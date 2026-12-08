using System;

namespace SCMSExplorerData;

[Serializable]
public class TextImportItem
{
	public string ID { get; set; }

	public string ElementName { get; set; }

	public string MatchType { get; set; } = "模糊匹配";

	public string HitText { get; set; } = "请输入关键字查询";
}
