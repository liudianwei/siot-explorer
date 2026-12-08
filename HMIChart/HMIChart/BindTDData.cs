using System.ComponentModel;

namespace HMIChart;

public class BindTDData : INotifyPropertyChanged
{
	private string m_dataValue = "Loading...";

	private string m_ChangeTextID;

	private string m_ChangeLightID;

	private string m_ChangeColor;

	private string m_ChangeText;

	private string m_ColorIsChange;

	private string m_TextIsChange;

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

	public string ChangeTextID
	{
		get
		{
			return m_ChangeTextID;
		}
		set
		{
			m_ChangeTextID = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("ChangeTextID"));
			}
		}
	}

	public string ChangeLightID
	{
		get
		{
			return m_ChangeLightID;
		}
		set
		{
			m_ChangeLightID = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("ChangeLightID"));
			}
		}
	}

	public string ChangeColor
	{
		get
		{
			return m_ChangeColor;
		}
		set
		{
			m_ChangeColor = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("ChangeColor"));
			}
		}
	}

	public string ChangeText
	{
		get
		{
			return m_ChangeText;
		}
		set
		{
			m_ChangeText = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("ChangeText"));
			}
		}
	}

	public string ColorIsChange
	{
		get
		{
			return m_ColorIsChange;
		}
		set
		{
			m_ColorIsChange = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("ColorIsChange"));
			}
		}
	}

	public string TextIsChange
	{
		get
		{
			return m_TextIsChange;
		}
		set
		{
			m_TextIsChange = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("TextIsChange"));
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;
}
