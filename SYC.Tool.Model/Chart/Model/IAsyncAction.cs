using System.Threading.Tasks;

namespace Chart.Model;

public interface IAsyncAction
{
	Task InvokeAsync();
}
