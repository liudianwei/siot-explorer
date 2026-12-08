using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Chart.Model;
using ProductFlow.Settings;
using ProductFlow.Settings.Information;

namespace ProductFlow.Flushing;

public abstract class FlushAsyncActionBase : IAsyncAction, IProductElementFlusher
{
	protected class ViewGenUnit
	{
		public ShowInfo ShowInfo { get; set; }

		public Func<UIElement> ViewGenerater { get; set; }
	}

	public ProductDataContainer DataContainer { get; }

	public IProductContentAdapter ProductContentAdapter { get; }

	public ProductFlowElement Element { get; }

	public bool IncrementFlush { get; set; }

	public FlushAsyncActionBase(ProductFlowElement element, IProductContentAdapter productContentAdapter, ProductDataContainer container)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		if (productContentAdapter == null)
		{
			throw new ArgumentNullException("productContentAdapter");
		}
		if (container == null)
		{
			throw new ArgumentNullException("container");
		}
		Element = element;
		ProductContentAdapter = productContentAdapter;
		DataContainer = container;
	}

	protected abstract Task<IDictionary<string, string>> GetDataAsync();

	protected virtual ViewGenUnit GenView(IDictionary<string, string> datas, IReadOnlyDictionary<int, CorrelationInfo[]> correlations, ShowInfo showInfo, int index)
	{
		ProductContentMakeContext ctx = new ProductContentMakeContext(index, datas)
		{
			CorrelationInfoGroup = correlations,
			Element = Element,
			ShowInfo = showInfo
		};
		Func<UIElement> view = ProductContentAdapter.MakeContent(ctx);
		return new ViewGenUnit
		{
			ShowInfo = showInfo,
			ViewGenerater = view
		};
	}

	protected virtual async Task FlushByNewAsync(IDictionary<string, string> datas, IReadOnlyDictionary<int, CorrelationInfo[]> correlations, int rowStart, int rowCount)
	{
		ViewGenUnit[] viewBuilders = new ViewGenUnit[(rowCount - rowStart) * Element.Layout.Column.Value];
		for (int i = rowStart; i < rowCount; i++)
		{
			for (int j = 0; j < Element.Layout.Column.Value; j++)
			{
				int index = i * Element.Layout.Column.Value + j + 1;
				int insertIndex = index - Element.Layout.Column.Value * rowStart;
				for (int k = 0; k < Element.ShowInfos.Count; k++)
				{
					ShowInfo showInfo = Element.ShowInfos[k];
					ViewGenUnit bulk = GenView(datas, correlations, showInfo, index);
					viewBuilders[insertIndex - 1] = bulk;
				}
			}
		}
		var views = viewBuilders.Select((ViewGenUnit x) => new
		{
			UI = x.ViewGenerater(),
			Info = x.ShowInfo
		}).ToArray();
		for (int i2 = rowStart; i2 < rowCount; i2++)
		{
			ProductShowInfo[] row = (from x in views.Skip(i2 * Element.Layout.Column.Value).Take(Element.Layout.Column.Value)
				select new ProductShowInfo(x.Info)
				{
					UIElement = x.UI
				}).ToArray();
			DataContainer.Add(new ProductDataContainerItem(row));
		}
	}

	protected virtual async Task FlushByInc(IDictionary<string, string> datas, IReadOnlyDictionary<int, CorrelationInfo[]> correlations)
	{
		if (Element.Layout.Row.Value == 0)
		{
			return;
		}
		for (int i = Element.Layout.Row.Value; i < DataContainer.Count; i++)
		{
			DataContainer.RemoveAt(i);
		}
		if (Element.Layout.Row.Value - DataContainer.Count > 0)
		{
			await FlushByNewAsync(datas, correlations, DataContainer.Count, Element.Layout.Row.Value);
		}
		for (int j = 0; j < Element.Layout.Row.Value; j++)
		{
			ProductDataContainerItem dataRow = DataContainer[j];
			for (int k = 0; k < Element.Layout.Column.Value; k++)
			{
				for (int l = Element.Layout.Column.Value; l < dataRow.Count; l++)
				{
					dataRow.RemoveAt(l);
				}
				int index = j * Element.Layout.Column.Value + k + 1;
				for (int m = 0; m < Element.ShowInfos.Count; m++)
				{
					ShowInfo showInfo = Element.ShowInfos[m];
					ProductContentMakeContext ctx = new ProductContentMakeContext(index, datas)
					{
						Element = Element,
						CorrelationInfoGroup = correlations,
						ShowInfo = showInfo
					};
					if (dataRow.Count < Element.Layout.Column.Value)
					{
						for (int w = dataRow.Count; w < Element.Layout.Column.Value; w++)
						{
							UIElement view = ProductContentAdapter.MakeContent(ctx)();
							ProductShowInfo entity = new ProductShowInfo(showInfo)
							{
								UIElement = view
							};
							dataRow.Add(entity);
						}
					}
				}
			}
		}
	}

	public void FlushIndex(IDictionary<string, string> datas, IReadOnlyDictionary<int, CorrelationInfo[]> correlations)
	{
		for (int i = 0; i < Element.Layout.Row.Value; i++)
		{
			ProductDataContainerItem dataRow = DataContainer[i];
			for (int j = 0; j < Element.Layout.Column.Value; j++)
			{
				ProductContentMakeContext ctx = new ProductContentMakeContext(i * Element.Layout.Column.Value + j + 1, datas)
				{
					Element = Element,
					CorrelationInfoGroup = correlations
				};
				ctx.SourceElement = dataRow[j].UIElement;
				ProductContentAdapter.UpdateContent(ctx);
			}
		}
	}

	public virtual async Task InvokeAsync()
	{
		if (Element.Layout.Row.Value <= 0 || Element.Layout.Column.Value <= 0 || Element.ShowInfos.Count == 0)
		{
			return;
		}
		IDictionary<string, string> result = await GetDataAsync();
		Dictionary<int, CorrelationInfo[]> group = (from x in Element.CorrelationInfos
			group x by x.ProductId).ToDictionary((IGrouping<int, CorrelationInfo> x) => x.Key, (IGrouping<int, CorrelationInfo> y) => y.ToArray());
		await Application.Current.Dispatcher.Invoke((Func<Task>)(async () =>
		{
			if (IncrementFlush)
			{
				await FlushByInc(result, group);
			}
			else
			{
				DataContainer?.Clear();
				await FlushByNewAsync(result, group, 0, Element.Layout.Row.Value);
			}
			FlushIndex(result, group);
		}));
	}
}
