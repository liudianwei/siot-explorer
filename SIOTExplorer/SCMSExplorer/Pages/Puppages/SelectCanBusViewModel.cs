using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class SelectCanBusViewModel : AutoScreen
{
	private string selectedDataType;

	private string bitNo;

	public List<string> DataTypes
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataTypes");
			}
		}
	}

	public string SelectedDataType
	{
		get
		{
			return selectedDataType;
		}
		set
		{
			if (!string.Equals(selectedDataType, value, StringComparison.Ordinal))
			{
				selectedDataType = value;
				OnPropertyChanged("SelectedDataType");
				IsShowBit = selectedDataType == "二进制变量";
			}
		}
	}

	public List<string> BitNos
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("BitNos");
			}
		}
	}

	public string BitNo
	{
		get
		{
			return bitNo;
		}
		set
		{
			if (!string.Equals(bitNo, value, StringComparison.Ordinal))
			{
				bitNo = value;
				OnPropertyChanged("BitNo");
			}
		}
	}

	public bool IsShowBit
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsShowBit");
			}
		}
	}

	public string NodeID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("NodeID");
			}
		}
	}

	public string ByteNo
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ByteNo");
			}
		}
	}

	public string Address
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Address");
			}
		}
	}

	public string FrameType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("FrameType");
			}
		}
	}

	public SelectCanBusViewModel(string dataType, string address)
	{
		ByteNo = "0";
		DataTypes = ProtocolDataType.CAN_BUS;
		SelectedDataType = dataType ?? DataTypes.FirstOrDefault();
		BitNos = CanBusHelper.BitNos;
		if (address != null && CanBusHelper.AddressSeparator(address, out var nodeID, out var byteNo, out var text))
		{
			NodeID = nodeID;
			ByteNo = byteNo;
			BitNo = text;
		}
		if (string.IsNullOrEmpty(BitNo))
		{
			BitNo = BitNos.FirstOrDefault();
		}
	}

	public void Save()
	{
		if (string.IsNullOrEmpty(NodeID))
		{
			SYCMessageBox.Show("请输入ID号");
			return;
		}
		if (!CanBusHelper.ValidateNodeID(FrameType, NodeID, out var _))
		{
			string text = ((FrameType == "标准帧") ? 2047.ToString("X") : 536870911.ToString("X"));
			SYCMessageBox.Show("ID号错误，请输入0-" + text + "的十六进制数据");
			return;
		}
		if (string.IsNullOrEmpty(ByteNo))
		{
			ByteNo = "0";
		}
		int num = 0;
		int num2 = 4;
		switch (SelectedDataType)
		{
		case "二进制变量":
		case "有符号8位整型":
		case "无符号8位整型":
			num2 = 7;
			break;
		case "有符号16位整型":
		case "无符号16位整型":
			num2 = 6;
			break;
		}
		if (int.TryParse(ByteNo, out var result))
		{
			if (result < num || result > num2)
			{
				SYCMessageBox.Show($"字节超出范围，请重新输入{num}-{num2}的整数");
				return;
			}
			string text2 = ((SelectedDataType != "二进制变量") ? null : ("." + bitNo));
			Address = "节点ID:" + NodeID + ";数据字节:" + ByteNo + text2 + ";";
			RequestClose(true);
		}
		else
		{
			SYCMessageBox.Show($"数据字节为{num}-{num2}的整数，请重新输入");
		}
	}
}
