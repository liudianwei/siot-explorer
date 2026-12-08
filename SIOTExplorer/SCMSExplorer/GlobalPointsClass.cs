using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using Prism.Mvvm;
using SCMSExplorer.ItemUserControl;
using SCMSExplorer.Pages.TabPages;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using SYC.LogToFile;

namespace SCMSExplorer;

public class GlobalPointsClass : BindableBase
{
	private Guid siotId;

	private long? nowPointCount;

	private long? authorizedPointCount;

	private Brush nowPointCountForeground;

	private static Brush blueBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#55ddff"));

	public static Dictionary<Guid, GlobalPointsClass> GlobalPoints = new Dictionary<Guid, GlobalPointsClass>();

	private static object lockObj = new object();

	private Brush _authDeviceForeground;

	private long existDevices;

	private long? _authDevice;

	public long? NowPointCount
	{
		get
		{
			return nowPointCount;
		}
		set
		{
			if (!Nullable.Equals(nowPointCount, value))
			{
				nowPointCount = value;
				RaisePropertyChanged("NowPointCount");
				RefreshNowPointCountForeground();
			}
		}
	}

	public Dictionary<string, List<Guid>> UnsavedDic
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.UnsavedDic);
			}
		}
	}

	public string AuthorizedPointCountStr
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.AuthorizedPointCountStr);
			}
		}
	}

	public Brush NowPointCountForeground
	{
		get
		{
			return nowPointCountForeground;
		}
		set
		{
			if (!object.Equals(nowPointCountForeground, value))
			{
				nowPointCountForeground = value;
				RaisePropertyChanged("NowPointCountForeground");
			}
		}
	}

	public bool IsShowedMessage
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.IsShowedMessage);
			}
		}
	}

	public long? AuthorizedPointCount
	{
		get
		{
			return authorizedPointCount;
		}
		set
		{
			if (!Nullable.Equals(authorizedPointCount, value))
			{
				authorizedPointCount = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.AuthorizedPointCount);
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
				_authDeviceForeground = value;
				RaisePropertyChanged("AuthDeviceForeground");
			}
		}
	}

	public long ExistDevices
	{
		get
		{
			return existDevices;
		}
		set
		{
			if (existDevices != value)
			{
				existDevices = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.ExistDevices);
			}
		}
	}

	public long? AuthDevice
	{
		get
		{
			return _authDevice;
		}
		set
		{
			if (!Nullable.Equals(_authDevice, value))
			{
				_authDevice = value;
				RaisePropertyChanged("AuthDevice");
			}
		}
	}

	public string AuthDeviceStr
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.AuthDeviceStr);
			}
		}
	}

	private GlobalPointsClass()
	{
		UnsavedDic = new Dictionary<string, List<Guid>>();
		_authDeviceForeground = blueBrush;
	}

	public static GlobalPointsClass GetInstance(Guid siotId)
	{
		lock (lockObj)
		{
			if (!GlobalPoints.TryGetValue(siotId, out var value))
			{
				value = new GlobalPointsClass();
				value.siotId = siotId;
				GlobalPoints.Add(siotId, value);
			}
			value.Init();
			return value;
		}
	}

	private void Init()
	{
		try
		{
			if (string.IsNullOrEmpty(AuthorizedPointCountStr))
			{
				ViewGatewayNodeViewModel viewGatewayNodeViewModel = GatewayManageViewModel.StaticNodeCollection.Where((ViewGatewayNodeViewModel p) => p.nId == siotId).FirstOrDefault();
				if (viewGatewayNodeViewModel != null && viewGatewayNodeViewModel.nAuthPoints != 0L)
				{
					AuthorizedPointCount = viewGatewayNodeViewModel.nAuthPoints;
				}
				AuthorizedPointCountStr = (AuthorizedPointCount.HasValue ? AuthorizedPointCount.ToString() : "不限");
			}
			if (!NowPointCount.HasValue)
			{
				using (NodeDbContext nodeDbContext = new NodeDbContext(siotId))
				{
					NowPointCount = nodeDbContext.scmsVariable.Count();
				}
				IsShowedMessage = NowPointCount > AuthorizedPointCount;
			}
			ExistDevices = GetDeviceCount();
			AuthDevice = GatewayManageViewModel.StaticNodeCollection.Where((ViewGatewayNodeViewModel p) => p.nId == siotId).FirstOrDefault()?.nAuthDevices;
			AuthDeviceStr = AuthDevice?.ToString() ?? "不限";
			AuthDeviceForeground = ((_authDevice.HasValue && ExistDevices > _authDevice.Value) ? Brushes.Red : blueBrush);
		}
		catch (Exception exception)
		{
			SYCLog.Error("初始化当前点数/授权点数", exception);
		}
	}

	public void AddToUnsavedDic(Guid argArrayID, List<Guid> unsavedGuids)
	{
		if (argArrayID != Guid.Empty && unsavedGuids != null)
		{
			string key = argArrayID.ToString();
			UnsavedDic[key] = unsavedGuids;
		}
		RefreshNowPointCountForeground();
	}

	public void Reset()
	{
		GlobalPoints.Clear();
	}

	public void RefreshNowPointCount()
	{
		try
		{
			using NodeDbContext nodeDbContext = new NodeDbContext(siotId);
			int num = nodeDbContext.scmsVariable.Count();
			NowPointCount = num + UnsavedDic.Sum((KeyValuePair<string, List<Guid>> t) => t.Value.Count());
		}
		catch (Exception exception)
		{
			SYCLog.Error("刷新当前点数失败", exception);
		}
	}

	public bool ContinueConfig(long num, string msg = "")
	{
		if (!IsShowedMessage && AuthorizedPointCount.HasValue && NowPointCount + num > AuthorizedPointCount)
		{
			if (string.IsNullOrEmpty(msg))
			{
				msg = "已超出点数限制，将无法启动数采及SCMS，是否继续配置";
			}
			if (SYCMessageBox.Show(msg, "提示", MessageBoxButton.YesNo, MessageBoxImage.Asterisk) == MessageBoxResult.No)
			{
				return false;
			}
			IsShowedMessage = true;
			return true;
		}
		return true;
	}

	public bool ContinueConfigOutofDevice(int num, string msg = "")
	{
		if (AuthDevice.HasValue && ExistDevices + num > AuthDevice)
		{
			if (string.IsNullOrEmpty(msg))
			{
				msg = "设备连接数已超出最大授权数，将无法启动数采及SCMS，是否继续配置?";
			}
			if (SYCMessageBox.Show(msg, "提示", MessageBoxButton.YesNo, MessageBoxImage.Asterisk) == MessageBoxResult.No)
			{
				return false;
			}
			return true;
		}
		return true;
	}

	private void RefreshNowPointCountForeground()
	{
		if (UnsavedDic.Count != 0)
		{
			if (nowPointCount <= AuthorizedPointCount || !AuthorizedPointCount.HasValue)
			{
				NowPointCountForeground = blueBrush;
			}
			else
			{
				NowPointCountForeground = Brushes.Red;
			}
		}
	}

	public long GetDeviceCount()
	{
		using NodeDbContext nodeDbContext = new NodeDbContext(siotId);
		var source = from p in nodeDbContext.scmsPLCInfo
			where p.pParam == "IPAddress" || p.pParam == "ServerName"
			select new { p.pId, p.pParamValue };
		int num = source.Count() - (from p in source
			group p by p.pParamValue).Count();
		return nodeDbContext.scmsPLC.Count() - num;
	}

	public long GetPointCount()
	{
		using NodeDbContext nodeDbContext = new NodeDbContext(siotId);
		return nodeDbContext.scmsVariable.Count();
	}
}
