namespace SIOTGatewayAPI.Model;

public class ResponseRoot<T>
{
	public Header header { get; set; }

	public T body { get; set; }
}
