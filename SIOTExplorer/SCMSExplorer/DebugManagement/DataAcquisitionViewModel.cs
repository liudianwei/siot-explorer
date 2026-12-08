using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Prism.Commands;
using SIOTGatewayAPI;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.ExcelHelper;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.DebugManagement;

public class DataAcquisitionViewModel : AutoScreen, IComponent
{
	private IWindowManager windowManager;

	private IViewManager viewManager;

	private Thread _refreshThread;

	private bool _refreshFlag = true;

	private readonly int maxSleepRange = 2000;

	private bool _isReload;

	private global::SIOTGatewayAPI.SIOTGatewayAPI _gatewayAPI;

	private Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem> selectedTreeItemExtend;

	private ICommand m_CommandShowVariables;

	public TreeItemExtend CurrentDeviceItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentDeviceItem");
			}
		}
	}

	public int CurrentPageIndex
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CurrentPageIndex");
			}
		}
	}

	public Pdu Pdu
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("Pdu");
			}
		}
	}

	public string KeyWord_PDUID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("KeyWord_PDUID");
			}
		}
	}

	public string KeyWord_Group
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("KeyWord_Group");
			}
		}
	}

	public string KeyWord_VariableName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("KeyWord_VariableName");
			}
		}
	}

	public string KeyWord_PDUID_Bak
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("KeyWord_PDUID_Bak");
			}
		}
	}

	public string KeyWord_Group_Bak
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("KeyWord_Group_Bak");
			}
		}
	}

	public string KeyWord_VariableName_Bak
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("KeyWord_VariableName_Bak");
			}
		}
	}

	public bool IsCheckedSingle
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsCheckedSingle");
			}
		}
	}

	public ObservableCollection<Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem>> ListTreeItemExtends
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ListTreeItemExtends");
			}
		}
	}

	public Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem> SelectedTreeItemExtend
	{
		get
		{
			return selectedTreeItemExtend;
		}
		set
		{
			if (!object.Equals(selectedTreeItemExtend, value))
			{
				selectedTreeItemExtend = value;
				OnPropertyChanged("SelectedTreeItemExtend");
				Pdu = new Pdu();
				_gatewayAPI = SelectedTreeItemExtend?.Item1;
				CurrentDeviceItem = SelectedTreeItemExtend?.Item2 as TreeItemExtend;
				_isReload = true;
			}
		}
	}

	public ICommand CommandShowVariables
	{
		get
		{
			ICommand obj = m_CommandShowVariables ?? new DelegateCommand<PduCollection>((PduCollection args) =>
			{
				if (args != null)
				{
					ShowVariables(args);
				}
			});
			ICommand result = obj;
			m_CommandShowVariables = obj;
			return result;
		}
	}

	public DataAcquisitionViewModel(IWindowManager windowManager, IViewManager viewManager)
	{
		Pdu = new Pdu();
		KeyWord_PDUID = "";
		KeyWord_Group = "";
		KeyWord_VariableName = "";
		KeyWord_PDUID_Bak = "";
		KeyWord_Group_Bak = "";
		KeyWord_VariableName_Bak = "";
		IsCheckedSingle = true;
		ListTreeItemExtends = new ObservableCollection<Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem>>();
		this.windowManager = windowManager;
		this.viewManager = viewManager;
		_refreshThread = new Thread(RefreshThreadProccess);
		_refreshThread.IsBackground = true;
		_refreshThread?.Start();
		if (int.TryParse(ConfigurationManagerHelper.Read("DebugMessageTimeRange"), out var result))
		{
			maxSleepRange = Math.Max(500, result);
		}
	}

	public async void ExportClicked()
	{
		if (Pdu?.pdu == null || Pdu.pdu.Count == 0)
		{
			return;
		}
		try
		{
			string savePath = FileHelper.SaveFileDialog("File|*.xls");
			if (!string.IsNullOrEmpty(savePath))
			{
				List<PduCollection> exportEntities = Pdu.pdu.ToList();
				await Task.Factory.StartNew(() =>
				{
					ExcelHelper.SimpleExportExcel(DataHelper.EntityToDataTableFilterDesc(exportEntities, "数采监控"), savePath);
				});
				SYCMessageBox.Show("导出成功");
			}
		}
		catch (Exception ex)
		{
			SYCLog.Error($"数采监控导出失败，{ex}");
			SYCMessageBox.Show("导出失败，" + ex.Message);
		}
	}

	public void ShowVariables(IListVariable controlModel)
	{
		if (controlModel != null)
		{
			PDUVariablesViewModel viewModel = new PDUVariablesViewModel(controlModel.variableList);
			StyletEnv.Instance.WindowManager.ShowDialog(viewModel);
		}
	}

	private void RefreshThreadProccess()
	{
		while (_refreshFlag)
		{
			try
			{
				if (DebugViewModel.SelectedPageStatic == CurrentPageIndex && !IsBusy)
				{
					bool isReload = _isReload;
					_isReload = false;
					GetCollection(_gatewayAPI, CurrentDeviceItem, isReload);
				}
			}
			catch (Exception arg)
			{
				SYCLog.Error($"[Data Acquisition] RefreshThreadProccess error: {arg}");
			}
			finally
			{
				Thread.Sleep(maxSleepRange);
			}
		}
	}

	public void SearchClicked()
	{
		_isReload = true;
		KeyWord_PDUID_Bak = KeyWord_PDUID;
		KeyWord_Group_Bak = KeyWord_Group;
		KeyWord_VariableName_Bak = KeyWord_VariableName;
	}

	public void TreeNodeChecked(global::SIOTGatewayAPI.SIOTGatewayAPI gatewayAPI, TreeItemExtend treeItem)
	{
		_gatewayAPI = gatewayAPI;
		CurrentDeviceItem = treeItem;
		_isReload = true;
	}

	public void GetCollection(global::SIOTGatewayAPI.SIOTGatewayAPI gatewayAPI, TreeItemExtend treeItem, bool isReload)
	{
		if (gatewayAPI == null || treeItem == null)
		{
			return;
		}
		Pdu pdu = new Pdu();
		try
		{
			IsBusy = true;
			Task.Run(() =>
			{
				pdu = (gatewayAPI?.GetDataAcquisition(new List<string> { treeItem.ID.ToString() }))?.collect.FirstOrDefault().Value;
				if (pdu != null)
				{
					pdu.pdu = pdu.pdu.Where((PduCollection p) =>
					{
						string pduId = p.pduId;
						if (pduId == null || pduId.Contains(KeyWord_PDUID_Bak))
						{
							string variableGroups = p.variableGroups;
							if (variableGroups == null || variableGroups.Contains(KeyWord_Group_Bak))
							{
								return p.variableList.FirstOrDefault((variable k) => k.name.Contains(KeyWord_VariableName_Bak)) != null;
							}
						}
						return false;
					}).ToList();
					int num = 1;
					foreach (PeriodGroup item in pdu.periodGroup)
					{
						item.index = num++;
					}
					num = 1;
					foreach (PduCollection item2 in pdu.pdu)
					{
						item2.index = num++;
					}
				}
			}).ContinueWith((Task t) =>
			{
				Pdu = pdu;
				IsBusy = false;
			});
		}
		catch (Exception arg)
		{
			SYCLog.Error($"[Data Acquisition] RefreshValues error: {arg}");
			IsBusy = false;
		}
	}

	public void TreeNodeCheckedAll()
	{
		List<Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem>> listTreeItemExtends = DebugViewModel.GetCheckedDevices();
		Execute.OnUIThread(() =>
		{
			ListTreeItemExtends.Clear();
			ListTreeItemExtends.AddRange(listTreeItemExtends);
			ObservableCollection<Tuple<global::SIOTGatewayAPI.SIOTGatewayAPI, TreeItem>> listTreeItemExtends2 = ListTreeItemExtends;
			if (listTreeItemExtends2 != null && listTreeItemExtends2.Count > 0 && SelectedTreeItemExtend == null)
			{
				SelectedTreeItemExtend = ListTreeItemExtends.FirstOrDefault();
			}
		});
	}

	public void Dispose()
	{
		try
		{
			_refreshFlag = false;
			_refreshThread?.Abort();
		}
		finally
		{
			_refreshThread = null;
		}
		base.OnClose();
	}

	public void Clear()
	{
		Pdu = new Pdu();
		CurrentDeviceItem = null;
		ListTreeItemExtends = null;
		SelectedTreeItemExtend = null;
	}
}
