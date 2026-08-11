using Siona.Docs.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Siona.Docs.Templates.ClPt
{
	public class ClPtTemplate(ClPtPDFGenerator pdfGenerator, ClPtDocxGenerator docxGenerator) : IDocumentTemplate
	{
		public string TemplateName => "AC&R";

		public byte[] GenerateDocx(Models.DocumentRequest request)
		{
			return docxGenerator.Generate(request);
		}

		public byte[] GeneratePdf(Models.DocumentRequest request)
		{
			return pdfGenerator.Generate(request);
		}
	}
}
