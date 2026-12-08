namespace SYCCustomControl;

public class DynamicTextBindData : BasePropertyChanged
{
	private string m_foreground;

	private string m_background;

	private string m_borderBrush;

	private string m_text;

	public string ElementName { get; set; }

	public string Foreground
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

	public string Background
	{
		get
		{
			return m_background;
		}
		set
		{
			if (m_background != value)
			{
				m_background = value;
				OnPropertyChanged("Background");
			}
		}
	}

	public string BorderBrush
	{
		get
		{
			return m_borderBrush;
		}
		set
		{
			if (m_borderBrush != value)
			{
				m_borderBrush = value;
				OnPropertyChanged("BorderBrush");
			}
		}
	}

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
}
