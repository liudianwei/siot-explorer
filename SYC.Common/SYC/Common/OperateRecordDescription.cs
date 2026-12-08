using System.Collections.Generic;

namespace SYC.Common;

public class OperateRecordDescription
{
	public string Key { get; set; } = "";

	public List<LanguageTextArg> Args { get; set; } = new List<LanguageTextArg>();
}
