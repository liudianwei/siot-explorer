using System;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Windows;
using Microsoft.Practices.ObjectBuilder2;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer;

public class UploadPluginViewModel : AutoScreen
{
	private Guid _siotId;

	private bool isAllChecked;

	public ObservableCollection<PluginModel> DataItems
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataItems");
			}
		}
	}

	public PluginModel SelectDataItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectDataItem");
			}
		}
	}

	public string SiotName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("SiotName");
			}
		}
	}

	public bool IsAllChecked
	{
		get
		{
			return isAllChecked;
		}
		set
		{
			if (isAllChecked != value)
			{
				isAllChecked = value;
				OnPropertyChanged("IsAllChecked");
				SelectedAll(isAllChecked);
			}
		}
	}

	public UploadPluginViewModel(Guid siotId)
	{
		DataItems = new ObservableCollection<PluginModel>();
		_siotId = siotId;
	}

	public void Install()
	{
		if (SYCMessageBox.Show("将替换原来工程配置，是否下发？", "提示", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
		{
			RequestClose(true);
		}
	}

	private void SelectedAll(bool isAllChecked)
	{
		DataItems.ForEach((PluginModel p) =>
		{
			p.IsChecked = isAllChecked;
		});
	}
}
