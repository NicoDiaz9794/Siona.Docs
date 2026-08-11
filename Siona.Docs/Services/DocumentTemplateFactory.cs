using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Siona.Docs.Interfaces;
using Siona.Docs.Templates;
using Siona.Docs.Templates.Blank;
using Siona.Docs.Templates.ClPt;
using Siona.Docs.Templates.ClTaX;

namespace Siona.Docs.Services
{
	public static class DocumentTemplateFactory
	{
		public static IDocumentTemplate GetTemplate(string templateName)
		{
			return templateName?.ToUpper() switch
			{
				"TAX" => new ClTaxTemplate(new ClTaxPDFGenerator(), new ClTaxDocxGenerator()),
				"AC&R" => new ClPtTemplate(new ClPtPDFGenerator(), new ClPtDocxGenerator()),
				"BLANK" => new BlankTemplate(),
				_ => throw new NotSupportedException($"Template '{templateName}' is not supported")
			};
		}

		public static List<string> GetAvailableTemplates()
		{
			return new List<string> { "AC&R", "TAX", "BLANK" };
		}
	}
}
