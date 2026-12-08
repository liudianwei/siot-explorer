using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class SelectABMicroTCPViewModel : AutoScreen
{
	private ABMicroTcpAddressObject selectedObject = new ABMicroTcpAddressObject();

	private string _dataType;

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

	public List<ABMicroTcpAddressObject> ABMicroTcpAddressObjects
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ABMicroTcpAddressObjects");
			}
		}
	}

	public ABMicroTcpAddressObject SelectedObject
	{
		get
		{
			return selectedObject;
		}
		set
		{
			if (!object.Equals(selectedObject, value))
			{
				selectedObject = value;
				OnPropertyChanged("SelectedObject");
			}
		}
	}

	public SelectABMicroTCPViewModel(string dataType, string address, string stringLength)
	{
		ABMicroTcpAddressObjects = new List<ABMicroTcpAddressObject>();
		_dataType = dataType;
		InitSource(dataType, address, stringLength);
	}

	private void InitSource(string dataType, string address, string stringLength)
	{
		bool flag = ABMicroTcpAddressHelper.IsAddressValidate(dataType, address, out var addressObject);
		InitData(dataType);
		SelectedObject = ABMicroTcpAddressObjects.FirstOrDefault((ABMicroTcpAddressObject p) => p.FileTypeID == addressObject?.FileTypeID);
		if ((addressObject != null) & flag)
		{
			SelectedObject.FileNo = addressObject.FileNo;
			SelectedObject.CPUNotch = addressObject.CPUNotch;
			SelectedObject.ElementNo = addressObject.ElementNo;
			SelectedObject.Bit = addressObject.Bit;
			SelectedObject.ChildElementNo = addressObject.ChildElementNo;
		}
		if (SelectedObject == null)
		{
			SelectedObject = ABMicroTcpAddressObjects.FirstOrDefault();
		}
		if (SelectedObject.FileTypeName == "ASCII文件(A)" || SelectedObject.FileTypeName == "字符串文件(ST)")
		{
			SelectedObject.Length = stringLength ?? "1";
		}
	}

	private void InitData(string dataType)
	{
		ABMicroTcpAddressObjects.Clear();
		ABMicroTcpAddressObjects.AddRange(ABMicroTcpAddressHelper.GetListABMicroTcpAddressObject(dataType, isReload: true));
	}

	private void AddressSetter()
	{
		switch (_dataType)
		{
		case "二进制变量":
			switch (SelectedObject.FileTypeName)
			{
			case "输入(I)":
			case "输出(O)":
				Address = SelectedObject.FileTypeID + SelectedObject.FileNo + ":" + SelectedObject.CPUNotch + "/" + SelectedObject.Bit;
				break;
			case "位文件(B)":
			case "字文件(N)":
			case "状态文件(S)":
			case "定时器(T)":
			case "计数器(C)":
			case "控制文件(R)":
				Address = SelectedObject.FileTypeID + SelectedObject.FileNo + ":" + SelectedObject.ElementNo + "/" + SelectedObject.Bit;
				break;
			}
			break;
		case "有符号16位整型":
			switch (SelectedObject.FileTypeName)
			{
			case "字文件(N)":
			case "状态文件(S)":
				Address = SelectedObject.FileTypeID + SelectedObject.FileNo + ":" + SelectedObject.ElementNo;
				break;
			case "定时器(T)":
			case "计数器(C)":
			case "控制文件(R)":
				Address = SelectedObject.FileTypeID + SelectedObject.FileNo + ":" + SelectedObject.ElementNo + "." + SelectedObject.ChildElementNo;
				break;
			}
			break;
		case "无符号16位整型":
			Address = SelectedObject.FileTypeID + SelectedObject.FileNo + ":" + SelectedObject.CPUNotch;
			break;
		case "有符号32位整型":
		case "无符号32位整型":
		case "F32位浮点数IEEE754":
		case "字符串":
		case "ASCII字符集":
			Address = SelectedObject.FileTypeID + SelectedObject.FileNo + ":" + SelectedObject.ElementNo;
			break;
		}
	}

	public void Save()
	{
		if (!SelectedObject.Validate())
		{
			SYCMessageBox.Show(SelectedObject.ErrorMsg);
			return;
		}
		AddressSetter();
		RequestClose(true);
	}
}
