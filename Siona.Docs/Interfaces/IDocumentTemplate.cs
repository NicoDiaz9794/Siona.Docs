using Siona.Docs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Siona.Docs.Interfaces
{
	public interface IDocumentTemplate
	{
		byte[] GeneratePdf(DocumentRequest request);
		byte[] GenerateDocx(DocumentRequest request);
		string TemplateName { get; }
	}
}
