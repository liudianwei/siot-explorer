using ProductFlow.Settings;

namespace ProductFlow.Flushing;

public interface IProductElementFlusher
{
	ProductDataContainer DataContainer { get; }

	ProductFlowElement Element { get; }

	bool IncrementFlush { get; set; }

	IProductContentAdapter ProductContentAdapter { get; }
}
