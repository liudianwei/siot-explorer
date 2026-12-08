using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Prism.Mvvm;
using SYC.Common;

namespace SYC.SelfAdaption;

public class SelfAdaptionHelper : BindableBase
{
	public const double DefaultWidth = 1920.0;

	public const double DefaultHeight = 952.0;

	private const double _menuHeight = 98.0;

	private const double _timeHeight = 30.0;

	private SelfAdaptionMode? _currentSelfAdaptionMode;

	private double _scrollViewerWidth = SystemParameters.PrimaryScreenWidth;

	private double _scrollViewerHeight = SystemParameters.PrimaryScreenHeight - 98.0 - 30.0;

	private double _viewboxWidth = 1920.0;

	private double _viewboxHeight = 952.0;

	private double _zoomScaleWidth = 1.0;

	private double _zoomScaleHeight = 1.0;

	private Stretch _viewboxStretch;

	private ScrollBarVisibility _svHorizontalScrollBarVisibility = ScrollBarVisibility.Hidden;

	private ScrollBarVisibility _svVerticalScrollBarVisibility = ScrollBarVisibility.Hidden;

	public static SelfAdaptionHelper Instance = new SelfAdaptionHelper();

	public const double LoginDefaultWidth = 1920.0;

	public const double LoginDefaultHeight = 1080.0;

	private double _loginScrollViewerWidth = SystemParameters.PrimaryScreenWidth;

	private double _loginScrollViewerHeight = SystemParameters.PrimaryScreenHeight;

	private double _loginViewboxWidth = 1920.0;

	private double _loginViewboxHeight = 1080.0;

	public SelfAdaptionMode CurrentSelfAdaptionMode
	{
		get
		{
			return _currentSelfAdaptionMode.GetValueOrDefault();
		}
		set
		{
			if (value != _currentSelfAdaptionMode)
			{
				_currentSelfAdaptionMode = value;
				ChangeSelfAdaptionMode();
				ChangeLoginSelfAdaptionMode();
				RaisePropertyChanged("CurrentSelfAdaptionMode");
			}
		}
	}

	public double SelfAdaptionScrollViewerWidth
	{
		get
		{
			return _scrollViewerWidth;
		}
		set
		{
			if (value != _scrollViewerWidth)
			{
				_scrollViewerWidth = value;
				RaisePropertyChanged("SelfAdaptionScrollViewerWidth");
			}
		}
	}

	public double SelfAdaptionScrollViewerHeight
	{
		get
		{
			return _scrollViewerHeight;
		}
		set
		{
			if (value != _scrollViewerHeight)
			{
				_scrollViewerHeight = value;
				RaisePropertyChanged("SelfAdaptionScrollViewerHeight");
			}
		}
	}

	public double SelfAdaptionViewboxWidth
	{
		get
		{
			return _viewboxWidth;
		}
		set
		{
			if (value != _viewboxWidth)
			{
				_viewboxWidth = value;
				RaisePropertyChanged("SelfAdaptionViewboxWidth");
			}
		}
	}

	public double SelfAdaptionViewboxHeight
	{
		get
		{
			return _viewboxHeight;
		}
		set
		{
			if (value != _viewboxHeight)
			{
				_viewboxHeight = value;
				RaisePropertyChanged("SelfAdaptionViewboxHeight");
			}
		}
	}

	public double MenuHeight => 98.0;

	public double TimeHeight => 30.0;

	public double ZoomScaleWidth
	{
		get
		{
			return _zoomScaleWidth;
		}
		set
		{
			_zoomScaleWidth = value;
		}
	}

	public double ZoomScaleHeight
	{
		get
		{
			return _zoomScaleHeight;
		}
		set
		{
			_zoomScaleHeight = value;
		}
	}

	public Stretch SelfAdaptionViewboxStretch
	{
		get
		{
			return _viewboxStretch;
		}
		set
		{
			if (value != _viewboxStretch)
			{
				_viewboxStretch = value;
				RaisePropertyChanged("SelfAdaptionViewboxStretch");
			}
		}
	}

	public ScrollBarVisibility SvHorizontalScrollBarVisibility
	{
		get
		{
			return _svHorizontalScrollBarVisibility;
		}
		set
		{
			if (value != _svHorizontalScrollBarVisibility)
			{
				_svHorizontalScrollBarVisibility = value;
				RaisePropertyChanged("SvHorizontalScrollBarVisibility");
			}
		}
	}

	public ScrollBarVisibility SvVerticalScrollBarVisibility
	{
		get
		{
			return _svVerticalScrollBarVisibility;
		}
		set
		{
			if (value != _svVerticalScrollBarVisibility)
			{
				_svVerticalScrollBarVisibility = value;
				RaisePropertyChanged("SvVerticalScrollBarVisibility");
			}
		}
	}

	public double LoginScrollViewerWidth
	{
		get
		{
			return _loginScrollViewerWidth;
		}
		set
		{
			if (value != _loginScrollViewerWidth)
			{
				_loginScrollViewerWidth = value;
				RaisePropertyChanged("LoginScrollViewerWidth");
			}
		}
	}

	public double LoginScrollViewerHeight
	{
		get
		{
			return _loginScrollViewerHeight;
		}
		set
		{
			if (value != _loginScrollViewerHeight)
			{
				_loginScrollViewerHeight = value;
				RaisePropertyChanged("LoginScrollViewerHeight");
			}
		}
	}

	public double LoginViewboxWidth
	{
		get
		{
			return _loginViewboxWidth;
		}
		set
		{
			if (value != _loginViewboxWidth)
			{
				_loginViewboxWidth = value;
				RaisePropertyChanged("LoginViewboxWidth");
			}
		}
	}

	public double LoginViewboxHeight
	{
		get
		{
			return _loginViewboxHeight;
		}
		set
		{
			if (value != _loginViewboxHeight)
			{
				_loginViewboxHeight = value;
				RaisePropertyChanged("LoginViewboxHeight");
			}
		}
	}

	private SelfAdaptionHelper()
	{
	}

	private static void ChangeSelfAdaptionMode()
	{
		Instance.SelfAdaptionScrollViewerWidth = SystemParameters.PrimaryScreenWidth;
		Instance.SelfAdaptionScrollViewerHeight = SystemParameters.PrimaryScreenHeight - 98.0 - 30.0;
		switch (Instance.CurrentSelfAdaptionMode)
		{
		case SelfAdaptionMode.FitScreen:
			Instance.SvHorizontalScrollBarVisibility = ScrollBarVisibility.Hidden;
			Instance.SvVerticalScrollBarVisibility = ScrollBarVisibility.Hidden;
			Instance.SelfAdaptionViewboxStretch = Stretch.Fill;
			Instance.SelfAdaptionViewboxHeight = Instance.SelfAdaptionScrollViewerHeight;
			Instance.SelfAdaptionViewboxWidth = Instance.SelfAdaptionScrollViewerWidth;
			Instance.ZoomScaleHeight = Instance.SelfAdaptionScrollViewerHeight / 952.0;
			Instance.ZoomScaleWidth = Instance.SelfAdaptionScrollViewerWidth / 1920.0;
			break;
		case SelfAdaptionMode.OriginalSize:
			Instance.SvHorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
			Instance.SvVerticalScrollBarVisibility = ScrollBarVisibility.Auto;
			Instance.SelfAdaptionViewboxStretch = Stretch.None;
			Instance.SelfAdaptionViewboxHeight = 952.0;
			Instance.SelfAdaptionViewboxWidth = 1920.0;
			Instance.ZoomScaleHeight = 1.0;
			Instance.ZoomScaleWidth = 1.0;
			break;
		case SelfAdaptionMode.SelfAdaptionWidth:
			Instance.SvHorizontalScrollBarVisibility = ScrollBarVisibility.Hidden;
			Instance.SvVerticalScrollBarVisibility = ScrollBarVisibility.Auto;
			Instance.SelfAdaptionViewboxStretch = Stretch.Uniform;
			Instance.ZoomScaleWidth = Instance.SelfAdaptionScrollViewerWidth / 1920.0;
			Instance.SelfAdaptionViewboxHeight = Instance.ZoomScaleWidth * 952.0;
			if (Instance.SelfAdaptionViewboxHeight > Instance.SelfAdaptionScrollViewerHeight)
			{
				Instance.SelfAdaptionViewboxWidth = Instance.SelfAdaptionScrollViewerWidth - 20.0;
			}
			else
			{
				Instance.SelfAdaptionViewboxWidth = Instance.SelfAdaptionScrollViewerWidth;
			}
			Instance.ZoomScaleHeight = Instance.ZoomScaleWidth;
			break;
		case SelfAdaptionMode.SelfAdaptionHeight:
			Instance.SvHorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
			Instance.SvVerticalScrollBarVisibility = ScrollBarVisibility.Hidden;
			Instance.SelfAdaptionViewboxStretch = Stretch.Uniform;
			Instance.ZoomScaleHeight = Instance.SelfAdaptionScrollViewerHeight / 952.0;
			Instance.SelfAdaptionViewboxWidth = Instance.ZoomScaleHeight * 1920.0;
			if (Instance.SelfAdaptionViewboxWidth > Instance.SelfAdaptionScrollViewerWidth)
			{
				Instance.SelfAdaptionViewboxHeight = Instance.SelfAdaptionScrollViewerHeight - 20.0;
			}
			else
			{
				Instance.SelfAdaptionViewboxHeight = Instance.SelfAdaptionScrollViewerHeight;
			}
			Instance.ZoomScaleWidth = Instance.ZoomScaleHeight;
			break;
		}
	}

	private static void ChangeLoginSelfAdaptionMode()
	{
		Instance.LoginScrollViewerWidth = SystemParameters.PrimaryScreenWidth;
		Instance.LoginScrollViewerHeight = SystemParameters.PrimaryScreenHeight;
		switch (Instance.CurrentSelfAdaptionMode)
		{
		case SelfAdaptionMode.FitScreen:
			Instance.LoginViewboxHeight = Instance.LoginScrollViewerHeight;
			Instance.LoginViewboxWidth = Instance.LoginScrollViewerWidth;
			break;
		case SelfAdaptionMode.OriginalSize:
			Instance.LoginViewboxHeight = 1080.0;
			Instance.LoginViewboxWidth = 1920.0;
			break;
		case SelfAdaptionMode.SelfAdaptionWidth:
		{
			double zoomScaleWidth = Instance.LoginScrollViewerWidth / 1920.0;
			Instance.LoginViewboxHeight = zoomScaleWidth * 1080.0;
			if (Instance.LoginViewboxHeight > Instance.LoginScrollViewerHeight)
			{
				Instance.LoginViewboxWidth = Instance.LoginScrollViewerWidth - 20.0;
			}
			else
			{
				Instance.LoginViewboxWidth = Instance.LoginScrollViewerWidth;
			}
			break;
		}
		case SelfAdaptionMode.SelfAdaptionHeight:
		{
			double zoomScaleHeight = Instance.LoginScrollViewerHeight / 1080.0;
			Instance.LoginViewboxWidth = zoomScaleHeight * 1920.0;
			if (Instance.LoginViewboxWidth > Instance.LoginScrollViewerWidth)
			{
				Instance.LoginViewboxHeight = Instance.LoginScrollViewerHeight - 20.0;
			}
			else
			{
				Instance.LoginViewboxHeight = Instance.LoginScrollViewerHeight;
			}
			break;
		}
		}
	}

	public static WindowSizePosition GetWindowSizePosition(double width, double height)
	{
		double workWidth = SystemParameters.WorkArea.Width;
		double workHeight = SystemParameters.WorkArea.Height;
		double screenWidth = SystemParameters.PrimaryScreenWidth;
		double screenHeight = SystemParameters.PrimaryScreenHeight;
		double top;
		double left;
		if (Instance.CurrentSelfAdaptionMode == SelfAdaptionMode.OriginalSize && (width > screenWidth || height > screenHeight))
		{
			double zoom = ((!(width - screenWidth <= height - screenHeight)) ? (screenWidth / width) : (screenHeight / height));
			width = zoom * width;
			height = zoom * height;
			top = (screenHeight - height) / 2.0;
			left = (screenWidth - width) / 2.0;
		}
		else
		{
			width *= Instance.ZoomScaleWidth;
			height *= Instance.ZoomScaleHeight;
			top = (workHeight - height) / 2.0;
			left = (workWidth - width) / 2.0;
		}
		return new WindowSizePosition
		{
			Width = width,
			Height = height,
			Top = ((top < 0.0) ? 0.0 : top),
			Left = ((left < 0.0) ? 0.0 : left)
		};
	}
}
