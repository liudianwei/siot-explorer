using SYC.Common;

namespace HMIChart;

public class BindDateTimePickerData : BaseNotifyPropertyChanged
{
	private string m_DTText;

	public string ElementName { get; set; }

	public string DTText
	{
		get
		{
			return m_DTText;
		}
		set
		{
			m_DTText = value;
			OnPropertyChanged("DTText");
		}
	}
}
