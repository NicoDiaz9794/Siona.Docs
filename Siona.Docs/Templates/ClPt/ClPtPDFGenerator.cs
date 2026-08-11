using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Siona.Docs.Models;
using System.Globalization;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using iText.Layout.Borders;

namespace Siona.Docs.Templates.ClPt
{
	public class ClPtPDFGenerator
	{
		// Paleta corporativa para TAX template
		private static readonly DeviceRgb BrandPrimary = new DeviceRgb(0, 51, 141); // Azul más corporativo
		private static readonly DeviceRgb TextColor = new DeviceRgb(33, 37, 41);

		private const float PageMargin = 56f; // ~2cm

		public byte[] Generate(DocumentRequest request)
		{
			if (request == null) throw new ArgumentNullException(nameof(request));
			using var ms = new MemoryStream();

			using var writer = new PdfWriter(ms);
			using var pdf = new PdfDocument(writer);
			using var doc = new Document(pdf, PageSize.A4, immediateFlush: true);

			// Márgenes
			doc.SetMargins(PageMargin, PageMargin, PageMargin, PageMargin);

			// Metadatos
			pdf.GetDocumentInfo()
			   .SetAuthor(request.Auth ?? string.Empty)
			   .SetTitle(request.Tl ?? "Documento TAX")
			   .SetCreator("Siona Docs - Azure Function")
			   .SetSubject("Reporte TAX Template");

			// ===== Fuentes =====
			var fontsDir = System.IO.Path.Combine(AppContext.BaseDirectory, "Fonts");

			var arialFont = TryLoadFont(System.IO.Path.Combine(fontsDir, "Arial.ttf"))
							?? PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA);

			var kpmgBoldFont = TryLoadFont(System.IO.Path.Combine(fontsDir, "KPMG-Bold.ttf"))
							   ?? PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA_BOLD);

			var kpmgThinFont = TryLoadFont(System.IO.Path.Combine(fontsDir, "KPMG-Extralight.ttf"))
							   ?? PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.HELVETICA_BOLD);

			// Fuente base por defecto
			doc.SetFont(arialFont).SetFontColor(TextColor);

			// Portada estilo PT
			AddPtCoverPage(doc, request, arialFont, kpmgBoldFont);

			// Contenido
			if (request.Sect != null && request.Sect.Any())
			{
				foreach (var section in request.Sect)
				{
					switch (section?.Ty?.ToLowerInvariant())
					{
						case "h":
							doc.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
							AddHeading(doc, section?.Txt, kpmgThinFont);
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

			// Portada estilo PT
			doc.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
			AddPtAnexosPage(doc, request, arialFont, kpmgBoldFont, kpmgThinFont);

			doc.Close();
			return ms.ToArray();
		}

		private static PdfFont? TryLoadFont(string fontPath)
		{
			try
			{
				if (File.Exists(fontPath))
				{
					return PdfFontFactory.CreateFont(fontPath, iText.IO.Font.PdfEncodings.IDENTITY_H);
				}
			}
			catch { }
			return null;
		}

		// ===== TAX Specific Helpers =====
		private static void AddPtCoverPage(Document doc, DocumentRequest request, PdfFont baseFont, PdfFont boldFont)
		{

			//
			// 1. Fecha
			//

			var cultura = new CultureInfo("es-ES");
			string fechaFormateada = DateTime.Now.ToString("MMMM dd, yyyy", cultura);
			doc.Add(new Paragraph($"Ciudad, {fechaFormateada}")
					.SetTextAlignment(TextAlignment.RIGHT)
					.SetFont(baseFont)
					.SetFontSize(11)
					.SetMarginBottom(25));

			//
			// 2. Bloque del destinatario
			//

			var recipient = new Paragraph()
		.SetFont(baseFont)
		.SetFontSize(12)
		.SetMarginBottom(20);

			recipient.Add(new Text("Para:  ").SetFont(boldFont));
			recipient.Add($"{request.clt}\n");
			recipient.Add(new Text("{CARGO}\n").SetFont(baseFont));
			recipient.Add($"{request.clt}\n");
			recipient.Add(new Text("{CIUDAD}\n").SetFont(baseFont));

			doc.Add(recipient);

			//
			// 3. Referencia
			//

			doc.Add(new Paragraph()
					.Add(new Text("Referencia:  ").SetFont(boldFont))
					.Add(request.Tl).SetFont(boldFont)
					.SetFontSize(12)
					.SetMarginBottom(20));

			//
			// 4. Introducción formal
			//

			var intro1 = $"Apreciado(a) {request.clt},";
			var intro2 =
				$"De acuerdo con su solicitud, KPMG Advisory, Tax & Legal S.A.S. (en adelante \"KPMG Colombia\") " +
				$"tiene el gusto de presentar a continuación el análisis de precios de transferencia sobre {request.ds}.";
			var intro3 = "Por favor no dude en contactarnos si tiene alguna pregunta o inquietud.";

			doc.Add(new Paragraph(intro1)
				.SetFont(baseFont)
				.SetFontSize(11)
				.SetMarginBottom(10));

			doc.Add(new Paragraph(intro2)
				.SetFont(baseFont)
				.SetFontSize(11)
				.SetTextAlignment(TextAlignment.JUSTIFIED)
				.SetMarginBottom(10));

			doc.Add(new Paragraph(intro3)
				.SetFont(baseFont)
				.SetFontSize(11)
				.SetTextAlignment(TextAlignment.JUSTIFIED)
				.SetMarginBottom(20));


			//
			// 5. Firma
			//
			doc.Add(new Paragraph("Cordialmente,")
				.SetFont(baseFont)
				.SetFontSize(11)
				.SetMarginBottom(12));

			var table = new Table(2).UseAllAvailableWidth();

			var left = new Paragraph()
				.Add(new Text("{NOMBRE SOCIO}\n").SetFont(baseFont))
				.Add("Socio\n")
				.Add("Precios de transferencia")
				.SetFont(baseFont)
				.SetFontSize(11);

			var right = new Paragraph()
				.Add(new Text($"{{NOMBRE GERENTE/DIRECTOR}}\n").SetFont(baseFont))
				.Add($"{{CARGO}}\n")
				.Add("Precios de transferencia")
				.SetFont(baseFont)
				.SetFontSize(11);

			table.AddCell(new Cell().Add(left).SetBorder(Border.NO_BORDER));
			table.AddCell(new Cell().Add(right).SetBorder(Border.NO_BORDER));
			doc.Add(table);


			// separación final
			doc.Add(new Paragraph("\n"));

		}


		private static void AddHeading(Document doc, string text, PdfFont thinFont)
		{
			if (string.IsNullOrWhiteSpace(text)) return;
			var p = new Paragraph(text)
				.SetFont(thinFont)
				.SetFontSize(30)
				.SetFontColor(BrandPrimary)
				.SetMarginTop(20)
				.SetMarginBottom(10);
			doc.Add(p);
		}

		private static void AddParagraph(Document doc, string text, PdfFont baseFont)
		{
			if (string.IsNullOrWhiteSpace(text)) return;
			var p = new Paragraph(text)
				.SetFont(baseFont)
				.SetFontSize(11)
				.SetFontColor(TextColor)
				.SetTextAlignment(TextAlignment.JUSTIFIED)
				.SetMarginBottom(10);
			doc.Add(p);
		}

		private static void AddTable(Document doc, IList<string> columns, IEnumerable<IEnumerable<string>> rows, PdfFont baseFont, PdfFont boldFont)
		{
			if (columns == null || columns.Count == 0)
			{
				AddParagraph(doc, "Tabla sin columnas.", baseFont);
				return;
			}

			var table = new Table(columns.Count, true).UseAllAvailableWidth().SetMarginTop(10).SetMarginBottom(15);

			// Header
			foreach (var col in columns)
			{
				var headerCell = new Cell()
					.Add(new Paragraph(col ?? string.Empty)
						.SetFont(boldFont)
						.SetFontSize(11)
						.SetFontColor(ColorConstants.WHITE))
					.SetBackgroundColor(BrandPrimary)
					.SetBorder(new iText.Layout.Borders.SolidBorder(ColorConstants.WHITE, 1))
					.SetPadding(8);
				table.AddHeaderCell(headerCell);
			}

			// Rows
			if (rows != null && rows.Any())
			{
				int r = 0;
				foreach (var row in rows)
				{
					var bg = (r % 2 == 1) ? new DeviceRgb(248, 250, 252) : ColorConstants.WHITE;
					for (int c = 0; c < columns.Count; c++)
					{
						string cellText = (row != null && c < row.Count()) ? row.ElementAt(c) : string.Empty;
						var cell = new Cell()
							.Add(new Paragraph(cellText ?? string.Empty)
								.SetFont(baseFont)
								.SetFontSize(10)
								.SetFontColor(TextColor))
							.SetBackgroundColor(bg)
							.SetBorder(new iText.Layout.Borders.SolidBorder(new DeviceRgb(220, 220, 220), 1))
							.SetPadding(6);
						table.AddCell(cell);
					}
					r++;
				}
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

			var list = new List()
				.SetSymbolIndent(12)
				.SetListSymbol("\u25AA") // ▪ (square bullet)
				.SetMarginLeft(20)
				.SetMarginBottom(15);

			foreach (var item in items)
			{
				var listItem = new ListItem();

				if (!string.IsNullOrWhiteSpace(item.Tls))
				{
					var titleParagraph = new Paragraph()
						.Add(new Text(item.Tls)
							.SetFont(boldFont)
							.SetFontSize(12)
							.SetFontColor(TextColor))
						.SetMarginBottom(3);

					listItem.Add(titleParagraph);
				}

				if (!string.IsNullOrWhiteSpace(item.Bls))
				{
					var contentParagraph = new Paragraph(item.Bls)
						.SetFont(baseFont)
						.SetFontSize(11)
						.SetFontColor(TextColor)
						.SetTextAlignment(TextAlignment.JUSTIFIED)
						.SetMarginBottom(8);

					listItem.Add(contentParagraph);
				}

				if (string.IsNullOrWhiteSpace(item.Tls) && string.IsNullOrWhiteSpace(item.Bls))
				{
					var emptyParagraph = new Paragraph("Item sin contenido")
						.SetFont(baseFont)
						.SetFontSize(10)
						.SetFontColor(new DeviceRgb(120, 120, 120));

					listItem.Add(emptyParagraph);
				}

				list.Add(listItem);
			}

			doc.Add(list);
		}

		private static void AddPtAnexosPage(Document doc, DocumentRequest request, PdfFont baseFont, PdfFont boldFont, PdfFont thinFont)
		{
			string titleText = "IV. Anexos";
			var title = new Paragraph(titleText)
				.SetFont(thinFont)
				.SetFontSize(30)
				.SetFontColor(BrandPrimary)
				.SetMarginTop(20)
				.SetMarginBottom(10);
			doc.Add(title);

			string disclaimerText = "OPCIONAL Y SEGÚN CORRESPONDA";
			var disclaimer = new Paragraph(disclaimerText)
				.SetFont(baseFont)
				.SetFontSize(11)
				.SetFontColor(TextColor)
				.SetTextAlignment(TextAlignment.JUSTIFIED)
				.SetMarginBottom(10);
			doc.Add(disclaimer);

			string responsabilityTitleText = "Cláusula de Responsabilidad";
			var responsabilityTitle = new Paragraph(responsabilityTitleText)
				.SetFont(boldFont)
				.SetFontSize(11)
				.SetFontColor(TextColor)
				.SetTextAlignment(TextAlignment.JUSTIFIED)
				.SetMarginBottom(10);
			doc.Add(responsabilityTitle);

			string responsabilityText = "KPMG Advisory, Tax & Legal S.A.S. realizó este documento con base en la información que la Compañía le proveyó, la cual se asume que es veraz, completa, precisa y pertinente. Este trabajo fue preparado por KPMG Advisory, Tax & Legal S.A.S., en consideración a que la Compañía conoce las materias de que trata el mismo. Es posible que las autoridades de control no compartan nuestra opinión y se genere por ello una disparidad de criterios. En todo caso, la responsabilidad principal de asegurar que el análisis esté completo y preciso reposa en la Compañía. \n\nEs importante tener en cuenta que el presente documento se ha basado en una razonable interpretación de las normas vigentes. Nuestros criterios son autónomos y por tanto nuestra interpretación de la norma puede diferir de aquellas que hagan las autoridades competentes en cada uno de los casos. Por lo anterior, KPMG Advisory, Tax & Legal S.A.S. salva su responsabilidad, incluyendo la de sus socios, empleados y consultores, frente a puntos de interpretación normativa, dejando de presente que su criterio y el de estos tienen fundamento legal y que podrían debatirse ante las diferentes autoridades. \n\nAprovechamos la oportunidad para agradecerles la confianza depositada en nosotros. En caso de requerir alguna información adicional con respecto a lo tratado en esta carta y su anexo, estamos a sus órdenes para suministrársela. ";
			var responsability = new Paragraph(responsabilityText)
				.SetFont(baseFont)
				.SetFontSize(11)
				.SetFontColor(TextColor)
				.SetTextAlignment(TextAlignment.JUSTIFIED)
				.SetMarginBottom(10);
			doc.Add(responsability);
		}
	}
}
