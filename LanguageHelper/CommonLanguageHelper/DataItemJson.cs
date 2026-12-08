using System;

namespace CommonLanguageHelper;

[Serializable]
public class DataItemJson
{
	public string Module { get; set; }

	public string Field { get; set; }

	public string FieldType { get; set; }

	public string Origin { get; set; }

	public string Chinese { get; set; }

	public string MultiLanguage { get; set; }
}
