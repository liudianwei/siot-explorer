using System;
using System.Linq;
using System.Runtime.CompilerServices;
using SCMSExplorer.ItemUserControl;

namespace SCMSExplorer;

public class TreeItemExtend : TreeItem
{
	private string icon;

	private bool isShowIcon;

	private ViewGatewayNodeViewModel.GatewayNode_State state;

	private string stateColor = "#CCCCCC";

	public bool? _isChecked = false;

	private bool isShowCheckedControl = true;

	private bool isSingle;

	private bool isShowStatusControl;

	public string Icon
	{
		get
		{
			return icon;
		}
		set
		{
			if (!string.Equals(icon, value, StringComparison.Ordinal))
			{
				icon = value;
				OnPropertyChanged("Icon");
			}
		}
	}

	public bool IsShowIcon
	{
		get
		{
			return isShowIcon;
		}
		set
		{
			if (isShowIcon != value)
			{
				isShowIcon = value;
				OnPropertyChanged("IsShowIcon");
			}
		}
	}

	public new string Tag
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Tag");
			}
		}
	}

	public ViewGatewayNodeViewModel.GatewayNode_State State
	{
		get
		{
			return state;
		}
		set
		{
			if (state != value)
			{
				state = value;
				OnPropertyChanged("State");
				switch (value)
				{
				case ViewGatewayNodeViewModel.GatewayNode_State.Online:
					StateColor = "#3BC00D";
					break;
				case ViewGatewayNodeViewModel.GatewayNode_State.Offline:
					StateColor = "#DE5C5C";
					break;
				default:
					StateColor = "#CCCCCC";
					break;
				}
			}
		}
	}

	public string StateColor
	{
		get
		{
			return stateColor;
		}
		set
		{
			if (!string.Equals(stateColor, value, StringComparison.Ordinal))
			{
				stateColor = value;
				OnPropertyChanged("StateColor");
			}
		}
	}

	public bool? IsChecked
	{
		get
		{
			return _isChecked;
		}
		set
		{
			if (!Nullable.Equals(_isChecked, value))
			{
				SetIsChecked(value);
				OnPropertyChanged("IsChecked");
			}
		}
	}

	public bool IsShowCheckedControl
	{
		get
		{
			return isShowCheckedControl;
		}
		set
		{
			if (isShowCheckedControl != value)
			{
				isShowCheckedControl = value;
				OnPropertyChanged("IsShowCheckedControl");
			}
		}
	}

	public bool IsSingle
	{
		get
		{
			return isSingle;
		}
		set
		{
			if (isSingle != value)
			{
				isSingle = value;
				OnPropertyChanged("IsSingle");
			}
		}
	}

	public bool IsShowStatusControl
	{
		get
		{
			return isShowStatusControl;
		}
		set
		{
			if (isShowStatusControl != value)
			{
				isShowStatusControl = value;
				OnPropertyChanged("IsShowStatusControl");
			}
		}
	}

	private void SetIsChecked(bool? value)
	{
		if (_isChecked == value)
		{
			return;
		}
		_isChecked = value;
		OnPropertyChanged("IsChecked");
		if (IsSingle && IsChecked != false && Parent != null)
		{
			foreach (TreeItem item in Parent.Childern)
			{
				if (!(item.ID == ID) && !(item.ItemType == "InnerVariable"))
				{
					(item as TreeItemExtend).IsChecked = false;
				}
			}
		}
		if (value.HasValue && Childern != null)
		{
			Childern.ToList().ForEach((TreeItem ch) =>
			{
				(ch as TreeItemExtend)?.SetIsChecked(value);
			});
		}
		if (Parent != null)
		{
			(Parent as TreeItemExtend)?.CheckParentCheckState();
		}
	}

	private void CheckParentCheckState()
	{
		bool? isChecked = IsChecked;
		if (Childern != null && Childern.Count() > 0)
		{
			if (Childern.FirstOrDefault((TreeItem p) =>
			{
				TreeItemExtend obj = p as TreeItemExtend;
				return obj == null || obj.IsChecked != true;
			}) == null)
			{
				isChecked = true;
			}
			else
			{
				isChecked = ((Childern.FirstOrDefault((TreeItem p) =>
				{
					TreeItemExtend obj = p as TreeItemExtend;
					return obj == null || obj.IsChecked != false;
				}) != null) ? ((bool?)null) : new bool?(false));
			}
		}
		SetIsChecked(isChecked);
	}
}
