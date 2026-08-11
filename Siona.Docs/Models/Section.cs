using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Siona.Docs.Models
{
	public class Section
	{
		public string Ty { get; set; } = string.Empty; // "h", "p", "t", "ls"
		public string Txt { get; set; } = string.Empty;
		public List<string> Cols { get; set; } = new();
		public List<List<string>> Rws { get; set; } = new();
		public List<ItemList> Itms { get; set; } = new();
	}

}
