using System;
using System.ComponentModel;
using System.Diagnostics;

namespace ProductFlow.Settings.Information;

[Serializable]
[Description("ShowInfo")]
[DebuggerDisplay("Id:{Id} No:{No} PromptText:{PromptText} FontSize:{FontSize.Value}")]
public class ShowInfo : InfoBase
{
	private string promptText;

	public string PromptText
	{
		get
		{
			return promptText;
		}
		set
		{
			RaisePropertyChanged(ref promptText, value, "PromptText");
			PromptTextChanged?.Invoke(this, value);
		}
	}

	public RangeValue<int> FontSize { get; }

	[field: NonSerialized]
	public event Action<ShowInfo, string> PromptTextChanged;

	public ShowInfo()
	{
		FontSize = new RangeValue<int>();
	}

	public ShowInfo Copy()
	{
		ShowInfo showInfo = new ShowInfo();
		showInfo.Id = Id;
		showInfo.PromptText = PromptText;
		showInfo.No = No;
		showInfo.Remarks = Remarks;
		showInfo.VariableCanEmpty = VariableCanEmpty;
		showInfo.FontSize.Maximum = FontSize.Maximum;
		showInfo.FontSize.Minimum = FontSize.Minimum;
		showInfo.FontSize.Value = FontSize.Value;
		return showInfo;
	}
}
