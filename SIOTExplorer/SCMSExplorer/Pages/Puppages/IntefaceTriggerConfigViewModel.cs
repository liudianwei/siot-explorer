using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class IntefaceTriggerConfigViewModel : AutoScreenNode
{
	private IWindowManager WindowManager;

	private ScmsIntefaceGroup _selectedIntefaceGroup;

	public string Title
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Title");
			}
		}
	}

	public ScmsIntefaceHttp ScmsIntefaceHttp
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ScmsIntefaceHttp");
			}
		}
	}

	public IEnumerable<ScmsIntefaceHttp> ScmsIntefaceHttps
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ScmsIntefaceHttps");
			}
		}
	}

	public List<string> UnitTypes
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("UnitTypes");
			}
		}
	}

	public IEnumerable<ScmsIntefaceGroup> IntefaceGroups
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("IntefaceGroups");
			}
		}
	}

	public ScmsIntefaceGroup SelectedIntefaceGroup
	{
		get
		{
			return _selectedIntefaceGroup;
		}
		set
		{
			if (object.Equals(_selectedIntefaceGroup, value))
			{
				return;
			}
			_selectedIntefaceGroup = value;
			OnPropertyChanged("SelectedIntefaceGroup");
			if (_selectedIntefaceGroup == null)
			{
				return;
			}
			if (_selectedIntefaceGroup.Id == ScmsIntefaceHttp.GroupId)
			{
				Intefaces = ScmsIntefaceHttps.Where((ScmsIntefaceHttp e) => e.Id != ScmsIntefaceHttp.Id);
			}
			else
			{
				Intefaces = BusinessSession.ScmsIntefaceHttpLogic.Where((ScmsIntefaceHttp e) => e.GroupId == _selectedIntefaceGroup.Id && e.Id != ScmsIntefaceHttp.Id);
			}
		}
	}

	public IEnumerable<ScmsIntefaceHttp> Intefaces
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("Intefaces");
			}
		}
	}

	public IntefaceTriggerConfigViewModel(IWindowManager windowManager, Guid nodeId)
		: base(nodeId)
	{
		WindowManager = windowManager;
		Title = "触发类型配置";
		UnitTypes = new List<string> { "ms", "s", "m", "h" };
		IntefaceGroups = BusinessSession.ScmsIntefaceGroupLogic.GetAll();
	}

	public void IntefaceSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		ComboBox comboBox = sender as ComboBox;
		if (comboBox.SelectedItem is ScmsIntefaceHttp scmsIntefaceHttp && HasCycleReference(scmsIntefaceHttp.Id))
		{
			SYCMessageBox.Show("接口存在循环调用，配置无效");
			comboBox.SelectedItem = null;
		}
	}

	private bool HasCycleReference(Guid? intefaceId)
	{
		ScmsIntefaceHttp scmsIntefaceHttp = ((!(_selectedIntefaceGroup.Id == ScmsIntefaceHttp.GroupId)) ? BusinessSession.ScmsIntefaceHttpLogic.FirstOrDefault((ScmsIntefaceHttp e) => e.Id == intefaceId, simple: false) : ScmsIntefaceHttps.FirstOrDefault((ScmsIntefaceHttp e) =>
		{
			Guid id = e.Id;
			Guid? guid2 = intefaceId;
			return id == guid2;
		}));
		if (scmsIntefaceHttp != null)
		{
			Guid? guid = scmsIntefaceHttp.TriggerConfigurationLinkIntefaceObj?.IntefaceId;
			if (guid == ScmsIntefaceHttp.Id)
			{
				return true;
			}
			return HasCycleReference(guid);
		}
		return false;
	}

	public void Save()
	{
		try
		{
			if (ScmsIntefaceHttp != null && !ScmsIntefaceHttp.ValidateTrigger(out var error))
			{
				SYCMessageBox.Show(error);
				return;
			}
			ScmsIntefaceHttp.UpdateTriggerConfiguration();
			RequestClose(true);
		}
		catch (Exception ex)
		{
			SYCLog.Error(ex);
			SYCMessageBox.Show(ex.Message);
		}
	}

	public void SelectVariable()
	{
		CommonMultiVariableChoseViewModel commonMultiVariableChoseViewModel = new CommonMultiVariableChoseViewModel(string.Join(",", ScmsIntefaceHttp.TriggerConfigurationDataChangeObj?.Tags), SiotId, SystemVariableGroupId, 0, ',');
		if (WindowManager.ShowDialog(commonMultiVariableChoseViewModel) == true)
		{
			if (ScmsIntefaceHttp.TriggerConfigurationDataChangeObj == null)
			{
				ScmsIntefaceHttp.TriggerConfigurationDataChangeObj = new IntefaceTriggerConfig_DataChange();
			}
			ScmsIntefaceHttp.TriggerConfigurationDataChangeObj.Tags = commonMultiVariableChoseViewModel.VariableSelectedItems.Select((VariableDataItem e) => e.VariableName).ToArray();
		}
	}
}
