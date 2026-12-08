using System;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using SCMSExplorer.ItemUserControl;

namespace SCMSExplorer.Model;

public class GatewayDetailInfoRow : DataGridRowWrap<ViewGatewayNodeViewModel>
{
	private static readonly Brush BlueForeground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#55ddff"));

	private static readonly Brush RedForeground = new SolidColorBrush(Colors.Red);

	private Brush _authStateForeground = BlueForeground;

	private Brush _authPointForeground = BlueForeground;

	private Brush _authDeviceForeground = BlueForeground;

	private string _authStateText;

	private string _authPoint;

	private string _authDevice;

	public Brush AuthStateForeground
	{
		get
		{
			return _authStateForeground;
		}
		set
		{
			if (!object.Equals(_authStateForeground, value))
			{
				SetAndNotify(ref _authStateForeground, value, "AuthStateForeground");
				NotifyOfPropertyChange("AuthStateForeground");
			}
		}
	}

	public Brush AuthPointForeground
	{
		get
		{
			return _authPointForeground;
		}
		set
		{
			if (!object.Equals(_authPointForeground, value))
			{
				SetAndNotify(ref _authPointForeground, value, "AuthPointForeground");
				NotifyOfPropertyChange("AuthPointForeground");
			}
		}
	}

	public Brush AuthDeviceForeground
	{
		get
		{
			return _authDeviceForeground;
		}
		set
		{
			if (!object.Equals(_authDeviceForeground, value))
			{
				SetAndNotify(ref _authDeviceForeground, value, "AuthDeviceForeground");
				NotifyOfPropertyChange("AuthDeviceForeground");
			}
		}
	}

	public string AuthStateText
	{
		get
		{
			return _authStateText;
		}
		set
		{
			if (!string.Equals(_authStateText, value, StringComparison.Ordinal))
			{
				SetAndNotify(ref _authStateText, value, "AuthStateText");
				AuthStateForeground = ((Data.nAuthState != ViewGatewayNodeViewModel.SiotAuthState.Unknown && !Data.nIsPermanentAuth && (Data.nAuthTime - DateTime.Now).TotalDays < 30.0) ? RedForeground : BlueForeground);
				NotifyOfPropertyChange("AuthStateText");
			}
		}
	}

	public long ExistPoints
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				NotifyOfPropertyChange("ExistPoints");
			}
		}
	}

	public string AuthPoint
	{
		get
		{
			return _authPoint;
		}
		set
		{
			if (!string.Equals(_authPoint, value, StringComparison.Ordinal))
			{
				SetAndNotify(ref _authPoint, value, "AuthPoint");
				AuthPointForeground = ((Data.nAuthPoints != 0L && ExistPoints > Data.nAuthPoints) ? RedForeground : BlueForeground);
				NotifyOfPropertyChange("AuthPoint");
			}
		}
	}

	public long ExistDevices
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				NotifyOfPropertyChange("ExistDevices");
			}
		}
	}

	public string AuthDevice
	{
		get
		{
			return _authDevice;
		}
		set
		{
			if (!string.Equals(_authDevice, value, StringComparison.Ordinal))
			{
				SetAndNotify(ref _authDevice, value, "AuthDevice");
				AuthDeviceForeground = ((Data.nAuthDevices.HasValue && ExistDevices > Data.nAuthDevices.Value) ? RedForeground : BlueForeground);
				NotifyOfPropertyChange("AuthDevice");
			}
		}
	}

	public void RefreshAuth()
	{
		AuthPoint = ((Data.nAuthPoints == 0L) ? "不限" : Data.nAuthPoints.ToString());
		AuthDevice = ((!Data.nAuthDevices.HasValue) ? "不限" : Data.nAuthDevices.ToString());
	}
}
