using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Siona.Docs.Models
{
	public class DocumentRequest
	{
		public string Tl { get; set; } = string.Empty;
		public string Auth { get; set; } = string.Empty;
		public string? clt { get; set; } = string.Empty;
		public string? ds { get; set; } = string.Empty;
		public string? tmpl { get; set; } = string.Empty; //Plantill 1 o plantilla 2
		public string Fmt { get; set; } = "pdf"; // "pdf" o "word"
		public List<Section> Sect { get; set; } = new();
	}

}