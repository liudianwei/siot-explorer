using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using SYC.Common;
using Stylet;

namespace SCMSExplorer.Model;

public class ConditionalSettingGroupContext : PropertyChangedBase
{
	public ComboBoxItem<LogicalOperationEnum> Relationship
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				NotifyOfPropertyChange("Relationship");
			}
		}
	}

	public int Number
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				NotifyOfPropertyChange("GroupRelationshipHeight");
				NotifyOfPropertyChange("Number");
			}
		}
	}

	public double GroupRelationshipHeight
	{
		get
		{
			if (Number <= 1)
			{
				return 0.0;
			}
			return 50.0;
		}
	}

	public ObservableCollection<ConditionalSettingItemContext> DataItems
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				NotifyOfPropertyChange("DataItems");
			}
		}
	}

	public ConditionalSettingGroupContext()
	{
		DataItems = new ObservableCollection<ConditionalSettingItemContext>();
	}
}
