using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Chart.Model;
using Chart.Model.Datas.Filters;
using SCMSDataBase;
using SCMSExplorer.Development.Windows;
using SCMSExplorer.Pages.Puppages;
using SCMSExplorerData;
using SCMSExplorerData.ControlEntities;
using SYC.CustomMessageBox;
using SYC.DataSetHelper;
using SYC.HMIControlProperty;
using SYC.LogToFile;
using SYC.PopUpControls;
using SYCCustomControl;
using SYCUserControl;
using Stylet;
using WpfAnimatedGif;

namespace SCMSExplorer.Development;

public class EditorViewModel : Screen
{
	private TextBox NameTextBox;

	private Grid StyleEventSelectGrid;

	private Grid MainStackPanel;

	private StackPanel StyleStackPanel;

	private Grid LocationGrid;

	private Grid AngleGrid;

	private Grid CornerGrid;

	private Grid TextGrid;

	private Grid MultiTextGrid;

	private Grid FillGrid;

	private Grid BackgroundGrid;

	private Grid ShadowGrid;

	private Grid ItemBackgroundGrid;

	private Grid TankWallGrid;

	private Grid LineStrokeGrid;

	private Panel PresetShadowPanel;

	private Grid StrokeGrid;

	private Grid BorderGrid;

	private Grid OpacityGrid;

	private Grid MatrixGridGrid;

	private Grid AlignmentGrid;

	private Grid FontGrid;

	private Grid HeaderFontGrid;

	private Grid ImageGrid;

	private Grid MediaPlayerGrid;

	private Grid AnimationGrid;

	private StackPanel EventStackPanel;

	private DependencyProperty[] OuterShadowArray;

	private DependencyProperty[] InnerShadowArray;

	private DependencyProperty[] InnerShadowThicknessArray;

	private DependencyProperty[] InnerShadowAndInnerShadowThicknessArray;

	private int MultiContentControlAmount;

	private bool IsMultiContentControl;

	protected List<ContentControl> ContentControlList;

	protected List<UIElement> UIElementList;

	protected Dictionary<string, UIElement> UIElementDic;

	private ControlProperty CP;

	private ContentControl SelectContentControl;

	private bool IsSameTypeContentControl;

	private FrameworkElement SelectContentControlFrameworkElement;

	private FrameworkElement SelectFrameworkElement;

	private string m_chineseName;

	private string m_name;

	private double m_height;

	private double m_width;

	private double m_left;

	private double m_top;

	private string m_angle;

	private double m_coner;

	private string m_text;

	private Brush m_backgroundColor;

	private Brush m_itemBackgroundColor;

	private Brush m_lineStrokeColor;

	private Brush m_foregroundColor;

	private Brush m_headerForegroundColor;

	private Brush m_fillColor;

	private double m_opacity;

	private FontFamily m_fontFamily;

	private FontFamily m_headerFontFamily;

	private FontFamily SYCFontFamily;

	private string SYCFontFamilyName;

	private string SYCFontFamilySource;

	private FontFamily SYCFontFamilyBold;

	private string SYCFontFamilyNameBold;

	private string SYCFontFamilySourceBold;

	private bool m_isHorizontalLeftAlignment;

	private bool m_isHorizontalCenterAlignment;

	private bool m_isHorizontalRightAlignment;

	private bool m_isVerticalTopAlignment;

	private bool m_isVerticalCenterAlignment;

	private bool m_isVerticalBottomAlignment;

	private double m_fontSize;

	private double m_headerFontSize;

	private bool m_isBlod;

	private bool m_headerIsBlod;

	private bool m_hasTextDecorations;

	private bool m_headerHasTextDecorations;

	private double m_strokeThickness;

	public string OldAngle;

	private Brush m_strokeColor;

	private bool m_isSolidLine;

	private bool m_headerIsSolidLine;

	private double m_borderThickness;

	private Brush m_borderBrush;

	private double m_tankWall;

	private Brush m_tankWallFill;

	private bool m_IsAuthorityControl;

	private bool m_IsPopupKeyboard;

	private Visibility m_AuthorityControlVisibility;

	private Visibility m_keyboardControlVisibility;

	private const string OuterShadowCheckedImage = "pack://application:,,,/Image/AttributeImage/OuterShadowChecked.png";

	private const string OuterShadowUnCheckedImage = "pack://application:,,,/Image/AttributeImage/OuterShadowUnChecked.png";

	private const string InnerShadowCheckedImage = "pack://application:,,,/Image/AttributeImage/InnerShadowChecked.png";

	private const string InnerShadowUnCheckedImage = "pack://application:,,,/Image/AttributeImage/InnerShadowUnChecked.png";

	private string m_outerShadowStatusImage;

	private string m_innerShadowStatusImage;

	private DropShadowEffect m_outerShadow;

	private DropShadowEffect m_innerShadow;

	private double m_innerShadowThicknessValue;

	private Thickness m_innerShadowThickness;

	private TextBox VirtualTextBox;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private TreeView ESTreeView;

	private readonly Style ContextMenuStyle;

	private readonly Style ContextMenuItemStyle;

	private AssociateDateTimePickerItem dateTimePicker;

	private bool m_isInitProperty;

	private bool isOuterShadow;

	private readonly TimeSpan DoubleTime;

	private DateTime rootClickTime;

	private object rootSender;

	private DateTime childClickTime;

	private object childSender;

	private Button prevButton;

	public bool HasSelectElement
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("HasSelectElement");
			}
		}
	}

	public bool HasStroke
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("HasStroke");
			}
		}
	}

	public string LocationSizeText
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("LocationSizeText");
			}
		}
	}

	public string FillGridText
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("FillGridText");
			}
		}
	}

	public string ChineseName
	{
		get
		{
			return m_chineseName;
		}
		set
		{
			if (m_chineseName != value)
			{
				m_chineseName = value;
				OnPropertyChanged("ChineseName");
			}
		}
	}

	public string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			if (m_name != value)
			{
				m_name = value;
				OnPropertyChanged("Name");
			}
		}
	}

	public double Height
	{
		get
		{
			return m_height;
		}
		set
		{
			if (m_height != value)
			{
				double height = Math.Round(value, MidpointRounding.AwayFromZero);
				m_height = height;
				OnPropertyChanged("Height");
			}
		}
	}

	public double Width
	{
		get
		{
			return m_width;
		}
		set
		{
			if (m_width != value)
			{
				double width = Math.Round(value, MidpointRounding.AwayFromZero);
				m_width = width;
				OnPropertyChanged("Width");
			}
		}
	}

	public double Left
	{
		get
		{
			return m_left;
		}
		set
		{
			if (m_left != value)
			{
				double left = Math.Round(value, MidpointRounding.AwayFromZero);
				m_left = left;
				OnPropertyChanged("Left");
			}
		}
	}

	public double Top
	{
		get
		{
			return m_top;
		}
		set
		{
			if (m_top != value)
			{
				double top = Math.Round(value, MidpointRounding.AwayFromZero);
				m_top = top;
				OnPropertyChanged("Top");
			}
		}
	}

	public string Angle
	{
		get
		{
			return m_angle;
		}
		set
		{
			if (m_angle != value)
			{
				m_angle = value;
				OnPropertyChanged("Angle");
			}
		}
	}

	public double Corner
	{
		get
		{
			return m_coner;
		}
		set
		{
			if (m_coner != value)
			{
				m_coner = value;
				OnPropertyChanged("Corner");
			}
		}
	}

	public string Text
	{
		get
		{
			return m_text;
		}
		set
		{
			if (m_text != value)
			{
				m_text = value;
				OnPropertyChanged("Text");
			}
		}
	}

	public Brush BackgroundColor
	{
		get
		{
			return m_backgroundColor;
		}
		set
		{
			if (m_backgroundColor != value)
			{
				m_backgroundColor = value;
				OnPropertyChanged("BackgroundColor");
			}
		}
	}

	public Brush ItemBackgroundColor
	{
		get
		{
			return m_itemBackgroundColor;
		}
		set
		{
			if (m_itemBackgroundColor != value)
			{
				m_itemBackgroundColor = value;
				OnPropertyChanged("ItemBackgroundColor");
			}
		}
	}

	public Brush LineStrokeColor
	{
		get
		{
			return m_lineStrokeColor;
		}
		set
		{
			if (m_lineStrokeColor != value)
			{
				m_lineStrokeColor = value;
				OnPropertyChanged("LineStrokeColor");
			}
		}
	}

	public Brush ForegroundColor
	{
		get
		{
			return m_foregroundColor;
		}
		set
		{
			if (m_foregroundColor != value)
			{
				m_foregroundColor = value;
				OnPropertyChanged("ForegroundColor");
			}
		}
	}

	public Brush HeaderForegroundColor
	{
		get
		{
			return m_headerForegroundColor;
		}
		set
		{
			if (m_headerForegroundColor != value)
			{
				m_headerForegroundColor = value;
				OnPropertyChanged("HeaderForegroundColor");
			}
		}
	}

	public Brush FillColor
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

	public double Opacity
	{
		get
		{
			return m_opacity;
		}
		set
		{
			if (m_opacity != value)
			{
				m_opacity = value;
				OnPropertyChanged("Opacity");
			}
		}
	}

	public double AdjustmentValue
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("AdjustmentValue");
			}
		}
	}

	public double SpaceRowHeight
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("SpaceRowHeight");
			}
		}
	}

	public double SpaceColumnWidth
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("SpaceColumnWidth");
			}
		}
	}

	public FontFamily FontFamily
	{
		get
		{
			return m_fontFamily;
		}
		set
		{
			if (m_fontFamily != value)
			{
				m_fontFamily = value;
				OnPropertyChanged("FontFamily");
			}
		}
	}

	public FontFamily HeaderFontFamily
	{
		get
		{
			return m_headerFontFamily;
		}
		set
		{
			if (m_headerFontFamily != value)
			{
				m_headerFontFamily = value;
				OnPropertyChanged("HeaderFontFamily");
			}
		}
	}

	public bool IsHorizontalLeftAlignment
	{
		get
		{
			return m_isHorizontalLeftAlignment;
		}
		set
		{
			if (m_isHorizontalLeftAlignment != value)
			{
				m_isHorizontalLeftAlignment = value;
				OnPropertyChanged("IsHorizontalLeftAlignment");
				if (value)
				{
					IsHorizontalCenterAlignment = false;
					IsHorizontalRightAlignment = false;
				}
			}
		}
	}

	public bool IsHorizontalCenterAlignment
	{
		get
		{
			return m_isHorizontalCenterAlignment;
		}
		set
		{
			if (m_isHorizontalCenterAlignment != value)
			{
				m_isHorizontalCenterAlignment = value;
				OnPropertyChanged("IsHorizontalCenterAlignment");
				if (value)
				{
					IsHorizontalLeftAlignment = false;
					IsHorizontalRightAlignment = false;
				}
			}
		}
	}

	public bool IsHorizontalRightAlignment
	{
		get
		{
			return m_isHorizontalRightAlignment;
		}
		set
		{
			if (m_isHorizontalRightAlignment != value)
			{
				m_isHorizontalRightAlignment = value;
				OnPropertyChanged("IsHorizontalRightAlignment");
				if (value)
				{
					IsHorizontalLeftAlignment = false;
					IsHorizontalCenterAlignment = false;
				}
			}
		}
	}

	public bool IsVerticalTopAlignment
	{
		get
		{
			return m_isVerticalTopAlignment;
		}
		set
		{
			if (m_isVerticalTopAlignment != value)
			{
				m_isVerticalTopAlignment = value;
				OnPropertyChanged("IsVerticalTopAlignment");
				if (value)
				{
					IsVerticalCenterAlignment = false;
					IsVerticalBottomAlignment = false;
				}
			}
		}
	}

	public bool IsVerticalCenterAlignment
	{
		get
		{
			return m_isVerticalCenterAlignment;
		}
		set
		{
			if (m_isVerticalCenterAlignment != value)
			{
				m_isVerticalCenterAlignment = value;
				OnPropertyChanged("IsVerticalCenterAlignment");
				if (value)
				{
					IsVerticalTopAlignment = false;
					IsVerticalBottomAlignment = false;
				}
			}
		}
	}

	public bool IsVerticalBottomAlignment
	{
		get
		{
			return m_isVerticalBottomAlignment;
		}
		set
		{
			if (m_isVerticalBottomAlignment != value)
			{
				m_isVerticalBottomAlignment = value;
				OnPropertyChanged("IsVerticalBottomAlignment");
				if (value)
				{
					IsVerticalTopAlignment = false;
					IsVerticalCenterAlignment = false;
				}
			}
		}
	}

	public double FontSize
	{
		get
		{
			return m_fontSize;
		}
		set
		{
			if (m_fontSize != value)
			{
				m_fontSize = value;
				OnPropertyChanged("FontSize");
			}
		}
	}

	public double HeaderFontSize
	{
		get
		{
			return m_headerFontSize;
		}
		set
		{
			if (m_headerFontSize != value)
			{
				m_headerFontSize = value;
				OnPropertyChanged("HeaderFontSize");
			}
		}
	}

	public bool IsBlod
	{
		get
		{
			return m_isBlod;
		}
		set
		{
			if (m_isBlod != value)
			{
				m_isBlod = value;
				OnPropertyChanged("IsBlod");
				RefreshFontWeight();
			}
		}
	}

	public bool HeaderIsBlod
	{
		get
		{
			return m_headerIsBlod;
		}
		set
		{
			if (m_headerIsBlod != value)
			{
				m_headerIsBlod = value;
				OnPropertyChanged("HeaderIsBlod");
				RefreshHeaderFontWeight();
			}
		}
	}

	public bool HasTextDecorations
	{
		get
		{
			return m_hasTextDecorations;
		}
		set
		{
			if (m_hasTextDecorations != value)
			{
				m_hasTextDecorations = value;
				OnPropertyChanged("HasTextDecorations");
				RefreshUnderline();
			}
		}
	}

	public bool HeaderHasTextDecorations
	{
		get
		{
			return m_headerHasTextDecorations;
		}
		set
		{
			if (m_headerHasTextDecorations != value)
			{
				m_headerHasTextDecorations = value;
				OnPropertyChanged("HeaderHasTextDecorations");
				RefreshUnderline();
			}
		}
	}

	public double StrokeThickness
	{
		get
		{
			return m_strokeThickness;
		}
		set
		{
			if (m_strokeThickness != value)
			{
				m_strokeThickness = value;
				OnPropertyChanged("StrokeThickness");
			}
		}
	}

	public string StrokeName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("StrokeName");
			}
		}
	}

	public string FontColor
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("FontColor");
			}
		}
	}

	public bool HeightEnable
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("HeightEnable");
			}
		}
	}

	public string EnableBackGroundColor
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("EnableBackGroundColor");
			}
		}
	}

	public Brush StrokeColor
	{
		get
		{
			return m_strokeColor;
		}
		set
		{
			if (m_strokeColor != value)
			{
				m_strokeColor = value;
				OnPropertyChanged("StrokeColor");
			}
		}
	}

	public bool IsSolidLine
	{
		get
		{
			return m_isSolidLine;
		}
		set
		{
			if (m_isSolidLine != value)
			{
				m_isSolidLine = value;
				OnPropertyChanged("IsSolidLine");
				RefreshLineStyle();
			}
		}
	}

	public bool HeaderIsSolidLine
	{
		get
		{
			return m_headerIsSolidLine;
		}
		set
		{
			if (m_headerIsSolidLine != value)
			{
				m_headerIsSolidLine = value;
				OnPropertyChanged("HeaderIsSolidLine");
				RefreshHeaderLineStyle();
			}
		}
	}

	public double BorderThickness
	{
		get
		{
			return m_borderThickness;
		}
		set
		{
			if (m_borderThickness != value)
			{
				m_borderThickness = value;
				OnPropertyChanged("BorderThickness");
			}
		}
	}

	public Brush BorderBrush
	{
		get
		{
			return m_borderBrush;
		}
		set
		{
			if (m_borderBrush != value)
			{
				m_borderBrush = value;
				OnPropertyChanged("BorderBrush");
			}
		}
	}

	public double TankWall
	{
		get
		{
			return m_tankWall;
		}
		set
		{
			if (m_tankWall != value)
			{
				m_tankWall = value;
				OnPropertyChanged("TankWall");
			}
		}
	}

	public Brush TankWallFill
	{
		get
		{
			return m_tankWallFill;
		}
		set
		{
			if (m_tankWallFill != value)
			{
				m_tankWallFill = value;
				OnPropertyChanged("TankWallFill");
			}
		}
	}

	public bool IsAuthorityControl
	{
		get
		{
			return m_IsAuthorityControl;
		}
		set
		{
			if (m_IsAuthorityControl != value)
			{
				m_IsAuthorityControl = value;
				OnPropertyChanged("IsAuthorityControl");
			}
		}
	}

	public bool IsPopupKeyboard
	{
		get
		{
			return m_IsPopupKeyboard;
		}
		set
		{
			if (m_IsPopupKeyboard != value)
			{
				m_IsPopupKeyboard = value;
				OnPropertyChanged("IsPopupKeyboard");
			}
		}
	}

	public Visibility AuthorityControlVisibility
	{
		get
		{
			return m_AuthorityControlVisibility;
		}
		set
		{
			if (m_AuthorityControlVisibility != value)
			{
				m_AuthorityControlVisibility = value;
				OnPropertyChanged("AuthorityControlVisibility");
			}
		}
	}

	public Visibility KeyboardControlVisibility
	{
		get
		{
			return m_keyboardControlVisibility;
		}
		set
		{
			if (m_keyboardControlVisibility != value)
			{
				m_keyboardControlVisibility = value;
				OnPropertyChanged("KeyboardControlVisibility");
			}
		}
	}

	public Visibility EventVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("EventVisibility");
			}
		}
	}

	public string OuterShadowStatusImage
	{
		get
		{
			return m_outerShadowStatusImage;
		}
		set
		{
			if (m_outerShadowStatusImage != value)
			{
				m_outerShadowStatusImage = value;
				OnPropertyChanged("OuterShadowStatusImage");
			}
		}
	}

	public string InnerShadowStatusImage
	{
		get
		{
			return m_innerShadowStatusImage;
		}
		set
		{
			if (m_innerShadowStatusImage != value)
			{
				m_innerShadowStatusImage = value;
				OnPropertyChanged("InnerShadowStatusImage");
			}
		}
	}

	public DropShadowEffect OuterShadow
	{
		get
		{
			return m_outerShadow;
		}
		set
		{
			if (m_outerShadow != value)
			{
				m_outerShadow = value;
				OnPropertyChanged("OuterShadow");
			}
		}
	}

	public DropShadowEffect InnerShadow
	{
		get
		{
			return m_innerShadow;
		}
		set
		{
			if (m_innerShadow != value)
			{
				m_innerShadow = value;
				OnPropertyChanged("InnerShadow");
			}
		}
	}

	public double InnerShadowThicknessValue
	{
		get
		{
			return m_innerShadowThicknessValue;
		}
		set
		{
			if (m_innerShadowThicknessValue != value)
			{
				m_innerShadowThicknessValue = value;
				OnPropertyChanged("InnerShadowThickness");
				OnPropertyChanged("InnerShadowThicknessValue");
			}
		}
	}

	public Thickness InnerShadowThickness
	{
		get
		{
			return new Thickness((int)(m_innerShadowThickness.Left * InnerShadowThicknessValue), (int)(m_innerShadowThickness.Top * InnerShadowThicknessValue), (int)(m_innerShadowThickness.Right * InnerShadowThicknessValue), (int)(m_innerShadowThickness.Bottom * InnerShadowThicknessValue));
		}
		set
		{
			if (!(m_innerShadowThickness == value))
			{
				m_innerShadowThickness = new Thickness((value.Left > 0.0) ? 1 : 0, (value.Top > 0.0) ? 1 : 0, (value.Right > 0.0) ? 1 : 0, (value.Bottom > 0.0) ? 1 : 0);
				OnPropertyChanged("InnerShadowThickness");
				EditorViewModel editorViewModel = this;
				double innerShadowThicknessValue;
				if (value.Left > 0.0)
				{
					innerShadowThicknessValue = value.Left;
				}
				else if (value.Top > 0.0)
				{
					innerShadowThicknessValue = value.Top;
				}
				else
				{
					innerShadowThicknessValue = ((value.Right > 0.0) ? value.Right : value.Bottom);
				}
				editorViewModel.InnerShadowThicknessValue = innerShadowThicknessValue;
			}
		}
	}

	public bool IsOuterShadowChecked
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsOuterShadowChecked");
			}
		}
	}

	public bool IsInnerShadowChecked
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsInnerShadowChecked");
			}
		}
	}

	public bool IsPresetShadowPopupOpen
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsPresetShadowPopupOpen");
			}
		}
	}

	public bool IsShadowPopupStaysOpen
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsShadowPopupStaysOpen");
			}
		}
	}

	public bool UnderlineImageButtonEnable
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("UnderlineImageButtonEnable");
			}
		}
	}

	public bool HeaderUnderlineImageButtonEnable
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("HeaderUnderlineImageButtonEnable");
			}
		}
	}

	public bool ForegroundColorButtonEnable
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("ForegroundColorButtonEnable");
			}
		}
	}

	public bool HeaderForegroundColorButtonEnable
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("HeaderForegroundColorButtonEnable");
			}
		}
	}

	public ObservableCollection<ImageInfo> ImageList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ImageList");
			}
		}
	}

	public ImageInfo SelectImage
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectImage");
			}
		}
	}

	public ObservableCollection<MediaInfo> MediaList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("MediaList");
			}
		}
	}

	public MediaInfo SelectMedia
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectMedia");
			}
		}
	}

	public ObservableCollection<KeyValueItem> AnimationList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("AnimationList");
			}
		}
	}

	public ObservableCollection<KeyValueItem> EventList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("EventList");
			}
		}
	}

	public List<MyFontFamily> FontFamilyList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("FontFamilyList");
			}
		}
	}

	public ImageSource UnderlineImage
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("UnderlineImage");
			}
		}
	}

	public ImageSource HeaderUnderlineImage
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("HeaderUnderlineImage");
			}
		}
	}

	public ImageSource BlodImage
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("BlodImage");
			}
		}
	}

	public ImageSource HeaderBlodImage
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("HeaderBlodImage");
			}
		}
	}

	public ImageSource LineStyleImage
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("LineStyleImage");
			}
		}
	}

	public ImageSource HeaderLineStyleImage
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("HeaderLineStyleImage");
			}
		}
	}

	public bool HasFocus
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("HasFocus");
			}
		}
	}

	public ObservableCollection<ESTreeItem> ESTreeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ESTreeList");
			}
		}
	}

	public ESTreeItem CurrentESTreeItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentESTreeItem");
			}
		}
	}

	public ObservableCollection<string> DTPInitialTimeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DTPInitialTimeList");
			}
		}
	}

	public string ComboboxRangeText
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ComboboxRangeText");
			}
		}
	}

	public string ComboboxSelectText
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ComboboxSelectText");
			}
		}
	}

	public ObservableCollection<string> TIMatchTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TIMatchTypeList");
			}
		}
	}

	public string TIMatchTypeItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TIMatchTypeItem");
			}
		}
	}

	public string TIHitText
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TIHitText");
			}
		}
	}

	public Visibility DateTimePickerVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("DateTimePickerVisibility");
			}
		}
	}

	public Visibility ComboBoxVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("ComboBoxVisibility");
			}
		}
	}

	public Visibility NumericalVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("NumericalVisibility");
			}
		}
	}

	public bool FlowPipeRotateIsHorizontalAlignment
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("FlowPipeRotateIsHorizontalAlignment");
			}
		}
	}

	public Visibility FlowPipeRotateSwapVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("FlowPipeRotateSwapVisibility");
			}
		}
	}

	public Visibility FlowPipeStyleVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("FlowPipeStyleVisibility");
			}
		}
	}

	public Visibility TextImportVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("TextImportVisibility");
			}
		}
	}

	public AssociateDateTimePickerItem DateTimePicker
	{
		get
		{
			return dateTimePicker;
		}
		set
		{
			if (!object.Equals(dateTimePicker, value))
			{
				if (dateTimePicker != null)
				{
					dateTimePicker.PropertyChanged -= DateTimePicker_PropertyChanged;
				}
				value?.FlushDate();
				SetAndNotify(ref dateTimePicker, value, "DateTimePicker");
				if (value != null)
				{
					dateTimePicker.PropertyChanged += DateTimePicker_PropertyChanged;
				}
				OnPropertyChanged("DateTimePicker");
			}
		}
	}

	private void DateTimePicker_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (SelectContentControl != null && DateTimePicker != null)
		{
			UIElement uIElement = (SelectContentControl.Content as Grid).Children[0];
			if (uIElement is AssociateDateTimePicker)
			{
				((AssociateDateTimePicker)uIElement).SelectedDateTime = GstAssociateTime(DateTimePicker.InitialTime, DateTimePicker.BeforeTimeSecond, DateTimePicker.BeforeTimeMinute, DateTimePicker.BeforeTimeHour, DateTimePicker.BeforeTimeDay, DateTimePicker.BeforeTimeMonth, DateTimePicker.BeforeTimeYear);
			}
		}
	}

	public EditorViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator)
	{
		HasSelectElement = true;
		HasStroke = true;
		OuterShadowArray = new DependencyProperty[14]
		{
			BaseButton.OuterShadowProperty,
			BaseButton.OuterShadowProperty,
			BaseButton.OuterShadowProperty,
			BaseSwitch.OuterShadowProperty,
			BaseButton.OuterShadowProperty,
			DataTextBlock.OuterShadowProperty,
			DataTextBox.OuterShadowProperty,
			RWTextBox.OuterShadowProperty,
			CommonLamp.OuterShadowProperty,
			EllipseLamp.OuterShadowProperty,
			SolidRectangle.OuterShadowProperty,
			SolidEllipse.OuterShadowProperty,
			AssociateNumerical.OuterShadowProperty,
			FlowPipe.OuterShadowProperty
		};
		InnerShadowArray = new DependencyProperty[14]
		{
			BaseButton.InnerShadowProperty,
			BaseButton.InnerShadowProperty,
			BaseButton.InnerShadowProperty,
			BaseSwitch.InnerShadowProperty,
			BaseButton.InnerShadowProperty,
			DataTextBlock.InnerShadowProperty,
			DataTextBox.InnerShadowProperty,
			RWTextBox.InnerShadowProperty,
			CommonLamp.InnerShadowProperty,
			EllipseLamp.InnerShadowProperty,
			SolidRectangle.InnerShadowProperty,
			SolidEllipse.InnerShadowProperty,
			AssociateNumerical.InnerShadowProperty,
			FlowPipe.InnerShadowProperty
		};
		InnerShadowThicknessArray = new DependencyProperty[13]
		{
			BaseButton.InnerShadowThicknessProperty,
			BaseButton.InnerShadowThicknessProperty,
			BaseButton.InnerShadowThicknessProperty,
			BaseSwitch.InnerShadowThicknessProperty,
			BaseButton.InnerShadowThicknessProperty,
			DataTextBlock.InnerShadowThicknessProperty,
			DataTextBox.InnerShadowThicknessProperty,
			CommonLamp.InnerShadowThicknessProperty,
			EllipseLamp.InnerShadowThicknessProperty,
			SolidRectangle.InnerShadowThicknessProperty,
			SolidEllipse.InnerShadowThicknessProperty,
			AssociateNumerical.InnerShadowThicknessProperty,
			FlowPipe.InnerShadowThicknessProperty
		};
		InnerShadowAndInnerShadowThicknessArray = new DependencyProperty[26]
		{
			BaseButton.InnerShadowProperty,
			BaseButton.InnerShadowProperty,
			BaseButton.InnerShadowProperty,
			BaseSwitch.InnerShadowProperty,
			BaseButton.InnerShadowProperty,
			DataTextBlock.InnerShadowProperty,
			DataTextBox.InnerShadowProperty,
			CommonLamp.InnerShadowProperty,
			EllipseLamp.InnerShadowProperty,
			SolidRectangle.InnerShadowProperty,
			SolidEllipse.InnerShadowProperty,
			AssociateNumerical.InnerShadowProperty,
			FlowPipe.InnerShadowProperty,
			BaseButton.InnerShadowThicknessProperty,
			BaseButton.InnerShadowThicknessProperty,
			BaseButton.InnerShadowThicknessProperty,
			BaseSwitch.InnerShadowThicknessProperty,
			BaseButton.InnerShadowThicknessProperty,
			DataTextBlock.InnerShadowThicknessProperty,
			DataTextBox.InnerShadowThicknessProperty,
			CommonLamp.InnerShadowThicknessProperty,
			EllipseLamp.InnerShadowThicknessProperty,
			SolidRectangle.InnerShadowThicknessProperty,
			SolidEllipse.InnerShadowThicknessProperty,
			AssociateNumerical.InnerShadowThicknessProperty,
			FlowPipe.InnerShadowThicknessProperty
		};
		ContentControlList = new List<ContentControl>();
		UIElementList = new List<UIElement>();
		UIElementDic = new Dictionary<string, UIElement>();
		IsSameTypeContentControl = true;
		FillGridText = "填充";
		AdjustmentValue = 1.0;
		SYCFontFamily = new FontFamily(new Uri("pack://application:,,,/"), "./Resources/#思源黑体 CN Normal");
		SYCFontFamilyName = "思源黑体";
		SYCFontFamilySource = "pack://application;,,,/Resources/#思源黑体 CN Normal";
		SYCFontFamilyBold = new FontFamily(new Uri("pack://application:,,,/"), "./Resources/#思源黑体 CN Bold");
		SYCFontFamilyNameBold = "思源黑体加粗";
		SYCFontFamilySourceBold = "pack://application;,,,/Resources/#思源黑体 CN Bold";
		StrokeName = "边框";
		FontColor = "#EEEEEE";
		HeightEnable = true;
		EnableBackGroundColor = "#434343";
		OldAngle = "0";
		m_AuthorityControlVisibility = Visibility.Collapsed;
		m_keyboardControlVisibility = Visibility.Collapsed;
		m_outerShadowStatusImage = "pack://application:,,,/Image/AttributeImage/OuterShadowUnChecked.png";
		m_innerShadowStatusImage = "pack://application:,,,/Image/AttributeImage/InnerShadowUnChecked.png";
		ImageList = new ObservableCollection<ImageInfo>();
		MediaList = new ObservableCollection<MediaInfo>();
		FontFamilyList = new List<MyFontFamily>();
		ESTreeList = new ObservableCollection<ESTreeItem>();
		ContextMenuStyle = (Style)Application.Current.Resources["BlackContextMenuStyle"];
		ContextMenuItemStyle = (Style)Application.Current.Resources["BlackContextMenuItemStyle"];
		DTPInitialTimeList = new ObservableCollection<string> { "当前时刻", "当前小时", "当前日期", "当前周", "当前月份", "当前季度", "当前年份" };
		TIMatchTypeList = new ObservableCollection<string> { "模糊匹配", "精确匹配" };
		TIMatchTypeItem = "模糊匹配";
		TIHitText = "请输入关键字查询";
		DateTimePickerVisibility = Visibility.Collapsed;
		ComboBoxVisibility = Visibility.Collapsed;
		NumericalVisibility = Visibility.Collapsed;
		FlowPipeRotateIsHorizontalAlignment = true;
		FlowPipeRotateSwapVisibility = Visibility.Collapsed;
		FlowPipeStyleVisibility = Visibility.Collapsed;
		TextImportVisibility = Visibility.Collapsed;
		DoubleTime = TimeSpan.FromMilliseconds(500.0);
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		InitFontFamily();
		RefreshImageList();
	}

	private string GstAssociateTime(string argType, string argBeforeTimeSecond, string argBeforeTimeMinute, string argBeforeTimeHour, string argBeforeTimeDay, string argBeforeTimeMonth, string argBeforeTimeYear)
	{
		string s = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
		switch (argType)
		{
		case "当前时刻":
			s = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
			break;
		case "当前小时":
			s = DateTime.Now.ToString("yyyy-MM-dd HH:00:00");
			break;
		case "当前日期":
			s = DateTime.Now.ToString("yyyy-MM-dd 00:00:00");
			break;
		case "当前周":
			s = DateTime.Now.AddDays(1 - Convert.ToInt32(DateTime.Now.DayOfWeek.ToString("d"))).ToString("yyyy-MM-dd 00:00:00");
			break;
		case "当前月份":
			s = DateTime.Now.ToString("yyyy-MM-01 00:00:00");
			break;
		case "当前季度":
			s = DateTime.Now.AddMonths(-((DateTime.Now.Month - 1) % 3)).AddDays(1 - DateTime.Now.Day).ToString("yyyy-MM-dd 00:00:00");
			break;
		case "当前年份":
			s = DateTime.Now.ToString("yyyy-01-01 00:00:00");
			break;
		}
		int beforeTime = GetBeforeTime(argBeforeTimeSecond);
		int beforeTime2 = GetBeforeTime(argBeforeTimeMinute);
		int beforeTime3 = GetBeforeTime(argBeforeTimeHour);
		int beforeTime4 = GetBeforeTime(argBeforeTimeDay);
		int beforeTime5 = GetBeforeTime(argBeforeTimeMonth);
		int beforeTime6 = GetBeforeTime(argBeforeTimeYear);
		return DateTime.Parse(s).AddSeconds(-beforeTime).AddMinutes(-beforeTime2)
			.AddHours(-beforeTime3)
			.AddDays(-beforeTime4)
			.AddMonths(-beforeTime5)
			.AddYears(-beforeTime6)
			.ToString("yyyy-MM-dd HH:mm:ss");
	}

	private int GetBeforeTime(string argBeforeTime)
	{
		if (int.TryParse(argBeforeTime, out var result))
		{
			return result;
		}
		return 0;
	}

	public void ShowStyleStackPanel()
	{
		StyleStackPanel.Visibility = Visibility.Visible;
		EventStackPanel.Visibility = Visibility.Collapsed;
	}

	public void ShowEventStackPanel()
	{
		StyleStackPanel.Visibility = Visibility.Collapsed;
		EventStackPanel.Visibility = Visibility.Visible;
		if (SelectFrameworkElement != null)
		{
			InitESTreeList_Canvas();
		}
		else
		{
			InitESTreeList();
		}
	}

	public void RefreshEventList()
	{
		EventVisibility = Visibility.Visible;
		AuthorityControlVisibility = Visibility.Collapsed;
		KeyboardControlVisibility = Visibility.Collapsed;
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (SelectFrameworkElement != null && SelectFrameworkElement is Canvas)
		{
			InitESTreeList_Canvas();
			AuthorityControlVisibility = Visibility.Collapsed;
			KeyboardControlVisibility = Visibility.Collapsed;
		}
		else if (MultiContentControlAmount == 1)
		{
			InitESTreeList();
			Grid grid = SelectContentControl.Content as Grid;
			FrameworkElement content = (FrameworkElement)grid.Children[0];
			if (content != null)
			{
				AuthorityControlClass authorityControlClass = currentDesignerViewModel.AuthorityControlList.SingleOrDefault((AuthorityControlClass l) => l.ElementName == content.Name);
				if (authorityControlClass != null)
				{
					IsAuthorityControl = authorityControlClass.IsAuthorityControl;
				}
				else
				{
					IsAuthorityControl = false;
				}
				KeyboardControl keyboardControl = currentDesignerViewModel.KeyboardControlList.SingleOrDefault((KeyboardControl l) => l.ElementName == content.Name);
				if (keyboardControl != null)
				{
					IsPopupKeyboard = keyboardControl.IsPopupKeyboard;
				}
				else
				{
					IsPopupKeyboard = false;
				}
			}
			AuthorityControlVisibility = Visibility.Visible;
		}
		else if (MultiContentControlAmount > 1)
		{
			EventVisibility = Visibility.Collapsed;
			AuthorityControlVisibility = Visibility.Visible;
			bool isAuthorityControl = true;
			foreach (ContentControl contentControl in ContentControlList)
			{
				Grid grid2 = contentControl.Content as Grid;
				FrameworkElement content2 = (FrameworkElement)grid2.Children[0];
				if (content2 != null)
				{
					AuthorityControlClass authorityControlClass2 = currentDesignerViewModel.AuthorityControlList.SingleOrDefault((AuthorityControlClass l) => l.ElementName == content2.Name);
					if (authorityControlClass2 == null)
					{
						isAuthorityControl = false;
						break;
					}
					if (authorityControlClass2 != null && !authorityControlClass2.IsAuthorityControl)
					{
						isAuthorityControl = false;
						break;
					}
				}
			}
			IsAuthorityControl = isAuthorityControl;
		}
		if (!CheckKeyboardControlVisibility())
		{
			return;
		}
		IsPopupKeyboard = true;
		foreach (ContentControl contentControl2 in ContentControlList)
		{
			if (!(contentControl2.Content is Grid grid3))
			{
				continue;
			}
			FrameworkElement ele = (FrameworkElement)grid3.Children[0];
			if (ele != null)
			{
				KeyboardControl keyboardControl2 = currentDesignerViewModel.KeyboardControlList.SingleOrDefault((KeyboardControl l) => l.ElementName == ele.Name);
				if (keyboardControl2 == null)
				{
					IsPopupKeyboard = false;
					break;
				}
				if (!keyboardControl2.IsPopupKeyboard)
				{
					IsPopupKeyboard = false;
					break;
				}
			}
		}
		KeyboardControlVisibility = Visibility.Visible;
	}

	private bool CheckKeyboardControlVisibility()
	{
		if (ContentControlList.Count == 0)
		{
			return false;
		}
		bool result = true;
		foreach (ContentControl contentControl in ContentControlList)
		{
			if (contentControl == null)
			{
				continue;
			}
			object content = contentControl.Content;
			if (content == null)
			{
				continue;
			}
			Grid grid = (Grid)content;
			if (grid != null)
			{
				FrameworkElement frameworkElement = (FrameworkElement)grid.Children[0];
				if (!(frameworkElement is DataTextBox) && !(frameworkElement is RWTextBox))
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}

	public void RefreshControlProperty()
	{
		IsSameTypeContentControl = true;
		try
		{
			if (ContentControlList != null && ContentControlList.Count > 1 && ContentControlList.Select((ContentControl l) => l.Tag.ToString()).Distinct().Count() > 1)
			{
				IsSameTypeContentControl = false;
			}
		}
		catch
		{
		}
		Dictionary<string, DependencyObject> dictionary = new Dictionary<string, DependencyObject>();
		Dictionary<string, DependencyObject> dictionary2 = new Dictionary<string, DependencyObject>();
		foreach (ContentControl contentControl in ContentControlList)
		{
			if (contentControl == null)
			{
				continue;
			}
			object content = contentControl.Content;
			if (content != null)
			{
				Grid grid = (Grid)content;
				if (grid != null)
				{
					FrameworkElement frameworkElement = (FrameworkElement)grid.Children[0];
					string name = frameworkElement.Name;
					dictionary[name] = frameworkElement;
					dictionary2[name] = contentControl;
					UIElementList.Add(frameworkElement);
					UIElementDic[name] = frameworkElement;
				}
			}
		}
		CP = new ControlProperty(dictionary, dictionary2, argIsNeedCheckDependencyPropertyEnable: true, argIsDevelopment: true);
	}

	public void HideEditor()
	{
		IsMultiContentControl = false;
		ContentControlList.Clear();
		UIElementList.Clear();
		UIElementDic.Clear();
		MultiContentControlAmount = 0;
		SelectContentControl = null;
		SelectFrameworkElement = null;
		LoadSelectFrameworkElement();
		if (MainStackPanel != null)
		{
			MainStackPanel.Visibility = Visibility.Hidden;
		}
	}

	public void RefreshEditFrameworkElement(FrameworkElement argFrameworkElement)
	{
		IsMultiContentControl = false;
		ContentControlList.Clear();
		UIElementList.Clear();
		UIElementDic.Clear();
		MultiContentControlAmount = 0;
		SelectContentControl = null;
		SelectFrameworkElement = argFrameworkElement;
		LoadSelectFrameworkElement();
		RefreshEventList();
		RefreshAssociateVisibility();
		RefreshAssociateAttributes();
	}

	public void RefreshEditContentControl(ContentControl argContentControl)
	{
		SelectFrameworkElement = null;
		IsMultiContentControl = false;
		ContentControlList.Clear();
		UIElementList.Clear();
		UIElementDic.Clear();
		MultiContentControlAmount = 0;
		SelectContentControl = argContentControl;
		if (SelectContentControl != null)
		{
			MultiContentControlAmount = 1;
			ContentControlList.Add(SelectContentControl);
		}
		RefreshControlProperty();
		LoadSelectContentControl();
		RefreshEventList();
		RefreshAssociateVisibility();
		RefreshAssociateAttributes();
	}

	public void RefreshEditContentControl(List<ContentControl> argList)
	{
		SelectFrameworkElement = null;
		IsMultiContentControl = false;
		ContentControlList.Clear();
		if (argList != null)
		{
			ContentControlList.AddRange(argList);
		}
		MultiContentControlAmount = 0;
		SelectContentControl = null;
		if (ContentControlList != null)
		{
			MultiContentControlAmount = ContentControlList.Count;
			if (MultiContentControlAmount > 1)
			{
				IsMultiContentControl = true;
			}
			SelectContentControl = ContentControlList.FirstOrDefault();
		}
		RefreshControlProperty();
		LoadSelectContentControl();
		RefreshEventList();
		RefreshAssociateVisibility();
		RefreshAssociateAttributes();
	}

	public void RefreshImageList()
	{
		if (DevelopmentViewModel.CurrentDesignerViewModel != null)
		{
			List<ImageInfo> imageList = DevelopmentViewModel.CurrentDesignerViewModel.ImageList;
			ImageList = new ObservableCollection<ImageInfo>(imageList);
		}
	}

	public void RefreshMediaList()
	{
		if (DevelopmentViewModel.CurrentDesignerViewModel != null)
		{
			List<MediaInfo> mediaList = DevelopmentViewModel.CurrentDesignerViewModel.MediaList;
			MediaList = new ObservableCollection<MediaInfo>(mediaList);
		}
	}

	public void InitFontFamily()
	{
		try
		{
			FontFamilyList.Clear();
			FontFamilyList.Add(new MyFontFamily
			{
				Name = SYCFontFamilyName,
				FontFamily = SYCFontFamily
			});
			FontFamilyList.Add(new MyFontFamily
			{
				Name = SYCFontFamilyNameBold,
				FontFamily = SYCFontFamilyBold
			});
			foreach (FontFamily systemFontFamily in Fonts.SystemFontFamilies)
			{
				LanguageSpecificStringDictionary familyNames = systemFontFamily.FamilyNames;
				if (familyNames.ContainsKey(XmlLanguage.GetLanguage("zh-cn")))
				{
					string value = null;
					if (familyNames.TryGetValue(XmlLanguage.GetLanguage("zh-cn"), out value) && value != SYCFontFamilyName && value != SYCFontFamilyNameBold)
					{
						FontFamilyList.Add(new MyFontFamily
						{
							Name = value,
							FontFamily = systemFontFamily
						});
					}
				}
				else
				{
					string value2 = null;
					if (familyNames.TryGetValue(XmlLanguage.GetLanguage("en-us"), out value2) && value2 != SYCFontFamilyName && value2 != SYCFontFamilyNameBold)
					{
						FontFamilyList.Add(new MyFontFamily
						{
							Name = value2,
							FontFamily = systemFontFamily
						});
					}
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("InitFontFamily()方法初始化字体发生异常", exception);
		}
	}

	public void VirtualTextBox_Loaded(object sender, RoutedEventArgs e)
	{
		VirtualTextBox = sender as TextBox;
	}

	public void NameTextBox_Loaded(object sender, RoutedEventArgs e)
	{
		NameTextBox = sender as TextBox;
	}

	public void StyleEventSelectGrid_Loaded(object sender, RoutedEventArgs e)
	{
		StyleEventSelectGrid = sender as Grid;
	}

	public void MainStackPanel_Loaded(object sender, RoutedEventArgs e)
	{
		MainStackPanel = sender as Grid;
		MainStackPanel.Visibility = Visibility.Hidden;
	}

	public void StyleStackPanel_Loaded(object sender, RoutedEventArgs e)
	{
		StyleStackPanel = sender as StackPanel;
		StyleStackPanel.Visibility = Visibility.Visible;
	}

	public void EventStackPanel_Loaded(object sender, RoutedEventArgs e)
	{
		EventStackPanel = sender as StackPanel;
		EventStackPanel.Visibility = Visibility.Collapsed;
	}

	public void LocationGrid_Loaded(object sender, RoutedEventArgs e)
	{
		LocationGrid = sender as Grid;
	}

	public void AngleGrid_Loaded(object sender, RoutedEventArgs e)
	{
		AngleGrid = sender as Grid;
	}

	public void CornerGrid_Loaded(object sender, RoutedEventArgs e)
	{
		CornerGrid = sender as Grid;
	}

	public void TextGrid_Loaded(object sender, RoutedEventArgs e)
	{
		TextGrid = sender as Grid;
	}

	public void MultiTextGrid_Loaded(object sender, RoutedEventArgs e)
	{
		MultiTextGrid = sender as Grid;
	}

	public void FillGrid_Loaded(object sender, RoutedEventArgs e)
	{
		FillGrid = sender as Grid;
	}

	public void BackgroundGrid_Loaded(object sender, RoutedEventArgs e)
	{
		BackgroundGrid = sender as Grid;
	}

	public void ItemBackgroundGrid_Loaded(object sender, RoutedEventArgs e)
	{
		ItemBackgroundGrid = sender as Grid;
	}

	public void TankWallGrid_Loaded(object sender, RoutedEventArgs e)
	{
		TankWallGrid = sender as Grid;
	}

	public void LineStrokeGrid_Loaded(object sender, RoutedEventArgs e)
	{
		LineStrokeGrid = sender as Grid;
	}

	public void ShadowGrid_Loaded(object sender, RoutedEventArgs e)
	{
		ShadowGrid = sender as Grid;
	}

	public void ShadowParmSlider_Loaded(object sender, RoutedEventArgs e)
	{
		Slider slider = sender as Slider;
		switch (slider.Name)
		{
		case "sliderOuterShadowDepth":
			slider.AddHandler(UIElement.PreviewMouseDownEvent, new RoutedEventHandler(SetOuterShadowDepth), handledEventsToo: true);
			break;
		case "sliderOuterShadowBlurRadius":
			slider.AddHandler(UIElement.PreviewMouseDownEvent, new RoutedEventHandler(SetOuterShadowBlurRadius), handledEventsToo: true);
			break;
		case "sliderOuterShadowDirection":
			slider.AddHandler(UIElement.PreviewMouseDownEvent, new RoutedEventHandler(SetOuterShadowDirection), handledEventsToo: true);
			break;
		case "sliderOuterShadowOpacity":
			slider.AddHandler(UIElement.PreviewMouseDownEvent, new RoutedEventHandler(SetOuterShadowOpacity), handledEventsToo: true);
			break;
		case "sliderInnerShadowBlurRadius":
			slider.AddHandler(UIElement.PreviewMouseDownEvent, new RoutedEventHandler(SetInnerShadowBlurRadius), handledEventsToo: true);
			break;
		case "sliderInnerShadowThicknessValue":
			slider.AddHandler(UIElement.PreviewMouseDownEvent, new RoutedEventHandler(SetInnerShadowThickness), handledEventsToo: true);
			break;
		case "sliderInnerShadowOpacity":
			slider.AddHandler(UIElement.PreviewMouseDownEvent, new RoutedEventHandler(SetInnerShadowOpacity), handledEventsToo: true);
			break;
		}
	}

	public void PresetShadowPanel_Loaded(object sender, RoutedEventArgs e)
	{
		PresetShadowPanel = sender as Panel;
	}

	public void StrokeGrid_Loaded(object sender, RoutedEventArgs e)
	{
		StrokeGrid = sender as Grid;
	}

	public void BorderGrid_Loaded(object sender, RoutedEventArgs e)
	{
		BorderGrid = sender as Grid;
	}

	public void OpacityGrid_Loaded(object sender, RoutedEventArgs e)
	{
		OpacityGrid = sender as Grid;
	}

	public void MatrixGridGrid_Loaded(object sender, RoutedEventArgs e)
	{
		MatrixGridGrid = sender as Grid;
	}

	public void AlignmentGrid_Loaded(object sender, RoutedEventArgs e)
	{
		AlignmentGrid = sender as Grid;
	}

	public void FontGrid_Loaded(object sender, RoutedEventArgs e)
	{
		FontGrid = sender as Grid;
	}

	public void HeaderFontGrid_Loaded(object sender, RoutedEventArgs e)
	{
		HeaderFontGrid = sender as Grid;
	}

	public void ImageGrid_Loaded(object sender, RoutedEventArgs e)
	{
		ImageGrid = sender as Grid;
	}

	public void MediaPlayerGrid_Loaded(object sender, RoutedEventArgs e)
	{
		MediaPlayerGrid = sender as Grid;
	}

	public void AnimationGrid_Loaded(object sender, RoutedEventArgs e)
	{
		AnimationGrid = sender as Grid;
	}

	public void TextBox_GotFocus(object sender, RoutedEventArgs e)
	{
		if (SelectFrameworkElement != null || SelectContentControl != null)
		{
			HasFocus = true;
		}
	}

	public void MainGrid_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			VirtualTextBox.Focus();
			e.Handled = true;
		}
	}

	public void SaveChange()
	{
		if (VirtualTextBox != null)
		{
			VirtualTextBox.Focus();
		}
	}

	public void ResetVisibilityAndEnable()
	{
		StyleEventSelectGrid.Visibility = Visibility.Visible;
		NameTextBox.Visibility = Visibility.Visible;
		LocationGrid.Visibility = Visibility.Collapsed;
		AngleGrid.Visibility = Visibility.Visible;
		CornerGrid.Visibility = Visibility.Collapsed;
		TextGrid.Visibility = Visibility.Collapsed;
		MultiTextGrid.Visibility = Visibility.Collapsed;
		FillGrid.Visibility = Visibility.Collapsed;
		BackgroundGrid.Visibility = Visibility.Collapsed;
		ItemBackgroundGrid.Visibility = Visibility.Collapsed;
		TankWallGrid.Visibility = Visibility.Collapsed;
		LineStrokeGrid.Visibility = Visibility.Collapsed;
		ShadowGrid.Visibility = Visibility.Collapsed;
		StrokeGrid.Visibility = Visibility.Collapsed;
		BorderGrid.Visibility = Visibility.Collapsed;
		OpacityGrid.Visibility = Visibility.Collapsed;
		MatrixGridGrid.Visibility = Visibility.Collapsed;
		AlignmentGrid.Visibility = Visibility.Collapsed;
		FontGrid.Visibility = Visibility.Collapsed;
		HeaderFontGrid.Visibility = Visibility.Collapsed;
		ImageGrid.Visibility = Visibility.Collapsed;
		MediaPlayerGrid.Visibility = Visibility.Collapsed;
		AnimationGrid.Visibility = Visibility.Collapsed;
		UnderlineImageButtonEnable = false;
		HeaderUnderlineImageButtonEnable = false;
		ForegroundColorButtonEnable = false;
		IsOuterShadowChecked = false;
		IsInnerShadowChecked = false;
		IsShadowPopupStaysOpen = false;
		FlowPipeStyleVisibility = Visibility.Collapsed;
		FlowPipeRotateSwapVisibility = Visibility.Collapsed;
	}

	public void LoadSelectFrameworkElement()
	{
		ResetVisibilityAndEnable();
		if (SelectFrameworkElement != null)
		{
			MainStackPanel.Visibility = Visibility.Visible;
			LocationSizeText = "尺寸";
			if (SelectFrameworkElement is Canvas)
			{
				Canvas canvas = SelectFrameworkElement as Canvas;
				Width = canvas.Width;
				Height = canvas.Height;
				Name = canvas.Name;
				ChineseName = "画布";
				BackgroundGrid.Visibility = Visibility.Visible;
				BackgroundColor = canvas.Background;
			}
			FontColor = "#EEEEEE";
			HeightEnable = true;
			EnableBackGroundColor = "#434343";
			AngleGrid.Visibility = Visibility.Collapsed;
		}
		else
		{
			MainStackPanel.Visibility = Visibility.Hidden;
		}
	}

	public void LoadSelectContentControl()
	{
		ResetVisibilityAndEnable();
		if (SelectContentControl != null)
		{
			m_isInitProperty = true;
			MainStackPanel.Visibility = Visibility.Visible;
			LocationSizeText = "位置，尺寸";
			Width = SelectContentControl.Width;
			if (SelectContentControl.Tag.ToString() != "Line")
			{
				Height = SelectContentControl.Height;
			}
			else
			{
				Height = StrokeThickness;
			}
			if (!IsMultiContentControl)
			{
				LocationGrid.Visibility = Visibility.Visible;
				Left = Canvas.GetLeft(SelectContentControl);
				Top = Canvas.GetTop(SelectContentControl);
			}
			else
			{
				LocationSizeText = "尺寸";
				LocationGrid.Visibility = Visibility.Collapsed;
			}
			FrameworkElement frameworkElement = (SelectContentControlFrameworkElement = (FrameworkElement)(SelectContentControl.Content as Grid).Children[0]);
			if (CP.CheckDependencyPropertyEnable("Opacity"))
			{
				OpacityGrid.Visibility = Visibility.Visible;
				Opacity = frameworkElement.Opacity * 100.0;
			}
			string argKey = frameworkElement.GetType().Name.ToLower();
			string name = frameworkElement.Name;
			if (!IsMultiContentControl)
			{
				Name = name;
				ChineseName = ToolBoxViewModel.GetToolBoxName(argKey);
			}
			else if (IsSameTypeContentControl)
			{
				ChineseName = ToolBoxViewModel.GetToolBoxName(argKey) + "(" + MultiContentControlAmount + ")";
				NameTextBox.Visibility = Visibility.Collapsed;
			}
			else
			{
				ChineseName = "控件(" + MultiContentControlAmount + ")";
				NameTextBox.Visibility = Visibility.Collapsed;
			}
			if (frameworkElement is Tank)
			{
				FillGridText = "背景";
			}
			else if (frameworkElement is FlowPipe)
			{
				FillGridText = "管道颜色";
			}
			else
			{
				FillGridText = "填充";
			}
			if (CP.CheckDependencyPropertyEnable("Text"))
			{
				TextGrid.Visibility = Visibility.Visible;
				object property = CP.GetProperty(name, "Text");
				if (property != null)
				{
					Text = property.ToString();
				}
				else
				{
					Text = "";
				}
			}
			if (!IsMultiContentControl && frameworkElement is StaticText)
			{
				AlignmentGrid.Visibility = Visibility.Visible;
				StaticText staticText = frameworkElement as StaticText;
				if (staticText.HorizontalContentAlignment == HorizontalAlignment.Left)
				{
					IsHorizontalLeftAlignment = true;
				}
				else if (staticText.HorizontalContentAlignment == HorizontalAlignment.Center)
				{
					IsHorizontalCenterAlignment = true;
				}
				else if (staticText.HorizontalContentAlignment == HorizontalAlignment.Right)
				{
					IsHorizontalRightAlignment = true;
				}
				if (staticText.VerticalContentAlignment == VerticalAlignment.Top)
				{
					IsVerticalTopAlignment = true;
				}
				else if (staticText.VerticalContentAlignment == VerticalAlignment.Center)
				{
					IsVerticalCenterAlignment = true;
				}
				else if (staticText.VerticalContentAlignment == VerticalAlignment.Bottom)
				{
					IsVerticalBottomAlignment = true;
				}
			}
			if (CP.CheckDependencyPropertyEnable("Foreground"))
			{
				FontGrid.Visibility = Visibility.Visible;
				ForegroundColorButtonEnable = true;
				object property2 = CP.GetProperty(name, "Foreground");
				if (property2 != null)
				{
					ForegroundColor = (Brush)property2;
				}
				else
				{
					ForegroundColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#000000"));
				}
			}
			if (CP.CheckDependencyPropertyEnable("HeaderForeground"))
			{
				HeaderFontGrid.Visibility = Visibility.Visible;
				HeaderForegroundColorButtonEnable = true;
				object property3 = CP.GetProperty(name, "HeaderForeground");
				if (property3 != null)
				{
					HeaderForegroundColor = (Brush)property3;
				}
				else
				{
					HeaderForegroundColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#000000"));
				}
			}
			if (CP.CheckDependencyPropertyEnable("Fill"))
			{
				FillGrid.Visibility = Visibility.Visible;
				object property4 = CP.GetProperty(name, "Fill");
				if (property4 != null)
				{
					FillColor = (Brush)property4;
				}
				else
				{
					FillColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ffffff"));
				}
			}
			if (CP.CheckDependencyPropertyEnable("Background"))
			{
				BackgroundGrid.Visibility = Visibility.Visible;
				object property5 = CP.GetProperty(name, "Background");
				if (property5 != null)
				{
					BackgroundColor = (((Brush)property5 == null) ? Brushes.Transparent : ((Brush)property5));
				}
				else
				{
					BackgroundColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ffffff"));
				}
			}
			if (CP.CheckDependencyPropertyEnable("ItemBackground"))
			{
				ItemBackgroundGrid.Visibility = Visibility.Visible;
				object property6 = CP.GetProperty(name, "ItemBackground");
				if (property6 != null)
				{
					ItemBackgroundColor = (((Brush)property6 == null) ? Brushes.Transparent : ((Brush)property6));
				}
				else
				{
					ItemBackgroundColor = Brushes.White;
				}
			}
			if (CP.CheckDependencyPropertyEnable("TankWall"))
			{
				TankWallGrid.Visibility = Visibility.Visible;
				object property7 = CP.GetProperty(name, "TankWall");
				if (property7 != null)
				{
					TankWall = (double)property7;
				}
				else
				{
					TankWall = 0.0;
				}
				object property8 = CP.GetProperty(name, "TankWallFill");
				if (property8 != null)
				{
					TankWallFill = (((Brush)property8 == null) ? Brushes.Transparent : ((Brush)property8));
				}
				else
				{
					TankWallFill = Brushes.White;
				}
			}
			if (CP.CheckDependencyPropertyEnable("FlowPipeRotateSwap"))
			{
				FlowPipeRotateIsHorizontalAlignment = true;
				foreach (ContentControl contentControl in ContentControlList)
				{
					_ = contentControl;
					if (SelectContentControl.RenderTransform is RotateTransform { Angle: >0.0 })
					{
						FlowPipeRotateIsHorizontalAlignment = false;
						break;
					}
				}
				FlowPipeRotateSwapVisibility = Visibility.Visible;
			}
			if (CP.CheckDependencyPropertyEnable("FlowPipeStyle"))
			{
				FlowPipeStyleVisibility = Visibility.Visible;
			}
			if (CP.CheckDependencyPropertyEnable("LineStroke"))
			{
				LineStrokeGrid.Visibility = Visibility.Visible;
				object property9 = CP.GetProperty(name, "LineStroke");
				if (property9 != null)
				{
					LineStrokeColor = (((Brush)property9 == null) ? Brushes.Transparent : ((Brush)property9));
				}
				else
				{
					LineStrokeColor = Brushes.White;
				}
			}
			if (CP.CheckDependencyPropertyEnable("BorderThickness"))
			{
				BorderGrid.Visibility = Visibility.Visible;
				object property10 = CP.GetProperty(name, "BorderThickness");
				if (property10 != null)
				{
					BorderThickness = ((Thickness)property10).Left;
				}
				else
				{
					BorderThickness = 0.0;
				}
			}
			if (CP.CheckDependencyPropertyEnable("BorderBrush"))
			{
				BorderGrid.Visibility = Visibility.Visible;
				object property11 = CP.GetProperty(name, "BorderBrush");
				if (property11 != null)
				{
					BorderBrush = (Brush)property11;
				}
				else
				{
					BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#000000"));
				}
			}
			if (CP.CheckDependencyPropertyEnable("StrokeThickness"))
			{
				StrokeGrid.Visibility = Visibility.Visible;
				object property12 = CP.GetProperty(name, "StrokeThickness");
				if (property12 != null)
				{
					if (property12 is Thickness)
					{
						StrokeThickness = ((Thickness)property12).Left;
					}
					else
					{
						StrokeThickness = (double)property12;
					}
				}
				else
				{
					StrokeThickness = 1.0;
				}
			}
			if (CP.CheckDependencyPropertyEnable("Stroke"))
			{
				StrokeGrid.Visibility = Visibility.Visible;
				object property13 = CP.GetProperty(name, "Stroke");
				if (property13 != null)
				{
					StrokeColor = (Brush)property13;
				}
				else
				{
					StrokeColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#000000"));
				}
			}
			if (CP.CheckDependencyPropertyEnable("IsSolidLine"))
			{
				StrokeGrid.Visibility = Visibility.Visible;
				object property14 = CP.GetProperty(name, "IsSolidLine");
				if (property14 != null)
				{
					IsSolidLine = ((DoubleCollection)property14).Count == 0;
				}
				else
				{
					IsSolidLine = true;
				}
			}
			if (CP.CheckDependencyPropertyEnable("IsBlod"))
			{
				FontGrid.Visibility = Visibility.Visible;
				object property15 = CP.GetProperty(name, "IsBlod");
				if (property15 != null)
				{
					IsBlod = (((FontWeight)property15 == FontWeights.Bold) ? true : false);
				}
				else
				{
					IsBlod = false;
				}
			}
			if (CP.CheckDependencyPropertyEnable("HeaderIsBlod"))
			{
				HeaderFontGrid.Visibility = Visibility.Visible;
				object property16 = CP.GetProperty(name, "HeaderIsBlod");
				if (property16 != null)
				{
					HeaderIsBlod = (((FontWeight)property16 == FontWeights.Bold) ? true : false);
				}
				else
				{
					HeaderIsBlod = false;
				}
			}
			if (CP.CheckDependencyPropertyEnable("CornerRadius"))
			{
				CornerGrid.Visibility = Visibility.Visible;
				object property17 = CP.GetProperty(name, "CornerRadius");
				if (property17 != null)
				{
					Corner = ((CornerRadius)property17).TopLeft;
				}
				else
				{
					Corner = 0.0;
				}
			}
			if (CP.CheckDependencyPropertyEnable("FontFamily"))
			{
				FontGrid.Visibility = Visibility.Visible;
				object property18 = CP.GetProperty(name, "FontFamily");
				if (property18 != null)
				{
					FontFamily = (FontFamily)property18;
				}
				else
				{
					FontFamily = SYCFontFamily;
				}
				SetFontFamilySource();
			}
			if (CP.CheckDependencyPropertyEnable("HeaderFontFamily"))
			{
				HeaderFontGrid.Visibility = Visibility.Visible;
				object property19 = CP.GetProperty(name, "HeaderFontFamily");
				if (property19 != null)
				{
					HeaderFontFamily = (FontFamily)property19;
				}
				else
				{
					HeaderFontFamily = SYCFontFamily;
				}
				SetHeaderFontFamilySource();
			}
			if (CP.CheckDependencyPropertyEnable("TextDecorations"))
			{
				FontGrid.Visibility = Visibility.Visible;
				UnderlineImageButtonEnable = true;
				HasTextDecorations = false;
				object property20 = CP.GetProperty(name, "TextDecorations");
				if (property20 != null && property20 is TextDecorationCollection { Count: >0 } textDecorationCollection)
				{
					HasTextDecorations = (textDecorationCollection[0].Location.Equals(TextDecorations.Underline[0].Location) ? true : false);
				}
			}
			if (CP.CheckDependencyPropertyEnable("HeaderTextDecorations"))
			{
				HeaderFontGrid.Visibility = Visibility.Visible;
				HeaderUnderlineImageButtonEnable = true;
				HeaderHasTextDecorations = false;
				object property21 = CP.GetProperty(name, "HeaderTextDecorations");
				if (property21 != null && property21 is TextDecorationCollection { Count: >0 } textDecorationCollection2)
				{
					HeaderHasTextDecorations = (textDecorationCollection2[0].Location.Equals(TextDecorations.Underline[0].Location) ? true : false);
				}
			}
			if (CP.CheckDependencyPropertyEnable("FontSize"))
			{
				FontGrid.Visibility = Visibility.Visible;
				object property22 = CP.GetProperty(name, "FontSize");
				if (property22 != null)
				{
					FontSize = (double)property22;
				}
				else
				{
					FontSize = 14.0;
				}
			}
			if (CP.CheckDependencyPropertyEnable("HeaderFontSize"))
			{
				HeaderFontGrid.Visibility = Visibility.Visible;
				object property23 = CP.GetProperty(name, "HeaderFontSize");
				if (property23 != null)
				{
					HeaderFontSize = (double)property23;
				}
				else
				{
					HeaderFontSize = 14.0;
				}
			}
			if (!CP.HasDependencyProperty("Media") && CP.CheckDependencyPropertyEnable("Source"))
			{
				ImageGrid.Visibility = Visibility.Visible;
				object property24 = CP.GetProperty(name, "Tag");
				string iamgename = ((property24 != null) ? ((string)property24) : "");
				RefreshImageList();
				if (ImageList != null)
				{
					SelectImage = ImageList.SingleOrDefault((ImageInfo l) => l.ImageName == iamgename);
				}
				else
				{
					SelectImage = null;
				}
			}
			if (CP.CheckDependencyPropertyEnable("Media"))
			{
				MediaPlayerGrid.Visibility = Visibility.Visible;
				object property25 = CP.GetProperty(name, "Tag");
				string medianame = ((property25 != null) ? ((string)property25) : "");
				RefreshMediaList();
				if (MediaList != null)
				{
					SelectMedia = MediaList.SingleOrDefault((MediaInfo l) => l.MediaName == medianame);
				}
				else
				{
					SelectMedia = null;
				}
			}
			if (CP.CheckDependencyPropertyEnable("OuterShadow"))
			{
				ShadowGrid.Visibility = Visibility.Visible;
				object property26 = CP.GetProperty(name, "OuterShadow");
				if (property26 != null)
				{
					OuterShadow = ((DropShadowEffect)property26).Clone();
					OuterShadowStatusImage = "pack://application:,,,/Image/AttributeImage/OuterShadowChecked.png";
				}
				else
				{
					OuterShadow = new DropShadowEffect();
					OuterShadow.ShadowDepth = 0.0;
					OuterShadow.BlurRadius = 0.0;
					OuterShadow.Direction = 0.0;
					OuterShadowStatusImage = "pack://application:,,,/Image/AttributeImage/OuterShadowUnChecked.png";
				}
			}
			if (CP.CheckDependencyPropertyEnable("InnerShadow"))
			{
				ShadowGrid.Visibility = Visibility.Visible;
				object property27 = CP.GetProperty(name, "InnerShadow");
				if (property27 != null)
				{
					InnerShadow = ((DropShadowEffect)property27).Clone();
					InnerShadowStatusImage = "pack://application:,,,/Image/AttributeImage/InnerShadowChecked.png";
				}
				else
				{
					InnerShadow = new DropShadowEffect();
					InnerShadow.BlurRadius = 0.0;
					InnerShadow.ShadowDepth = 0.0;
					InnerShadowStatusImage = "pack://application:,,,/Image/AttributeImage/InnerShadowUnChecked.png";
				}
			}
			if (CP.CheckDependencyPropertyEnable("InnerShadowThickness"))
			{
				object property28 = CP.GetProperty(name, "InnerShadowThickness");
				if (property28 != null && !property28.Equals(new Thickness(0.0)))
				{
					InnerShadowThickness = (Thickness)property28;
				}
				else
				{
					InnerShadowThickness = new Thickness(15.0);
				}
			}
			if (CP.CheckDependencyPropertyEnable("AdjustmentValue"))
			{
				MatrixGridGrid.Visibility = Visibility.Visible;
				object property29 = CP.GetProperty(name, "AdjustmentValue");
				if (property29 != null)
				{
					AdjustmentValue = (double)property29;
				}
				else
				{
					AdjustmentValue = 1.0;
				}
				property29 = CP.GetProperty(name, "SpaceRowHeight");
				if (property29 != null)
				{
					SpaceRowHeight = (double)property29;
				}
				else
				{
					SpaceRowHeight = 0.0;
				}
				property29 = CP.GetProperty(name, "SpaceColumnWidth");
				if (property29 != null)
				{
					SpaceColumnWidth = (double)property29;
				}
				else
				{
					SpaceColumnWidth = 0.0;
				}
			}
			bool flag = false;
			bool flag2 = true;
			foreach (KeyValuePair<string, UIElement> item in UIElementDic)
			{
				if (item.Value is Line)
				{
					flag = true;
				}
				else
				{
					flag2 = false;
				}
			}
			if (flag2)
			{
				AngleGrid.Visibility = Visibility.Visible;
				StrokeName = "线宽";
				FontColor = "#838383";
				HeightEnable = false;
				EnableBackGroundColor = "#474747";
			}
			else if (flag)
			{
				AngleGrid.Visibility = Visibility.Visible;
				StrokeName = "边框";
				FontColor = "#838383";
				HeightEnable = false;
				EnableBackGroundColor = "#474747";
			}
			else
			{
				StrokeName = "边框";
				FontColor = "#EEEEEE";
				HeightEnable = true;
				EnableBackGroundColor = "#434343";
			}
			Angle = "0";
			Transform renderTransform = SelectContentControl.RenderTransform;
			PropertyInfo[] properties = renderTransform.GetType().GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (propertyInfo.Name == "Angle")
				{
					if ((double)propertyInfo.GetValue(renderTransform) < 0.0)
					{
						Angle = ((double)propertyInfo.GetValue(renderTransform) + 360.0).ToString();
					}
					else
					{
						Angle = propertyInfo.GetValue(renderTransform).ToString();
					}
				}
			}
			if (Angle == "0")
			{
				RotateTransform renderTransform2 = new RotateTransform();
				SelectContentControl.RenderTransform = renderTransform2;
				OldAngle = Angle;
			}
			m_isInitProperty = false;
		}
		else
		{
			MainStackPanel.Visibility = Visibility.Hidden;
		}
	}

	public void Load()
	{
		ResetVisibilityAndEnable();
		if (SelectFrameworkElement != null)
		{
			LoadSelectFrameworkElement();
		}
		else if (SelectContentControl != null)
		{
			LoadSelectContentControl();
		}
	}

	public void SetFontFamilySource()
	{
		if (FontFamily.Source == SYCFontFamilySource)
		{
			FontFamily = SYCFontFamily;
		}
		if (FontFamily.Source.ToString().Contains("思源黑体") && IsBlod)
		{
			FontFamily = SYCFontFamilyBold;
		}
	}

	public void SetHeaderFontFamilySource()
	{
		if (HeaderFontFamily.Source == SYCFontFamilySource)
		{
			HeaderFontFamily = SYCFontFamily;
		}
		if (HeaderFontFamily.Source.ToString().Contains("思源黑体") && IsBlod)
		{
			HeaderFontFamily = SYCFontFamilyBold;
		}
	}

	public void PositiveRotate()
	{
	}

	public void NegativeRotate()
	{
		foreach (ContentControl contentControl in ContentControlList)
		{
			if (contentControl.Tag.ToString() != "Line")
			{
				RotateTransform rotateTransform = new RotateTransform();
				rotateTransform.Angle = 0.0;
				rotateTransform.CenterX = 0.0;
				rotateTransform.CenterY = 0.0;
				contentControl.RenderTransform = rotateTransform;
			}
			else
			{
				RotateTransform rotateTransform2 = new RotateTransform();
				rotateTransform2.Angle = 0.0;
				rotateTransform2.CenterX = (0.0 - contentControl.Width) / 2.0;
				rotateTransform2.CenterY = 0.0;
				contentControl.RenderTransform = rotateTransform2;
			}
		}
		Angle = "0";
		OldAngle = "0";
	}

	public void SetHorizontalLeftAlignment()
	{
		IsHorizontalLeftAlignment = true;
		if (SelectContentControlFrameworkElement != null)
		{
			DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Control.HorizontalContentAlignmentProperty };
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(SelectContentControlFrameworkElement, argDependencyProperty));
			SelectContentControlFrameworkElement.SetValue(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Left);
			DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
		}
	}

	public void SetHorizontalCenterAlignment()
	{
		IsHorizontalCenterAlignment = true;
		if (SelectContentControlFrameworkElement != null)
		{
			DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Control.HorizontalContentAlignmentProperty };
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(SelectContentControlFrameworkElement, argDependencyProperty));
			SelectContentControlFrameworkElement.SetValue(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Center);
			DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
		}
	}

	public void SetHorizontalRightAlignment()
	{
		IsHorizontalRightAlignment = true;
		if (SelectContentControlFrameworkElement != null)
		{
			DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Control.HorizontalContentAlignmentProperty };
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(SelectContentControlFrameworkElement, argDependencyProperty));
			SelectContentControlFrameworkElement.SetValue(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Right);
			DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
		}
	}

	public void SetVerticalTopAlignment()
	{
		IsVerticalTopAlignment = true;
		if (SelectContentControlFrameworkElement != null)
		{
			DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Control.VerticalContentAlignmentProperty };
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(SelectContentControlFrameworkElement, argDependencyProperty));
			SelectContentControlFrameworkElement.SetValue(Control.VerticalContentAlignmentProperty, VerticalAlignment.Top);
			DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
		}
	}

	public void SetVerticalCenterAlignment()
	{
		IsVerticalCenterAlignment = true;
		if (SelectContentControlFrameworkElement != null)
		{
			DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Control.VerticalContentAlignmentProperty };
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(SelectContentControlFrameworkElement, argDependencyProperty));
			SelectContentControlFrameworkElement.SetValue(Control.VerticalContentAlignmentProperty, VerticalAlignment.Center);
			DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
		}
	}

	public void SetVerticalBottomAlignment()
	{
		IsVerticalBottomAlignment = true;
		if (SelectContentControlFrameworkElement != null)
		{
			DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Control.VerticalContentAlignmentProperty };
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(SelectContentControlFrameworkElement, argDependencyProperty));
			SelectContentControlFrameworkElement.SetValue(Control.VerticalContentAlignmentProperty, VerticalAlignment.Bottom);
			DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
		}
	}

	public void RefreshFontWeight()
	{
		if (IsBlod)
		{
			BlodImage = new BitmapImage(new Uri("/Image/AttributeImage/Thickening.png", UriKind.Relative));
		}
		else
		{
			BlodImage = null;
		}
	}

	public void RefreshHeaderFontWeight()
	{
		if (IsBlod)
		{
			HeaderBlodImage = new BitmapImage(new Uri("/Image/AttributeImage/Thickening.png", UriKind.Relative));
		}
		else
		{
			HeaderBlodImage = null;
		}
	}

	public void RefreshUnderline()
	{
		if (HasTextDecorations)
		{
			UnderlineImage = new BitmapImage(new Uri("/Image/AttributeImage/Underline.png", UriKind.Relative));
		}
		else
		{
			UnderlineImage = null;
		}
	}

	public void RefreshHeaderUnderline()
	{
		if (HeaderHasTextDecorations)
		{
			HeaderUnderlineImage = new BitmapImage(new Uri("/Image/AttributeImage/Underline.png", UriKind.Relative));
		}
		else
		{
			HeaderUnderlineImage = null;
		}
	}

	public void RefreshLineStyle()
	{
		if (IsSolidLine)
		{
			LineStyleImage = null;
		}
		else
		{
			LineStyleImage = new BitmapImage(new Uri("/Image/AttributeImage/NoBorder.png", UriKind.Relative));
		}
	}

	public void RefreshHeaderLineStyle()
	{
		if (HeaderIsSolidLine)
		{
			HeaderLineStyleImage = null;
		}
		else
		{
			HeaderLineStyleImage = new BitmapImage(new Uri("/Image/AttributeImage/NoBorder.png", UriKind.Relative));
		}
	}

	public void AnimationTrigger(object sender, RoutedEventArgs e)
	{
		_ = (sender as Button).DataContext;
	}

	public void EventScriptTrigger(object sender, RoutedEventArgs e)
	{
		if ((sender as Button).DataContext is KeyValueItem { Key: var key } keyValueItem)
		{
			if (key == "InitView" || key == "ExitView")
			{
				EventScriptProgramViewModel viewModel = new EventScriptProgramViewModel(WindowManager, ViewManager, EventAggregator, Name, keyValueItem.Key, keyValueItem.Value);
				WindowManager.ShowDialog(viewModel);
			}
			else
			{
				EventScriptMultiProgramViewModel viewModel2 = new EventScriptMultiProgramViewModel(WindowManager, ViewManager, EventAggregator, Name, keyValueItem.Key, keyValueItem.Value);
				WindowManager.ShowDialog(viewModel2);
			}
		}
	}

	public void SetName()
	{
		HasFocus = false;
		if (SelectFrameworkElement != null)
		{
			DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { FrameworkElement.NameProperty };
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(SelectFrameworkElement, argDependencyProperty));
			DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
			SetNameValue(SelectFrameworkElement);
		}
		else if (SelectContentControlFrameworkElement != null)
		{
			DependencyProperty[] argDependencyProperty2 = new DependencyProperty[1] { FrameworkElement.NameProperty };
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(SelectContentControlFrameworkElement, argDependencyProperty2));
			DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
			SetNameValue(SelectContentControlFrameworkElement);
		}
	}

	public bool SetNameValue(FrameworkElement argFrameworkElement)
	{
		if (argFrameworkElement != null)
		{
			string name = argFrameworkElement.Name;
			if (DevelopmentViewModel.CurrentDesignerViewModel.ChangeFrameworkElementName(name, Name))
			{
				argFrameworkElement.SetValue(FrameworkElement.NameProperty, Name);
				return true;
			}
		}
		return false;
	}

	public void SetLeft()
	{
		if (SelectContentControl != null)
		{
			HasFocus = false;
			if (Canvas.GetLeft(SelectContentControl) != Left)
			{
				DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Canvas.LeftProperty };
				DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(SelectContentControl, argDependencyProperty));
				SelectContentControl.SetValue(Canvas.LeftProperty, Left);
				DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
				DevelopmentViewModel.CurrentDesignerViewModel.UpdateAndAddElementLocationList(SelectContentControl);
			}
		}
	}

	public void SetTop()
	{
		if (SelectContentControl != null)
		{
			HasFocus = false;
			if (Canvas.GetTop(SelectContentControl) != Top)
			{
				DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Canvas.TopProperty };
				DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(SelectContentControl, argDependencyProperty));
				SelectContentControl.SetValue(Canvas.TopProperty, Top);
				DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
				DevelopmentViewModel.CurrentDesignerViewModel.UpdateAndAddElementLocationList(SelectContentControl);
			}
		}
	}

	public void SetHeight()
	{
		if (SelectFrameworkElement != null)
		{
			HasFocus = false;
			if (SelectFrameworkElement.Height != Height)
			{
				DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { FrameworkElement.HeightProperty };
				DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(SelectFrameworkElement, argDependencyProperty));
				SelectFrameworkElement.SetValue(FrameworkElement.HeightProperty, Height);
				DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
			}
		}
		else
		{
			if (MultiContentControlAmount <= 0)
			{
				return;
			}
			HasFocus = false;
			if (DevelopmentViewModel.CurrentDesignerViewModel != null && DevelopmentViewModel.CurrentDesignerViewModel.CurrentCanvas != null)
			{
				foreach (ContentControl contentControl in ContentControlList)
				{
					_ = contentControl.Name;
					Canvas.GetTop(contentControl);
					if (Height < 1.0)
					{
						SYCMessageBox.Show($"设置值必须大于等于1！");
						Load();
						return;
					}
				}
			}
			DependencyProperty[] argDependencyProperty2 = new DependencyProperty[2]
			{
				FrameworkElement.HeightProperty,
				ContentControl.ContentProperty
			};
			List<UIElement> els = ((IEnumerable<ContentControl>)ContentControlList).Select((Func<ContentControl, UIElement>)((ContentControl a) => a)).ToList();
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(els, argDependencyProperty2));
			DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
			foreach (ContentControl contentControl2 in ContentControlList)
			{
				contentControl2.SetValue(FrameworkElement.HeightProperty, Height);
				if (contentControl2.Content is Grid grid)
				{
					UIElement uIElement = grid.Children[0];
					if (uIElement is Line)
					{
						Line obj = uIElement as Line;
						double y = (obj.Y2 = contentControl2.Height / 2.0);
						obj.Y1 = y;
					}
				}
			}
			DevelopmentViewModel.CurrentDesignerViewModel.RefreshSelectAllRectangle();
		}
	}

	public void SetWidth()
	{
		if (SelectFrameworkElement != null)
		{
			HasFocus = false;
			if (SelectFrameworkElement.Width != Width)
			{
				DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { FrameworkElement.WidthProperty };
				DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(SelectFrameworkElement, argDependencyProperty));
				SelectFrameworkElement.SetValue(FrameworkElement.WidthProperty, Width);
				DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
			}
		}
		else if (MultiContentControlAmount > 0)
		{
			HasFocus = false;
			if (DevelopmentViewModel.CurrentDesignerViewModel != null && DevelopmentViewModel.CurrentDesignerViewModel.CurrentCanvas != null)
			{
				foreach (ContentControl contentControl in ContentControlList)
				{
					_ = contentControl.Name;
					Canvas.GetLeft(contentControl);
					if (Width < 1.0)
					{
						SYCMessageBox.Show($"设置值必须大于等于1！");
						Load();
						return;
					}
				}
			}
			DependencyProperty[] argDependencyProperty2 = new DependencyProperty[2]
			{
				FrameworkElement.WidthProperty,
				ContentControl.ContentProperty
			};
			List<UIElement> els = ((IEnumerable<ContentControl>)ContentControlList).Select((Func<ContentControl, UIElement>)((ContentControl a) => a)).ToList();
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(els, argDependencyProperty2));
			DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
			foreach (ContentControl contentControl2 in ContentControlList)
			{
				contentControl2.SetValue(FrameworkElement.WidthProperty, Width);
				if (contentControl2.Tag.ToString() == "Line")
				{
					(contentControl2.RenderTransform as RotateTransform).CenterX = (0.0 - contentControl2.Width) / 2.0;
				}
				if (contentControl2.Content is Grid grid)
				{
					UIElement uIElement = grid.Children[0];
					if (uIElement is Line)
					{
						(uIElement as Line).X2 = contentControl2.Width;
					}
					else if (uIElement is FlowPipe)
					{
						(uIElement as FlowPipe).LineLength = contentControl2.Width;
					}
				}
			}
		}
		DevelopmentViewModel.CurrentDesignerViewModel.RefreshSelectAllRectangle();
	}

	public void SetText()
	{
		HasFocus = false;
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		DependencyProperty[] argDependencyProperty = new DependencyProperty[8]
		{
			ContentControl.ContentProperty,
			TextBox.TextProperty,
			StaticTextBlock.TextProperty,
			DataTextBlock.TextProperty,
			TextBlock.TextProperty,
			TextBox.TextProperty,
			TextBox.TextProperty,
			ContentControl.ContentProperty
		};
		DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			CP.SetProperty(item.Key, "Text", Text);
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetFillColor()
	{
		ColorPicker colorPicker = new ColorPicker(FillColor);
		colorPicker.BrushChanged += (object sender, BrushChangedEventArgs e) =>
		{
			Brush brush = e.Brush;
			if (brush != null)
			{
				FillColor = brush;
				if (UIElementDic != null && UIElementDic.Count > 0)
				{
					DependencyProperty[] argDependencyProperty = new DependencyProperty[2]
					{
						Shape.FillProperty,
						FlowPipe.FillProperty
					};
					DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
					foreach (KeyValuePair<string, UIElement> item in UIElementDic)
					{
						CP.SetProperty(item.Key, "Fill", FillColor);
					}
					DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
				}
			}
		};
		colorPicker.Show();
	}

	public void SetBackgroundColor()
	{
		if (SelectFrameworkElement != null)
		{
			ColorPicker colorPicker = new ColorPicker(BackgroundColor);
			colorPicker.BrushChanged += (object sender, BrushChangedEventArgs e) =>
			{
				Brush brush = e.Brush;
				if (brush != null)
				{
					BackgroundColor = brush;
					DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Control.BackgroundProperty };
					DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(SelectFrameworkElement, argDependencyProperty));
					SelectFrameworkElement.SetValue(Control.BackgroundProperty, BackgroundColor);
					DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
				}
			};
			colorPicker.Show();
			return;
		}
		ColorPicker colorPicker2 = new ColorPicker(BackgroundColor);
		colorPicker2.BrushChanged += (object sender, BrushChangedEventArgs e) =>
		{
			Brush brush = e.Brush;
			if (brush != null)
			{
				BackgroundColor = brush;
				if (UIElementDic != null && UIElementDic.Count > 0)
				{
					DependencyProperty[] argDependencyProperty = new DependencyProperty[5]
					{
						Control.BackgroundProperty,
						TextBlock.BackgroundProperty,
						Control.BackgroundProperty,
						Control.BackgroundProperty,
						AlarmUserControl.WraperBackgroundProperty
					};
					DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
					foreach (KeyValuePair<string, UIElement> item in UIElementDic)
					{
						CP.SetProperty(item.Key, "Background", BackgroundColor);
					}
					DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
				}
			}
		};
		colorPicker2.Show();
	}

	public void SetItemBackgroundColor()
	{
		if (SelectFrameworkElement != null)
		{
			ColorPicker colorPicker = new ColorPicker(ItemBackgroundColor);
			colorPicker.BrushChanged += (object sender, BrushChangedEventArgs e) =>
			{
				Brush brush = e.Brush;
				if (brush != null)
				{
					ItemBackgroundColor = brush;
					DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { AlarmUserControl.ItemBackgroundProperty };
					DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(SelectFrameworkElement, argDependencyProperty));
					SelectFrameworkElement.SetValue(AlarmUserControl.ItemBackgroundProperty, ItemBackgroundColor);
					DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
				}
			};
			colorPicker.Show();
			return;
		}
		ColorPicker colorPicker2 = new ColorPicker(ItemBackgroundColor);
		colorPicker2.BrushChanged += (object sender, BrushChangedEventArgs e) =>
		{
			Brush brush = e.Brush;
			if (brush != null)
			{
				ItemBackgroundColor = brush;
				if (UIElementDic != null && UIElementDic.Count > 0)
				{
					DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { AlarmUserControl.ItemBackgroundProperty };
					DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
					foreach (KeyValuePair<string, UIElement> item in UIElementDic)
					{
						CP.SetProperty(item.Key, "ItemBackground", ItemBackgroundColor);
					}
					DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
				}
			}
		};
		colorPicker2.Show();
	}

	public void RotateSwapFlowPipe()
	{
		if (SelectFrameworkElement != null)
		{
			DependencyProperty[] argDependencyProperty = new DependencyProperty[3]
			{
				UIElement.RenderTransformProperty,
				Canvas.LeftProperty,
				Canvas.TopProperty
			};
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(SelectFrameworkElement, argDependencyProperty));
			if (SelectContentControl.RenderTransform is RotateTransform rotateTransform)
			{
				FlowPipeRotateIsHorizontalAlignment = true;
				rotateTransform.Angle = 0.0;
				Angle = "0";
			}
			else
			{
				FlowPipeRotateIsHorizontalAlignment = false;
				RotateTransform renderTransform = new RotateTransform(90.0);
				SelectFrameworkElement.RenderTransform = renderTransform;
				Angle = "90";
			}
			DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
		}
		else if (MultiContentControlAmount > 0)
		{
			DependencyProperty[] argDependencyProperty2 = new DependencyProperty[3]
			{
				UIElement.RenderTransformProperty,
				Canvas.LeftProperty,
				Canvas.TopProperty
			};
			List<UIElement> els = ((IEnumerable<ContentControl>)ContentControlList).Select((Func<ContentControl, UIElement>)((ContentControl a) => a)).ToList();
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(els, argDependencyProperty2));
			DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
			if (FlowPipeRotateIsHorizontalAlignment)
			{
				Angle = "0";
				foreach (ContentControl contentControl in ContentControlList)
				{
					if (contentControl.RenderTransform is RotateTransform rotateTransform2)
					{
						double left = Canvas.GetLeft(contentControl);
						double top = Canvas.GetTop(contentControl);
						double num = left + contentControl.Width;
						double num2 = top + contentControl.Height;
						double width = contentControl.Width;
						double height = contentControl.Height;
						double num3 = (left + num) / 2.0;
						double num4 = (top + num2) / 2.0;
						double num5 = (0.0 - Math.Cos(rotateTransform2.Angle / 180.0 * Math.PI)) * width / 2.0 + num3;
						double num6 = (0.0 - Math.Sin(rotateTransform2.Angle / 180.0 * Math.PI)) * width / 2.0 + num4;
						double num7 = 90.0 - rotateTransform2.Angle;
						double length = Math.Cos(num7 / 180.0 * Math.PI) * height / 2.0 + num5;
						double length2 = (0.0 - Math.Sin(num7 / 180.0 * Math.PI)) * height / 2.0 + num6;
						Canvas.SetLeft(contentControl, length);
						Canvas.SetTop(contentControl, length2);
						RotateTransform renderTransform2 = new RotateTransform(0.0);
						contentControl.RenderTransform = renderTransform2;
					}
					else
					{
						RotateTransform renderTransform2 = new RotateTransform(0.0);
						contentControl.RenderTransform = renderTransform2;
					}
				}
			}
			else
			{
				Angle = "90";
				foreach (ContentControl contentControl2 in ContentControlList)
				{
					if (contentControl2.RenderTransform is RotateTransform rotateTransform3)
					{
						double left2 = Canvas.GetLeft(contentControl2);
						double top2 = Canvas.GetTop(contentControl2);
						double num8 = left2 + contentControl2.Width;
						double num9 = top2 + contentControl2.Height;
						double width2 = contentControl2.Width;
						double height2 = contentControl2.Height;
						double num10 = (left2 + num8) / 2.0;
						double num11 = (top2 + num9) / 2.0;
						double num12 = (0.0 - Math.Cos(rotateTransform3.Angle / 180.0 * Math.PI)) * width2 / 2.0 + num10;
						double num13 = (0.0 - Math.Sin(rotateTransform3.Angle / 180.0 * Math.PI)) * width2 / 2.0 + num11;
						double num14 = 90.0 - rotateTransform3.Angle;
						double num15 = Math.Cos(num14 / 180.0 * Math.PI) * height2 / 2.0 + num12;
						double num16 = (0.0 - Math.Sin(num14 / 180.0 * Math.PI)) * height2 / 2.0 + num13;
						double length3 = num15 - height2 / 2.0 - width2 / 2.0;
						double length4 = num16 + width2 / 2.0 - height2 / 2.0;
						Canvas.SetLeft(contentControl2, length3);
						Canvas.SetTop(contentControl2, length4);
						RotateTransform renderTransform3 = new RotateTransform(90.0);
						contentControl2.RenderTransform = renderTransform3;
					}
					else
					{
						double length5 = Canvas.GetLeft(contentControl2) - contentControl2.Height / 2.0 - contentControl2.Width / 2.0;
						double length6 = Canvas.GetTop(contentControl2) + contentControl2.Width / 2.0 - contentControl2.Height / 2.0;
						Canvas.SetLeft(contentControl2, length5);
						Canvas.SetTop(contentControl2, length6);
						RotateTransform renderTransform3 = new RotateTransform(90.0);
						contentControl2.RenderTransform = renderTransform3;
					}
				}
			}
		}
		DevelopmentViewModel.CurrentDesignerViewModel.RefreshSelectAllRectangle();
	}

	public void SelectFlowPipeStyle()
	{
		SelectFlowPipeStyleViewModel selectFlowPipeStyleViewModel = new SelectFlowPipeStyleViewModel(LineStrokeColor.ToString(), FillColor.ToString());
		selectFlowPipeStyleViewModel.SelectedAction = (Brush fill, Brush stroke) =>
		{
			if (SelectFrameworkElement != null)
			{
				FillColor = fill;
				LineStrokeColor = stroke;
				DependencyProperty[] argDependencyProperty = new DependencyProperty[2]
				{
					FlowPipe.FillProperty,
					FlowPipe.LineStrokeProperty
				};
				DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(SelectFrameworkElement, argDependencyProperty));
				SelectFrameworkElement.SetValue(FlowPipe.FillProperty, FillColor);
				SelectFrameworkElement.SetValue(FlowPipe.LineStrokeProperty, LineStrokeColor);
				DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
			}
			else
			{
				FillColor = fill;
				LineStrokeColor = stroke;
				if (UIElementDic != null && UIElementDic.Count > 0)
				{
					DependencyProperty[] argDependencyProperty2 = new DependencyProperty[2]
					{
						FlowPipe.FillProperty,
						FlowPipe.LineStrokeProperty
					};
					DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty2));
					foreach (KeyValuePair<string, UIElement> item in UIElementDic)
					{
						CP.SetProperty(item.Key, "Fill", FillColor);
						CP.SetProperty(item.Key, "LineStroke", LineStrokeColor);
					}
					DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
				}
			}
		};
		WindowManager.ShowWindow(selectFlowPipeStyleViewModel);
	}

	public void SetLineStrokeColor()
	{
		if (SelectFrameworkElement != null)
		{
			ColorPicker.GetSolidColorBrush(LineStrokeColor, (SolidColorBrush b) =>
			{
				LineStrokeColor = new SolidColorBrush(b.Color);
				DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { FlowPipe.LineStrokeProperty };
				DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(SelectFrameworkElement, argDependencyProperty));
				SelectFrameworkElement.SetValue(FlowPipe.LineStrokeProperty, LineStrokeColor);
				DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
			});
			return;
		}
		ColorPicker.GetSolidColorBrush(LineStrokeColor, (SolidColorBrush b) =>
		{
			LineStrokeColor = new SolidColorBrush(b.Color);
			if (UIElementDic != null && UIElementDic.Count > 0)
			{
				DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { FlowPipe.LineStrokeProperty };
				DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
				foreach (KeyValuePair<string, UIElement> item in UIElementDic)
				{
					CP.SetProperty(item.Key, "LineStroke", LineStrokeColor);
				}
				DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
			}
		});
	}

	public void SetStrokeThickness()
	{
		HasFocus = false;
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Shape.StrokeThicknessProperty };
		DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			CP.SetProperty(item.Key, "StrokeThickness", StrokeThickness.ToString());
		}
		foreach (ContentControl contentControl in ContentControlList)
		{
			if (!(contentControl.Tag.ToString() == "Line") || !(contentControl.RenderTransform is RotateTransform rotateTransform))
			{
				continue;
			}
			double num = StrokeThickness;
			if (StrokeThickness < 6.0)
			{
				num = 6.0;
			}
			double num2 = (num - contentControl.Height) / 2.0;
			double num3 = 90.0 - rotateTransform.Angle;
			double length = Math.Cos(num3 / 180.0 * Math.PI) * num2 / 2.0 + Canvas.GetLeft(contentControl);
			double length2 = (0.0 - Math.Sin(num3 / 180.0 * Math.PI)) * num2 / 2.0 + Canvas.GetTop(contentControl);
			contentControl.Height = num;
			Canvas.SetLeft(contentControl, length);
			Canvas.SetTop(contentControl, length2);
			Height = StrokeThickness;
			contentControl.SetValue(FrameworkElement.HeightProperty, num);
			SelectContentControl.Height = num;
			if (SelectContentControl.Content is Grid)
			{
				UIElement uIElement = (SelectContentControl.Content as Grid).Children[0];
				if (uIElement is Line)
				{
					Line obj = uIElement as Line;
					obj.Y1 = num / 2.0;
					obj.Y2 = num / 2.0;
				}
			}
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetStrokeColor()
	{
		ColorPicker colorPicker = new ColorPicker(StrokeColor);
		colorPicker.BrushChanged += (object sender, BrushChangedEventArgs e) =>
		{
			Brush brush = e.Brush;
			if (brush != null)
			{
				StrokeColor = brush;
				if (UIElementDic != null && UIElementDic.Count > 0)
				{
					DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Shape.StrokeProperty };
					DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
					foreach (KeyValuePair<string, UIElement> item in UIElementDic)
					{
						CP.SetProperty(item.Key, "Stroke", StrokeColor);
					}
					DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
				}
			}
		};
		colorPicker.Show();
	}

	public void SetStrokeDashArray()
	{
		new DoubleCollection();
		if (IsSolidLine)
		{
			List<double> list = new List<double>();
			list.Add(1.0);
			list.Add(4.0);
			new DoubleCollection(list);
		}
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Shape.StrokeDashArrayProperty };
		DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			CP.SetProperty(item.Key, "IsSolidLine", IsSolidLine.ToString());
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetTankWall()
	{
		HasFocus = false;
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Tank.TankWallProperty };
		DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			CP.SetProperty(item.Key, "TankWall", TankWall);
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetTankWallFill()
	{
		ColorPicker colorPicker = new ColorPicker(TankWallFill);
		colorPicker.BrushChanged += (object sender, BrushChangedEventArgs e) =>
		{
			Brush brush = e.Brush;
			if (brush != null)
			{
				TankWallFill = brush;
				if (UIElementDic != null && UIElementDic.Count > 0)
				{
					DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { Tank.TankWallFillProperty };
					DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
					foreach (KeyValuePair<string, UIElement> item in UIElementDic)
					{
						CP.SetProperty(item.Key, "TankWallFill", TankWallFill);
					}
					DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
				}
			}
		};
		colorPicker.Show();
	}

	public void SetBorderThickness()
	{
		HasFocus = false;
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		DependencyProperty[] argDependencyProperty = new DependencyProperty[3]
		{
			Control.BorderThicknessProperty,
			AssociateNumerical.GlobalBorderThicknessProperty,
			AlarmUserControl.WraperBorderThicknessProperty
		};
		DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			CP.SetProperty(item.Key, "BorderThickness", new Thickness(BorderThickness));
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetBorderBrush()
	{
		ColorPicker colorPicker = new ColorPicker(BorderBrush);
		colorPicker.BrushChanged += (object sender, BrushChangedEventArgs e) =>
		{
			Brush brush = e.Brush;
			if (brush != null)
			{
				BorderBrush = brush;
				if (UIElementDic != null && UIElementDic.Count > 0)
				{
					DependencyProperty[] argDependencyProperty = new DependencyProperty[4]
					{
						Control.BorderBrushProperty,
						Border.BorderBrushProperty,
						AssociateNumerical.GlobalBorderBrushProperty,
						AlarmUserControl.WraperBorderBrushProperty
					};
					DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
					foreach (KeyValuePair<string, UIElement> item in UIElementDic)
					{
						CP.SetProperty(item.Key, "BorderBrush", BorderBrush);
					}
					DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
				}
			}
		};
		colorPicker.Show();
	}

	public void SetOpacity()
	{
		if (MultiContentControlAmount <= 0)
		{
			return;
		}
		HasFocus = false;
		DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { UIElement.OpacityProperty };
		DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
		foreach (UIElement uIElement in UIElementList)
		{
			uIElement.SetValue(UIElement.OpacityProperty, Opacity / 100.0);
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetAdjustmentValue()
	{
		if (MultiContentControlAmount <= 0)
		{
			return;
		}
		HasFocus = false;
		DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { MatrixGrid.AdjustmentValueProperty };
		DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
		foreach (UIElement uIElement in UIElementList)
		{
			uIElement.SetValue(MatrixGrid.AdjustmentValueProperty, AdjustmentValue);
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetSpaceRowHeight()
	{
		if (MultiContentControlAmount <= 0)
		{
			return;
		}
		HasFocus = false;
		DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { MatrixGrid.SpaceRowHeightProperty };
		DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
		foreach (UIElement uIElement in UIElementList)
		{
			uIElement.SetValue(MatrixGrid.SpaceRowHeightProperty, SpaceRowHeight);
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetSpaceColumnWidth()
	{
		if (MultiContentControlAmount <= 0)
		{
			return;
		}
		HasFocus = false;
		DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { MatrixGrid.SpaceColumnWidthProperty };
		DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
		foreach (UIElement uIElement in UIElementList)
		{
			uIElement.SetValue(MatrixGrid.SpaceColumnWidthProperty, SpaceColumnWidth);
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetCorner()
	{
		HasFocus = false;
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		DependencyProperty[] argDependencyProperty = new DependencyProperty[9]
		{
			CornerButton.CornerRadiusProperty,
			PressButton.CornerRadiusProperty,
			TabModuleButton.CornerRadiusProperty,
			PopupButton.CornerRadiusProperty,
			OutputButton.CornerRadiusProperty,
			QueryButton.CornerRadiusProperty,
			PrintingButton.CornerRadiusProperty,
			CommonLamp.CornerRadiusProperty,
			AlarmUserControl.WraperCornerRadiusProperty
		};
		DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			CP.SetProperty(item.Key, "CornerRadius", Corner.ToString());
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetAngle()
	{
		HasFocus = false;
		string pattern = "^\\+?(:?(:?\\d+\\.\\d+)|(:?\\d+))|(-?\\d+)(\\.\\d+)?$";
		if (Regex.IsMatch(Angle, pattern))
		{
			DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { UIElement.RenderTransformProperty };
			List<UIElement> els = ((IEnumerable<ContentControl>)ContentControlList).Select((Func<ContentControl, UIElement>)((ContentControl a) => a)).ToList();
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(els, argDependencyProperty));
			double num = Convert.ToDouble(Angle);
			double num2 = num - Math.Floor(num / 360.0) * 360.0;
			foreach (ContentControl contentControl in ContentControlList)
			{
				if (contentControl.Tag.ToString() != "Line")
				{
					RotateTransform rotateTransform = new RotateTransform();
					rotateTransform.Angle = num2;
					rotateTransform.CenterX = 0.0;
					rotateTransform.CenterY = 0.0;
					contentControl.RenderTransform = rotateTransform;
					Angle = num2.ToString();
					OldAngle = Angle;
				}
				else
				{
					RotateTransform rotateTransform2 = new RotateTransform();
					rotateTransform2.Angle = num2;
					rotateTransform2.CenterX = (0.0 - contentControl.Width) / 2.0;
					rotateTransform2.CenterY = 0.0;
					contentControl.RenderTransform = rotateTransform2;
					Angle = num2.ToString();
					OldAngle = Angle;
				}
			}
			if (num2 > 0.0)
			{
				FlowPipeRotateIsHorizontalAlignment = false;
			}
			else
			{
				FlowPipeRotateIsHorizontalAlignment = true;
			}
			DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
		}
		else
		{
			Angle = OldAngle;
		}
	}

	public void SetBlod()
	{
		_ = FontWeights.Normal;
		if (IsBlod)
		{
			_ = FontWeights.Bold;
		}
		if (FontFamily.Source.ToString().Contains("思源黑体") && IsBlod)
		{
			FontFamily = SYCFontFamilyBold;
		}
		else if (FontFamily.Source.ToString().Contains("思源黑体") && !IsBlod)
		{
			FontFamily = SYCFontFamily;
		}
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		DependencyProperty[] argDependencyProperty = new DependencyProperty[2]
		{
			TextBlock.FontWeightProperty,
			Control.FontWeightProperty
		};
		DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			CP.SetProperty(item.Key, "IsBlod", IsBlod.ToString());
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetHeaderBlod()
	{
		_ = FontWeights.Normal;
		if (HeaderIsBlod)
		{
			_ = FontWeights.Bold;
		}
		if (HeaderFontFamily.Source.ToString().Contains("思源黑体") && HeaderIsBlod)
		{
			HeaderFontFamily = SYCFontFamilyBold;
		}
		else if (HeaderFontFamily.Source.ToString().Contains("思源黑体") && !HeaderIsBlod)
		{
			HeaderFontFamily = SYCFontFamily;
		}
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { AlarmUserControl.HeaderFontWeightProperty };
		DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			CP.SetProperty(item.Key, "HeaderIsBlod", HeaderIsBlod.ToString());
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetHeaderFontFamily()
	{
		if (m_isInitProperty)
		{
			return;
		}
		HasFocus = false;
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { AlarmUserControl.HeaderFontFamilyProperty };
		DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			CP.SetProperty(item.Key, "HeaderFontFamily", HeaderFontFamily.Source.ToString());
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetFontFamily()
	{
		if (m_isInitProperty)
		{
			return;
		}
		HasFocus = false;
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		DependencyProperty[] argDependencyProperty = new DependencyProperty[14]
		{
			Control.FontFamilyProperty,
			Control.FontFamilyProperty,
			Control.FontFamilyProperty,
			Control.FontFamilyProperty,
			Control.FontFamilyProperty,
			Control.FontFamilyProperty,
			Control.FontFamilyProperty,
			TextBlock.FontFamilyProperty,
			Control.FontFamilyProperty,
			Control.FontFamilyProperty,
			Control.FontFamilyProperty,
			Control.FontFamilyProperty,
			Control.FontFamilyProperty,
			Control.FontFamilyProperty
		};
		DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			CP.SetProperty(item.Key, "FontFamily", FontFamily.Source.ToString());
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetUnderline()
	{
		TextDecorationCollection argValue = TextDecorations.Underline;
		if (!HasTextDecorations)
		{
			argValue = null;
		}
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		DependencyProperty[] argDependencyProperty = new DependencyProperty[6]
		{
			TextBox.TextDecorationsProperty,
			TextBox.TextDecorationsProperty,
			TextBlock.TextDecorationsProperty,
			DynamicText.TextDecorationsProperty,
			StaticTextBlock.TextDecorationsProperty,
			DataTextBlock.TextDecorationsProperty
		};
		DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			CP.SetProperty(item.Key, "TextDecorations", argValue);
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetHeaderUnderline()
	{
		TextDecorationCollection argValue = new TextDecorationCollection(TextDecorations.Underline);
		if (!HeaderHasTextDecorations)
		{
			argValue = null;
		}
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { AlarmUserControl.HeaderTextDecorationsProperty };
		DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			CP.SetProperty(item.Key, "HeaderTextDecorations", argValue);
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetFontSize()
	{
		HasFocus = false;
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		DependencyProperty[] argDependencyProperty = new DependencyProperty[7]
		{
			Control.FontSizeProperty,
			Control.FontSizeProperty,
			TextBlock.FontSizeProperty,
			Control.FontSizeProperty,
			Control.FontSizeProperty,
			Control.FontSizeProperty,
			Control.FontSizeProperty
		};
		DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			CP.SetProperty(item.Key, "FontSize", FontSize.ToString());
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetHeaderFontSize()
	{
		HasFocus = false;
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { AlarmUserControl.HeaderFontSizeProperty };
		DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			CP.SetProperty(item.Key, "HeaderFontSize", HeaderFontSize.ToString());
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetForegroundColor()
	{
		ColorPicker colorPicker = new ColorPicker(ForegroundColor);
		colorPicker.BrushChanged += (object sender, BrushChangedEventArgs e) =>
		{
			Brush brush = e.Brush;
			if (brush != null)
			{
				ForegroundColor = brush;
				if (UIElementDic != null && UIElementDic.Count > 0)
				{
					DependencyProperty[] argDependencyProperty = new DependencyProperty[4]
					{
						TextBlock.ForegroundProperty,
						BaseSwitch.OnForegroundProperty,
						BaseSwitch.OffForegroundProperty,
						Control.ForegroundProperty
					};
					DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
					foreach (KeyValuePair<string, UIElement> item in UIElementDic)
					{
						CP.SetProperty(item.Key, "Foreground", ForegroundColor);
					}
					DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
				}
			}
		};
		colorPicker.Show();
	}

	public void SetHeaderForegroundColor()
	{
		ColorPicker colorPicker = new ColorPicker(HeaderForegroundColor);
		colorPicker.BrushChanged += (object sender, BrushChangedEventArgs e) =>
		{
			Brush brush = e.Brush;
			if (brush != null)
			{
				HeaderForegroundColor = brush;
				if (UIElementDic != null && UIElementDic.Count > 0)
				{
					DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { AlarmUserControl.HeaderForegroundProperty };
					DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
					foreach (KeyValuePair<string, UIElement> item in UIElementDic)
					{
						CP.SetProperty(item.Key, "HeaderForeground", HeaderForegroundColor);
					}
					DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
				}
			}
		};
		colorPicker.Show();
	}

	public void SetImageSourceBTN()
	{
		if (SelectContentControlFrameworkElement == null)
		{
			return;
		}
		string name = DevelopmentViewModel.CurrentDesignerViewModel.GetOtherImage();
		RefreshImageList();
		if (!string.IsNullOrEmpty(name))
		{
			SelectImage = ImageList.SingleOrDefault((ImageInfo l) => l.ImageName == name);
		}
	}

	public void SetImageSourceCB()
	{
		if (m_isInitProperty || SelectImage == null)
		{
			return;
		}
		HasFocus = false;
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		DependencyProperty[] argDependencyProperty = new DependencyProperty[2]
		{
			ImageBehavior.AnimatedSourceProperty,
			FrameworkElement.TagProperty
		};
		DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			BitmapImage value = new BitmapImage(new Uri(SelectImage.Uri, UriKind.Absolute));
			ImageBehavior.SetAnimatedSource((Image)item.Value, value);
			CP.SetProperty(item.Key, "Tag", SelectImage.ImageName);
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetMediaPlayerSourceBTN()
	{
		if (SelectContentControlFrameworkElement == null)
		{
			return;
		}
		string name = DevelopmentViewModel.CurrentDesignerViewModel.GetOtherMedia();
		RefreshMediaList();
		if (!string.IsNullOrEmpty(name))
		{
			SelectMedia = MediaList.SingleOrDefault((MediaInfo l) => l.MediaName == name);
		}
	}

	public void SetMediaPlayerSourceCB()
	{
		if (m_isInitProperty || SelectMedia == null)
		{
			return;
		}
		HasFocus = false;
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { FrameworkElement.TagProperty };
		DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			if (item.Value is MiddleControl middleControl)
			{
				Uri value = new Uri(SelectMedia.Uri, UriKind.Absolute);
				middleControl.SetValue(MiddleControl.DesignedImageProperty, value);
				middleControl.SetValue(MiddleControl.IsInitImageVisibilityProperty, false);
				CP.SetProperty(item.Key, "Tag", SelectMedia.MediaName);
			}
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetMultiText()
	{
		_ = SelectContentControlFrameworkElement;
	}

	public void SetAuthorityControl()
	{
		if (MultiContentControlAmount == 1)
		{
			DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
			Grid grid = SelectContentControl.Content as Grid;
			FrameworkElement content = (FrameworkElement)grid.Children[0];
			if (content == null)
			{
				return;
			}
			if (IsAuthorityControl)
			{
				AuthorityControlClass authorityControlClass = currentDesignerViewModel.AuthorityControlList.SingleOrDefault((AuthorityControlClass l) => l.ElementName == content.Name);
				if (authorityControlClass != null)
				{
					authorityControlClass.IsAuthorityControl = true;
					return;
				}
				currentDesignerViewModel.AuthorityControlList.Add(new AuthorityControlClass
				{
					AuthorityID = Guid.NewGuid(),
					ElementName = content.Name,
					IsAuthorityControl = true
				});
			}
			else
			{
				AuthorityControlClass authorityControlClass2 = currentDesignerViewModel.AuthorityControlList.SingleOrDefault((AuthorityControlClass l) => l.ElementName == content.Name);
				if (authorityControlClass2 != null)
				{
					authorityControlClass2.IsAuthorityControl = false;
				}
			}
		}
		else
		{
			if (MultiContentControlAmount <= 1)
			{
				return;
			}
			DesignerViewModel currentDesignerViewModel2 = DevelopmentViewModel.CurrentDesignerViewModel;
			if (currentDesignerViewModel2 == null)
			{
				return;
			}
			foreach (ContentControl contentControl in ContentControlList)
			{
				Grid grid2 = contentControl.Content as Grid;
				FrameworkElement content2 = (FrameworkElement)grid2.Children[0];
				if (content2 == null)
				{
					break;
				}
				if (IsAuthorityControl)
				{
					AuthorityControlClass authorityControlClass3 = currentDesignerViewModel2.AuthorityControlList.SingleOrDefault((AuthorityControlClass l) => l.ElementName == content2.Name);
					if (authorityControlClass3 != null)
					{
						authorityControlClass3.IsAuthorityControl = true;
						continue;
					}
					currentDesignerViewModel2.AuthorityControlList.Add(new AuthorityControlClass
					{
						AuthorityID = Guid.NewGuid(),
						ElementName = content2.Name,
						IsAuthorityControl = true
					});
				}
				else
				{
					AuthorityControlClass authorityControlClass4 = currentDesignerViewModel2.AuthorityControlList.SingleOrDefault((AuthorityControlClass l) => l.ElementName == content2.Name);
					if (authorityControlClass4 != null)
					{
						authorityControlClass4.IsAuthorityControl = false;
					}
				}
			}
		}
	}

	public void SetPopupKeyboardControl()
	{
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel == null)
		{
			return;
		}
		foreach (ContentControl contentControl in ContentControlList)
		{
			Grid grid = contentControl.Content as Grid;
			FrameworkElement content = (FrameworkElement)grid.Children[0];
			if (content == null)
			{
				break;
			}
			if (IsPopupKeyboard)
			{
				KeyboardControl keyboardControl = currentDesignerViewModel.KeyboardControlList.SingleOrDefault((KeyboardControl l) => l.ElementName == content.Name);
				if (keyboardControl != null)
				{
					keyboardControl.IsPopupKeyboard = true;
					continue;
				}
				currentDesignerViewModel.KeyboardControlList.Add(new KeyboardControl
				{
					ElementName = content.Name,
					IsPopupKeyboard = true
				});
			}
			else
			{
				KeyboardControl keyboardControl2 = currentDesignerViewModel.KeyboardControlList.SingleOrDefault((KeyboardControl l) => l.ElementName == content.Name);
				if (keyboardControl2 != null)
				{
					keyboardControl2.IsPopupKeyboard = false;
				}
			}
		}
	}

	public void PresetShadowPopup_Opened(object sender, EventArgs e)
	{
		Popup popup = sender as Popup;
		if (IsOuterShadowChecked)
		{
			popup.HorizontalOffset = -30.0;
		}
		else if (IsInnerShadowChecked)
		{
			popup.HorizontalOffset = 20.0;
		}
	}

	public void InitPresetOuterShadow()
	{
		short[] array = new short[9] { 135, 90, 45, 180, -1, 0, 225, 270, 315 };
		PresetShadowPanel.Children.Clear();
		for (int i = 0; i < 9; i++)
		{
			CornerButton cornerButton = new CornerButton();
			cornerButton.CornerRadius = new CornerRadius(4.0);
			cornerButton.Width = 26.0;
			cornerButton.Height = 26.0;
			cornerButton.Margin = new Thickness(13.0, 15.0, 13.0, 0.0);
			cornerButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#AAB2B8"));
			cornerButton.OuterShadow = new DropShadowEffect();
			if (i != 4)
			{
				cornerButton.OuterShadow.Direction = array[i];
			}
			else
			{
				cornerButton.OuterShadow.ShadowDepth = 0.0;
				cornerButton.OuterShadow.BlurRadius = 10.0;
			}
			cornerButton.Click += SetOuterShadow;
			PresetShadowPanel.Children.Add(cornerButton);
		}
		isOuterShadow = true;
		IsPresetShadowPopupOpen = true;
	}

	public void InitPresetInnerShadow()
	{
		Thickness[] array = new Thickness[9]
		{
			new Thickness(50.0, 50.0, 0.0, 0.0),
			new Thickness(0.0, 50.0, 0.0, 0.0),
			new Thickness(0.0, 50.0, 50.0, 0.0),
			new Thickness(50.0, 0.0, 0.0, 0.0),
			new Thickness(50.0, 50.0, 50.0, 50.0),
			new Thickness(0.0, 0.0, 50.0, 0.0),
			new Thickness(50.0, 0.0, 0.0, 50.0),
			new Thickness(0.0, 0.0, 0.0, 50.0),
			new Thickness(0.0, 0.0, 50.0, 50.0)
		};
		PresetShadowPanel.Children.Clear();
		for (int i = 0; i < 9; i++)
		{
			CornerButton cornerButton = new CornerButton();
			cornerButton.CornerRadius = new CornerRadius(4.0);
			cornerButton.Width = 26.0;
			cornerButton.Height = 26.0;
			cornerButton.Margin = new Thickness(13.0, 15.0, 13.0, 0.0);
			cornerButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#AAB2B8"));
			cornerButton.InnerShadow = new DropShadowEffect();
			cornerButton.InnerShadow.ShadowDepth = 0.0;
			cornerButton.InnerShadow.BlurRadius = 30.0;
			cornerButton.InnerShadowThickness = array[i];
			cornerButton.Click += SetInnerShadow;
			PresetShadowPanel.Children.Add(cornerButton);
		}
		isOuterShadow = false;
		IsPresetShadowPopupOpen = true;
	}

	public void RemoveShadow(object sender, RoutedEventArgs e)
	{
		if (isOuterShadow)
		{
			SetOuterShadow(sender, e);
		}
		else
		{
			SetInnerShadow(sender, e);
		}
		IsPresetShadowPopupOpen = false;
	}

	public void SetOuterShadow(object sender, RoutedEventArgs e)
	{
		CornerButton cornerButton = sender as CornerButton;
		OuterShadow = cornerButton.OuterShadow;
		if (UIElementDic != null && UIElementDic.Count > 0)
		{
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, OuterShadowArray));
			foreach (KeyValuePair<string, UIElement> item in UIElementDic)
			{
				CP.SetProperty(item.Key, "OuterShadow", OuterShadow?.Clone());
			}
			DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
		}
		if (OuterShadow == null)
		{
			OuterShadow = new DropShadowEffect();
			OuterShadow.ShadowDepth = 0.0;
			OuterShadow.BlurRadius = 0.0;
			OuterShadow.Direction = 0.0;
			OuterShadowStatusImage = "pack://application:,,,/Image/AttributeImage/OuterShadowUnChecked.png";
		}
		else
		{
			OuterShadowStatusImage = "pack://application:,,,/Image/AttributeImage/OuterShadowChecked.png";
		}
		IsPresetShadowPopupOpen = false;
	}

	public void SetOuterShadowColor()
	{
		IsShadowPopupStaysOpen = true;
		ColorPicker colorPicker = new ColorPicker(new SolidColorBrush(OuterShadow.Color));
		colorPicker.BrushChanged += (object sender, BrushChangedEventArgs e) =>
		{
			Brush brush = e.Brush;
			if (brush != null && brush is SolidColorBrush)
			{
				OuterShadow.Color = ((SolidColorBrush)brush).Color;
				if (UIElementDic != null && UIElementDic.Count > 0)
				{
					DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, OuterShadowArray));
					foreach (KeyValuePair<string, UIElement> item in UIElementDic)
					{
						DropShadowEffect dropShadowEffect = (DropShadowEffect)CP.GetProperty(item.Key, "OuterShadow");
						if (dropShadowEffect != null)
						{
							dropShadowEffect.Color = OuterShadow.Color;
						}
						else
						{
							CP.SetProperty(item.Key, "OuterShadow", OuterShadow.Clone());
							OuterShadowStatusImage = "pack://application:,,,/Image/AttributeImage/OuterShadowChecked.png";
						}
					}
					DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
				}
			}
		};
		colorPicker.Closed += (object sender, EventArgs e) =>
		{
			IsShadowPopupStaysOpen = false;
		};
		colorPicker.Show();
	}

	public void SetOuterShadowDepth(object sender, RoutedEventArgs e)
	{
		HasFocus = false;
		if (OuterShadow.ShadowDepth > 200.0)
		{
			OuterShadow.ShadowDepth = 200.0;
		}
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		if (e.RoutedEvent.Name.Equals("PreviewMouseDown") || e.RoutedEvent.Name.Equals("LostFocus"))
		{
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, OuterShadowArray));
		}
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			DropShadowEffect dropShadowEffect = (DropShadowEffect)CP.GetProperty(item.Key, "OuterShadow");
			if (dropShadowEffect != null)
			{
				dropShadowEffect.ShadowDepth = OuterShadow.ShadowDepth;
				continue;
			}
			CP.SetProperty(item.Key, "OuterShadow", OuterShadow.Clone());
			OuterShadowStatusImage = "pack://application:,,,/Image/AttributeImage/OuterShadowChecked.png";
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetOuterShadowBlurRadius(object sender, RoutedEventArgs e)
	{
		HasFocus = false;
		if (OuterShadow.BlurRadius > 100.0)
		{
			OuterShadow.BlurRadius = 100.0;
		}
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		if (e.RoutedEvent.Name.Equals("PreviewMouseDown") || e.RoutedEvent.Name.Equals("LostFocus"))
		{
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, OuterShadowArray));
		}
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			DropShadowEffect dropShadowEffect = (DropShadowEffect)CP.GetProperty(item.Key, "OuterShadow");
			if (dropShadowEffect != null)
			{
				dropShadowEffect.BlurRadius = OuterShadow.BlurRadius;
				continue;
			}
			CP.SetProperty(item.Key, "OuterShadow", OuterShadow.Clone());
			OuterShadowStatusImage = "pack://application:,,,/Image/AttributeImage/OuterShadowChecked.png";
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetOuterShadowDirection(object sender, RoutedEventArgs e)
	{
		HasFocus = false;
		if (OuterShadow.Direction > 360.0)
		{
			OuterShadow.Direction = 360.0;
		}
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		if (e.RoutedEvent.Name.Equals("PreviewMouseDown") || e.RoutedEvent.Name.Equals("LostFocus"))
		{
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, OuterShadowArray));
		}
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			DropShadowEffect dropShadowEffect = (DropShadowEffect)CP.GetProperty(item.Key, "OuterShadow");
			if (dropShadowEffect != null)
			{
				dropShadowEffect.Direction = OuterShadow.Direction;
				continue;
			}
			CP.SetProperty(item.Key, "OuterShadow", OuterShadow.Clone());
			OuterShadowStatusImage = "pack://application:,,,/Image/AttributeImage/OuterShadowChecked.png";
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetOuterShadowOpacity(object sender, RoutedEventArgs e)
	{
		HasFocus = false;
		if (OuterShadow.Opacity > 1.0)
		{
			OuterShadow.Opacity = 1.0;
		}
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		if (e.RoutedEvent.Name.Equals("PreviewMouseDown") || e.RoutedEvent.Name.Equals("LostFocus"))
		{
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, OuterShadowArray));
		}
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			DropShadowEffect dropShadowEffect = (DropShadowEffect)CP.GetProperty(item.Key, "OuterShadow");
			if (dropShadowEffect != null)
			{
				dropShadowEffect.Opacity = OuterShadow.Opacity;
				continue;
			}
			CP.SetProperty(item.Key, "OuterShadow", OuterShadow.Clone());
			OuterShadowStatusImage = "pack://application:,,,/Image/AttributeImage/OuterShadowChecked.png";
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetInnerShadow(object sender, RoutedEventArgs e)
	{
		CornerButton cornerButton = sender as CornerButton;
		InnerShadow = cornerButton.InnerShadow;
		InnerShadowThickness = cornerButton.InnerShadowThickness;
		if (UIElementDic != null && UIElementDic.Count > 0)
		{
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, InnerShadowAndInnerShadowThicknessArray));
			foreach (KeyValuePair<string, UIElement> item in UIElementDic)
			{
				CP.SetProperty(item.Key, "InnerShadow", InnerShadow?.Clone());
				CP.SetProperty(item.Key, "InnerShadowThickness", InnerShadowThickness);
			}
			DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
		}
		if (InnerShadow == null)
		{
			InnerShadow = new DropShadowEffect();
			InnerShadow.BlurRadius = 0.0;
			InnerShadow.ShadowDepth = 0.0;
			InnerShadowThickness = new Thickness(15.0);
			InnerShadowStatusImage = "pack://application:,,,/Image/AttributeImage/InnerShadowUnChecked.png";
		}
		else
		{
			InnerShadowStatusImage = "pack://application:,,,/Image/AttributeImage/InnerShadowChecked.png";
		}
		IsPresetShadowPopupOpen = false;
	}

	public void SetInnerShadowColor()
	{
		IsShadowPopupStaysOpen = true;
		ColorPicker colorPicker = new ColorPicker(new SolidColorBrush(InnerShadow.Color));
		colorPicker.BrushChanged += (object sender, BrushChangedEventArgs e) =>
		{
			Brush brush = e.Brush;
			if (brush != null && brush is SolidColorBrush)
			{
				InnerShadow.Color = ((SolidColorBrush)brush).Color;
				if (UIElementDic != null && UIElementDic.Count > 0)
				{
					DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, InnerShadowArray));
					foreach (KeyValuePair<string, UIElement> item in UIElementDic)
					{
						DropShadowEffect dropShadowEffect = (DropShadowEffect)CP.GetProperty(item.Key, "InnerShadow");
						if (dropShadowEffect != null)
						{
							dropShadowEffect.Color = InnerShadow.Color;
						}
						else
						{
							CP.SetProperty(item.Key, "InnerShadow", InnerShadow.Clone());
							InnerShadowStatusImage = "pack://application:,,,/Image/AttributeImage/InnerShadowChecked.png";
						}
					}
					DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
				}
			}
		};
		colorPicker.Closed += (object sender, EventArgs e) =>
		{
			IsShadowPopupStaysOpen = false;
		};
		colorPicker.Show();
	}

	public void SetInnerShadowThickness(object sender, RoutedEventArgs e)
	{
		HasFocus = false;
		if (InnerShadowThicknessValue > 100.0)
		{
			InnerShadowThicknessValue = 100.0;
		}
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		if (e.RoutedEvent.Name.Equals("PreviewMouseDown") || e.RoutedEvent.Name.Equals("LostFocus"))
		{
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, InnerShadowThicknessArray));
		}
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			CP.SetProperty(item.Key, "InnerShadowThickness", InnerShadowThickness);
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetInnerShadowBlurRadius(object sender, RoutedEventArgs e)
	{
		HasFocus = false;
		if (InnerShadow.BlurRadius > 100.0)
		{
			InnerShadow.BlurRadius = 100.0;
		}
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		if (e.RoutedEvent.Name.Equals("PreviewMouseDown") || e.RoutedEvent.Name.Equals("LostFocus"))
		{
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, InnerShadowArray));
		}
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			DropShadowEffect dropShadowEffect = (DropShadowEffect)CP.GetProperty(item.Key, "InnerShadow");
			if (dropShadowEffect != null)
			{
				dropShadowEffect.BlurRadius = InnerShadow.BlurRadius;
				continue;
			}
			CP.SetProperty(item.Key, "InnerShadow", InnerShadow.Clone());
			InnerShadowStatusImage = "pack://application:,,,/Image/AttributeImage/InnerShadowChecked.png";
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void SetInnerShadowOpacity(object sender, RoutedEventArgs e)
	{
		HasFocus = false;
		if (InnerShadow.Opacity > 1.0)
		{
			InnerShadow.Opacity = 1.0;
		}
		if (UIElementDic == null || UIElementDic.Count <= 0)
		{
			return;
		}
		if (e.RoutedEvent.Name.Equals("PreviewMouseDown") || e.RoutedEvent.Name.Equals("LostFocus"))
		{
			DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, InnerShadowArray));
		}
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			DropShadowEffect dropShadowEffect = (DropShadowEffect)CP.GetProperty(item.Key, "InnerShadow");
			if (dropShadowEffect != null)
			{
				dropShadowEffect.Opacity = InnerShadow.Opacity;
				continue;
			}
			CP.SetProperty(item.Key, "InnerShadow", InnerShadow.Clone());
			InnerShadowStatusImage = "pack://application:,,,/Image/AttributeImage/InnerShadowChecked.png";
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
	}

	public void ESTreeView_Loaded(object sender, RoutedEventArgs e)
	{
		ESTreeView = sender as TreeView;
	}

	private void InitESTreeList()
	{
		string ElementName = GetElementName();
		ObservableCollection<ESTreeItem> observableCollection = new ObservableCollection<ESTreeItem>();
		ObservableCollection<ESTreeItem> observableCollection2 = new ObservableCollection<ESTreeItem>();
		ObservableCollection<ESTreeItem> observableCollection3 = new ObservableCollection<ESTreeItem>();
		ObservableCollection<ESTreeItem> observableCollection4 = new ObservableCollection<ESTreeItem>();
		ObservableCollection<ESTreeItem> observableCollection5 = new ObservableCollection<ESTreeItem>();
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			foreach (EventScriptItem item in from l in currentDesignerViewModel.EventScriptList.Where((EventScriptItem l) => l.ElementName == ElementName).ToList()
				orderby l.NO
				select l)
			{
				ESTreeItem eSTreeItem = new ESTreeItem
				{
					ID = new Guid(item.ID),
					Name = item.ScriptName,
					Level = 2,
					ItemType = GetTypeInt(item.EventType),
					SortNo = item.NO,
					Childern = new ObservableCollection<ESTreeItem>()
				};
				if (eSTreeItem.ItemType == 1)
				{
					observableCollection.Add(eSTreeItem);
				}
				else if (eSTreeItem.ItemType == 2)
				{
					observableCollection2.Add(eSTreeItem);
				}
				else if (eSTreeItem.ItemType == 3)
				{
					observableCollection3.Add(eSTreeItem);
				}
				else if (eSTreeItem.ItemType == 4)
				{
					observableCollection4.Add(eSTreeItem);
				}
				else if (eSTreeItem.ItemType == 5)
				{
					observableCollection5.Add(eSTreeItem);
				}
			}
		}
		ESTreeList = new ObservableCollection<ESTreeItem>
		{
			new ESTreeItem
			{
				ID = new Guid("11111111-1111-1111-1111-111111111111"),
				Name = "按下鼠标左键",
				Level = 1,
				ItemType = 1,
				SortNo = 1,
				Childern = observableCollection
			},
			new ESTreeItem
			{
				ID = new Guid("22222222-2222-2222-2222-222222222222"),
				Name = "释放鼠标左键",
				Level = 1,
				ItemType = 2,
				SortNo = 2,
				Childern = observableCollection2
			},
			new ESTreeItem
			{
				ID = new Guid("33333333-3333-3333-3333-333333333333"),
				Name = "按下鼠标右键",
				Level = 1,
				ItemType = 3,
				SortNo = 3,
				Childern = observableCollection3
			},
			new ESTreeItem
			{
				ID = new Guid("44444444-4444-4444-4444-444444444444"),
				Name = "释放鼠标右键",
				Level = 1,
				ItemType = 4,
				SortNo = 4,
				Childern = observableCollection4
			},
			new ESTreeItem
			{
				ID = new Guid("55555555-5555-5555-5555-555555555555"),
				Name = "鼠标双击",
				Level = 1,
				ItemType = 5,
				SortNo = 5,
				Childern = observableCollection5
			}
		};
	}

	private void InitESTreeList_Canvas()
	{
		string ElementName = GetElementName();
		ObservableCollection<ESTreeItem> observableCollection = new ObservableCollection<ESTreeItem>();
		ObservableCollection<ESTreeItem> observableCollection2 = new ObservableCollection<ESTreeItem>();
		ObservableCollection<ESTreeItem> observableCollection3 = new ObservableCollection<ESTreeItem>();
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			foreach (EventScriptItem item in from l in currentDesignerViewModel.EventScriptList.Where((EventScriptItem l) => l.ElementName == ElementName).ToList()
				orderby l.NO
				select l)
			{
				ESTreeItem eSTreeItem = new ESTreeItem
				{
					ID = new Guid(item.ID),
					Name = item.ScriptName,
					Level = 2,
					ItemType = GetTypeInt(item.EventType),
					SortNo = item.NO,
					Childern = new ObservableCollection<ESTreeItem>()
				};
				if (eSTreeItem.ItemType == 6)
				{
					observableCollection.Add(eSTreeItem);
				}
				else if (eSTreeItem.ItemType == 7)
				{
					observableCollection2.Add(eSTreeItem);
				}
				else if (eSTreeItem.ItemType == 8)
				{
					observableCollection3.Add(eSTreeItem);
				}
			}
		}
		ESTreeList = new ObservableCollection<ESTreeItem>
		{
			new ESTreeItem
			{
				ID = new Guid("66666666-6666-6666-6666-666666666666"),
				Name = "画面加载时",
				Level = 1,
				ItemType = 6,
				SortNo = 1,
				Childern = observableCollection
			},
			new ESTreeItem
			{
				ID = new Guid("77777777-7777-7777-7777-777777777777"),
				Name = "画面显示时",
				Level = 1,
				ItemType = 7,
				SortNo = 2,
				Childern = observableCollection2
			},
			new ESTreeItem
			{
				ID = new Guid("88888888-8888-8888-8888-888888888888"),
				Name = "画面退出时",
				Level = 1,
				ItemType = 8,
				SortNo = 3,
				Childern = observableCollection3
			}
		};
	}

	public void TreeViewItemMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (sender is Grid grid)
		{
			CurrentESTreeItem = grid.DataContext as ESTreeItem;
			if (CurrentESTreeItem != null)
			{
				CurrentESTreeItem.IsSelected = true;
				if (CurrentESTreeItem.Level != 1)
				{
					GoEditView(null, null);
				}
			}
		}
		e.Handled = true;
	}

	public void TreeViewItemMouseRightButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (sender is Grid grid)
		{
			CurrentESTreeItem = grid.DataContext as ESTreeItem;
			if (CurrentESTreeItem != null)
			{
				CurrentESTreeItem.IsSelected = true;
				ContextMenu contextMenu = new ContextMenu();
				contextMenu.Style = ContextMenuStyle;
				if (CurrentESTreeItem.Level == 1)
				{
					contextMenu.Items.Add(ESTreeMenuItemAdd("新增"));
				}
				else
				{
					contextMenu.Items.Add(ESTreeMenuItemMoveUp("上移"));
					contextMenu.Items.Add(ESTreeMenuItemMoveDown("下移"));
					contextMenu.Items.Add(ESTreeMenuItemEdit("编辑"));
					contextMenu.Items.Add(ESTreeMenuItemDelete("删除"));
				}
				ESTreeView.ContextMenu = contextMenu;
				ESTreeView.ContextMenu.IsOpen = true;
			}
		}
		e.Handled = true;
	}

	private MenuItem ESTreeMenuItemAdd(string argName)
	{
		MenuItem menuItem = new MenuItem();
		menuItem.Style = ContextMenuItemStyle;
		menuItem.Header = argName;
		menuItem.Click += ESTreeMenuItem_AddFun;
		return menuItem;
	}

	private MenuItem ESTreeMenuItemEdit(string argName)
	{
		MenuItem menuItem = new MenuItem();
		menuItem.Style = ContextMenuItemStyle;
		menuItem.Header = argName;
		menuItem.Click += ESTreeMenuItem_EditFun;
		return menuItem;
	}

	private MenuItem ESTreeMenuItemMoveUp(string argName)
	{
		MenuItem menuItem = new MenuItem();
		menuItem.Style = ContextMenuItemStyle;
		menuItem.Header = argName;
		menuItem.Click += ESTreeMenuItem_MoveUpFun;
		return menuItem;
	}

	private MenuItem ESTreeMenuItemMoveDown(string argName)
	{
		MenuItem menuItem = new MenuItem();
		menuItem.Style = ContextMenuItemStyle;
		menuItem.Header = argName;
		menuItem.Click += ESTreeMenuItem_MoveDownFun;
		return menuItem;
	}

	private MenuItem ESTreeMenuItemDelete(string argName)
	{
		MenuItem menuItem = new MenuItem();
		menuItem.Style = ContextMenuItemStyle;
		menuItem.Header = argName;
		menuItem.Click += ESTreeMenuItem_DeleteFun;
		return menuItem;
	}

	public void ESTreeMenuItem_AddFun(object sender, RoutedEventArgs e)
	{
		try
		{
			if (ESTreeView == null || CurrentESTreeItem == null)
			{
				return;
			}
			string elementName = GetElementName();
			if (string.IsNullOrEmpty(elementName))
			{
				return;
			}
			Func<string, bool> argCheckCanResetScriptNameFunc = (string l) => CheckCanResetScriptName(string.Empty, GetTypeSting(CurrentESTreeItem.ItemType), GetElementName(), l);
			ScriptManageViewModel scriptManageViewModel = new ScriptManageViewModel(WindowManager, ViewManager, EventAggregator, argIsNewScript: true, CurrentESTreeItem.ItemType, GetElementName(), GetElementType(), new EventScriptItem(), DevelopmentViewModel.CurrentDesignerViewModel.ElementList, argCheckCanResetScriptNameFunc);
			if (WindowManager.ShowDialog(scriptManageViewModel) != true)
			{
				return;
			}
			DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
			if (currentDesignerViewModel == null)
			{
				return;
			}
			int num = 1;
			int triggerTypeFlag = scriptManageViewModel.TriggerTypeFlag;
			if (ESTreeList[triggerTypeFlag].Childern.Count > 0)
			{
				num = ESTreeList[triggerTypeFlag].Childern.Max((ESTreeItem l) => l.SortNo) + 1;
			}
			Guid iD = Guid.NewGuid();
			EventScriptItem item = new EventScriptItem
			{
				ID = iD.ToString(),
				ElementName = elementName,
				EventType = scriptManageViewModel.TriggerTypeItem.Key,
				NO = num,
				ScriptName = scriptManageViewModel.ScriptName,
				Script = scriptManageViewModel.EditorText,
				Period = int.Parse(scriptManageViewModel.PeriodTime)
			};
			currentDesignerViewModel.EventScriptList.Add(item);
			ESTreeList[triggerTypeFlag].Childern.Add(new ESTreeItem
			{
				ID = iD,
				Name = scriptManageViewModel.ScriptName,
				ItemType = ESTreeList[triggerTypeFlag].ItemType,
				SortNo = num,
				Level = 2,
				Childern = new ObservableCollection<ESTreeItem>()
			});
		}
		catch (Exception exception)
		{
			SYCLog.Error("ESTreeMenuItem_AddFun(" + sender?.ToString() + "," + e?.ToString() + ")模型树右击菜单出现异常", exception);
		}
	}

	public void ESTreeMenuItem_EditFun(object sender, RoutedEventArgs e)
	{
		try
		{
			if (ESTreeView == null || CurrentESTreeItem == null)
			{
				return;
			}
			DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
			if (currentDesignerViewModel == null)
			{
				return;
			}
			string elementName = GetElementName();
			EventScriptItem eventScriptItem = currentDesignerViewModel.EventScriptList.SingleOrDefault((EventScriptItem l) => l.ID == CurrentESTreeItem.ID.ToString());
			if (eventScriptItem == null)
			{
				return;
			}
			Func<string, bool> argCheckCanResetScriptNameFunc = (string l) => CheckCanResetScriptName(CurrentESTreeItem.ID.ToString(), GetTypeSting(CurrentESTreeItem.ItemType), GetElementName(), l);
			ScriptManageViewModel scriptManageViewModel = new ScriptManageViewModel(WindowManager, ViewManager, EventAggregator, argIsNewScript: false, CurrentESTreeItem.ItemType, GetElementName(), GetElementType(), eventScriptItem, DevelopmentViewModel.CurrentDesignerViewModel.ElementList, argCheckCanResetScriptNameFunc);
			if (WindowManager.ShowDialog(scriptManageViewModel) != true)
			{
				return;
			}
			int num = CurrentESTreeItem.ItemType - 1;
			if (num > 4)
			{
				num -= 5;
			}
			EventScriptItem item = currentDesignerViewModel.EventScriptList.SingleOrDefault((EventScriptItem l) => l.ID == CurrentESTreeItem.ID.ToString());
			currentDesignerViewModel.EventScriptList.Remove(item);
			ESTreeList[num].Childern.Remove(CurrentESTreeItem);
			int num2 = 1;
			int triggerTypeFlag = scriptManageViewModel.TriggerTypeFlag;
			if (ESTreeList[triggerTypeFlag].Childern.Count > 0)
			{
				num2 = ESTreeList[triggerTypeFlag].Childern.Max((ESTreeItem l) => l.SortNo) + 1;
			}
			Guid iD = Guid.NewGuid();
			EventScriptItem item2 = new EventScriptItem
			{
				ID = iD.ToString(),
				ElementName = elementName,
				EventType = scriptManageViewModel.TriggerTypeItem.Key,
				NO = num2,
				ScriptName = scriptManageViewModel.ScriptName,
				Script = scriptManageViewModel.EditorText,
				Period = int.Parse(scriptManageViewModel.PeriodTime)
			};
			currentDesignerViewModel.EventScriptList.Add(item2);
			ESTreeList[triggerTypeFlag].Childern.Add(new ESTreeItem
			{
				ID = iD,
				Name = scriptManageViewModel.ScriptName,
				ItemType = ESTreeList[triggerTypeFlag].ItemType,
				SortNo = num2,
				Level = 2,
				Childern = new ObservableCollection<ESTreeItem>()
			});
		}
		catch (Exception exception)
		{
			SYCLog.Error("ESTreeMenuItem_ReNameFun(" + sender?.ToString() + "," + e?.ToString() + ")模型树右击菜单出现异常", exception);
		}
	}

	public void ESTreeMenuItem_MoveUpFun(object sender, RoutedEventArgs e)
	{
		try
		{
			if (ESTreeView == null || CurrentESTreeItem == null || CurrentESTreeItem.SortNo == 1)
			{
				return;
			}
			int num = CurrentESTreeItem.ItemType - 1;
			if (num > 4)
			{
				num -= 5;
			}
			int sortno = CurrentESTreeItem.SortNo;
			Guid id = CurrentESTreeItem.ID;
			string eventtypevalue = GetTypeSting(CurrentESTreeItem.ItemType);
			ESTreeItem eSTreeItem = ESTreeList[num].Childern.SingleOrDefault((ESTreeItem l) => l.SortNo == sortno - 1);
			if (eSTreeItem != null)
			{
				eSTreeItem.SortNo++;
			}
			ESTreeItem eSTreeItem2 = ESTreeList[num].Childern.SingleOrDefault((ESTreeItem l) => l.ID == id);
			if (eSTreeItem2 != null)
			{
				eSTreeItem2.SortNo--;
			}
			ESTreeList[num].Childern.Sort((ESTreeItem x) => x.SortNo);
			DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
			if (currentDesignerViewModel != null)
			{
				string ElementName = GetElementName();
				EventScriptItem eventScriptItem = currentDesignerViewModel.EventScriptList.SingleOrDefault((EventScriptItem l) => l.EventType == eventtypevalue && l.ElementName == ElementName && l.NO == sortno - 1);
				if (eventScriptItem != null)
				{
					eventScriptItem.NO++;
				}
				EventScriptItem eventScriptItem2 = currentDesignerViewModel.EventScriptList.SingleOrDefault((EventScriptItem l) => l.EventType == eventtypevalue && l.ElementName == ElementName && l.ID == id.ToString());
				if (eventScriptItem2 != null)
				{
					eventScriptItem2.NO--;
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("ESTreeMenuItem_MoveUpFun(" + sender?.ToString() + "," + e?.ToString() + ") 模型树移动方法:上移出现异常", exception);
		}
	}

	public void ESTreeMenuItem_MoveDownFun(object sender, RoutedEventArgs e)
	{
		try
		{
			if (ESTreeView == null || CurrentESTreeItem == null)
			{
				return;
			}
			int num = CurrentESTreeItem.ItemType - 1;
			if (num > 4)
			{
				num -= 5;
			}
			int sortno = CurrentESTreeItem.SortNo;
			Guid id = CurrentESTreeItem.ID;
			string eventtypevalue = GetTypeSting(CurrentESTreeItem.ItemType);
			ESTreeItem eSTreeItem = ESTreeList[num].Childern.SingleOrDefault((ESTreeItem l) => l.SortNo == sortno + 1);
			if (eSTreeItem != null)
			{
				eSTreeItem.SortNo--;
			}
			ESTreeItem eSTreeItem2 = ESTreeList[num].Childern.SingleOrDefault((ESTreeItem l) => l.ID == id);
			if (eSTreeItem2 != null)
			{
				eSTreeItem2.SortNo++;
			}
			ESTreeList[num].Childern.Sort((ESTreeItem x) => x.SortNo);
			DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
			if (currentDesignerViewModel != null)
			{
				string ElementName = GetElementName();
				EventScriptItem eventScriptItem = currentDesignerViewModel.EventScriptList.SingleOrDefault((EventScriptItem l) => l.EventType == eventtypevalue && l.ElementName == ElementName && l.NO == sortno + 1);
				if (eventScriptItem != null)
				{
					eventScriptItem.NO--;
				}
				EventScriptItem eventScriptItem2 = currentDesignerViewModel.EventScriptList.SingleOrDefault((EventScriptItem l) => l.EventType == eventtypevalue && l.ElementName == ElementName && l.ID == id.ToString());
				if (eventScriptItem2 != null)
				{
					eventScriptItem2.NO++;
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("ESTreeMenuItem_MoveDownFun(" + sender?.ToString() + "," + e?.ToString() + ") 模型树移动方法:下移出现异常", exception);
		}
	}

	public void ESTreeMenuItem_DeleteFun(object sender, RoutedEventArgs e)
	{
		if (SYCMessageBox.Show("是否删除当前选中项？", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
		{
			return;
		}
		int num = CurrentESTreeItem.ItemType - 1;
		if (num > 4)
		{
			num -= 5;
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			EventScriptItem item = currentDesignerViewModel.EventScriptList.SingleOrDefault((EventScriptItem l) => l.ID == CurrentESTreeItem.ID.ToString());
			currentDesignerViewModel.EventScriptList.Remove(item);
		}
		ESTreeList[num].Childern.Remove(CurrentESTreeItem);
	}

	private bool CheckCanResetScriptName(string argID, string argItemType, string argElementName, string argScriptName)
	{
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null && currentDesignerViewModel.EventScriptList.Where((EventScriptItem l) => l.ID != argID && l.ElementName == argElementName && l.ScriptName == argScriptName).Count() > 0)
		{
			return false;
		}
		return true;
	}

	private string GetElementName()
	{
		string result = "";
		if (SelectFrameworkElement != null)
		{
			result = SelectFrameworkElement.Name;
		}
		else if (SelectContentControlFrameworkElement != null)
		{
			result = SelectContentControlFrameworkElement.Name;
		}
		return result;
	}

	private string GetElementType()
	{
		string result = "";
		if (SelectFrameworkElement != null)
		{
			result = SelectFrameworkElement.GetType().Name;
		}
		else if (SelectContentControlFrameworkElement != null)
		{
			result = SelectContentControlFrameworkElement.GetType().Name;
		}
		return result;
	}

	private int GetTypeInt(string argKey)
	{
		return argKey switch
		{
			"MouseLeftButtonDown" => 1, 
			"MouseLeftButtonUp" => 2, 
			"MouseRightButtonDown" => 3, 
			"MouseRightButtonUp" => 4, 
			"MouseDoubleClick" => 5, 
			"InitView" => 6, 
			"ShowView" => 7, 
			"ExitView" => 8, 
			_ => 0, 
		};
	}

	private string GetTypeSting(int argValue)
	{
		return argValue switch
		{
			1 => "MouseLeftButtonDown", 
			2 => "MouseLeftButtonUp", 
			3 => "MouseRightButtonDown", 
			4 => "MouseRightButtonUp", 
			5 => "MouseDoubleClick", 
			6 => "InitView", 
			7 => "ShowView", 
			8 => "ExitView", 
			_ => "", 
		};
	}

	public void SelectComboboxRange()
	{
		Grid grid = SelectContentControl.Content as Grid;
		FrameworkElement content = (FrameworkElement)grid.Children[0];
		if (content == null)
		{
			return;
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel == null)
		{
			return;
		}
		AssociateComboBoxSouceItem SouceItem = null;
		AssociateComboBoxItem associateComboBoxItem = currentDesignerViewModel.ComboBoxList.SingleOrDefault((AssociateComboBoxItem l) => l.ElementName == content.Name);
		if (associateComboBoxItem != null)
		{
			SouceItem = associateComboBoxItem.SoucesItem;
		}
		AssociateComboboxSelectDataSetViewModel associateComboboxSelectDataSetViewModel = new AssociateComboboxSelectDataSetViewModel(WindowManager, ViewManager, SouceItem, "选择可选范围");
		if (associateComboBoxItem?.SoucesItem != null && associateComboboxSelectDataSetViewModel.IsSysSet(associateComboBoxItem.SoucesItem.Id))
		{
			AssociateComboboxSelectDataSetClass associateComboboxSelectDataSetClass = associateComboboxSelectDataSetViewModel.TreeList.FirstOrDefault((AssociateComboboxSelectDataSetClass x) => x.Id == DataSourceItem.sysId);
			if (associateComboboxSelectDataSetClass != null)
			{
				AssociateComboboxSelectDataSetClass associateComboboxSelectDataSetClass2 = associateComboboxSelectDataSetClass.Childern.FirstOrDefault((AssociateComboboxSelectDataSetClass x) => x.Id == SouceItem.Id);
				if (associateComboboxSelectDataSetClass2 != null)
				{
					associateComboboxSelectDataSetClass2.ItemSelected = true;
					associateComboboxSelectDataSetViewModel.CurrentTreeItem = associateComboboxSelectDataSetClass2;
				}
			}
		}
		if (WindowManager.ShowDialog(associateComboboxSelectDataSetViewModel) ?? true)
		{
			ComboboxRangeText = associateComboboxSelectDataSetViewModel.SelectedItem.Name;
			string defaultShowText = "全部";
			if (associateComboBoxItem != null)
			{
				associateComboBoxItem.SoucesItem = associateComboboxSelectDataSetViewModel.SelectedItem;
				associateComboBoxItem.SoucesShowText = associateComboboxSelectDataSetViewModel.SelectedItem.Name;
			}
			else
			{
				associateComboBoxItem = new AssociateComboBoxItem
				{
					ElementName = content.Name,
					ID = Guid.NewGuid().ToString(),
					SoucesItem = associateComboboxSelectDataSetViewModel.SelectedItem,
					SoucesShowText = associateComboboxSelectDataSetViewModel.SelectedItem.Name
				};
				currentDesignerViewModel.ComboBoxList.Add(associateComboBoxItem);
			}
			if (associateComboBoxItem?.SoucesItem != null && associateComboboxSelectDataSetViewModel.IsSysSet(associateComboBoxItem.SoucesItem.Id) && associateComboboxSelectDataSetViewModel.SelectedItem.Name == "时间单位")
			{
				string text = (ComboboxSelectText = "小时");
				defaultShowText = text;
			}
			if (associateComboboxSelectDataSetViewModel.IsSysSet(associateComboBoxItem.SoucesItem.Id) && associateComboboxSelectDataSetViewModel.SelectedItem.Name == "配方")
			{
				string text = (ComboboxSelectText = GetFirstFormula());
				defaultShowText = text;
			}
			associateComboBoxItem.DefaultShowText = defaultShowText;
		}
	}

	private string GetFirstFormula()
	{
		using ScmsDbContext scmsDbContext = new ScmsDbContext();
		return (from x in scmsDbContext.SCMSFormula.AsNoTracking()
			orderby x.CreateTime
			select x.Name).FirstOrDefault();
	}

	public void SelectComboboxSelect()
	{
		Grid grid = SelectContentControl.Content as Grid;
		FrameworkElement content = (FrameworkElement)grid.Children[0];
		if (content == null)
		{
			return;
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel == null)
		{
			return;
		}
		AssociateComboBoxSouceItem associateComboBoxSouceItem = null;
		string argDefaultShowText = "全部";
		bool argFalg = true;
		AssociateComboBoxItem associateComboBoxItem = currentDesignerViewModel.ComboBoxList.SingleOrDefault((AssociateComboBoxItem l) => l.ElementName == content.Name);
		if (associateComboBoxItem != null)
		{
			associateComboBoxSouceItem = associateComboBoxItem.SoucesItem;
			argDefaultShowText = associateComboBoxItem.DefaultShowText;
			if (associateComboBoxItem.SoucesItem != null && associateComboBoxItem.SoucesItem.Name == "配方")
			{
				argFalg = false;
			}
		}
		if (associateComboBoxSouceItem != null)
		{
			AssociateComboboxDefaultSelectViewModel associateComboboxDefaultSelectViewModel = new AssociateComboboxDefaultSelectViewModel(WindowManager, ViewManager, "选择初始选中项", associateComboBoxSouceItem, argDefaultShowText, argFalg);
			if (WindowManager.ShowDialog(associateComboboxDefaultSelectViewModel) ?? true)
			{
				ComboboxSelectText = associateComboboxDefaultSelectViewModel.SelectDefault;
				if (associateComboBoxItem != null)
				{
					associateComboBoxItem.DefaultShowText = associateComboboxDefaultSelectViewModel.SelectDefault;
				}
			}
		}
		else
		{
			SYCMessageBox.Show("请先选择该控件的可选范围！");
		}
	}

	public void RefreshAssociateVisibility()
	{
		EventVisibility = Visibility.Visible;
		NumericalVisibility = Visibility.Collapsed;
		if (MultiContentControlAmount == 1)
		{
			FrameworkElement frameworkElement = (FrameworkElement)(SelectContentControl.Content as Grid).Children[0];
			if (frameworkElement is ComboBox)
			{
				DateTimePickerVisibility = Visibility.Collapsed;
				ComboBoxVisibility = Visibility.Visible;
				TextImportVisibility = Visibility.Collapsed;
			}
			else if (frameworkElement is AssociateDateTimePicker)
			{
				DateTimePickerVisibility = Visibility.Visible;
				ComboBoxVisibility = Visibility.Collapsed;
				TextImportVisibility = Visibility.Collapsed;
			}
			else if (frameworkElement is TextImport)
			{
				DateTimePickerVisibility = Visibility.Collapsed;
				ComboBoxVisibility = Visibility.Collapsed;
				TextImportVisibility = Visibility.Visible;
			}
			else if (frameworkElement is AssociateNumerical)
			{
				DateTimePickerVisibility = Visibility.Collapsed;
				ComboBoxVisibility = Visibility.Collapsed;
				TextImportVisibility = Visibility.Collapsed;
				NumericalVisibility = Visibility.Visible;
			}
			else if (frameworkElement is ProductFlowWraper)
			{
				DateTimePickerVisibility = Visibility.Collapsed;
				ComboBoxVisibility = Visibility.Collapsed;
				TextImportVisibility = Visibility.Collapsed;
				NumericalVisibility = Visibility.Collapsed;
				AuthorityControlVisibility = Visibility.Visible;
				EventVisibility = Visibility.Visible;
			}
			else
			{
				DateTimePickerVisibility = Visibility.Collapsed;
				ComboBoxVisibility = Visibility.Collapsed;
				TextImportVisibility = Visibility.Collapsed;
			}
		}
		else
		{
			DateTimePickerVisibility = Visibility.Collapsed;
			ComboBoxVisibility = Visibility.Collapsed;
			TextImportVisibility = Visibility.Collapsed;
			if (MultiContentControlAmount > 1)
			{
				EventVisibility = Visibility.Collapsed;
			}
		}
	}

	public void RefreshAssociateAttributes()
	{
		if (MultiContentControlAmount != 1)
		{
			return;
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel == null)
		{
			return;
		}
		Grid grid = SelectContentControl.Content as Grid;
		FrameworkElement content = (FrameworkElement)grid.Children[0];
		if (content is ComboBox)
		{
			ComboboxRangeText = null;
			ComboboxSelectText = "全部";
			AssociateComboBoxItem associateComboBoxItem = currentDesignerViewModel.ComboBoxList.FirstOrDefault((AssociateComboBoxItem l) => l.ElementName == content.Name);
			if (associateComboBoxItem != null)
			{
				ComboboxRangeText = associateComboBoxItem.SoucesShowText;
				ComboboxSelectText = associateComboBoxItem.DefaultShowText;
			}
		}
		else if (content is AssociateDateTimePicker)
		{
			AssociateDateTimePickerItem[] array = currentDesignerViewModel.AssociateDateTimePickerList.Where((AssociateDateTimePickerItem l) => l.ElementName == content.Name).ToArray();
			AssociateDateTimePickerItem[] array2 = array;
			foreach (AssociateDateTimePickerItem associateDateTimePickerItem in array2)
			{
				if (array != null)
				{
					DateTimePicker = associateDateTimePickerItem;
				}
				else
				{
					DateTimePicker = new AssociateDateTimePickerItem();
				}
			}
		}
		else
		{
			if (!(content is TextImport))
			{
				return;
			}
			TextImportItem[] array3 = currentDesignerViewModel.TextImportList.Where((TextImportItem l) => l.ElementName == content.Name).ToArray();
			TextImportItem[] array4 = array3;
			foreach (TextImportItem textImportItem in array4)
			{
				if (array3 != null)
				{
					TIMatchTypeItem = textImportItem.MatchType;
					TIHitText = textImportItem.HitText;
				}
				else
				{
					ComboboxRangeText = "模糊匹配";
					ComboboxSelectText = "请输入关键字查询";
				}
			}
		}
	}

	public void SetDTPInitialTime()
	{
		HasFocus = false;
		if (MultiContentControlAmount != 1)
		{
			return;
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel == null)
		{
			return;
		}
		Grid grid = SelectContentControl.Content as Grid;
		FrameworkElement content = (FrameworkElement)grid.Children[0];
		if (content is AssociateDateTimePicker)
		{
			currentDesignerViewModel.AssociateDateTimePickerList.SingleOrDefault((AssociateDateTimePickerItem l) => l.ElementName == content.Name);
		}
	}

	public void SelectNumerical()
	{
		Grid grid = SelectContentControl.Content as Grid;
		FrameworkElement content = (FrameworkElement)grid.Children[0];
		if (content == null)
		{
			return;
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel == null)
		{
			return;
		}
		AssociateNumericalEntity associateNumericalEntity = currentDesignerViewModel.AssociateNumericalList.SingleOrDefault((AssociateNumericalEntity l) => l.ElementName == content.Name);
		AssociateNumericalConditionViewModel associateNumericalConditionViewModel = new AssociateNumericalConditionViewModel(WindowManager, ViewManager, associateNumericalEntity.SelectableComparerTypes.ToArray());
		if (WindowManager.ShowDialog(associateNumericalConditionViewModel) ?? true)
		{
			associateNumericalEntity.SelectableComparerTypes.Clear();
			NumericalComparerTypes[] selectedComparerTypes = associateNumericalConditionViewModel.SelectedComparerTypes;
			foreach (NumericalComparerTypes item in selectedComparerTypes)
			{
				associateNumericalEntity.SelectableComparerTypes.Add(item);
			}
		}
	}

	public void SetTIMatchType()
	{
		HasFocus = false;
		if (MultiContentControlAmount != 1)
		{
			return;
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel == null)
		{
			return;
		}
		Grid grid = SelectContentControl.Content as Grid;
		FrameworkElement content = (FrameworkElement)grid.Children[0];
		if (content is TextImport)
		{
			TextImportItem textImportItem = currentDesignerViewModel.TextImportList.SingleOrDefault((TextImportItem l) => l.ElementName == content.Name);
			if (textImportItem != null)
			{
				textImportItem.MatchType = TIMatchTypeItem;
			}
		}
	}

	public void SetTIHitText()
	{
		HasFocus = false;
		if (MultiContentControlAmount != 1)
		{
			return;
		}
		DependencyProperty[] argDependencyProperty = new DependencyProperty[1] { TextImport.HitTextProperty };
		DevelopmentViewModel.CurrentDesignerViewModel.UndoBuff.AddCommand(new ModifyGraphicsObject(UIElementList, argDependencyProperty));
		foreach (KeyValuePair<string, UIElement> item in UIElementDic)
		{
			CP.SetProperty(item.Key, "HitText", TIHitText);
		}
		DevelopmentViewModel.CurrentDesignerViewModel.ModifiedState = true;
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel == null)
		{
			return;
		}
		Grid grid = SelectContentControl.Content as Grid;
		FrameworkElement content = (FrameworkElement)grid.Children[0];
		if (content is TextImport)
		{
			TextImportItem textImportItem = currentDesignerViewModel.TextImportList.SingleOrDefault((TextImportItem l) => l.ElementName == content.Name);
			if (textImportItem != null)
			{
				textImportItem.HitText = TIHitText;
			}
		}
	}

	public void GoEditView(object sender, EventArgs e)
	{
		if (sender is FrameworkElement)
		{
			FrameworkElement frameworkElement = (FrameworkElement)sender;
			if (frameworkElement.Tag is ESTreeItem)
			{
				CurrentESTreeItem = (ESTreeItem)frameworkElement.Tag;
			}
		}
		ESTreeMenuItem_EditFun(null, null);
	}

	public void GoNewView(object sender, EventArgs e)
	{
		if (sender is FrameworkElement)
		{
			FrameworkElement frameworkElement = (FrameworkElement)sender;
			if (frameworkElement.Tag is ESTreeItem)
			{
				CurrentESTreeItem = (ESTreeItem)frameworkElement.Tag;
			}
		}
		ESTreeMenuItem_AddFun(null, null);
	}

	public void RootMouseDownCheck(object sender, MouseEventArgs e)
	{
		if (!(sender is Grid))
		{
			return;
		}
		foreach (object child in (sender as Grid).Children)
		{
			if (child is Button)
			{
				Button button = (Button)child;
				if (prevButton != null)
				{
					prevButton.Opacity = 0.0;
				}
				button.Opacity = 1.0;
				prevButton = button;
			}
		}
	}

	public void ChildMouseDownCheck(object sender, MouseEventArgs e)
	{
	}

	public void Showx(object sender, MouseEventArgs e)
	{
		if (!(sender is Grid))
		{
			return;
		}
		foreach (object child in (sender as Grid).Children)
		{
			if (child is Button)
			{
				((Button)child).Opacity = 1.0;
			}
		}
	}

	public void Hidex(object sender, MouseEventArgs e)
	{
		if (!(sender is Grid))
		{
			return;
		}
		foreach (object child in (sender as Grid).Children)
		{
			if (child is Button)
			{
				((Button)child).Opacity = 0.0;
			}
		}
	}
}
