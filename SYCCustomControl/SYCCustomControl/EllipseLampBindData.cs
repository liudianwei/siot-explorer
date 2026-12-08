namespace SYCCustomControl;

public class EllipseLampBindData : BasePropertyChanged
{
	private bool m_isTwinkle;

	private string m_fill;

	public string ElementName { get; set; }

	public bool IsTwinkle
	{
		get
		{
			return m_isTwinkle;
		}
		set
		{
			if (m_isTwinkle != value)
			{
				m_isTwinkle = value;
				OnPropertyChanged("IsTwinkle");
			}
		}
	}

	public string Fill
	{
		get
		{
			return m_fill;
		}
		set
		{
			if (m_fill != value)
			{
				m_fill = value;
				OnPropertyChanged("Fill");
			}
		}
	}
}
