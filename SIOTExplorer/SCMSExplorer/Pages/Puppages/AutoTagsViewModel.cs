using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SIOTDriverSdk;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class AutoTagsViewModel : AutoScreen
{
	private Guid _siotID;

	private List<AutoLabel> _all = new List<AutoLabel>();

	private double bitColumnWidth = 109.0;

	private ObservableCollection<AutoLabel> _children = new ObservableCollection<AutoLabel>();

	private bool allSelected;

	public List<AutoLabel> SelectedScmsVariables = new List<AutoLabel>();

	public Guid DeviceId
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("DeviceId");
			}
		}
	}

	public string ProtocalName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ProtocalName");
			}
		}
	}

	public ObservableCollection<AutoLabel> Children
	{
		get
		{
			return _children;
		}
		set
		{
			if (!object.Equals(_children, value))
			{
				_children = value;
				OnPropertyChanged("Children");
			}
		}
	}

	public bool AllSelected
	{
		get
		{
			return allSelected;
		}
		set
		{
			if (allSelected == value)
			{
				return;
			}
			allSelected = value;
			OnPropertyChanged("AllSelected");
			foreach (AutoLabel item in _all)
			{
				item.IsSelected = value;
			}
		}
	}

	public double BitColumnWidth
	{
		get
		{
			return bitColumnWidth;
		}
		set
		{
			if (!(bitColumnWidth == value))
			{
				bitColumnWidth = value;
				OnPropertyChanged("BitColumnWidth");
			}
		}
	}

	public AutoTagsViewModel(Guid siotId, string protocalName)
	{
		_siotID = siotId;
		ProtocalName = protocalName;
		if (ProtocalName == "Beckhoff_ADS_Tag")
		{
			BitColumnWidth = 0.0;
		}
		else
		{
			BitColumnWidth = 109.0;
		}
	}

	protected override void OnViewLoaded()
	{
		base.OnViewLoaded();
		LoadedLabels();
	}

	private async void LoadedLabels()
	{
		try
		{
			IsBusy = true;
			List<LABLE_INFO> labelInfos = new List<LABLE_INFO>();
			string errorMsg = null;
			AutoLabel root = new AutoLabel();
			await Task.Factory.StartNew(() =>
			{
				string protocalName = ProtocalName;
				if (!(protocalName == "EtherNet/IP_CIP"))
				{
					if (protocalName == "Beckhoff_ADS_Tag")
					{
						errorMsg = LoadedBeckhoffLabels(out labelInfos);
					}
				}
				else
				{
					errorMsg = LoadedAbcipLabels(out labelInfos);
				}
			});
			if (!string.IsNullOrEmpty(errorMsg))
			{
				SYCMessageBox.Show(errorMsg);
				IsBusy = false;
				return;
			}
			foreach (LABLE_INFO item in labelInfos)
			{
				AutoLabel autoLabel = new AutoLabel
				{
					Name = item.name,
					ValueType = item.type
				};
				if (!string.IsNullOrEmpty(item.parentName))
				{
					_all.FirstOrDefault((AutoLabel p) => p.Name == item.parentName)?.Children.Add(autoLabel);
				}
				else
				{
					root.Children.Add(autoLabel);
				}
				_all.Add(autoLabel);
				_all.AddRange(autoLabel.Children);
			}
			Children.AddRange(root.Children);
		}
		catch (Exception ex)
		{
			SYCLog.Error("获取自动标签失败！ " + ex);
			SYCMessageBox.Show("获取自动标签失败!！");
		}
		IsBusy = false;
	}

	private string LoadedAbcipLabels(out List<LABLE_INFO> labelInfos)
	{
		string result = null;
		labelInfos = new List<LABLE_INFO>();
		try
		{
			string pParamValue;
			string pParamValue2;
			string pParamValue3;
			using (NodeDbContext nodeDbContext = new NodeDbContext(_siotID))
			{
				IQueryable<scmsPLCInfo> source = nodeDbContext.scmsPLCInfo.Where((scmsPLCInfo p) => p.pId == DeviceId);
				pParamValue = source.FirstOrDefault((scmsPLCInfo p) => p.pParam == "IPAddress").pParamValue;
				pParamValue2 = source.FirstOrDefault((scmsPLCInfo p) => p.pParam == "Port").pParamValue;
				pParamValue3 = source.FirstOrDefault((scmsPLCInfo p) => p.pParam == "CPUNotch").pParamValue;
			}
			if (string.IsNullOrEmpty(pParamValue) || string.IsNullOrEmpty(pParamValue2) || string.IsNullOrEmpty(pParamValue3))
			{
				result = "设备参数错误，请检查配置！";
				return result;
			}
			result = SycAbcipSdkHelper.SYC_ABCIP_SDK_ReadAllLabel(pParamValue, int.Parse(pParamValue2), int.Parse(pParamValue3), out labelInfos);
		}
		catch (Exception ex)
		{
			SYCLog.Error("Abcip获取自动标签失败！ " + ex);
			SYCMessageBox.Show("获取自动标签失败！");
		}
		return result;
	}

	private string LoadedBeckhoffLabels(out List<LABLE_INFO> labelInfos)
	{
		string result = null;
		labelInfos = new List<LABLE_INFO>();
		try
		{
			string pParamValue;
			string pParamValue2;
			string pParamValue3;
			using (NodeDbContext nodeDbContext = new NodeDbContext(_siotID))
			{
				IQueryable<scmsPLCInfo> source = nodeDbContext.scmsPLCInfo.Where((scmsPLCInfo p) => p.pId == DeviceId);
				pParamValue = source.FirstOrDefault((scmsPLCInfo p) => p.pParam == "AmsNetId").pParamValue;
				pParamValue2 = source.FirstOrDefault((scmsPLCInfo p) => p.pParam == "ServerName").pParamValue;
				pParamValue3 = source.FirstOrDefault((scmsPLCInfo p) => p.pParam == "ADSPort").pParamValue;
			}
			if (string.IsNullOrEmpty(pParamValue) || string.IsNullOrEmpty(pParamValue2) || string.IsNullOrEmpty(pParamValue3))
			{
				result = "设备参数错误，请检查配置！";
				return result;
			}
			result = SycBeckhoffSdkHelper.SYC_BECKHOFF_ADS_SDK_ReadAllVariableInfo(pParamValue, pParamValue2, int.Parse(pParamValue3), out labelInfos);
		}
		catch (Exception ex)
		{
			SYCLog.Error("Beckhoff获取自动标签失败！ " + ex);
			SYCMessageBox.Show("获取自动标签失败！");
		}
		return result;
	}

	public void Comfirm()
	{
		SelectedScmsVariables = _all.Where((AutoLabel p) => p.IsSelected && p.Children.Count == 0).ToList();
		foreach (AutoLabel selectedScmsVariable in SelectedScmsVariables)
		{
			selectedScmsVariable.ShowName = selectedScmsVariable.Name?.Replace('[', '.').Trim(']');
			if (!string.IsNullOrEmpty(selectedScmsVariable.Bit) && selectedScmsVariable.Bit != "不取位")
			{
				selectedScmsVariable.ShowName = selectedScmsVariable.ShowName + "." + selectedScmsVariable.Bit;
			}
		}
		RequestClose(true);
	}
}
