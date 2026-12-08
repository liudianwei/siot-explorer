using System.Windows.Media;

namespace SYCCustomControl;

public class RWTextBoxBindData : BasePropertyChanged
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
			if (m_text != value && m_text != value)
			{
				Set(ref m_text, value, "Text");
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
				Set(ref m_foreground, value, "Foreground");
			}
		}
	}
}
