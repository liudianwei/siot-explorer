namespace SYCCustomControl;

public class CommonLampBindData : BasePropertyChanged
{
	private string m_fill;

	public string ElementName { get; set; }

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
