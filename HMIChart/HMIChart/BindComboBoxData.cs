using SYC.Common;

namespace HMIChart;

public class BindComboBoxData : BaseNotifyPropertyChanged
{
	private string m_CBText;

	public string ElementName { get; set; }

	public string CBText
	{
		get
		{
			return m_CBText;
		}
		set
		{
			m_CBText = value;
			OnPropertyChanged("CBText");
		}
	}
}
