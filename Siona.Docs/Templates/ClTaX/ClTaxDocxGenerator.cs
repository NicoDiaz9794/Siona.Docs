
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Siona.Docs.Models;

namespace Siona.Docs.Templates.ClTaX
{
	public class ClTaxDocxGenerator
	{
		public byte[] Generate(DocumentRequest request)
		{
			if (request == null) throw new ArgumentNullException(nameof(request));
			if (!string.Equals(request.Fmt, "word", StringComparison.OrdinalIgnoreCase) &&
				!string.Equals(request.Fmt, "docx", StringComparison.OrdinalIgnoreCase))
			{
				return Array.Empty<byte>();
			}

			using var ms = new MemoryStream();
			using (var wordDoc = WordprocessingDocument.Create(ms, WordprocessingDocumentType.Document))
			{
				var mainPart = wordDoc.AddMainDocumentPart();
				mainPart.Document = new Document(new Body());
				var body = mainPart.Document.Body;

				// ===== Portada =====
				AddTitle(body, request.Tl ?? "Reporte");
				if (!string.IsNullOrWhiteSpace(request.Auth))
					AddParagraph(body, $"Autor: {request.Auth}");
				AddParagraph(body, $"Fecha: {DateTime.Now:dd/MM/yyyy}");
				AddParagraph(body, new string('-', 40));
				AddHeading(body, "Resumen");
				var executiveSummary = request.Sect?
					.FirstOrDefault(s => s.Ty.Equals("paragraph", StringComparison.OrdinalIgnoreCase))?.Txt
					?? "Este reporte ha sido generado automáticamente.";
				AddParagraph(body, executiveSummary);

				// Salto de página
				body.Append(new Paragraph(new Run(new Break() { Type = BreakValues.Page })));

				// ===== Secciones =====
				if (request.Sect != null && request.Sect.Any())
				{
					foreach (var section in request.Sect)
					{
						switch (section.Ty.ToLowerInvariant())
						{
							case "h":
								AddHeading(body, section.Txt);
								break;
							case "p":
								AddParagraph(body, section.Txt);
								break;
							case "t":
								AddTable(body, section.Cols, section.Rws);
								break;
							case "ls":
								AddList(body, section.Itms);
								break;
							default:
								if (!string.IsNullOrWhiteSpace(section.Txt))
									AddParagraph(body, section.Txt);
								break;
						}
					}
				}
				else
				{
					AddParagraph(body, "No hay secciones para mostrar.");
				}

				mainPart.Document.Save();
			}

			return ms.ToArray();
		}

		// ===== Helpers =====

		private static void AddTitle(Body body, string text)
		{
			var paragraph = new Paragraph();

			var paragraphProperties = new ParagraphProperties(
				new ParagraphStyleId { Val = "Title" },
				new Justification { Val = JustificationValues.Left },
				new SpacingBetweenLines { After = "200" });

			paragraph.Append(paragraphProperties);

			var runProperties = new RunProperties(
				new Color { Val = "1E40AF" },
				new RunFonts { Ascii = "KPMG Bold", HighAnsi = "KPMG Bold" },
				new FontSize { Val = "48" }, // 24pt
				new Bold());

			var run = new Run(runProperties, new Text(text ?? string.Empty));
			paragraph.Append(run);

			body.Append(paragraph);
		}

		private static void AddHeading(Body body, string text)
		{
			var paragraph = new Paragraph();

			var paragraphProperties = new ParagraphProperties(
				new ParagraphStyleId { Val = "Heading1" },
				new Justification { Val = JustificationValues.Left },
				new SpacingBetweenLines { Before = "160", After = "80" });

			paragraph.Append(paragraphProperties);

			var runProperties = new RunProperties(
				new Color { Val = "1E40AF" },
				new RunFonts { Ascii = "KPMG Bold", HighAnsi = "KPMG Bold" },
				new FontSize { Val = "28" }, // 14pt
				new Bold());

			var run = new Run(runProperties, new Text(text ?? string.Empty));
			paragraph.Append(run);

			body.Append(paragraph);
		}

		private static void AddParagraph(Body body, string text)
		{
			var paragraph = new Paragraph();

			var paragraphProperties = new ParagraphProperties(
				new Justification { Val = JustificationValues.Both },
				new SpacingBetweenLines { After = "80" });

			paragraph.Append(paragraphProperties);

			var runProperties = new RunProperties(
				new Color { Val = "212529" },
				new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
				new FontSize { Val = "22" }); // 11pt

			var run = new Run(runProperties, new Text(text ?? string.Empty));
			paragraph.Append(run);

			body.Append(paragraph);
		}

		private static void AddTable(Body body, IList<string> columns, IEnumerable<IEnumerable<string>> rows)
		{
			if (columns == null || columns.Count == 0)
			{
				AddParagraph(body, "Tabla sin columnas.");
				return;
			}

			var table = new Table();

			// Bordes básicos con color suave similar al PDF
			var props = new TableProperties(new TableBorders(
				new TopBorder { Val = BorderValues.Single, Size = 4, Color = "E2E8F0" },
				new BottomBorder { Val = BorderValues.Single, Size = 4, Color = "E2E8F0" },
				new LeftBorder { Val = BorderValues.Single, Size = 4, Color = "E2E8F0" },
				new RightBorder { Val = BorderValues.Single, Size = 4, Color = "E2E8F0" },
				new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4, Color = "E2E8F0" },
				new InsideVerticalBorder { Val = BorderValues.Single, Size = 4, Color = "E2E8F0" }));
			table.AppendChild(props);

			// Header con fondo y texto en negrita
			var headerRow = new TableRow();
			foreach (var col in columns)
			{
				var cell = new TableCell();

				var cellProps = new TableCellProperties(
					new TableCellBorders(
						new TopBorder { Val = BorderValues.Single, Size = 4, Color = "E2E8F0" },
						new BottomBorder { Val = BorderValues.Single, Size = 4, Color = "E2E8F0" },
						new LeftBorder { Val = BorderValues.Single, Size = 4, Color = "E2E8F0" },
						new RightBorder { Val = BorderValues.Single, Size = 4, Color = "E2E8F0" }
					),
					new Shading { Val = ShadingPatternValues.Clear, Color = "auto", Fill = "F1F5F9" });

				cell.Append(cellProps);

				var p = new Paragraph();
				p.Append(new ParagraphProperties(new SpacingBetweenLines { After = "0" }));

				var rPr = new RunProperties(
					new Bold(),
					new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
					new FontSize { Val = "20" },
					new Color { Val = "212529" });

				var r = new Run(rPr, new Text(col ?? string.Empty));
				p.Append(r);
				cell.Append(p);
				headerRow.Append(cell);
			}
			table.Append(headerRow);

			// Filas con efecto "zebra" y texto estándar
			if (rows != null && rows.Any())
			{
				int rowIndex = 0;
				foreach (var row in rows)
				{
					var tr = new TableRow();
					var rowList = row?.ToList() ?? new List<string>();
					for (int c = 0; c < columns.Count; c++)
					{
						string cellText = c < rowList.Count ? rowList[c] : string.Empty;
						var cell = new TableCell();

						var bgColor = (rowIndex % 2 == 1) ? "FAFAFA" : "FFFFFF";

						var cellProps = new TableCellProperties(
							new TableCellBorders(
								new TopBorder { Val = BorderValues.Single, Size = 4, Color = "E2E8F0" },
								new BottomBorder { Val = BorderValues.Single, Size = 4, Color = "E2E8F0" },
								new LeftBorder { Val = BorderValues.Single, Size = 4, Color = "E2E8F0" },
								new RightBorder { Val = BorderValues.Single, Size = 4, Color = "E2E8F0" }
							),
							new Shading { Val = ShadingPatternValues.Clear, Color = "auto", Fill = bgColor });

						cell.Append(cellProps);

						var p = new Paragraph();
						p.Append(new ParagraphProperties(new SpacingBetweenLines { After = "0" }));

						var rPr = new RunProperties(
							new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
							new FontSize { Val = "20" },
							new Color { Val = "212529" });

						var r = new Run(rPr, new Text(cellText ?? string.Empty));
						p.Append(r);
						cell.Append(p);
						tr.Append(cell);
					}
					table.Append(tr);
					rowIndex++;
				}
			}
			else
			{
				// Mensaje de tabla vacía
				var row = new TableRow();
				var cell = new TableCell();

				var cellProps = new TableCellProperties(
					new TableCellBorders(
						new TopBorder { Val = BorderValues.Single, Size = 4, Color = "E2E8F0" },
						new BottomBorder { Val = BorderValues.Single, Size = 4, Color = "E2E8F0" },
						new LeftBorder { Val = BorderValues.Single, Size = 4, Color = "E2E8F0" },
						new RightBorder { Val = BorderValues.Single, Size = 4, Color = "E2E8F0" }
					),
					new GridSpan { Val = columns.Count },
					new Shading { Val = ShadingPatternValues.Clear, Color = "auto", Fill = "FFFFFF" });

				cell.Append(cellProps);

				var p = new Paragraph();
				p.Append(new ParagraphProperties(
					new Justification { Val = JustificationValues.Center },
					new SpacingBetweenLines { After = "0" }));

				var rPr = new RunProperties(
					new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
					new FontSize { Val = "20" },
					new Color { Val = "64748B" });

				var r = new Run(rPr, new Text("Sin datos"));
				p.Append(r);
				cell.Append(p);
				row.Append(cell);
				table.Append(row);
			}

			body.Append(table);
		}

		private static void AddList(Body body, IList<ItemList> items)
		{
			if (items == null || items.Count == 0)
			{
				AddParagraph(body, "Lista vacía.");
				return;
			}

			// Crear lista con viñetas
			foreach (var item in items)
			{
				var paragraph = new Paragraph();

				// Propiedades del párrafo con indentación para simular lista
				var paragraphProperties = new ParagraphProperties(
					new Indentation { Left = "720" }, // 720 twips = ~0.5 inch
					new SpacingBetweenLines { After = "120" });

				paragraph.Append(paragraphProperties);

				// Agregar viñeta
				var bulletRun = new Run(
					new RunProperties(
						new Color { Val = "1E40AF" },
						new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
						new FontSize { Val = "20" }),
					new Text("• "));

				paragraph.Append(bulletRun);

				// Agregar título del item si existe (en negrita)
				if (!string.IsNullOrWhiteSpace(item.Tls))
				{
					var titleRun = new Run(
						new RunProperties(
							new Bold(),
							new Color { Val = "1E40AF" },
							new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
							new FontSize { Val = "22" }), // 11pt
						new Text(item.Tls));

					paragraph.Append(titleRun);

					// Si también hay contenido, agregar dos puntos y espacio
					if (!string.IsNullOrWhiteSpace(item.Bls))
					{
						var separatorRun = new Run(
							new RunProperties(
								new Color { Val = "212529" },
								new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
								new FontSize { Val = "22" }),
							new Text(": "));

						paragraph.Append(separatorRun);
					}
				}

				// Agregar contenido del item si existe
				if (!string.IsNullOrWhiteSpace(item.Bls))
				{
					var contentRun = new Run(
						new RunProperties(
							new Color { Val = "212529" },
							new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
							new FontSize { Val = "22" }), // 11pt
						new Text(item.Bls));

					paragraph.Append(contentRun);
				}

				// Si no hay ni título ni contenido, mostrar mensaje por defecto
				if (string.IsNullOrWhiteSpace(item.Tls) && string.IsNullOrWhiteSpace(item.Bls))
				{
					var emptyRun = new Run(
						new RunProperties(
							new Italic(),
							new Color { Val = "64748B" },
							new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
							new FontSize { Val = "20" }),
						new Text("Item sin contenido"));

					paragraph.Append(emptyRun);
				}

				body.Append(paragraph);
			}

			// Agregar espacio después de la lista
			var spaceParagraph = new Paragraph();
			spaceParagraph.Append(new ParagraphProperties(new SpacingBetweenLines { After = "120" }));
			body.Append(spaceParagraph);
		}
	}
}
