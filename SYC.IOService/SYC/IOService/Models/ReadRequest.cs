using System.Collections.Generic;

namespace SYC.IOService.Models;

public class ReadRequest
{
	public IList<string> tagNames { get; set; }
}
