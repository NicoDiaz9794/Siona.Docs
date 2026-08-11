using Siona.Docs.Interfaces;
using Siona.Docs.Models;
using Siona.Docs.Templates.ClTaX;
using Siona.Docs.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Siona.Docs.Templates
{
	public class ClTaxTemplate(ClTaxPDFGenerator pdfGenerator, ClTaxDocxGenerator docxGenerator) : IDocumentTemplate
	{
		public string TemplateName => "TAX";

		public byte[] GenerateDocx(DocumentRequest request)
		{
			// Usar docxGenerator para generar DOCX y retornar el resultado
			return docxGenerator.Generate(request);
		}

		public byte[] GeneratePdf(DocumentRequest request)
		{
			// Usar pdfGenerator para generar PDF y retornar el resultado
			return pdfGenerator.Generate(request);
		}
	}
}
