using System.Windows.Media;

namespace SYCCustomControl;

public class DataTextBlockBindData : BasePropertyChanged
{
	private string m_text = "Loading...";

	private Brush m_foreground;

	public string ElementName { get; set; }

	public string TagName { get; set; }

	public string DataFormat { get; set; }

	public string Text
	{
		get
		{
			return m_text;
		}
		set
		{
			if (m_text != value)
			{
				m_text = value;
				OnPropertyChanged("Text");
			}
		}
	}

	public Brush Foreground
	{
		get
		{
			return m_foreground;
		}
		set
		{
			if (m_foreground != value)
			{
				m_foreground = value;
				OnPropertyChanged("Foreground");
			}
		}
	}
}
