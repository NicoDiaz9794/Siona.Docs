using Siona.Docs.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Siona.Docs.Templates.Blank
{
	public class BlankTemplate : IDocumentTemplate
	{
		public string TemplateName => "BLANK";
		public byte[] GenerateDocx(Models.DocumentRequest request)
		{
			// Implementación para generar un documento Word basado en la plantilla BLANK
			throw new NotImplementedException();
		}
		public byte[] GeneratePdf(Models.DocumentRequest request)
		{
			// Implementación para generar un documento PDF basado en la plantilla BLANK	
			throw new NotImplementedException();
		}
	}
}
