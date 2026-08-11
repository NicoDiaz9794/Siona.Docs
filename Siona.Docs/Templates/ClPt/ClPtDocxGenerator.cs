using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Siona.Docs.Models;
using System.Globalization;

namespace Siona.Docs.Templates.ClPt
{
	public class ClPtDocxGenerator
	{
		public byte[] Generate(DocumentRequest request)
		{
			if (request == null) throw new ArgumentNullException(nameof(request));

			using var ms = new MemoryStream();
			using (var wordDoc = WordprocessingDocument.Create(ms, WordprocessingDocumentType.Document))
			{
				var mainPart = wordDoc.AddMainDocumentPart();
				mainPart.Document = new Document(new Body());
				var body = mainPart.Document.Body;

				// ===== Portada estilo PT =====
				AddPtCoverPage(body, request);

				// ===== Secciones =====
				if (request.Sect != null && request.Sect.Any())
				{
					foreach (var section in request.Sect)
					{
						switch (section.Ty.ToLowerInvariant())
						{
							case "h":
								// Salto de página antes de cada heading
								body.Append(new Paragraph(new Run(new Break() { Type = BreakValues.Page })));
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

				// ===== Página de Anexos =====
				body.Append(new Paragraph(new Run(new Break() { Type = BreakValues.Page })));
				AddPtAnexosPage(body, request);

				mainPart.Document.Save();
			}

			return ms.ToArray();
		}

		// ===== Helper para manejar saltos de línea =====
		private static void AddTextWithBreaks(Paragraph paragraph, string text, RunProperties runProperties)
		{
			if (string.IsNullOrEmpty(text)) return;

			var lines = text.Split(new[] { '\n' }, StringSplitOptions.None);

			for (int i = 0; i < lines.Length; i++)
			{
				if (!string.IsNullOrEmpty(lines[i]))
				{
					var run = new Run();
					if (runProperties != null)
						run.Append(runProperties.CloneNode(true));
					run.Append(new Text(lines[i]));
					paragraph.Append(run);
				}

				// Agregar salto de línea excepto en la última línea
				if (i < lines.Length - 1)
				{
					var breakRun = new Run();
					if (runProperties != null)
						breakRun.Append(runProperties.CloneNode(true));
					breakRun.Append(new Break());
					paragraph.Append(breakRun);
				}
			}
		}

		// ===== PT Specific Helpers =====

		private static void AddPtCoverPage(Body body, DocumentRequest request)
		{
			// 1. Fecha
			var cultura = new CultureInfo("es-ES");
			string fechaFormateada = DateTime.Now.ToString("MMMM dd, yyyy", cultura);

			var dateParagraph = new Paragraph();
			dateParagraph.Append(new ParagraphProperties(
				new Justification { Val = JustificationValues.Right },
				new SpacingBetweenLines { After = "300" }));

			var dateRun = new Run(
				new RunProperties(
					new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
					new FontSize { Val = "22" },
					new Color { Val = "212529" }),
				new Text($"Ciudad, {fechaFormateada}"));
			dateParagraph.Append(dateRun);
			body.Append(dateParagraph);

			// 2. Bloque del destinatario
			var recipientParagraph = new Paragraph();
			recipientParagraph.Append(new ParagraphProperties(
				new SpacingBetweenLines { After = "240" }));

			// Para: (en negrita)
			recipientParagraph.Append(new Run(
				new RunProperties(
					new Bold(),
					new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
					new FontSize { Val = "24" },
					new Color { Val = "212529" }),
				new Text("Para:  ")));

			// Cliente
			recipientParagraph.Append(new Run(
				new RunProperties(
					new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
					new FontSize { Val = "24" },
					new Color { Val = "212529" }),
				new Text($"{request.clt}")));

			recipientParagraph.Append(new Run(new Break()));

			// CARGO
			recipientParagraph.Append(new Run(
				new RunProperties(
					new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
					new FontSize { Val = "24" },
					new Color { Val = "212529" }),
				new Text("{CARGO}")));

			recipientParagraph.Append(new Run(new Break()));

			// Cliente otra vez
			recipientParagraph.Append(new Run(
				new RunProperties(
					new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
					new FontSize { Val = "24" },
					new Color { Val = "212529" }),
				new Text($"{request.clt}")));

			recipientParagraph.Append(new Run(new Break()));

			// CIUDAD
			recipientParagraph.Append(new Run(
				new RunProperties(
					new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
					new FontSize { Val = "24" },
					new Color { Val = "212529" }),
				new Text("{CIUDAD}")));

			body.Append(recipientParagraph);

			// 3. Referencia
			var referenceParagraph = new Paragraph();
			referenceParagraph.Append(new ParagraphProperties(
				new SpacingBetweenLines { After = "240" }));

			referenceParagraph.Append(new Run(
				new RunProperties(
					new Bold(),
					new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
					new FontSize { Val = "24" },
					new Color { Val = "212529" }),
				new Text("Referencia:  ")));

			referenceParagraph.Append(new Run(
				new RunProperties(
					new Bold(),
					new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
					new FontSize { Val = "24" },
					new Color { Val = "212529" }),
				new Text(request.Tl)));

			body.Append(referenceParagraph);

			// 4. Introducción formal
			var intro1 = $"Apreciado(a) {request.clt},";
			AddParagraph(body, intro1);

			var intro2 = $"De acuerdo con su solicitud, KPMG Advisory, Tax & Legal S.A.S. (en adelante \"KPMG Colombia\") tiene el gusto de presentar a continuación el análisis de precios de transferencia sobre {request.ds}.";
			AddParagraph(body, intro2);

			var intro3 = "Por favor no dude en contactarnos si tiene alguna pregunta o inquietud.";
			AddParagraph(body, intro3);

			// 5. Firma
			var cordialmenteParagraph = new Paragraph();
			cordialmenteParagraph.Append(new ParagraphProperties(
				new SpacingBetweenLines { After = "180" }));

			cordialmenteParagraph.Append(new Run(
				new RunProperties(
					new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
					new FontSize { Val = "22" },
					new Color { Val = "212529" }),
				new Text("Cordialmente,")));

			body.Append(cordialmenteParagraph);

			// Tabla de firmas
			var table = new Table();

			var props = new TableProperties(
				new TableWidth { Type = TableWidthUnitValues.Pct, Width = "5000" },
				new TableBorders(
					new TopBorder { Val = BorderValues.None },
					new BottomBorder { Val = BorderValues.None },
					new LeftBorder { Val = BorderValues.None },
					new RightBorder { Val = BorderValues.None },
					new InsideHorizontalBorder { Val = BorderValues.None },
					new InsideVerticalBorder { Val = BorderValues.None }));

			table.AppendChild(props);

			var row = new TableRow();

			// Celda izquierda
			var leftCell = new TableCell();
			var leftParagraph = new Paragraph();
			leftParagraph.Append(new ParagraphProperties(new SpacingBetweenLines { After = "0" }));

			var leftRunProperties = new RunProperties(
				new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
				new FontSize { Val = "22" },
				new Color { Val = "212529" });

			AddTextWithBreaks(leftParagraph, "{NOMBRE SOCIO}\nSocio\nPrecios de transferencia", leftRunProperties);
			leftCell.Append(leftParagraph);

			// Celda derecha
			var rightCell = new TableCell();
			var rightParagraph = new Paragraph();
			rightParagraph.Append(new ParagraphProperties(new SpacingBetweenLines { After = "0" }));

			var rightRunProperties = new RunProperties(
				new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
				new FontSize { Val = "22" },
				new Color { Val = "212529" });

			AddTextWithBreaks(rightParagraph, "{NOMBRE GERENTE/DIRECTOR}\n{CARGO}\nPrecios de transferencia", rightRunProperties);
			rightCell.Append(rightParagraph);

			row.Append(leftCell);
			row.Append(rightCell);
			table.Append(row);
			body.Append(table);

			// Separación final
			body.Append(new Paragraph());
		}

		private static void AddHeading(Body body, string text)
		{
			if (string.IsNullOrWhiteSpace(text)) return;

			var paragraph = new Paragraph();

			var paragraphProperties = new ParagraphProperties(
				new Justification { Val = JustificationValues.Left },
				new SpacingBetweenLines { Before = "240", After = "120" });

			paragraph.Append(paragraphProperties);

			var runProperties = new RunProperties(
				new Color { Val = "00338D" }, // Color azul corporativo
				new RunFonts { Ascii = "KPMG Extralight", HighAnsi = "KPMG Extralight" },
				new FontSize { Val = "60" }, // 30pt
				new Bold());

			AddTextWithBreaks(paragraph, text, runProperties);
			body.Append(paragraph);
		}

		private static void AddParagraph(Body body, string text)
		{
			if (string.IsNullOrWhiteSpace(text)) return;

			var paragraph = new Paragraph();

			var paragraphProperties = new ParagraphProperties(
				new Justification { Val = JustificationValues.Both },
				new SpacingBetweenLines { After = "120" });

			paragraph.Append(paragraphProperties);

			var runProperties = new RunProperties(
				new Color { Val = "212529" },
				new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
				new FontSize { Val = "22" }); // 11pt

			AddTextWithBreaks(paragraph, text, runProperties);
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

			var props = new TableProperties(new TableBorders(
				new TopBorder { Val = BorderValues.Single, Size = 4, Color = "00338D" },
				new BottomBorder { Val = BorderValues.Single, Size = 4, Color = "00338D" },
				new LeftBorder { Val = BorderValues.Single, Size = 4, Color = "00338D" },
				new RightBorder { Val = BorderValues.Single, Size = 4, Color = "00338D" },
				new InsideHorizontalBorder { Val = BorderValues.Single, Size = 2, Color = "DCDCDC" },
				new InsideVerticalBorder { Val = BorderValues.Single, Size = 2, Color = "DCDCDC" }));
			table.AppendChild(props);

			// Header
			var headerRow = new TableRow();
			foreach (var col in columns)
			{
				var cell = new TableCell();
				var cellProps = new TableCellProperties(
					new Shading { Val = ShadingPatternValues.Clear, Color = "auto", Fill = "00338D" });
				cell.Append(cellProps);

				var p = new Paragraph();
				p.Append(new ParagraphProperties(new SpacingBetweenLines { After = "0" }));

				var rPr = new RunProperties(
					new Bold(),
					new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
					new FontSize { Val = "22" },
					new Color { Val = "FFFFFF" });

				AddTextWithBreaks(p, col ?? string.Empty, rPr);
				cell.Append(p);
				headerRow.Append(cell);
			}
			table.Append(headerRow);

			// Rows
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

						var bgColor = (rowIndex % 2 == 1) ? "F8FAFC" : "FFFFFF";

						var cellProps = new TableCellProperties(
							new Shading { Val = ShadingPatternValues.Clear, Color = "auto", Fill = bgColor });

						cell.Append(cellProps);

						var p = new Paragraph();
						p.Append(new ParagraphProperties(new SpacingBetweenLines { After = "0" }));

						var rPr = new RunProperties(
							new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
							new FontSize { Val = "20" },
							new Color { Val = "212529" });

						AddTextWithBreaks(p, cellText, rPr);
						cell.Append(p);
						tr.Append(cell);
					}
					table.Append(tr);
					rowIndex++;
				}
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

			foreach (var item in items)
			{
				var paragraph = new Paragraph();

				var paragraphProperties = new ParagraphProperties(
					new Indentation { Left = "720" },
					new SpacingBetweenLines { After = "120" });

				paragraph.Append(paragraphProperties);

				// Viñeta cuadrada
				var bulletRun = new Run(
					new RunProperties(
						new Color { Val = "212529" },
						new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
						new FontSize { Val = "20" }),
					new Text("▪ "));

				paragraph.Append(bulletRun);

				// Título
				if (!string.IsNullOrWhiteSpace(item.Tls))
				{
					var titleRunProperties = new RunProperties(
						new Bold(),
						new Color { Val = "212529" },
						new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
						new FontSize { Val = "24" });

					AddTextWithBreaks(paragraph, item.Tls, titleRunProperties);

					if (!string.IsNullOrWhiteSpace(item.Bls))
					{
						var separatorRun = new Run(
							new RunProperties(
								new Color { Val = "212529" },
								new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
								new FontSize { Val = "24" }),
							new Text(": "));

						paragraph.Append(separatorRun);
					}
				}

				// Contenido
				if (!string.IsNullOrWhiteSpace(item.Bls))
				{
					var contentRunProperties = new RunProperties(
						new Color { Val = "212529" },
						new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
						new FontSize { Val = "22" });

					AddTextWithBreaks(paragraph, item.Bls, contentRunProperties);
				}

				if (string.IsNullOrWhiteSpace(item.Tls) && string.IsNullOrWhiteSpace(item.Bls))
				{
					var emptyRun = new Run(
						new RunProperties(
							new Italic(),
							new Color { Val = "787878" },
							new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
							new FontSize { Val = "20" }),
						new Text("Item sin contenido"));

					paragraph.Append(emptyRun);
				}

				body.Append(paragraph);
			}
		}

		private static void AddPtAnexosPage(Body body, DocumentRequest request)
		{
			// Título de Anexos
			var titleParagraph = new Paragraph();
			titleParagraph.Append(new ParagraphProperties(
				new Justification { Val = JustificationValues.Left },
				new SpacingBetweenLines { Before = "240", After = "120" }));

			var titleRunProperties = new RunProperties(
				new Color { Val = "00338D" },
				new RunFonts { Ascii = "KPMG Extralight", HighAnsi = "KPMG Extralight" },
				new FontSize { Val = "60" }, // 30pt
				new Bold());

			AddTextWithBreaks(titleParagraph, "IV. Anexos", titleRunProperties);
			body.Append(titleParagraph);

			// Disclaimer opcional
			AddParagraph(body, "OPCIONAL Y SEGÚN CORRESPONDA");

			// Título de cláusula de responsabilidad
			var responsabilityTitleParagraph = new Paragraph();
			responsabilityTitleParagraph.Append(new ParagraphProperties(
				new Justification { Val = JustificationValues.Both },
				new SpacingBetweenLines { After = "120" }));

			var responsabilityTitleRunProperties = new RunProperties(
				new Bold(),
				new Color { Val = "212529" },
				new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
				new FontSize { Val = "22" });

			AddTextWithBreaks(responsabilityTitleParagraph, "Cláusula de Responsabilidad", responsabilityTitleRunProperties);
			body.Append(responsabilityTitleParagraph);

			// Texto de responsabilidad
			string responsabilityText = "KPMG Advisory, Tax & Legal S.A.S. realizó este documento con base en la información que la Compañía le proveyó, la cual se asume que es veraz, completa, precisa y pertinente. Este trabajo fue preparado por KPMG Advisory, Tax & Legal S.A.S., en consideración a que la Compañía conoce las materias de que trata el mismo. Es posible que las autoridades de control no compartan nuestra opinión y se genere por ello una disparidad de criterios. En todo caso, la responsabilidad principal de asegurar que el análisis esté completo y preciso reposa en la Compañía.\n\nEs importante tener en cuenta que el presente documento se ha basado en una razonable interpretación de las normas vigentes. Nuestros criterios son autónomos y por tanto nuestra interpretación de la norma puede diferir de aquellas que hagan las autoridades competentes en cada uno de los casos. Por lo anterior, KPMG Advisory, Tax & Legal S.A.S. salva su responsabilidad, incluyendo la de sus socios, empleados y consultores, frente a puntos de interpretación normativa, dejando de presente que su criterio y el de estos tienen fundamento legal y que podrían debatirse ante las diferentes autoridades.\n\nAprovechamos la oportunidad para agradecerles la confianza depositada en nosotros. En caso de requerir alguna información adicional con respecto a lo tratado en esta carta y su anexo, estamos a sus órdenes para suministrársela.";
			AddParagraph(body, responsabilityText);
		}
	}
}