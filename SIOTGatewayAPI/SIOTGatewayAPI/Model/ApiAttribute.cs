namespace SIOTGatewayAPI.Model;

public class ApiAttribute
{
	public string id { get; set; }

	public string type { get; set; }

	public string groupId { get; set; }

	public string groupName { get; set; }

	public string groupConfiguration { get; set; }

	public string name { get; set; }

	public string requestType { get; set; }

	public string url { get; set; }

	public int isLive { get; set; }

	public string desc { get; set; }

	public int? triggerType { get; set; }

	public string triggerConfiguration { get; set; }

	public string insertTime { get; set; }
}
