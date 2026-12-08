using System;
using System.Runtime.CompilerServices;
using ProtocalManagement;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class SelectAddressViewModel : AutoScreen
{
	private ProtocalModel _protocal;

	private string _dataType;

	private DesignerUIElements _designerUIElements;

	public DesignerUIElements DesignerUIElements
	{
		get
		{
			return _designerUIElements;
		}
		set
		{
			if (!object.Equals(_designerUIElements, value))
			{
				_designerUIElements = value;
				OnPropertyChanged("DesignerUIElements");
			}
		}
	}

	public string DisplayAddress
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DisplayAddress");
			}
		}
	}

	public string StrLength
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("StrLength");
			}
		}
	}

	public SelectAddressViewModel(string protocalName, string model, string dataType, string address, string strLength)
	{
		_protocal = ProtocalManagementHelper.Instance.GetProtocalModelByKey(protocalName, deepCopy: false);
		if (_protocal == null)
		{
			throw new ArgumentException("协议" + protocalName + "暂不支持");
		}
		_dataType = dataType;
		DesignerUIElements = _protocal.protocalAddressConfig.UpdateFixedFilter(model, dataType).Generate(model, dataType, address, strLength, out var _, out var _);
		AddressElementControl.Combobox_SelectedChanged += AddressElementControl_Combobox_SelectedChanged;
	}

	private void AddressElementControl_Combobox_SelectedChanged(object sender, SelectedValueChangedEventArgs e)
	{
		DesignerUIElements = _protocal.protocalAddressConfig.UpdateFilter(e.Key, e.Value).Refresh(DesignerUIElements);
	}

	public override void Close()
	{
		AddressElementControl.Combobox_SelectedChanged -= AddressElementControl_Combobox_SelectedChanged;
		base.Close();
	}

	public void Confirm()
	{
		if (!DesignerUIElements.Validate(out var error))
		{
			SYCMessageBox.Show(error);
			return;
		}
		DisplayAddress = DesignerUIElements.GetDisplayAddress(_dataType);
		StrLength = DesignerUIElements.GetStrLength();
		RequestClose(true);
	}
}
