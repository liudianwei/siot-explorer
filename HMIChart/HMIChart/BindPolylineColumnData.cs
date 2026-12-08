using System.ComponentModel;

namespace HMIChart;

public class BindPolylineColumnData : INotifyPropertyChanged
{
	private string m_dataValue = "Loading...";

	private string m_PageWidth = "";

	private string m_PageHeight = "";

	private double m_PageLeft;

	private double m_PageTop;

	private string m_Val = "";

	private string m_XData = "";

	private string m_YAxisValue = "";

	private string m_Title = "";

	private string m_TitlePosition = "";

	private string m_TitleFontColor = "";

	private string m_TitleFontSize = "";

	private string m_Orient = "";

	private string m_LegendLeft = "";

	private string m_LegendRight = "";

	private string m_LegendTop = "";

	private string m_LegendBottom = "";

	private string m_LegendColor = "";

	private string m_LabelFormatter = "";

	private string m_ToolTipm = "";

	private string m_BackGroundColor = "";

	private string m_GridSet = "";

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

	public string XData
	{
		get
		{
			return m_XData;
		}
		set
		{
			m_XData = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("XData"));
			}
		}
	}

	public string YAxisValue
	{
		get
		{
			return m_YAxisValue;
		}
		set
		{
			m_YAxisValue = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("YAxisValue"));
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

	public string GridSet
	{
		get
		{
			return m_GridSet;
		}
		set
		{
			m_GridSet = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("GridSet"));
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;
}
