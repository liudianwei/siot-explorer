using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using Chart.Model.Identity;
using Newtonsoft.Json;
using ProductFlow.Helper;
using ProductFlow.Settings.Information;

namespace ProductFlow.Settings;

[Serializable]
public abstract class ProductFlowElementBase : DesignElement
{
	private class CorrelationInfoComparer : IComparer<CorrelationInfo>
	{
		public int Compare(CorrelationInfo x, CorrelationInfo y)
		{
			if (x == null && y == null)
			{
				return 0;
			}
			if (x == null)
			{
				return -1;
			}
			if (y == null)
			{
				return 1;
			}
			if (x.ProductId == y.ProductId)
			{
				return x.Info.No - y.Info.No;
			}
			return x.ProductId - y.ProductId;
		}
	}

	public static readonly ColorEntity DefaultProductColor = ColorEntity.FromHexRGB(13302146);

	public static readonly ColorEntity DefaultFontColor = ColorEntity.FromHexRGB(7960953);

	public static readonly double[] SelectableFontSizes = new double[11]
	{
		12.0, 14.0, 16.0, 18.0, 20.0, 22.0, 24.0, 26.0, 28.0, 30.0,
		32.0
	};

	[NonSerialized]
	private ShowInfoCollection showInfos;

	private EntitySizeInfo sizeInfo;

	[NonSerialized]
	private IdGenerator idGenerator;

	private ColorEntity productColor;

	private ColorEntity fontColor;

	private double fontSize;

	[NonSerialized]
	private bool isWatch;

	[JsonIgnore]
	public IdGenerator IdGenerator
	{
		get
		{
			if (idGenerator == null)
			{
				for (int i = 0; i < ShowInfos.Count; i++)
				{
					ShowInfos[i].Id = Guid.NewGuid();
				}
				idGenerator = new IdGenerator(ShowInfos.Count + 2);
			}
			return idGenerator;
		}
	}

	public ProductInterval Interval { get; }

	public LayoutStartPoint StartPoint { get; }

	public ConversionScale Scale { get; }

	[JsonIgnore]
	public ShowInfoCollection ShowInfos
	{
		get
		{
			if (showInfos == null)
			{
				showInfos = new ShowInfoCollection();
				showInfos.CollectionChanged += Si_CollectionChanged;
			}
			return showInfos;
		}
	}

	public EntitySizeInfo SizeInfo => sizeInfo ?? (sizeInfo = new EntitySizeInfo());

	public CorrelationInfoCollection CorrelationInfos { get; }

	public double FontSize
	{
		get
		{
			return fontSize;
		}
		set
		{
			RaisePropertyChanged(ref fontSize, value, "FontSize");
		}
	}

	public ColorEntity FontColor
	{
		get
		{
			return fontColor;
		}
		set
		{
			RaisePropertyChanged(ref fontColor, value, "FontColor");
		}
	}

	public ColorEntity ProductColor
	{
		get
		{
			return productColor;
		}
		set
		{
			RaisePropertyChanged(ref productColor, value, "ProductColor");
		}
	}

	[JsonIgnore]
	public bool IsWatch => isWatch;

	public bool IsDynamic { get; protected set; }

	[field: NonSerialized]
	public event Action<ProductFlowElementBase> AttributeChanged;

	public ProductFlowElementBase()
	{
		Interval = new ProductInterval();
		StartPoint = new LayoutStartPoint();
		Scale = new ConversionScale();
		CorrelationInfos = new CorrelationInfoCollection();
		FontSize = 14.0;
		Interval.ColumnInterval.Value = 10;
		Interval.RowInterval.Value = 10;
		SizeInfo.SimulationHeight.Default.Value = 40;
		SizeInfo.SimulationWidth.Default.Value = 40;
		StartPoint.X.Value = 4;
		StartPoint.Y.Value = 4;
		ProductColor = DefaultProductColor;
		FontColor = DefaultFontColor;
	}

	private void Interval_ValueChanged(ProductInterval obj)
	{
		RaisePropertyChanged("Interval");
	}

	public ProductFlowElementBase(ProductInterval interval, LayoutStartPoint startPoint, ConversionScale scale, CorrelationInfoCollection correlationInfos)
	{
		Interval = interval;
		StartPoint = startPoint;
		Scale = scale;
	}

	public IEnumerable<string> GetAllVariables()
	{
		return (from x in CorrelationInfos
			where !string.IsNullOrEmpty(x.Info.VariableName)
			select x.Info.VariableName).Distinct().ToArray();
	}

	private void Si_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Add)
		{
			foreach (ShowInfo item in e.NewItems.OfType<ShowInfo>())
			{
				item.RemarkChanged += Item_RemarkChanged;
				item.NoChanged += Item_NoChanged;
				item.PromptTextChanged += Item_PromptTextChanged;
				item.Id = Guid.NewGuid();
			}
			return;
		}
		if (e.Action != NotifyCollectionChangedAction.Remove)
		{
			return;
		}
		foreach (ShowInfo item2 in e.OldItems.OfType<ShowInfo>())
		{
			item2.RemarkChanged -= Item_RemarkChanged;
			item2.NoChanged -= Item_NoChanged;
			item2.PromptTextChanged -= Item_PromptTextChanged;
		}
	}

	private void Item_PromptTextChanged(ShowInfo arg1, string arg2)
	{
		for (int i = 0; i < CorrelationInfos.Count; i++)
		{
			CorrelationInfo corr = CorrelationInfos[i];
			if (corr.Info.Id == arg1.Id && corr.Info is ShowInfo)
			{
				((ShowInfo)corr.Info).PromptText = arg2;
			}
		}
	}

	private void Item_NoChanged(InfoBase arg1, int arg2)
	{
		for (int i = 0; i < CorrelationInfos.Count; i++)
		{
			CorrelationInfo corr = CorrelationInfos[i];
			if (corr.Info.Id == arg1.Id)
			{
				corr.Info.No = arg2;
			}
		}
	}

	private void Item_RemarkChanged(InfoBase arg1, string arg2)
	{
		for (int i = 0; i < CorrelationInfos.Count; i++)
		{
			CorrelationInfo corr = CorrelationInfos[i];
			if (corr.Info.Id == arg1.Id)
			{
				corr.Info.Remarks = arg2;
			}
		}
	}

	public void Watch()
	{
		if (!IsWatch)
		{
			ShowInfos.Subject();
			CorrelationInfos.Subject();
			ShowInfos.CollectionChanged += ShowInfos_CollectionChanged;
			SizeInfo.SimulationHeight.Default.ValueChanged += Default_ValueChanged;
			SizeInfo.SimulationWidth.Default.ValueChanged += Default_ValueChanged;
			Interval.RowInterval.ValueChanged += RowInterval_ValueChanged;
			Interval.ColumnInterval.ValueChanged += RowInterval_ValueChanged;
			Interval.ValueChanged += Interval_ValueChanged;
			OnWatch();
			isWatch = true;
		}
	}

	private void RowInterval_ValueChanged(RangeValue<int> source, int oldValue, int newValue)
	{
		FlushCorrelationInfos();
	}

	protected virtual void OnWatch()
	{
	}

	private void Default_ValueChanged(RangeValue<int> source, int oldValue, int newValue)
	{
		FlushCorrelationInfos();
	}

	public void UnWatch()
	{
		if (IsWatch)
		{
			ShowInfos.Dispose();
			CorrelationInfos.Dispose();
			SizeInfo.SimulationHeight.Default.ValueChanged -= Default_ValueChanged;
			SizeInfo.SimulationWidth.Default.ValueChanged -= Default_ValueChanged;
			ShowInfos.CollectionChanged -= ShowInfos_CollectionChanged;
			Interval.RowInterval.ValueChanged -= RowInterval_ValueChanged;
			Interval.ColumnInterval.ValueChanged -= RowInterval_ValueChanged;
			Interval.ValueChanged -= Interval_ValueChanged;
			OnUnWatch();
			isWatch = false;
		}
	}

	protected virtual void OnUnWatch()
	{
	}

	private void ShowInfos_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Add || e.Action == NotifyCollectionChangedAction.Remove)
		{
			FlushCorrelationInfos();
		}
	}

	public void Build()
	{
		ShowInfos.StartIndex = 3;
		ShowInfos.ReCalcNo();
		IGrouping<int, CorrelationInfo> q = (from y in CorrelationInfos
			group y by y.ProductId).Take(1).FirstOrDefault();
		if (q == null)
		{
			return;
		}
		foreach (CorrelationInfo item in q)
		{
			if (item.Info is ShowInfo)
			{
				ShowInfo si = item.Info as ShowInfo;
				ShowInfo copyed = si.Copy();
				ShowInfos.Add(copyed);
				copyed.Id = si.Id;
			}
		}
	}

	public void ReCalcCorrelationNo()
	{
		foreach (CorrelationInfo[] item in from x in CorrelationInfos
			group x by x.ProductId into x
			select x.ToArray())
		{
			for (int i = 0; i < item.Length; i++)
			{
				item[i].Info.No = i + 1;
			}
		}
	}

	protected abstract int GetTotalProductCount();

	public void FlushCorrelationInfos()
	{
		ReCalcCorrelationNo();
		int total = GetTotalProductCount();
		CorrelationInfo[] array = CorrelationInfos.Where((CorrelationInfo x) => x.ProductId > total).ToArray();
		foreach (CorrelationInfo item in array)
		{
			CorrelationInfos.Remove(item);
		}
		HashSet<int> sets = new HashSet<int>(ShowInfos.Select((ShowInfo x) => x.No)) { 1, 2 };
		array = CorrelationInfos.Where((CorrelationInfo c) => !sets.Contains(c.Info.No)).ToArray();
		foreach (CorrelationInfo item2 in array)
		{
			CorrelationInfos.Remove(item2);
		}
		Dictionary<int, CorrelationInfo[]> corrMap = (from x in CorrelationInfos
			group x by x.ProductId).ToDictionary((IGrouping<int, CorrelationInfo> x) => x.Key, (IGrouping<int, CorrelationInfo> x) => x.ToArray());
		for (int i = 0; i < total; i++)
		{
			int productId = i + 1;
			CorrelationInfo[] prod = null;
			bool force = false;
			if (!corrMap.ContainsKey(productId))
			{
				force = true;
			}
			else
			{
				prod = corrMap[productId];
			}
			if (force || !prod.Any((CorrelationInfo correlationInfo) => correlationInfo.Info.No == 1))
			{
				CorrelationInfos.Add(new CorrelationInfo(SizeInfo.SimulationWidth.Copy())
				{
					ProductId = productId
				});
			}
			if (force || !prod.Any((CorrelationInfo correlationInfo) => correlationInfo.Info.No == 2))
			{
				CorrelationInfos.Add(new CorrelationInfo(SizeInfo.SimulationHeight.Copy())
				{
					ProductId = productId
				});
			}
			for (int k = 0; k < ShowInfos.Count; k++)
			{
				ShowInfo showInfo = ShowInfos[k];
				if (force || !prod.Any((CorrelationInfo x) => x.Info.No == showInfo.No))
				{
					CorrelationInfos.Add(new CorrelationInfo(showInfo.Copy())
					{
						ProductId = productId
					});
				}
			}
		}
		ShowInfos.ReCalcNo();
		CorrelationInfo[] array2 = CorrelationInfos.OrderBy((CorrelationInfo x) => x, new CorrelationInfoComparer()).ToArray();
		CorrelationInfos.Clear();
		array = array2;
		foreach (CorrelationInfo item3 in array)
		{
			CorrelationInfos.Add(item3);
		}
		AttributeChanged?.Invoke(this);
	}
}
