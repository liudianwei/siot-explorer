using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.Practices.ObjectBuilder2;
using Prism.Mvvm;

namespace SCMSExplorer;

public class AutoLabel : BindableBase
{
	private string _dataType;

	private string valueType;

	private string _showName;

	private string bit;

	private bool enableBit;

	private string stringLength;

	private bool isSelected;

	private ObservableCollection<AutoLabel> _children = new ObservableCollection<AutoLabel>();

	private List<string> bitTypeList = new List<string> { "不取位" };

	public string DataType
	{
		get
		{
			return _dataType;
		}
		set
		{
			if (!string.Equals(_dataType, value, StringComparison.Ordinal))
			{
				_dataType = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.DataType);
			}
		}
	}

	public string ValueType
	{
		get
		{
			return valueType;
		}
		set
		{
			if (!string.Equals(valueType, value, StringComparison.Ordinal))
			{
				valueType = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.ValueType);
				InitDataType(value.ToUpper());
				InitBit(value.ToUpper());
			}
		}
	}

	public string ShowName
	{
		get
		{
			return _showName;
		}
		set
		{
			if (!string.Equals(_showName, value, StringComparison.Ordinal))
			{
				_showName = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.ShowName);
			}
		}
	}

	public string Name
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.Name);
			}
		}
	}

	public string Bit
	{
		get
		{
			return bit;
		}
		set
		{
			if (!string.Equals(bit, value, StringComparison.Ordinal))
			{
				bit = value;
				RaisePropertyChanged("Bit");
			}
		}
	}

	public bool EnableBit
	{
		get
		{
			return enableBit;
		}
		set
		{
			if (enableBit != value)
			{
				enableBit = value;
				RaisePropertyChanged("EnableBit");
			}
		}
	}

	public string StringLength
	{
		get
		{
			return stringLength;
		}
		set
		{
			if (!string.Equals(stringLength, value, StringComparison.Ordinal))
			{
				stringLength = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.StringLength);
			}
		}
	}

	public bool IsSelected
	{
		get
		{
			return isSelected;
		}
		set
		{
			if (isSelected == value)
			{
				return;
			}
			isSelected = value;
			RaisePropertyChanged("IsSelected");
			if (Children != null)
			{
				Children.ForEach((AutoLabel p) =>
				{
					p.IsSelected = isSelected;
				});
			}
		}
	}

	public ObservableCollection<AutoLabel> Children => _children;

	public List<string> BitTypeList
	{
		get
		{
			return bitTypeList;
		}
		set
		{
			if (!object.Equals(bitTypeList, value))
			{
				bitTypeList = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.BitTypeList);
			}
		}
	}

	private void InitBit(string value)
	{
		int num = -1;
		switch (value)
		{
		case "BYTE":
		case "SINT":
		case "USINT":
			EnableBit = true;
			num = 7;
			break;
		case "WORD":
		case "INT":
		case "UINT":
			EnableBit = true;
			num = 15;
			break;
		case "DWORD":
		case "DINT":
		case "UDINT":
			EnableBit = true;
			num = 31;
			break;
		case "LWORD":
			EnableBit = true;
			num = 63;
			break;
		default:
			EnableBit = false;
			break;
		}
		BitTypeList.Clear();
		List<string> list = new List<string> { "不取位" };
		for (int i = 0; i <= num; i++)
		{
			list.Add(i.ToString());
		}
		BitTypeList.AddRange(list);
		Bit = BitTypeList.FirstOrDefault();
	}

	private void InitDataType(string value)
	{
		if (DatatypeConst.DicDatatypes.TryGetValue(value, out var value2))
		{
			DataType = value2;
		}
		else if (value.StartsWith("STRING(") || value.StartsWith("WSTRING("))
		{
			int length = value.IndexOf(")") - 1 - value.IndexOf("(");
			string text = value.Substring(value.IndexOf("(") + 1, length);
			StringLength = text;
			if (value.StartsWith("STRING("))
			{
				DataType = "字符串";
			}
			else
			{
				DataType = "宽字符串";
			}
		}
	}
}
