using System.ComponentModel;

namespace HMIChart;

public class BindDashBoardData : INotifyPropertyChanged
{
	private string m_dataValue = "Loading...";

	private string m_Title = "";

	private string m_Decs = "";

	private string m_Unit = "";

	private string m_Min = "";

	private string m_Max = "";

	private string m_SplitNumber = "";

	private string m_TitlePosition = "";

	private string m_TitleFontColor = "";

	private string m_TitleFontSize = "";

	private string m_ToolTipm = "";

	private string m_ValueDecs = "";

	private string m_PageWidth = "";

	private string m_PageHeight = "";

	private double m_PageLeft;

	private double m_PageTop;

	private string m_AreaColor = "";

	private string m_BackGroundColor = "";

	private string m_valueColor = "";

	private string m_Val = "";

	private string m_AxisSplitNumber = "";

	private string m_AxisLabelFontSize = "";

	private string m_SeriesDetailFontSize = "";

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

	public string Decs
	{
		get
		{
			return m_Decs;
		}
		set
		{
			m_Decs = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("Decs"));
			}
		}
	}

	public string Unit
	{
		get
		{
			return m_Unit;
		}
		set
		{
			m_Unit = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("Unit"));
			}
		}
	}

	public string Min
	{
		get
		{
			return m_Min;
		}
		set
		{
			m_Min = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("Min"));
			}
		}
	}

	public string Max
	{
		get
		{
			return m_Max;
		}
		set
		{
			m_Max = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("Max"));
			}
		}
	}

	public string SplitNumber
	{
		get
		{
			return m_SplitNumber;
		}
		set
		{
			m_SplitNumber = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("SplitNumber"));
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

	public string ValueDecs
	{
		get
		{
			return m_ValueDecs;
		}
		set
		{
			m_ValueDecs = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("ValueDecs"));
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

	public string AreaColor
	{
		get
		{
			return m_AreaColor;
		}
		set
		{
			m_AreaColor = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("AreaColor"));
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

	public string AxisSplitNumber
	{
		get
		{
			return m_AxisSplitNumber;
		}
		set
		{
			m_AxisSplitNumber = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("AxisSplitNumber"));
			}
		}
	}

	public string AxisLabelFontSize
	{
		get
		{
			return m_AxisLabelFontSize;
		}
		set
		{
			m_AxisLabelFontSize = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("AxisLabelFontSize"));
			}
		}
	}

	private bool m_AxisLabelShow { get; set; }

	public bool AxisLabelShow
	{
		get
		{
			return m_AxisLabelShow;
		}
		set
		{
			m_AxisLabelShow = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("AxisLabelShow"));
			}
		}
	}

	public string SeriesDetailFontSize
	{
		get
		{
			return m_SeriesDetailFontSize;
		}
		set
		{
			m_SeriesDetailFontSize = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("SeriesDetailFontSize"));
			}
		}
	}

	private bool m_SeriesDetailShow { get; set; }

	public bool SeriesDetailShow
	{
		get
		{
			return m_SeriesDetailShow;
		}
		set
		{
			m_SeriesDetailShow = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs("SeriesDetailShow"));
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;
}
