using System.Collections.Generic;
using System.Windows;
using ProductFlow.Settings;
using ProductFlow.Settings.Information;

namespace ProductFlow.Flushing;

public class ProductContentMakeContext : IProductContentMakeContext
{
	public int Column
	{
		get
		{
			if (Element.Layout.Row.Value == 0)
			{
				return 0;
			}
			return Index % Element.Layout.Row.Value;
		}
	}

	public Dictionary<string, string> Datas { get; }

	IReadOnlyDictionary<string, string> IProductContentMakeContext.Datas => Datas;

	public ProductFlowElement Element { get; set; }

	public int Index { get; }

	public int Row
	{
		get
		{
			if (Element.Layout.Row.Value == 0)
			{
				return 0;
			}
			return Index / Element.Layout.Row.Value;
		}
	}

	public UIElement SourceElement { get; set; }

	public IReadOnlyDictionary<int, CorrelationInfo[]> CorrelationInfoGroup { get; set; }

	public CorrelationInfo[] CurrentCorrelationInfos
	{
		get
		{
			if (CorrelationInfoGroup.ContainsKey(Index))
			{
				return CorrelationInfoGroup[Index];
			}
			return null;
		}
	}

	public ShowInfo ShowInfo { get; set; }

	public ProductContentMakeContext(int index)
		: this(index, null)
	{
	}

	public ProductContentMakeContext(int index, IDictionary<string, string> datas)
	{
		Index = index;
		if (datas != null)
		{
			if (datas is Dictionary<string, string>)
			{
				Datas = (Dictionary<string, string>)datas;
			}
			else
			{
				Datas = new Dictionary<string, string>(datas);
			}
		}
		else
		{
			Datas = new Dictionary<string, string>();
		}
	}
}
