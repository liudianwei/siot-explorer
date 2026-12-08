using SYC.Common;

namespace HMIChart;

public class BindTextImportData : BaseNotifyPropertyChanged
{
	private string m_TIText;

	private string matchType;

	public string ElementName { get; set; }

	public string MatchType
	{
		get
		{
			return matchType;
		}
		set
		{
			matchType = value;
			OnPropertyChanged("MatchType");
		}
	}

	public string TIText
	{
		get
		{
			return m_TIText;
		}
		set
		{
			m_TIText = value;
			OnPropertyChanged("TIText");
		}
	}
}
