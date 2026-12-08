using System.ComponentModel;

namespace HMIChart;

public class BindData : INotifyPropertyChanged
{
	private string m_dataValue = "Loading...";

	public string TagName { get; set; }

	public string ElementName { get; set; }

	public string DataFormat { get; set; }

	public string DataValue
	{
		get
		{
			return m_dataValue;
		}
		set
		{
			m_dataValue = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("DataValue"));
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;
}
