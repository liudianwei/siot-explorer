using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using CommonLanguageHelper;
using ElementFinder;

namespace SYCUserControl;

public partial class AlarmUserControl : UserControl, IComponentConnector
{
	public static readonly DependencyProperty LangProperty = DependencyProperty.Register("Lang", typeof(string), typeof(AlarmUserControl), new PropertyMetadata("zh", OnPropertyChangedCallback));

	public static readonly DependencyProperty LangNoProperty = DependencyProperty.Register("LangNo", typeof(string), typeof(AlarmUserControl), new PropertyMetadata("序号"));

	public static readonly DependencyProperty LangAlarmInfoProperty = DependencyProperty.Register("LangAlarmInfo", typeof(string), typeof(AlarmUserControl), new PropertyMetadata("报警信息"));

	public static readonly DependencyProperty LangNoAlarmProperty = DependencyProperty.Register("LangNoAlarm", typeof(string), typeof(AlarmUserControl), new PropertyMetadata("暂无报警信息"));

	public static readonly DependencyProperty LangCurrentAlarmAmonutProperty = DependencyProperty.Register("LangCurrentAlarmAmonut", typeof(string), typeof(AlarmUserControl), new PropertyMetadata("当前报警数："));

	public static readonly DependencyProperty HeaderTextDecorationsProperty = DependencyProperty.Register("HeaderTextDecorations", typeof(TextDecorationCollection), typeof(AlarmUserControl), new PropertyMetadata(null));

	public static readonly DependencyProperty HeaderForegroundProperty = DependencyProperty.Register("HeaderForeground", typeof(Brush), typeof(AlarmUserControl), new PropertyMetadata(Brushes.White));

	public static readonly DependencyProperty HeaderFontWeightProperty = DependencyProperty.Register("HeaderFontWeight", typeof(FontWeight), typeof(AlarmUserControl), new PropertyMetadata(FontWeights.Normal));

	public static readonly DependencyProperty HeaderFontFamilyProperty = DependencyProperty.Register("HeaderFontFamily", typeof(FontFamily), typeof(AlarmUserControl), new PropertyMetadata(new FontFamily(new Uri("pack://application:,,,/"), "./Resources/#思源黑体 CN Normal")));

	public static readonly DependencyProperty HeaderFontSizeProperty = DependencyProperty.Register("HeaderFontSize", typeof(double), typeof(AlarmUserControl), new PropertyMetadata(14.0));

	public static readonly DependencyProperty WraperBackgroundProperty = DependencyProperty.Register("WraperBackground", typeof(Brush), typeof(AlarmUserControl), new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#090d2c"))));

	public static readonly DependencyProperty ItemBackgroundProperty = DependencyProperty.Register("ItemBackground", typeof(Brush), typeof(AlarmUserControl), new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0f2151"))));

	public static readonly DependencyProperty OutWraperCornerRadiusProperty = DependencyProperty.Register("OutWraperCornerRadius", typeof(CornerRadius), typeof(AlarmUserControl), new PropertyMetadata(new CornerRadius(10.0)));

	public static readonly DependencyProperty WraperCornerRadiusProperty = DependencyProperty.Register("WraperCornerRadius", typeof(CornerRadius), typeof(AlarmUserControl), new PropertyMetadata(new CornerRadius(10.0)));

	public static readonly DependencyProperty TextDecorationsProperty = DependencyProperty.Register("TextDecorations", typeof(TextDecorationCollection), typeof(AlarmUserControl), new PropertyMetadata(null));

	public static readonly DependencyProperty WraperBorderThicknessProperty = DependencyProperty.Register("WraperBorderThickness", typeof(Thickness), typeof(AlarmUserControl), new PropertyMetadata(new Thickness(1.0)));

	public static readonly DependencyProperty WraperBorderBrushProperty = DependencyProperty.Register("WraperBorderBrush", typeof(Brush), typeof(AlarmUserControl), new PropertyMetadata(new LinearGradientBrush
	{
		StartPoint = new Point(0.0, 0.0),
		EndPoint = new Point(1.0, 0.0),
		GradientStops = new GradientStopCollection
		{
			new GradientStop((Color)ColorConverter.ConvertFromString("#1b4390"), 0.0),
			new GradientStop((Color)ColorConverter.ConvertFromString("#225fc2"), 0.5),
			new GradientStop((Color)ColorConverter.ConvertFromString("#1b4390"), 1.0)
		}
	}));

	public static readonly DependencyProperty NoAlarmInfoVisibilityProperty = DependencyProperty.Register("NoAlarmInfoVisibility", typeof(Visibility), typeof(AlarmUserControl), new PropertyMetadata(Visibility.Visible));

	public static readonly DependencyProperty DataGridHeadersVisibilityProperty = DependencyProperty.Register("DataGridHeadersVisibility", typeof(DataGridHeadersVisibility), typeof(AlarmUserControl), new PropertyMetadata(DataGridHeadersVisibility.All));

	public static readonly DependencyProperty NOVisibilityProperty = DependencyProperty.Register("NOVisibility", typeof(Visibility), typeof(AlarmUserControl), new PropertyMetadata(Visibility.Visible));

	public static readonly DependencyProperty DateTimeVisibilityProperty = DependencyProperty.Register("DateTimeVisibility", typeof(Visibility), typeof(AlarmUserControl), new PropertyMetadata(Visibility.Visible));

	public static readonly DependencyProperty InfoVisibilityProperty = DependencyProperty.Register("InfoVisibility", typeof(Visibility), typeof(AlarmUserControl), new PropertyMetadata(Visibility.Visible));

	public static readonly DependencyProperty AlarmInfosProperty = DependencyProperty.Register("AlarmInfos", typeof(AlarmInfoCollection), typeof(AlarmUserControl), new PropertyMetadata(AlarmInfosPropertyChanged));

	public static readonly DependencyProperty UnconfirmedAlarmAmountProperty = DependencyProperty.Register("UnconfirmedAlarmAmount", typeof(int), typeof(AlarmUserControl), new PropertyMetadata(0));

	public static readonly DependencyProperty AlarmAmountProperty = DependencyProperty.Register("AlarmAmount", typeof(int), typeof(AlarmUserControl), new PropertyMetadata(0));

	public static readonly DependencyProperty AlarmAmountVisibilityProperty = DependencyProperty.Register("AlarmAmountVisibility", typeof(Visibility), typeof(AlarmUserControl), new PropertyMetadata(Visibility.Visible));

	public static readonly DependencyProperty HasSelectAlarmProperty = DependencyProperty.Register("HasSelectAlarm", typeof(bool), typeof(AlarmUserControl), new PropertyMetadata(false));

	public static readonly RoutedEvent ItemConfirmEvent = EventManager.RegisterRoutedEvent("ItemConfirm", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventArgs<object>), typeof(AlarmUserControl));

	public static readonly DependencyProperty SelectedItemsProperty = DependencyProperty.Register("SelectedItems", typeof(List<Guid>), typeof(AlarmUserControl), new PropertyMetadata(null));

	private DataGrid dataGrid;

	public string Lang
	{
		get
		{
			return (string)GetValue(LangProperty);
		}
		set
		{
			SetValue(LangProperty, value);
		}
	}

	public string LangNo
	{
		get
		{
			return (string)GetValue(LangNoProperty);
		}
		set
		{
			SetValue(LangNoProperty, value);
		}
	}

	public string LangAlarmInfo
	{
		get
		{
			return (string)GetValue(LangAlarmInfoProperty);
		}
		set
		{
			SetValue(LangAlarmInfoProperty, value);
		}
	}

	public string LangNoAlarm
	{
		get
		{
			return (string)GetValue(LangNoAlarmProperty);
		}
		set
		{
			SetValue(LangNoAlarmProperty, value);
		}
	}

	public string LangCurrentAlarmAmonut
	{
		get
		{
			return (string)GetValue(LangCurrentAlarmAmonutProperty);
		}
		set
		{
			SetValue(LangCurrentAlarmAmonutProperty, value);
		}
	}

	public Brush WraperBorderBrush
	{
		get
		{
			return (Brush)GetValue(WraperBorderBrushProperty);
		}
		set
		{
			SetValue(WraperBorderBrushProperty, value);
		}
	}

	public Thickness WraperBorderThickness
	{
		get
		{
			return (Thickness)GetValue(WraperBorderThicknessProperty);
		}
		set
		{
			SetValue(WraperBorderThicknessProperty, value);
		}
	}

	public TextDecorationCollection TextDecorations
	{
		get
		{
			return (TextDecorationCollection)GetValue(TextDecorationsProperty);
		}
		set
		{
			SetValue(TextDecorationsProperty, value);
		}
	}

	public CornerRadius OutWraperCornerRadius
	{
		get
		{
			return (CornerRadius)GetValue(OutWraperCornerRadiusProperty);
		}
		set
		{
			SetValue(OutWraperCornerRadiusProperty, value);
		}
	}

	public CornerRadius WraperCornerRadius
	{
		get
		{
			return (CornerRadius)GetValue(WraperCornerRadiusProperty);
		}
		set
		{
			SetValue(WraperCornerRadiusProperty, value);
		}
	}

	public Brush ItemBackground
	{
		get
		{
			return (Brush)GetValue(ItemBackgroundProperty);
		}
		set
		{
			SetValue(ItemBackgroundProperty, value);
		}
	}

	public Brush WraperBackground
	{
		get
		{
			return (Brush)GetValue(WraperBackgroundProperty);
		}
		set
		{
			SetValue(WraperBackgroundProperty, value);
		}
	}

	public double HeaderFontSize
	{
		get
		{
			return (double)GetValue(HeaderFontSizeProperty);
		}
		set
		{
			SetValue(HeaderFontSizeProperty, value);
		}
	}

	public FontFamily HeaderFontFamily
	{
		get
		{
			return (FontFamily)GetValue(HeaderFontFamilyProperty);
		}
		set
		{
			SetValue(HeaderFontFamilyProperty, value);
		}
	}

	public FontWeight HeaderFontWeight
	{
		get
		{
			return (FontWeight)GetValue(HeaderFontWeightProperty);
		}
		set
		{
			SetValue(HeaderFontWeightProperty, value);
		}
	}

	public Brush HeaderForeground
	{
		get
		{
			return (Brush)GetValue(HeaderForegroundProperty);
		}
		set
		{
			SetValue(HeaderForegroundProperty, value);
		}
	}

	public TextDecorationCollection HeaderTextDecorations
	{
		get
		{
			return (TextDecorationCollection)GetValue(HeaderTextDecorationsProperty);
		}
		set
		{
			SetValue(HeaderTextDecorationsProperty, value);
		}
	}

	public bool IsUnderline { get; set; }

	[Browsable(true)]
	[Category("Appearance")]
	[Description("无报警信息可见性")]
	public Visibility NoAlarmInfoVisibility
	{
		get
		{
			return (Visibility)GetValue(NoAlarmInfoVisibilityProperty);
		}
		set
		{
			SetValue(NoAlarmInfoVisibilityProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("设置表头可见性")]
	public DataGridHeadersVisibility DataGridHeadersVisibility
	{
		get
		{
			return (DataGridHeadersVisibility)GetValue(DataGridHeadersVisibilityProperty);
		}
		set
		{
			SetValue(DataGridHeadersVisibilityProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("设置序号可见性")]
	public Visibility NOVisibility
	{
		get
		{
			return (Visibility)GetValue(NOVisibilityProperty);
		}
		set
		{
			SetValue(NOVisibilityProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("设置报警时间可见性")]
	public Visibility DateTimeVisibility
	{
		get
		{
			return (Visibility)GetValue(DateTimeVisibilityProperty);
		}
		set
		{
			SetValue(DateTimeVisibilityProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("设置报警信息可见性")]
	public Visibility InfoVisibility
	{
		get
		{
			return (Visibility)GetValue(InfoVisibilityProperty);
		}
		set
		{
			SetValue(InfoVisibilityProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("设置报警信息")]
	public AlarmInfoCollection AlarmInfos
	{
		get
		{
			return (AlarmInfoCollection)GetValue(AlarmInfosProperty);
		}
		set
		{
			SetValue(AlarmInfosProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("未确认报警数量")]
	public int UnconfirmedAlarmAmount
	{
		get
		{
			return (int)GetValue(UnconfirmedAlarmAmountProperty);
		}
		set
		{
			SetValue(UnconfirmedAlarmAmountProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("报警数量")]
	public int AlarmAmount
	{
		get
		{
			return (int)GetValue(AlarmAmountProperty);
		}
		set
		{
			SetValue(AlarmAmountProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("设置报警数量可见性")]
	public Visibility AlarmAmountVisibility
	{
		get
		{
			return (Visibility)GetValue(AlarmAmountVisibilityProperty);
		}
		set
		{
			SetValue(AlarmAmountVisibilityProperty, value);
		}
	}

	[Browsable(true)]
	[Category("Appearance")]
	[Description("是否选中报警")]
	public bool HasSelectAlarm
	{
		get
		{
			return (bool)GetValue(HasSelectAlarmProperty);
		}
		set
		{
			SetValue(HasSelectAlarmProperty, value);
		}
	}

	public List<Guid> SelectedItems
	{
		get
		{
			return (List<Guid>)GetValue(SelectedItemsProperty);
		}
		set
		{
			SetValue(SelectedItemsProperty, value);
		}
	}

	public event RoutedEventHandler ItemConfirm
	{
		add
		{
			AddHandler(ItemConfirmEvent, value);
		}
		remove
		{
			RemoveHandler(ItemConfirmEvent, value);
		}
	}

	private static void OnPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is AlarmUserControl uc)
		{
			uc.RefreshLang();
		}
	}

	public void UpdateColumn(TextDecorationCollection coll)
	{
		if (dataGrid == null)
		{
			return;
		}
		coll = coll ?? new TextDecorationCollection();
		foreach (DataGridColumn column in dataGrid.Columns)
		{
			if (column.Header is TextBlock tbx)
			{
				tbx.TextDecorations = coll.Clone();
			}
		}
	}

	public static void AlarmInfosPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj == null || !(dobj is AlarmUserControl uc))
		{
			return;
		}
		object tmp = e.NewValue;
		if (tmp != null && tmp is AlarmInfoCollection)
		{
			AlarmInfoCollection list = tmp as AlarmInfoCollection;
			uc.UnconfirmedAlarmAmount = list.Count((AlarmInfo l) => l.IsUnconfirmedAlarm);
			uc.AlarmAmount = list.Count();
			if (uc.AlarmAmount > 0)
			{
				uc.NoAlarmInfoVisibility = Visibility.Collapsed;
			}
			else
			{
				uc.NoAlarmInfoVisibility = Visibility.Visible;
			}
		}
	}

	public AlarmUserControl()
	{
		InitializeComponent();
		FontFamily = new FontFamily(new Uri("pack://application:,,,/"), "./Resources/#思源黑体 CN Normal");
		Loaded += AlarmUserControl_Loaded;
	}

	private void AlarmUserControl_Loaded(object sender, RoutedEventArgs e)
	{
		FindCountAndBind();
	}

	public void StyleCopyTo(AlarmUserControl auc)
	{
		auc.Name = Name;
		auc.WraperBorderBrush = WraperBorderBrush;
		auc.WraperBorderThickness = WraperBorderThickness;
		auc.TextDecorations = TextDecorations;
		auc.WraperCornerRadius = WraperCornerRadius;
		auc.ItemBackground = ItemBackground;
		auc.WraperBackground = WraperBackground;
		auc.Foreground = Foreground;
		auc.FontFamily = FontFamily;
		auc.FontWeight = FontWeight;
		auc.FontSize = FontSize;
		auc.HeaderFontFamily = HeaderFontFamily;
		auc.HeaderFontSize = HeaderFontSize;
		auc.HeaderFontWeight = HeaderFontWeight;
		auc.HeaderForeground = HeaderForeground;
		auc.HeaderTextDecorations = HeaderTextDecorations;
		auc.Opacity = Opacity;
	}

	private void RaiseItemConfirmEvent()
	{
		RoutedEventArgs args = new RoutedEventArgs(ItemConfirmEvent, this);
		RaiseEvent(args);
	}

	public void FindCountAndBind()
	{
		if (dataGrid == null)
		{
			dataGrid = this.FindElement((DependencyObject x) => x is DataGrid) as DataGrid;
		}
		if (dataGrid != null)
		{
			dataGrid.SetBinding(ItemsControl.ItemsSourceProperty, new Binding("AlarmInfos")
			{
				Source = this
			});
		}
		if (this.FindElement((DependencyObject x) => x is FrameworkElement { Tag: var tag } && tag?.ToString() == "AlarmAmount") is FrameworkElement tbx)
		{
			tbx.SetBinding(TextBlock.TextProperty, "AlarmAmount");
		}
		this.FindElement((DependencyObject x) =>
		{
			if (x is TextBlock)
			{
				TextBlock textBlock = (TextBlock)x;
				if (textBlock.Tag?.ToString() != "noneBind")
				{
					textBlock.SetBinding(TextBlock.TextDecorationsProperty, new Binding("TextDecorations")
					{
						Source = this
					});
				}
				else
				{
					textBlock.SetBinding(TextBlock.TextDecorationsProperty, new Binding("HeaderTextDecorations")
					{
						Source = this
					});
				}
			}
			return false;
		});
		if (this.FindElement((DependencyObject x) => x is FrameworkElement && ((FrameworkElement)x).Tag?.ToString() == "Wraper") is FrameworkElement wraper)
		{
			wraper.SetBinding(Border.CornerRadiusProperty, new Binding("WraperCornerRadius")
			{
				Source = this
			});
			wraper.SetBinding(Border.BorderThicknessProperty, new Binding("WraperBorderThickness")
			{
				Source = this
			});
			wraper.SetBinding(Border.BorderBrushProperty, new Binding("WraperBorderBrush")
			{
				Source = this
			});
			wraper.SetBinding(Control.BackgroundProperty, new Binding("WraperBackground")
			{
				Source = this
			});
		}
	}

	private void btnConfirm_Click(object sender, RoutedEventArgs e)
	{
		List<Guid> list = new List<Guid>();
		IList selectedItems = dataGrid.SelectedItems;
		if (selectedItems != null)
		{
			foreach (object item in selectedItems)
			{
				AlarmInfo tmp = item as AlarmInfo;
				list.Add(tmp.ID);
			}
		}
		SelectedItems = list;
		RaiseItemConfirmEvent();
	}

	private void dataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		IList selectedItems = dataGrid.SelectedItems;
		if (selectedItems != null && selectedItems.Count > 0)
		{
			HasSelectAlarm = true;
		}
		else
		{
			HasSelectAlarm = false;
		}
	}

	private void Grid_Loaded(object sender, RoutedEventArgs e)
	{
		if (sender != null)
		{
			Grid grid = sender as Grid;
			if (DataGridHeadersVisibility == DataGridHeadersVisibility.All)
			{
				grid.Height = 36.0;
			}
			else
			{
				grid.Height = 0.0;
			}
		}
	}

	private void RefreshLang()
	{
		if (!string.IsNullOrEmpty(Lang))
		{
			LangNo = LanguageHelper.FindResource("AlarmRecord_HT_AlarmPointManageUC_SerialNumber");
			LangAlarmInfo = LanguageHelper.FindResource("AlarmRecord_Time_DataGrid_Information");
			LangNoAlarm = LanguageHelper.FindResource("AlarmRecord_NoAlarmInformation");
			LangCurrentAlarmAmonut = LanguageHelper.FindResource("AlarmRecord_CurrentNumberOfAlarms");
		}
	}
}
