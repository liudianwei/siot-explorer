using System.ComponentModel;

namespace HMIChart;

public class BindBool : INotifyPropertyChanged
{
	private bool m_isTrue;

	public string TagName { get; set; }

	public string ElementName { get; set; }

	public bool IsTrue
	{
		get
		{
			return m_isTrue;
		}
		set
		{
			m_isTrue = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("IsTrue"));
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;
}
