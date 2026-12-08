using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SIOTGatewayAPI;
using Stylet;

namespace SCMSExplorer.DebugManagement;

public class PDUVariablesViewModel : AutoScreen
{
	public List<variable> DataItems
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

	public bool IsShowModeDescColumn
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsShowModeDescColumn");
			}
		}
	}

	public PDUVariablesViewModel(List<variable> variableList)
	{
		if (!string.IsNullOrEmpty(variableList?.FirstOrDefault()?.modeDesc))
		{
			IsShowModeDescColumn = true;
		}
		OnPropertyChanged("IsShowModeDescColumn");
		InitAsync(variableList);
	}

	private async void InitAsync(List<variable> variableList)
	{
		await Task.Run(() =>
		{
			int index = 1;
			variableList.ForEach((variable p) =>
			{
				p.index = index++;
			});
		});
		DataItems = variableList;
	}
}
