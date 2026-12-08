using System.Windows;
using System.Windows.Controls;
using SYC.Common;
using SYCUserControl;

namespace HMIChart;

public class BindAlarmData : BaseNotifyPropertyChanged
{
	private bool m_hasSelectAlarm;

	private DataGridHeadersVisibility m_dataGridHeadersVisibility = DataGridHeadersVisibility.All;

	private Visibility m_alarmAmountVisibility;

	private AlarmInfoCollection m_alarmInfos;

	public string ElementName { get; set; }

	public bool HasSelectAlarm
	{
		get
		{
			return m_hasSelectAlarm;
		}
		set
		{
			m_hasSelectAlarm = value;
			OnPropertyChanged("HasSelectAlarm");
		}
	}

	public DataGridHeadersVisibility DataGridHeadersVisibility
	{
		get
		{
			return m_dataGridHeadersVisibility;
		}
		set
		{
			m_dataGridHeadersVisibility = value;
			OnPropertyChanged("DataGridHeadersVisibility");
		}
	}

	public Visibility AlarmAmountVisibility
	{
		get
		{
			return m_alarmAmountVisibility;
		}
		set
		{
			m_alarmAmountVisibility = value;
			OnPropertyChanged("AlarmAmountVisibility");
		}
	}

	public AlarmInfoCollection AlarmInfos
	{
		get
		{
			return m_alarmInfos;
		}
		set
		{
			m_alarmInfos = value;
			OnPropertyChanged("AlarmInfos");
		}
	}
}
