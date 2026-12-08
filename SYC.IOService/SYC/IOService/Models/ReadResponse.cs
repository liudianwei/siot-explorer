using System.Collections.Generic;

namespace SYC.IOService.Models;

public class ReadResponse : ResponseBase
{
	public IDictionary<string, ResponseData> tagDatas { get; set; }
}
