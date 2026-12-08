using Chart.Model.Identity.Filter;

namespace SCMSExplorer;

public class ChartAddControlEvent
{
	public ControlTypes Type { get; set; }

	public string EleName { get; set; }
}
