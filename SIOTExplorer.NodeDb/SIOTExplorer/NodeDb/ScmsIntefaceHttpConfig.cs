using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Newtonsoft.Json;
using SYC.Common;

namespace SIOTExplorer.NodeDb;

[Table("ScmsIntefaceConfig")]
public class ScmsIntefaceHttpConfig : EntityBase
{
	public const string NoneValue = "——";

	private string _type;

	private string _key;

	private bool _isRequired;

	private string _description;

	private string _nodeType;

	private string _nodeProperty;

	private int? _valueType;

	private string _value;

	private string _systemType;

	private string _treeIcon = "▼";

	private bool _hide;

	private ScmsIntefaceHttpConfig _parent;

	private List<ScmsIntefaceHttpConfig> _children;

	private ObservableCollection<string> _nodeTypes;

	private ObservableCollection<string> _nodeProperties;

	protected override bool AutoDetectStatus => true;

	[Key]
	public Guid Id { get; set; }

	[Required]
	public string Type
	{
		get
		{
			return _type;
		}
		set
		{
			_type = value;
			OnPropertyChanged("Type");
		}
	}

	[Required]
	public Guid IntefaceId { get; set; }

	[Required]
	public string Key
	{
		get
		{
			return _key;
		}
		set
		{
			_key = value;
			OnPropertyChanged("Key");
		}
	}

	[Required]
	public bool IsRequired
	{
		get
		{
			return _isRequired;
		}
		set
		{
			_isRequired = value;
			OnPropertyChanged("IsRequired");
		}
	}

	public string Description
	{
		get
		{
			return _description;
		}
		set
		{
			_description = value;
			OnPropertyChanged("Description");
		}
	}

	[Required]
	public string Action { get; set; }

	public string NodeType
	{
		get
		{
			return _nodeType;
		}
		set
		{
			if (_nodeType != value)
			{
				_nodeType = value;
			}
			OnPropertyChanged("NodeType");
		}
	}

	public string NodeProperty
	{
		get
		{
			return _nodeProperty;
		}
		set
		{
			if (_nodeProperty != value)
			{
				_nodeProperty = value;
				OnPropertyChanged("NodeProperty");
			}
		}
	}

	public Guid? ParentId { get; set; }

	public int? ValueType
	{
		get
		{
			return _valueType;
		}
		set
		{
			_valueType = value;
			OnPropertyChanged("ValueType");
		}
	}

	public string Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
			OnPropertyChanged("Value");
		}
	}

	[JsonIgnore]
	public bool KeyDisable
	{
		get
		{
			if (!(Parent?.NodeType == "array") && (!(NodeType == "object") || !(NodeProperty == "tag_name")))
			{
				if (NodePropertys.IsTag(NodeProperty) && Parent?.NodeType == "object")
				{
					return Parent?.NodeProperty == "default";
				}
				return false;
			}
			return true;
		}
	}

	[JsonIgnore]
	public bool ValueDisable
	{
		get
		{
			if (!new string[2] { "array", "object" }.Contains(NodeType) && SystemType == null)
			{
				return NodePropertys.IsStatic(NodeProperty);
			}
			return true;
		}
	}

	public int SortOrder { get; set; }

	public string SystemType
	{
		get
		{
			return _systemType;
		}
		set
		{
			_systemType = value;
			OnPropertyChanged("SystemType");
		}
	}

	[NotMapped]
	[JsonIgnore]
	public string TreeNode => new string('一', Depth - 1);

	[NotMapped]
	[JsonIgnore]
	public string TreeIcon
	{
		get
		{
			return _treeIcon;
		}
		set
		{
			_treeIcon = value;
			OnPropertyChanged("TreeIcon");
		}
	}

	[NotMapped]
	[JsonIgnore]
	public int Depth { get; set; } = 1;

	[NotMapped]
	[JsonIgnore]
	public bool HasChildren => Children.Any();

	[NotMapped]
	[JsonIgnore]
	public bool Hide
	{
		get
		{
			return _hide;
		}
		set
		{
			_hide = value;
			OnPropertyChanged("Hide");
		}
	}

	[NotMapped]
	[JsonIgnore]
	public ScmsIntefaceHttpConfig Parent
	{
		get
		{
			return _parent;
		}
		set
		{
			if (_parent != null)
			{
				ParentId = null;
				_parent.Children.Remove(this);
			}
			ParentId = value?.Id;
			value?.Children.Add(this);
			_parent = value;
			OnPropertyChanged("Parent");
			if (_parent != null)
			{
				_parent.OnPropertyChanged("HasChildren");
			}
		}
	}

	[NotMapped]
	[JsonIgnore]
	public List<ScmsIntefaceHttpConfig> Children
	{
		get
		{
			return _children;
		}
		set
		{
			_children = value;
			OnPropertyChanged("Children");
		}
	}

	[NotMapped]
	[JsonIgnore]
	public ObservableCollection<string> NodeTypes
	{
		get
		{
			if (_nodeTypes == null)
			{
				_nodeTypes = new ObservableCollection<string>(SIOTExplorer.NodeDb.NodeTypes.AllNodeTypes);
			}
			return _nodeTypes;
		}
		set
		{
			if (_nodeTypes == null)
			{
				_nodeTypes = value;
			}
			OnPropertyChanged("NodeTypes");
		}
	}

	[NotMapped]
	[JsonIgnore]
	public ObservableCollection<string> NodeProperties
	{
		get
		{
			if (_nodeProperties == null)
			{
				_nodeProperties = new ObservableCollection<string>(NodePropertys.AllNodeProperties);
			}
			return _nodeProperties;
		}
		set
		{
			_nodeProperties = value;
			OnPropertyChanged("NodeProperties");
		}
	}

	[NotMapped]
	[JsonIgnore]
	public bool CanDelete
	{
		get
		{
			if (Parent?.NodeType == "array" && Parent?.SystemType != "Items")
			{
				return false;
			}
			return true;
		}
	}

	public ScmsIntefaceHttpConfig()
	{
		Children = new List<ScmsIntefaceHttpConfig>();
	}

	public void SetSystemType(string value, bool setNodeProperty = false)
	{
		_systemType = value;
		if (!(value == "Items"))
		{
			if (value == "@Tag")
			{
				if (KeyDisable)
				{
					Key = value;
				}
				if (setNodeProperty)
				{
					NodeProperty = ((Parent?.NodeType == "object") ? "tag_value" : "tag_name");
				}
				Value = "——";
			}
		}
		else
		{
			Key = value;
			Value = "——";
		}
		OnPropertyChanged("SystemType");
	}

	public void Refresh()
	{
		OnPropertyChanged("HasChildren");
		OnPropertyChanged("KeyDisable");
		OnPropertyChanged("CanDelete");
		OnPropertyChanged("ValueDisable");
	}

	public bool Validate(Func<ScmsIntefaceHttpConfig, bool> func, IEnumerable<ScmsIntefaceHttpConfig> memoryList, out string error)
	{
		error = null;
		if (string.IsNullOrWhiteSpace(Key))
		{
			error = "请输入参数ID";
			return false;
		}
		if (memoryList.Any((ScmsIntefaceHttpConfig e) =>
		{
			if (e.SystemType != "Items" && e.Id != Id && e.IntefaceId == IntefaceId)
			{
				Guid? parentId = e.ParentId;
				Guid? parentId2 = ParentId;
				if (parentId.HasValue == parentId2.HasValue && (!parentId.HasValue || parentId.GetValueOrDefault() == parentId2.GetValueOrDefault()) && e.Key?.Trim() == Key.Trim() && e.Type == Type)
				{
					return e.Depth == Depth;
				}
			}
			return false;
		}))
		{
			error = "参数ID【" + Key + "】已存在";
			return false;
		}
		if (Type != "header" && Type != "param")
		{
			if (NodeType == null)
			{
				error = "请输入类型";
				return false;
			}
			if (!func(this))
			{
				error = "参数值跟指定的类型【" + NodeType + "】不匹配";
				return false;
			}
			if (NodeProperty == null)
			{
				error = "请输入属性";
				return false;
			}
		}
		return true;
	}

	public bool IsParent(ScmsIntefaceHttpConfig entity)
	{
		ScmsIntefaceHttpConfig parent = this;
		do
		{
			parent = parent.Parent;
			if (parent == entity)
			{
				return true;
			}
		}
		while (parent != null);
		return false;
	}
}
