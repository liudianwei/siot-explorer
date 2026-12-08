using System.Windows.Controls;
using System.Windows.Media;
using SYC.Common;

namespace SYC.SelfAdaption;

public class BoardSelfAdaptionHelper
{
	private SelfAdaptionMode _currentSelfAdaptionMode;

	private double _scrollViewerWidth = double.NaN;

	private double _scrollViewerHeight = double.NaN;

	private double _viewboxWidth = double.NaN;

	private double _viewboxHeight = double.NaN;

	private Stretch _viewboxStretch;

	private ScrollBarVisibility _svHorizontalScrollBarVisibility = ScrollBarVisibility.Hidden;

	private ScrollBarVisibility _svVerticalScrollBarVisibility = ScrollBarVisibility.Hidden;

	public double ViewOriginalWidth { get; set; }

	public double ViewOriginalHeight { get; set; }

	public SelfAdaptionMode CurrentSelfAdaptionMode
	{
		get
		{
			return _currentSelfAdaptionMode;
		}
		set
		{
			_currentSelfAdaptionMode = value;
			ChangeSelfAdaptionMode();
		}
	}

	public double BoardScrollViewerWidth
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
			}
		}
	}

	public double BoardScrollViewerHeight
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
			}
		}
	}

	public double BoardViewboxWidth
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
			}
		}
	}

	public double BoardViewboxHeight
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
			}
		}
	}

	public Stretch BoardViewboxStretch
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
			}
		}
	}

	public ScrollBarVisibility BoardHBarVisibility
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
			}
		}
	}

	public ScrollBarVisibility BoardVBarVisibility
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
			}
		}
	}

	public BoardSelfAdaptionHelper(SelfAdaptionMode mode, double screenWidth, double screenHeight, double viewOriginalWidth, double viewOriginalHeight)
	{
		BoardScrollViewerWidth = screenWidth;
		BoardScrollViewerHeight = screenHeight;
		ViewOriginalWidth = viewOriginalWidth;
		ViewOriginalHeight = viewOriginalHeight;
		CurrentSelfAdaptionMode = mode;
	}

	private void ChangeSelfAdaptionMode()
	{
		switch (CurrentSelfAdaptionMode)
		{
		case SelfAdaptionMode.FitScreen:
			BoardHBarVisibility = ScrollBarVisibility.Hidden;
			BoardVBarVisibility = ScrollBarVisibility.Hidden;
			BoardViewboxStretch = Stretch.Fill;
			BoardViewboxHeight = BoardScrollViewerHeight;
			BoardViewboxWidth = BoardScrollViewerWidth;
			break;
		case SelfAdaptionMode.OriginalSize:
			BoardHBarVisibility = ScrollBarVisibility.Auto;
			BoardVBarVisibility = ScrollBarVisibility.Auto;
			BoardViewboxStretch = Stretch.None;
			BoardViewboxHeight = ViewOriginalHeight;
			BoardViewboxWidth = ViewOriginalWidth;
			break;
		case SelfAdaptionMode.SelfAdaptionWidth:
		{
			BoardHBarVisibility = ScrollBarVisibility.Hidden;
			BoardVBarVisibility = ScrollBarVisibility.Auto;
			BoardViewboxStretch = Stretch.Uniform;
			double zoomScaleWidth = BoardScrollViewerWidth / ViewOriginalWidth;
			BoardViewboxHeight = zoomScaleWidth * ViewOriginalHeight;
			if (BoardViewboxHeight > BoardScrollViewerHeight)
			{
				BoardViewboxWidth = BoardScrollViewerWidth - 20.0;
			}
			else
			{
				BoardViewboxWidth = BoardScrollViewerWidth;
			}
			break;
		}
		case SelfAdaptionMode.SelfAdaptionHeight:
		{
			BoardHBarVisibility = ScrollBarVisibility.Auto;
			BoardVBarVisibility = ScrollBarVisibility.Hidden;
			BoardViewboxStretch = Stretch.Uniform;
			double zoomScaleHeight = BoardScrollViewerHeight / ViewOriginalHeight;
			BoardViewboxWidth = zoomScaleHeight * ViewOriginalWidth;
			if (BoardViewboxWidth > BoardScrollViewerWidth)
			{
				BoardViewboxHeight = BoardScrollViewerHeight - 20.0;
			}
			else
			{
				BoardViewboxHeight = BoardScrollViewerHeight;
			}
			break;
		}
		}
	}
}
