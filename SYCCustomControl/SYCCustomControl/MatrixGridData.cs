using System;

namespace SYCCustomControl;

public class MatrixGridData : BasePropertyChanged
{
	private bool m_isSelected;

	private string m_tagValue = "";

	private string m_fillColor;

	private string m_fontColor;

	public Guid ID { get; set; } = Guid.Empty;

	public bool IsSelected
	{
		get
		{
			return m_isSelected;
		}
		set
		{
			if (m_isSelected != value)
			{
				m_isSelected = value;
				OnPropertyChanged("IsSelected");
			}
		}
	}

	public string MatrixGridName { get; set; }

	public int Row { get; set; }

	public int Column { get; set; }

	public CellType CellType { get; set; }

	public string TagName { get; set; } = "";

	public string TagValue
	{
		get
		{
			return m_tagValue;
		}
		set
		{
			if (m_tagValue != value)
			{
				m_tagValue = value;
				OnPropertyChanged("TagValue");
			}
		}
	}

	public string FillColor
	{
		get
		{
			return m_fillColor;
		}
		set
		{
			if (m_fillColor != value)
			{
				m_fillColor = value;
				OnPropertyChanged("FillColor");
			}
		}
	}

	public string FontColor
	{
		get
		{
			return m_fontColor;
		}
		set
		{
			if (m_fontColor != value)
			{
				m_fontColor = value;
				OnPropertyChanged("FontColor");
			}
		}
	}
}
