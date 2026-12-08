using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Threading.Tasks;
using ProductFlow.Flushing;
using ProductFlow.Settings;

namespace ProductFlow;

public class IndexProductFlowViewModel : ProductFlowViewModelBase, IDisposable
{
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public IndexFlushAsyncAction Flusher { get; set; }

	public IndexProductFlowViewModel(ProductFlowElement element)
		: this(element, new IndexProductContentAdapter())
	{
	}

	public IndexProductFlowViewModel(ProductFlowElement element, IProductContentAdapter adapter)
		: base(element)
	{
		Flusher = new IndexFlushAsyncAction(element, adapter, DataContainer);
	}

	private void CorrelationInfos_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		FlushData();
	}

	public void BeginWatch()
	{
		Element.PropertyChanged += OnPropertyChanged;
		Element.CorrelationInfos.CollectionChanged += CorrelationInfos_CollectionChanged;
		Element.Scale.PropertyChanged += OnPropertyChanged;
		Element.Layout.PropertyChanged += OnPropertyChanged;
		Element.Layout.PropertyChanged += OnPropertyChanged;
		Element.Interval.PropertyChanged += OnPropertyChanged;
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		FlushData();
	}

	public async void FlushData()
	{
		await Flusher.InvokeAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	public Task FlushDataAsync()
	{
		return Flusher.InvokeAsync();
	}

	public void Dispose()
	{
		Element.PropertyChanged -= OnPropertyChanged;
		Element.CorrelationInfos.CollectionChanged -= CorrelationInfos_CollectionChanged;
		Element.Scale.PropertyChanged -= OnPropertyChanged;
		Element.Layout.PropertyChanged -= OnPropertyChanged;
		Element.Layout.PropertyChanged -= OnPropertyChanged;
		Element.Interval.PropertyChanged -= OnPropertyChanged;
	}

	public static IndexProductFlowViewModel FromDefault(ProductFlowElement element = null)
	{
		return new IndexProductFlowViewModel(element ?? new ProductFlowElement())
		{
			Flusher = 
			{
				IncrementFlush = true
			}
		};
	}
}
