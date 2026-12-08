using System.Linq;
using Newtonsoft.Json;
using SYC.Common;

namespace SIOTExplorer.NodeDb;

public class IntefaceTriggerConfig_DataChange : NotifyPropertyChangedBase
{
	private string[] _tags;

	public string[] Tags
	{
		get
		{
			return _tags;
		}
		set
		{
			_tags = value;
			OnPropertyChanged("Tags");
			OnPropertyChanged("DisplayTags");
		}
	}

	[JsonIgnore]
	public string DisplayTags
	{
		get
		{
			if (Tags == null)
			{
				return null;
			}
			return string.Join(",", Tags);
		}
	}

	public bool Validate(out string error)
	{
		error = null;
		if (Tags == null || !Tags.Any())
		{
			error = "请选择关联变量";
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		return DisplayTags;
	}
}
