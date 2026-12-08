using System;
using System.ComponentModel;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace SYCUserControl;

public partial class MediaUserControl : UserControl, IComponentConnector
{
	public static readonly DependencyProperty MediaSourceProperty = DependencyProperty.Register("MediaSource", typeof(Uri), typeof(MediaUserControl), new PropertyMetadata(null, OnMediaSourcePropertyChangedCallback));

	public static readonly DependencyProperty ControlPanelVisibilityProperty = DependencyProperty.Register("ControlPanelVisibility", typeof(Visibility), typeof(MediaUserControl), new PropertyMetadata(Visibility.Collapsed));

	public static readonly DependencyProperty PlayButtonVisibilityProperty = DependencyProperty.Register("PlayButtonVisibility", typeof(Visibility), typeof(MediaUserControl), new PropertyMetadata(Visibility.Visible));

	public static readonly DependencyProperty PauseButtonVisibilityProperty = DependencyProperty.Register("PauseButtonVisibility", typeof(Visibility), typeof(MediaUserControl), new PropertyMetadata(Visibility.Collapsed));

	public static readonly DependencyProperty CurrentPlayTimeProperty = DependencyProperty.Register("CurrentPlayTime", typeof(string), typeof(MediaUserControl), new PropertyMetadata("00:00:00"));

	public static readonly DependencyProperty TotalPlayTimeProperty = DependencyProperty.Register("TotalPlayTime", typeof(string), typeof(MediaUserControl), new PropertyMetadata("00:00:00"));

	private Timer m_timer;

	private double m_totalSeconds;

	[Browsable(true)]
	[Category("Appearance")]
	[Description("视频源")]
	public Uri MediaSource
	{
		get
		{
			return (Uri)GetValue(MediaSourceProperty);
		}
		set
		{
			SetValue(MediaSourceProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("控制面板可见性")]
	public Visibility ControlPanelVisibility
	{
		get
		{
			return (Visibility)GetValue(ControlPanelVisibilityProperty);
		}
		set
		{
			SetValue(ControlPanelVisibilityProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("播放按钮可见性")]
	public Visibility PlayButtonVisibility
	{
		get
		{
			return (Visibility)GetValue(PlayButtonVisibilityProperty);
		}
		set
		{
			SetValue(PlayButtonVisibilityProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("暂停按钮可见性")]
	public Visibility PauseButtonVisibility
	{
		get
		{
			return (Visibility)GetValue(PauseButtonVisibilityProperty);
		}
		set
		{
			SetValue(PauseButtonVisibilityProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("当前播放时长")]
	public string CurrentPlayTime
	{
		get
		{
			return (string)GetValue(CurrentPlayTimeProperty);
		}
		set
		{
			SetValue(CurrentPlayTimeProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("总播放时长")]
	public string TotalPlayTime
	{
		get
		{
			return (string)GetValue(TotalPlayTimeProperty);
		}
		set
		{
			SetValue(TotalPlayTimeProperty, value);
		}
	}

	private static void OnMediaSourcePropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is MediaUserControl muc)
		{
			muc.Play();
		}
	}

	public MediaUserControl()
	{
		InitializeComponent();
		m_timer = new Timer();
		m_timer.Elapsed += Timer_Elapsed;
		m_timer.AutoReset = true;
		m_timer.Enabled = true;
		m_timer.Interval = 1000.0;
	}

	private void Timer_Elapsed(object sender, ElapsedEventArgs e)
	{
		try
		{
			Dispatcher.Invoke(() =>
			{
				if (ProgressBar != null && MediaPlayer != null && m_totalSeconds > 0.0)
				{
					double totalSeconds = MediaPlayer.Position.TotalSeconds;
					ProgressBar.Value = totalSeconds / m_totalSeconds * 100.0;
					CurrentPlayTime = new DateTime(2000, 1, 1).AddSeconds(totalSeconds).ToString("HH:mm:ss");
				}
				else
				{
					ProgressBar.Value = 0.0;
					CurrentPlayTime = "00:00:00";
				}
			});
		}
		catch
		{
		}
	}

	private void SetPlayButtonVisibility()
	{
		PlayButtonVisibility = Visibility.Visible;
		PauseButtonVisibility = Visibility.Collapsed;
	}

	private void SetPauseButtonVisibility()
	{
		PlayButtonVisibility = Visibility.Collapsed;
		PauseButtonVisibility = Visibility.Visible;
	}

	private void MediaPlayer_MediaOpened(object sender, RoutedEventArgs e)
	{
		if (MediaPlayer.NaturalDuration.HasTimeSpan)
		{
			SetPauseButtonVisibility();
			m_totalSeconds = MediaPlayer.NaturalDuration.TimeSpan.TotalSeconds;
		}
		else
		{
			m_totalSeconds = 0.0;
		}
		TotalPlayTime = new DateTime(2000, 1, 1).AddSeconds(m_totalSeconds).ToString("HH:mm:ss");
	}

	private void MediaPlayer_MediaEnded(object sender, RoutedEventArgs e)
	{
		(sender as MediaElement).Stop();
		SetPlayButtonVisibility();
		(sender as MediaElement).Play();
		SetPauseButtonVisibility();
	}

	public void Play()
	{
		if (MediaSource != null)
		{
			SetPauseButtonVisibility();
			MediaPlayer.Play();
		}
	}

	private void PlayButton_Click(object sender, RoutedEventArgs e)
	{
		Play();
	}

	private void PauseButton_Click(object sender, RoutedEventArgs e)
	{
		SetPlayButtonVisibility();
		MediaPlayer.Pause();
	}

	private void UserControl_Loaded(object sender, RoutedEventArgs e)
	{
		Play();
	}

	private void UserControl_Unloaded(object sender, RoutedEventArgs e)
	{
		if (m_timer != null)
		{
			m_timer.Stop();
			m_timer = null;
		}
	}

	private void UserControl_MouseEnter(object sender, MouseEventArgs e)
	{
		ControlPanelVisibility = Visibility.Visible;
	}

	private void UserControl_MouseLeave(object sender, MouseEventArgs e)
	{
		ControlPanelVisibility = Visibility.Collapsed;
	}
}
