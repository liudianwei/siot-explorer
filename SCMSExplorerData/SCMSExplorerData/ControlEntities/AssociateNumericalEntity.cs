using System;
using System.Collections.ObjectModel;
using System.Linq;
using Chart.Model;
using Chart.Model.Datas.Filters;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;
using Newtonsoft.Json;

namespace SCMSExplorerData.ControlEntities;

[Serializable]
public class AssociateNumericalEntity : DesignElement
{
	private StringValue value1;

	private StringValue value2;

	[NonSerialized]
	private NumericalComparerTypes selectedComparerType;

	private bool enable;

	public bool Enable
	{
		get
		{
			return enable;
		}
		set
		{
			RaisePropertyChanged(ref enable, value, "Enable");
		}
	}

	[JsonIgnore]
	public NumericalComparerTypes SelectedComparerType
	{
		get
		{
			return selectedComparerType;
		}
		set
		{
			selectedComparerType = value;
			Value1 = Value1;
			Value2 = Value2;
			RaisePropertyChanged("SelectedComparerType");
			ComparerTypeChanged?.Invoke(this, value);
		}
	}

	[JsonIgnore]
	public StringValue Value2
	{
		get
		{
			return value2;
		}
		set
		{
			if (CurrentTypeIsValueType() && value != null && !value.DecimalValue.HasValue)
			{
				ValueSetError?.Invoke(this, value);
				value = StringValue.Empty;
			}
			RaisePropertyChanged(ref value2, value, "Value2");
		}
	}

	[JsonIgnore]
	public StringValue Value1
	{
		get
		{
			return value1;
		}
		set
		{
			if (CurrentTypeIsValueType() && value != null && !value.DecimalValue.HasValue)
			{
				ValueSetError?.Invoke(this, value);
				value = StringValue.Empty;
			}
			RaisePropertyChanged(ref value1, value, "Value1");
		}
	}

	public ObservableCollection<NumericalComparerTypes> SelectableComparerTypes { get; }

	[JsonIgnore]
	public ObservableCollection<DescribableValue<NumericalComparerTypes>> SelectableComparerTypeDescs { get; private set; }

	[field: NonSerialized]
	public event Action<AssociateNumericalEntity, NumericalComparerTypes> ComparerTypeChanged;

	[field: NonSerialized]
	public event Action<AssociateNumericalEntity, StringValue> ValueSetError;

	public AssociateNumericalEntity()
	{
		SelectableComparerTypes = new ObservableCollection<NumericalComparerTypes>();
		SelectedComparerType = NumericalComparerTypes.Section;
		SelectableComparerTypeDescs = new ObservableCollection<DescribableValue<NumericalComparerTypes>>();
		Enable = true;
	}

	public bool CurrentTypeIsValueType()
	{
		if (SelectedComparerType != NumericalComparerTypes.LessOrEqualThen && SelectedComparerType != NumericalComparerTypes.LessThen && SelectedComparerType != NumericalComparerTypes.MoreOrEqualThen && SelectedComparerType != NumericalComparerTypes.MoreThen)
		{
			return SelectedComparerType == NumericalComparerTypes.Section;
		}
		return true;
	}

	public void FlushComparers()
	{
		if (SelectableComparerTypeDescs == null)
		{
			SelectableComparerTypeDescs = new ObservableCollection<DescribableValue<NumericalComparerTypes>>();
		}
		SelectableComparerTypeDescs.Clear();
		foreach (NumericalComparerTypes item in SelectableComparerTypes)
		{
			DescribableValue<NumericalComparerTypes> val = KnowFilterSettings.KnowNumericalComparerTypes.FirstOrDefault((DescribableValue<NumericalComparerTypes> x) => x.Value == item);
			if (val != null)
			{
				SelectableComparerTypeDescs.Add(val);
			}
		}
	}
}
