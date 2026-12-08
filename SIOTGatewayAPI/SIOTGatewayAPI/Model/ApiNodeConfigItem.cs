namespace SIOTGatewayAPI.Model;

public class ApiNodeConfigItem
{
	public string id { get; set; }

	public string type { get; set; }

	public string interfaceId { get; set; }

	public string key { get; set; }

	public int isRequired { get; set; }

	public string desc { get; set; }

	public string action { get; set; }

	public string nodeType { get; set; }

	public string nodeProperty { get; set; }

	public string parentId { get; set; }

	public int? valueType { get; set; }

	public string value { get; set; }

	public int sortOrder { get; set; }

	public string systemType { get; set; }
}
