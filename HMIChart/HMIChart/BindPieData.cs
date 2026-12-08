using System.ComponentModel;

namespace HMIChart;

public class BindPieData : INotifyPropertyChanged
{
	private string m_dataValue = "Loading...";

	private string m_Title = "";

	private string m_TitlePosition = "";

	private string m_TitleFontColor = "";

	private string m_TitleFontSize = "";

	private string m_Orient = "";

	private string m_LegendLeft = "";

	private string m_LegendRight = "";

	private string m_LegendTop = "";

	private string m_LegendBottom = "";

	private string m_Radius = "";

	private string m_LabelfontSize = "";

	private string m_LabelFormatter = "";

	private string m_LabelLineLength = "";

	private string m_LabelLineLength2 = "";

	private string m_ToolTipm = "";

	private string m_ThemeItem = "";

	private string m_PageWidth = "";

	private string m_PageHeight = "";

	private double m_PageLeft;

	private double m_PageTop;

	private string m_BackGroundColor = "";

	private string m_valueColor = "";

	private string m_Val = "";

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

	public string Title
	{
		get
		{
			return m_Title;
		}
		set
		{
			m_Title = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("Title"));
			}
		}
	}

	public string TitlePosition
	{
		get
		{
			return m_TitlePosition;
		}
		set
		{
			m_TitlePosition = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("TitlePosition"));
			}
		}
	}

	public string TitleFontColor
	{
		get
		{
			return m_TitleFontColor;
		}
		set
		{
			m_TitleFontColor = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("TitleFontColor"));
			}
		}
	}

	public string TitleFontSize
	{
		get
		{
			return m_TitleFontSize;
		}
		set
		{
			m_TitleFontSize = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("TitleFontSize"));
			}
		}
	}

	public string Orient
	{
		get
		{
			return m_Orient;
		}
		set
		{
			m_Orient = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("Orient"));
			}
		}
	}

	public string LegendLeft
	{
		get
		{
			return m_LegendLeft;
		}
		set
		{
			m_LegendLeft = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("LegendLeft"));
			}
		}
	}

	public string LegendRight
	{
		get
		{
			return m_LegendRight;
		}
		set
		{
			m_LegendRight = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("LegendRight"));
			}
		}
	}

	public string LegendTop
	{
		get
		{
			return m_LegendTop;
		}
		set
		{
			m_LegendTop = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("LegendTop"));
			}
		}
	}

	public string LegendBottom
	{
		get
		{
			return m_LegendBottom;
		}
		set
		{
			m_LegendBottom = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("LegendBottom"));
			}
		}
	}

	private bool m_LegendShow { get; set; }

	public bool LegendShow
	{
		get
		{
			return m_LegendShow;
		}
		set
		{
			m_LegendShow = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("LegendShow"));
			}
		}
	}

	private string m_LegendColor { get; set; }

	public string LegendColor
	{
		get
		{
			return m_LegendColor;
		}
		set
		{
			m_LegendColor = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("LegendColor"));
			}
		}
	}

	public string Radius
	{
		get
		{
			return m_Radius;
		}
		set
		{
			m_Radius = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("Radius"));
			}
		}
	}

	public string LabelfontSize
	{
		get
		{
			return m_LabelfontSize;
		}
		set
		{
			m_LabelfontSize = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("LabelfontSize"));
			}
		}
	}

	private bool m_LabelShow { get; set; }

	public bool LabelShow
	{
		get
		{
			return m_LabelShow;
		}
		set
		{
			m_LabelShow = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("LabelShow"));
			}
		}
	}

	public string LabelFormatter
	{
		get
		{
			return m_LabelFormatter;
		}
		set
		{
			m_LabelFormatter = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("LabelFormatter"));
			}
		}
	}

	public string LabelLineLength
	{
		get
		{
			return m_LabelLineLength;
		}
		set
		{
			m_LabelLineLength = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("LabelLineLength"));
			}
		}
	}

	public string LabelLineLength2
	{
		get
		{
			return m_LabelLineLength2;
		}
		set
		{
			m_LabelLineLength2 = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("LabelLineLength2"));
			}
		}
	}

	private bool m_LabelLineShow { get; set; }

	public bool LabelLineShow
	{
		get
		{
			return m_LabelLineShow;
		}
		set
		{
			m_LabelLineShow = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("LabelLineShow"));
			}
		}
	}

	public string ToolTipm
	{
		get
		{
			return m_ToolTipm;
		}
		set
		{
			m_ToolTipm = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("ToolTipm"));
			}
		}
	}

	private bool m_ToolTipShow { get; set; }

	public bool ToolTipShow
	{
		get
		{
			return m_ToolTipShow;
		}
		set
		{
			m_ToolTipShow = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("ToolTipShow"));
			}
		}
	}

	public string ThemeItem
	{
		get
		{
			return m_ThemeItem;
		}
		set
		{
			m_ThemeItem = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("ThemeItem"));
			}
		}
	}

	public string PageWidth
	{
		get
		{
			return m_PageWidth;
		}
		set
		{
			m_PageWidth = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("PageWidth"));
			}
		}
	}

	public string PageHeight
	{
		get
		{
			return m_PageHeight;
		}
		set
		{
			m_PageHeight = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("PageHeight"));
			}
		}
	}

	public double PageLeft
	{
		get
		{
			return m_PageLeft;
		}
		set
		{
			m_PageLeft = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("PageLeft"));
			}
		}
	}

	public double PageTop
	{
		get
		{
			return m_PageTop;
		}
		set
		{
			m_PageTop = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("PageTop"));
			}
		}
	}

	public string BackGroundColor
	{
		get
		{
			return m_BackGroundColor;
		}
		set
		{
			m_BackGroundColor = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("BackGroundColor"));
			}
		}
	}

	public string valueColor
	{
		get
		{
			return m_valueColor;
		}
		set
		{
			m_valueColor = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("valueColor"));
			}
		}
	}

	public string Val
	{
		get
		{
			return m_Val;
		}
		set
		{
			m_Val = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("Val"));
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;
}
