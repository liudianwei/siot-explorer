using System.ComponentModel;
using Chart.Model.Datas;

namespace Chart.Model;

public class HandleResult<TElement, TProcessingContext> where TElement : INotifyPropertyChanged where TProcessingContext : ProcessingContext
{
	public TElement Element { get; }

	public TProcessingContext ProcessingContext { get; }

	public HandleResult(TElement element, TProcessingContext processingContext)
	{
		Element = element;
		ProcessingContext = processingContext;
	}
}
