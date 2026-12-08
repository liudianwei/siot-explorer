using System.Collections.Generic;

namespace SYC.IOService.Models;

public class WriteRequest
{
	public IDictionary<string, string> tagDatas { get; set; }
}
