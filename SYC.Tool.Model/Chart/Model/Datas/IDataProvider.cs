using System.Threading.Tasks;

namespace Chart.Model.Datas;

public interface IDataProvider
{
	Task<IDataView> GetAsync();
}
