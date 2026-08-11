
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Siona.Docs.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Siona.Docs.Templates.ClTaX
{
	public class ClTaxPDFGenerator
	{
		// Paleta corporativa
		private static readonly DeviceRgb BrandPrimary = new DeviceRgb(30, 64, 175);
		private static readonly DeviceRgb TextColor = new DeviceRgb(33, 37, 41);
		private static readonly DeviceRgb TableHeaderBg = new DeviceRgb(241, 245, 249);

		private const float PageMargin = 56f; // ~2cm

		public byte[] Generate(DocumentRequest request)
		{
			if (request == null) throw new ArgumentNullException(nameof(request));
			using var ms = new MemoryStream();

			if (!string.Equals(request.Fmt, "pdf", StringComparison.OrdinalIgnoreCase))
				return Array.Empty<byte>();

			using var writer = new PdfWriter(ms);
			using var pdf = new PdfDocument(writer);
			using var doc = new Document(pdf, PageSize.A4, immediateFlush: true);

			// Márgenes
			doc.SetMargins(PageMargin, PageMargin, PageMargin, PageMargin);

			// Metadatos
			pdf.GetDocumentInfo()
			   .SetAuthor(request.Auth ?? string.Empty)
			   .SetTitle(request.Tl ?? "Documento")
			   .SetCreator("Siona Docs - Azure Function")
			   .SetSubject("Reporte");

			// ===== Fuentes personalizadas =====
			// Coloca tus TTF/OTF en /Fonts y usa nombres reales de archivo.
			var fontsDir = System.IO.Path.Combine(AppContext.BaseDirectory, "Fonts");

			// Arial para párrafos
			var arialFont = TryLoadFont(System.IO.Path.Combine(fontsDir, "Arial.ttf"))
							?? PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA);

			// KPMG Bold (tu fuente corporativa) para títulos/encabezados
			var kpmgBoldFont = TryLoadFont(System.IO.Path.Combine(fontsDir, "KPMG-Bold.ttf"))
							   ?? PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA_BOLD);

			// Fuente base por defecto en el documento
			doc.SetFont(arialFont).SetFontColor(TextColor);

			// Portada
			AddCoverPage(doc, request, arialFont, kpmgBoldFont);
			doc.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));

			// Contenido
			if (request.Sect != null && request.Sect.Any())
			{
				foreach (var section in request.Sect)
				{
					switch (section?.Ty?.ToLowerInvariant())
					{
						case "h":
							AddHeading(doc, section?.Txt, kpmgBoldFont);
							break;

						case "p":
							AddParagraph(doc, section?.Txt, arialFont);
							break;

						case "t":
							AddTable(doc, section?.Cols, section?.Rws, arialFont, kpmgBoldFont);
							break;

						case "ls":
							AddList(doc, section?.Itms, arialFont, kpmgBoldFont);
							break;

						default:
							if (!string.IsNullOrWhiteSpace(section?.Txt))
								AddParagraph(doc, section.Txt, arialFont);
							break;
					}
				}
			}
			else
			{
				AddParagraph(doc, "No hay secciones para mostrar.", arialFont);
			}

			doc.Close();
			return ms.ToArray();
		}

		// Carga una fuente TTF/OTF con soporte Unicode y embedding. Devuelve null si falla.
		private static PdfFont? TryLoadFont(string fontPath)
		{
			try
			{
				if (File.Exists(fontPath))
				{
					// IDENTITY_H = Unicode; true = embed font in PDF
					return PdfFontFactory.CreateFont(fontPath, iText.IO.Font.PdfEncodings.IDENTITY_H);
				}
			}
			catch
			{
				// Log opcional
			}
			return null;
		}

		// ===== Helpers =====

		private static void AddCoverPage(Document doc, DocumentRequest request, PdfFont baseFont, PdfFont boldFont)
		{
			var title = new Paragraph(request.Tl ?? "Reporte")
				.SetFont(boldFont).SetFontSize(24).SetFontColor(BrandPrimary)
				.SetTextAlignment(TextAlignment.LEFT).SetMarginTop(100);

			var author = new Paragraph(string.IsNullOrWhiteSpace(request.Auth) ? "" : $"Autor: {request.Auth}")
				.SetFont(baseFont).SetFontSize(11).SetFontColor(TextColor).SetMarginTop(10);

			var date = new Paragraph($"Fecha: {DateTime.Now:dd/MM/yyyy}")
				.SetFont(baseFont).SetFontSize(11).SetFontColor(TextColor).SetMarginTop(2);

			var line = new iText.Layout.Element.LineSeparator(new iText.Kernel.Pdf.Canvas.Draw.SolidLine(1))
				.SetStrokeColor(BrandPrimary).SetMarginTop(20).SetMarginBottom(30);

			string executiveSummary = request.Sect?
				.FirstOrDefault(s => string.Equals(s.Ty, "p", StringComparison.OrdinalIgnoreCase))?.Txt;

			var card = BuildInfoCard("Resumen",
				string.IsNullOrWhiteSpace(executiveSummary)
					? "Este reporte ha sido generado automáticamente."
					: executiveSummary,
				baseFont, boldFont);

			doc.Add(title);
			if (!string.IsNullOrWhiteSpace(request.Auth)) doc.Add(author);
			doc.Add(date);
			doc.Add(line);
			doc.Add(card);
		}

		private static Div BuildInfoCard(string header, string body, PdfFont baseFont, PdfFont boldFont)
		{
			var headerP = new Paragraph(header)
				.SetFont(boldFont).SetFontSize(12).SetFontColor(BrandPrimary).SetMarginBottom(6);

			var bodyP = new Paragraph(body ?? string.Empty)
				.SetFont(baseFont).SetFontSize(11).SetFontColor(TextColor)
				.SetTextAlignment(TextAlignment.JUSTIFIED);

			var container = new Div()
				.SetBorder(new iText.Layout.Borders.SolidBorder(new DeviceRgb(226, 232, 240), 1))
				.SetBackgroundColor(new DeviceRgb(248, 250, 252))
				.SetPadding(12).SetMarginTop(5);

			container.Add(headerP);
			container.Add(bodyP);
			return container;
		}

		private static void AddHeading(Document doc, string text, PdfFont boldFont)
		{
			if (string.IsNullOrWhiteSpace(text)) return;
			var p = new Paragraph(text)
				.SetFont(boldFont).SetFontSize(14).SetFontColor(BrandPrimary)
				.SetMarginTop(16).SetMarginBottom(6);
			doc.Add(p);
		}

		private static void AddParagraph(Document doc, string text, PdfFont baseFont)
		{
			if (string.IsNullOrWhiteSpace(text)) return;
			var p = new Paragraph(text)
				.SetFont(baseFont).SetFontSize(11).SetFontColor(TextColor)
				.SetTextAlignment(TextAlignment.JUSTIFIED).SetMarginBottom(8);
			doc.Add(p);
		}

		private static void AddTable(
			Document doc,
			IList<string> columns,
			IEnumerable<IEnumerable<string>> rows,
			PdfFont baseFont,
			PdfFont boldFont)
		{
			if (columns == null || columns.Count == 0)
			{
				AddParagraph(doc, "Tabla sin columnas.", baseFont);
				return;
			}

			var table = new Table(columns.Count, true)
				.UseAllAvailableWidth().SetMarginTop(8).SetMarginBottom(12);

			// Header
			foreach (var col in columns)
			{
				var headerCell = new Cell()
					.Add(new Paragraph(col ?? string.Empty)
						.SetFont(boldFont).SetFontSize(10).SetFontColor(TextColor))
					.SetBackgroundColor(TableHeaderBg)
					.SetBorder(new iText.Layout.Borders.SolidBorder(new DeviceRgb(226, 232, 240), 1))
					.SetPadding(6);
				table.AddHeaderCell(headerCell);
			}

			// Rows (zebra)
			if (rows != null && rows.Any())
			{
				int r = 0;
				foreach (var row in rows)
				{
					var bg = (r % 2 == 1) ? new DeviceRgb(250, 250, 250) : ColorConstants.WHITE;
					for (int c = 0; c < columns.Count; c++)
					{
						string cellText = (row != null && c < row.Count()) ? row.ElementAt(c) : string.Empty;
						var cell = new Cell()
							.Add(new Paragraph(cellText ?? string.Empty)
								.SetFont(baseFont).SetFontSize(10).SetFontColor(TextColor))
							.SetBackgroundColor(bg)
							.SetBorder(new iText.Layout.Borders.SolidBorder(new DeviceRgb(226, 232, 240), 1))
							.SetPadding(6);
						table.AddCell(cell);
					}
					r++;
				}
			}
			else
			{
				var empty = new Cell(1, columns.Count)
					.Add(new Paragraph("Sin datos")
						.SetFont(baseFont).SetFontSize(10).SetFontColor(new DeviceRgb(100, 116, 139)))
					.SetTextAlignment(TextAlignment.CENTER).SetPadding(8);
				table.AddCell(empty);
			}

			doc.Add(table);
		}

		private static void AddList(Document doc, IList<ItemList> items, PdfFont baseFont, PdfFont boldFont)
		{
			if (items == null || items.Count == 0)
			{
				AddParagraph(doc, "Lista vacía.", baseFont);
				return;
			}

			// Crear una lista con viñetas
			var list = new List()
				.SetSymbolIndent(12)
				.SetListSymbol("\u2022") // Bullet point
				.SetMarginLeft(20)
				.SetMarginBottom(10);

			foreach (var item in items)
			{
				// Crear el contenido del item
				var listItem = new ListItem();

				// Si tiene título (Tls), agregarlo en negrita
				if (!string.IsNullOrWhiteSpace(item.Tls))
				{
					var titleParagraph = new Paragraph()
						.Add(new Text(item.Tls)
							.SetFont(boldFont)
							.SetFontSize(11)
							.SetFontColor(BrandPrimary))
						.SetMarginBottom(2);

					listItem.Add(titleParagraph);
				}

				// Agregar el contenido (Bls) si existe
				if (!string.IsNullOrWhiteSpace(item.Bls))
				{
					var contentParagraph = new Paragraph(item.Bls)
						.SetFont(baseFont)
						.SetFontSize(10)
						.SetFontColor(TextColor)
						.SetTextAlignment(TextAlignment.JUSTIFIED)
						.SetMarginBottom(4);

					listItem.Add(contentParagraph);
				}

				// Si no hay ni título ni contenido, agregar texto por defecto
				if (string.IsNullOrWhiteSpace(item.Tls) && string.IsNullOrWhiteSpace(item.Bls))
				{
					var emptyParagraph = new Paragraph("Item sin contenido")
						.SetFont(baseFont)
						.SetFontSize(10)
						.SetFontColor(new DeviceRgb(100, 116, 139));

					listItem.Add(emptyParagraph);
				}

				list.Add(listItem);
			}

			doc.Add(list);
		}
	}
}
