using Chart.Model.Datas;

namespace Chart.Model.Identity;

public interface IDataContainer
{
	IDataView DataView { get; set; }
}
