using System.Collections.Generic;

namespace SYC.IOService.Models;

public class WriteResponse : ResponseBase
{
	public IDictionary<string, int> tagResults { get; set; }
}
