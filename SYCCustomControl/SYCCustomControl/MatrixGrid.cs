using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace SYCCustomControl;

public class MatrixGrid : ContentControl
{
	private bool _isLoaded;

	public static readonly RoutedEvent MatrixGridDataChangedEvent;

	public static readonly RoutedEvent MatrixGridSelectChangedEvent;

	public static readonly DependencyProperty CanRefreshMatrixGridProperty;

	public static readonly DependencyProperty UseCellFillProperty;

	public static readonly DependencyProperty CellFillProperty;

	public static readonly DependencyProperty TextDecorationsProperty;

	public static readonly DependencyProperty AdjustmentValueProperty;

	public static readonly DependencyProperty TotalRowProperty;

	public static readonly DependencyProperty RowGroupAmountProperty;

	public static readonly DependencyProperty SpaceRowHeightProperty;

	public static readonly DependencyProperty TotalColumnProperty;

	public static readonly DependencyProperty ColumnGroupAmountProperty;

	public static readonly DependencyProperty SpaceColumnWidthProperty;

	public static readonly DependencyProperty MatrixGridRowDatasProperty;

	public static readonly DependencyProperty MatrixGridColumnDatasProperty;

	public static readonly DependencyProperty MatrixGridDatasProperty;

	public static readonly DependencyProperty CornerRadiusProperty;

	public static readonly DependencyProperty OuterShadowProperty;

	public static readonly DependencyProperty InnerShadowProperty;

	public static readonly DependencyProperty InnerShadowThicknessProperty;

	private Grid _grid;

	public bool CanRefreshMatrixGrid
	{
		get
		{
			return (bool)GetValue(CanRefreshMatrixGridProperty);
		}
		set
		{
			SetValue(CanRefreshMatrixGridProperty, value);
		}
	}

	public bool UseCellFill
	{
		get
		{
			return (bool)GetValue(UseCellFillProperty);
		}
		set
		{
			SetValue(UseCellFillProperty, value);
		}
	}

	public Brush CellFill
	{
		get
		{
			return (Brush)GetValue(CellFillProperty);
		}
		set
		{
			SetValue(CellFillProperty, value);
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

	public double AdjustmentValue
	{
		get
		{
			return (double)GetValue(AdjustmentValueProperty);
		}
		set
		{
			SetValue(AdjustmentValueProperty, value);
		}
	}

	public int TotalRow
	{
		get
		{
			return (int)GetValue(TotalRowProperty);
		}
		set
		{
			SetValue(TotalRowProperty, value);
		}
	}

	public int RowGroupAmount
	{
		get
		{
			return (int)GetValue(RowGroupAmountProperty);
		}
		set
		{
			SetValue(RowGroupAmountProperty, value);
		}
	}

	public double SpaceRowHeight
	{
		get
		{
			return (double)GetValue(SpaceRowHeightProperty);
		}
		set
		{
			SetValue(SpaceRowHeightProperty, value);
		}
	}

	public int TotalColumn
	{
		get
		{
			return (int)GetValue(TotalColumnProperty);
		}
		set
		{
			SetValue(TotalColumnProperty, value);
		}
	}

	public int ColumnGroupAmount
	{
		get
		{
			return (int)GetValue(ColumnGroupAmountProperty);
		}
		set
		{
			SetValue(ColumnGroupAmountProperty, value);
		}
	}

	public double SpaceColumnWidth
	{
		get
		{
			return (double)GetValue(SpaceColumnWidthProperty);
		}
		set
		{
			SetValue(SpaceColumnWidthProperty, value);
		}
	}

	public MatrixGridRowDataCollection MatrixGridRowDatas
	{
		get
		{
			return (MatrixGridRowDataCollection)GetValue(MatrixGridRowDatasProperty);
		}
		set
		{
			SetValue(MatrixGridRowDatasProperty, value);
		}
	}

	public MatrixGridColumnDataCollection MatrixGridColumnDatas
	{
		get
		{
			return (MatrixGridColumnDataCollection)GetValue(MatrixGridColumnDatasProperty);
		}
		set
		{
			SetValue(MatrixGridColumnDatasProperty, value);
		}
	}

	public MatrixGridDataCollection MatrixGridDatas
	{
		get
		{
			return (MatrixGridDataCollection)GetValue(MatrixGridDatasProperty);
		}
		set
		{
			SetValue(MatrixGridDatasProperty, value);
		}
	}

	public CornerRadius CornerRadius
	{
		get
		{
			return (CornerRadius)GetValue(CornerRadiusProperty);
		}
		set
		{
			SetValue(CornerRadiusProperty, value);
		}
	}

	public DropShadowEffect OuterShadow
	{
		get
		{
			return (DropShadowEffect)GetValue(OuterShadowProperty);
		}
		set
		{
			SetValue(OuterShadowProperty, value);
		}
	}

	public DropShadowEffect InnerShadow
	{
		get
		{
			return (DropShadowEffect)GetValue(InnerShadowProperty);
		}
		set
		{
			value.ShadowDepth = 0.0;
			SetValue(InnerShadowProperty, value);
		}
	}

	public Thickness InnerShadowThickness
	{
		get
		{
			return (Thickness)GetValue(InnerShadowThicknessProperty);
		}
		set
		{
			SetValue(InnerShadowThicknessProperty, value);
		}
	}

	public event RoutedEventHandler MatrixGridDataChanged
	{
		add
		{
			AddHandler(MatrixGridDataChangedEvent, value);
		}
		remove
		{
			RemoveHandler(MatrixGridDataChangedEvent, value);
		}
	}

	public event RoutedEventHandler MatrixGridSelectChanged
	{
		add
		{
			AddHandler(MatrixGridSelectChangedEvent, value);
		}
		remove
		{
			RemoveHandler(MatrixGridSelectChangedEvent, value);
		}
	}

	private static void OnCellFillPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is MatrixGrid matrix)
		{
			matrix.RefreshMatrixGrid();
		}
	}

	private static void OnTextDecorationsPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
	}

	private static void OnAdjustmentValuePropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is MatrixGrid matrix)
		{
			double value = 1.0;
			try
			{
				value = (double)e.NewValue;
			}
			catch
			{
			}
			matrix.RefreshMatrixGridDependencyProperty(MatrixGridReadWriteUpDown.AdjustmentValueProperty, value);
		}
	}

	private static void OnTotalRowPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is MatrixGrid matrix)
		{
			matrix.RefreshMatrixGridRowDatas();
		}
	}

	private static void OnRowGroupAmountPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is MatrixGrid matrix)
		{
			matrix.RefreshMatrixGridRowDatas();
		}
	}

	private static void OnSpaceRowHeightPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is MatrixGrid matrix)
		{
			matrix.RefreshMatrixGridRowDatas();
		}
	}

	private static void OnTotalColumnPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is MatrixGrid matrix)
		{
			matrix.RefreshMatrixGridColumnDatas();
		}
	}

	private static void OnColumnGroupAmountPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is MatrixGrid matrix)
		{
			matrix.RefreshMatrixGridColumnDatas();
		}
	}

	private static void OnSpaceColumnWidthPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is MatrixGrid matrix)
		{
			matrix.RefreshMatrixGridColumnDatas();
		}
	}

	private static void OnMatrixGridRowDatasPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is MatrixGrid matrix)
		{
			matrix.RefreshMatrixGrid();
		}
	}

	private static void OnMatrixGridColumnDatasPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is MatrixGrid matrix)
		{
			matrix.RefreshMatrixGrid();
		}
	}

	private static void OnMatrixGridDatasPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is MatrixGrid matrix)
		{
			matrix.RefreshMatrixGrid();
		}
	}

	static MatrixGrid()
	{
		MatrixGridDataChangedEvent = EventManager.RegisterRoutedEvent("MatrixGridDataChangedEvent", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventArgs<object>), typeof(MatrixGrid));
		MatrixGridSelectChangedEvent = EventManager.RegisterRoutedEvent("MatrixGridSelectChangedEvent", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventArgs<object>), typeof(MatrixGrid));
		CanRefreshMatrixGridProperty = DependencyProperty.Register("CanRefreshMatrixGrid", typeof(bool), typeof(MatrixGrid), new PropertyMetadata(true));
		UseCellFillProperty = DependencyProperty.Register("UseCellFill", typeof(bool), typeof(MatrixGrid), new PropertyMetadata(false));
		CellFillProperty = DependencyProperty.Register("CellFill", typeof(Brush), typeof(MatrixGrid), new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D5E0FA")), OnCellFillPropertyChangedCallback));
		TextDecorationsProperty = DependencyProperty.Register("TextDecorations", typeof(TextDecorationCollection), typeof(MatrixGrid), new PropertyMetadata(null, OnTextDecorationsPropertyChangedCallback));
		AdjustmentValueProperty = DependencyProperty.Register("AdjustmentValue", typeof(double), typeof(MatrixGrid), new PropertyMetadata(1.0, OnAdjustmentValuePropertyChangedCallback));
		TotalRowProperty = DependencyProperty.Register("TotalRow", typeof(int), typeof(MatrixGrid), new PropertyMetadata(1, OnTotalRowPropertyChangedCallback));
		RowGroupAmountProperty = DependencyProperty.Register("RowGroupAmount", typeof(int), typeof(MatrixGrid), new PropertyMetadata(1, OnRowGroupAmountPropertyChangedCallback));
		SpaceRowHeightProperty = DependencyProperty.Register("SpaceRowHeight", typeof(double), typeof(MatrixGrid), new PropertyMetadata(0.0, OnSpaceRowHeightPropertyChangedCallback));
		TotalColumnProperty = DependencyProperty.Register("TotalColumn", typeof(int), typeof(MatrixGrid), new PropertyMetadata(1, OnTotalColumnPropertyChangedCallback));
		ColumnGroupAmountProperty = DependencyProperty.Register("ColumnGroupAmount", typeof(int), typeof(MatrixGrid), new PropertyMetadata(1, OnColumnGroupAmountPropertyChangedCallback));
		SpaceColumnWidthProperty = DependencyProperty.Register("SpaceColumnWidth", typeof(double), typeof(MatrixGrid), new PropertyMetadata(0.0, OnSpaceColumnWidthPropertyChangedCallback));
		MatrixGridRowDatasProperty = DependencyProperty.Register("MatrixGridRowDatas", typeof(MatrixGridRowDataCollection), typeof(MatrixGrid), new PropertyMetadata(new MatrixGridRowDataCollection(), OnMatrixGridRowDatasPropertyChangedCallback));
		MatrixGridColumnDatasProperty = DependencyProperty.Register("MatrixGridColumnDatas", typeof(MatrixGridColumnDataCollection), typeof(MatrixGrid), new PropertyMetadata(new MatrixGridColumnDataCollection(), OnMatrixGridColumnDatasPropertyChangedCallback));
		MatrixGridDatasProperty = DependencyProperty.Register("MatrixGridDatas", typeof(MatrixGridDataCollection), typeof(MatrixGrid), new PropertyMetadata(new MatrixGridDataCollection(), OnMatrixGridDatasPropertyChangedCallback));
		CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(MatrixGrid), new PropertyMetadata(new CornerRadius(0.0)));
		OuterShadowProperty = DependencyProperty.Register("OuterShadow", typeof(DropShadowEffect), typeof(MatrixGrid), new PropertyMetadata(null));
		InnerShadowProperty = DependencyProperty.Register("InnerShadow", typeof(DropShadowEffect), typeof(MatrixGrid), new PropertyMetadata(null));
		InnerShadowThicknessProperty = DependencyProperty.Register("InnerShadowThickness", typeof(Thickness), typeof(MatrixGrid), new PropertyMetadata(new Thickness(0.0)));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(MatrixGrid), new FrameworkPropertyMetadata(typeof(MatrixGrid)));
	}

	public MatrixGrid()
	{
		DependencyPropertyDescriptor.FromProperty(Control.FontFamilyProperty, typeof(MatrixGrid)).AddValueChanged(this, (object s, EventArgs e) =>
		{
			RefreshMatrixGridDependencyProperty(Control.FontFamilyProperty, FontFamily);
		});
		DependencyPropertyDescriptor.FromProperty(Control.FontWeightProperty, typeof(MatrixGrid)).AddValueChanged(this, (object s, EventArgs e) =>
		{
			RefreshMatrixGridDependencyProperty(Control.FontWeightProperty, FontWeight);
		});
		DependencyPropertyDescriptor.FromProperty(TextDecorationsProperty, typeof(MatrixGrid)).AddValueChanged(this, (object s, EventArgs e) =>
		{
			RefreshMatrixGridDependencyProperty(TextBox.TextDecorationsProperty, TextDecorations);
			RefreshMatrixGridDependencyProperty(MatrixGridText.TextDecorationsProperty, TextDecorations);
		});
		DependencyPropertyDescriptor.FromProperty(Control.FontSizeProperty, typeof(MatrixGrid)).AddValueChanged(this, (object s, EventArgs e) =>
		{
			RefreshMatrixGridDependencyProperty(Control.FontSizeProperty, FontSize);
		});
		DependencyPropertyDescriptor.FromProperty(Control.ForegroundProperty, typeof(MatrixGrid)).AddValueChanged(this, (object s, EventArgs e) =>
		{
			RefreshMatrixGridDependencyProperty(Control.ForegroundProperty, Foreground);
		});
	}

	~MatrixGrid()
	{
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		Loaded += MatrixGrid_Loaded;
		SizeChanged += MatrixGrid_SizeChanged;
	}

	private void MatrixGrid_SizeChanged(object sender, SizeChangedEventArgs e)
	{
	}

	private void MatrixGrid_Loaded(object sender, RoutedEventArgs e)
	{
		_isLoaded = true;
		RefreshMatrixGrid();
	}

	public void RefreshMatrixGrid()
	{
		if (CanRefreshMatrixGrid && _isLoaded)
		{
			RefreshMatrixGridDatas();
			RefreshMatrixGridStyle();
		}
	}

	public void RefreshMatrixGridRowDatas()
	{
		MatrixGridRowDataCollection rowlist = new MatrixGridRowDataCollection();
		int amount = RowGroupAmount + 1;
		for (int i = 0; i < TotalRow; i++)
		{
			if ((i + 1) % amount == 0)
			{
				rowlist.Add(new MatrixGridRowData
				{
					Row = i,
					Height = SpaceRowHeight,
					HeightGridUnitType = GridUnitType.Pixel
				});
			}
			else
			{
				rowlist.Add(new MatrixGridRowData
				{
					Row = i,
					Height = 1.0
				});
			}
		}
		MatrixGridRowDatas = rowlist;
	}

	public void RefreshMatrixGridColumnDatas()
	{
		MatrixGridColumnDataCollection columnlist = new MatrixGridColumnDataCollection();
		int amount = ColumnGroupAmount + 1;
		for (int i = 0; i < TotalColumn; i++)
		{
			if ((i + 1) % amount == 0)
			{
				columnlist.Add(new MatrixGridColumnData
				{
					Column = i,
					Width = SpaceColumnWidth,
					WidthGridUnitType = GridUnitType.Pixel
				});
			}
			else
			{
				columnlist.Add(new MatrixGridColumnData
				{
					Column = i,
					Width = 1.0
				});
			}
		}
		MatrixGridColumnDatas = columnlist;
	}

	private void RefreshMatrixGridStyle()
	{
		RefreshMatrixGridDependencyProperty(Control.FontFamilyProperty, FontFamily);
		RefreshMatrixGridDependencyProperty(Control.FontWeightProperty, FontWeight);
		RefreshMatrixGridDependencyProperty(TextBox.TextDecorationsProperty, TextDecorations);
		RefreshMatrixGridDependencyProperty(MatrixGridText.TextDecorationsProperty, TextDecorations);
		RefreshMatrixGridDependencyProperty(Control.FontSizeProperty, FontSize);
		RefreshMatrixGridDependencyProperty(Control.ForegroundProperty, Foreground);
		if (UseCellFill)
		{
			RefreshMatrixGridDependencyProperty(Control.BackgroundProperty, CellFill);
		}
	}

	private void RefreshMatrixGridDatas()
	{
		if (MatrixGridDatas == null || MatrixGridDatas.Count <= 0)
		{
			return;
		}
		object content = Content;
		if (content != null && content is Grid grid)
		{
			SubReadWriteEvent();
			grid.Children.Clear();
			Grid grid2 = null;
		}
		_grid = new Grid();
		Content = _grid;
		int row = 0;
		int column = 0;
		if (MatrixGridRowDatas.Count > 0)
		{
			row = MatrixGridRowDatas.Max((MatrixGridRowData l) => l.Row);
		}
		if (MatrixGridColumnDatas.Count > 0)
		{
			column = MatrixGridColumnDatas.Max((MatrixGridColumnData l) => l.Column);
		}
		int r;
		for (r = 0; r <= row; r++)
		{
			MatrixGridRowData data = MatrixGridRowDatas.FirstOrDefault((MatrixGridRowData l) => l.Row == r);
			if (data != null)
			{
				_grid.RowDefinitions.Add(new RowDefinition
				{
					Height = new GridLength(data.Height, data.HeightGridUnitType)
				});
			}
			else
			{
				_grid.RowDefinitions.Add(new RowDefinition
				{
					Height = new GridLength(1.0, GridUnitType.Star)
				});
			}
		}
		int c;
		for (c = 0; c <= column; c++)
		{
			MatrixGridColumnData data2 = MatrixGridColumnDatas.FirstOrDefault((MatrixGridColumnData l) => l.Column == c);
			if (data2 != null)
			{
				_grid.ColumnDefinitions.Add(new ColumnDefinition
				{
					Width = new GridLength(data2.Width, data2.WidthGridUnitType)
				});
			}
			else
			{
				_grid.ColumnDefinitions.Add(new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				});
			}
		}
		for (int r2 = 0; r2 <= row; r2++)
		{
			int c2;
			for (c2 = 0; c2 <= column; c2++)
			{
				Thickness margin = new Thickness(1.0);
				UIElement ele = null;
				MatrixGridData item = MatrixGridDatas.FirstOrDefault((MatrixGridData l) => l.Row == r2 && l.Column == c2);
				if (item != null)
				{
					switch (item.CellType)
					{
					case CellType.MatrixGridText:
					{
						MatrixGridText matrixGridText = new MatrixGridText();
						matrixGridText.Row = r2;
						matrixGridText.Column = c2;
						matrixGridText.TagName = item.TagName;
						matrixGridText.Text = item.TagValue;
						matrixGridText.Margin = margin;
						matrixGridText.SetBinding(MatrixGridText.TextProperty, new Binding("TagValue")
						{
							Source = item,
							Mode = BindingMode.TwoWay,
							UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
						});
						matrixGridText.SetBinding(Control.BackgroundProperty, new Binding("FillColor")
						{
							Source = item,
							Mode = BindingMode.TwoWay,
							UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
						});
						matrixGridText.SetBinding(Control.ForegroundProperty, new Binding("FontColor")
						{
							Source = item,
							Mode = BindingMode.TwoWay,
							UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
						});
						ele = matrixGridText;
						break;
					}
					case CellType.MatrixGridTextBlack:
					{
						MatrixGridTextBlack matrixGridTextBlack = new MatrixGridTextBlack();
						matrixGridTextBlack.Row = r2;
						matrixGridTextBlack.Column = c2;
						matrixGridTextBlack.Text = item.TagValue;
						matrixGridTextBlack.Margin = margin;
						matrixGridTextBlack.SetBinding(MatrixGridText.TextProperty, new Binding("TagValue")
						{
							Source = item,
							Mode = BindingMode.TwoWay,
							UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
						});
						ele = matrixGridTextBlack;
						break;
					}
					case CellType.MatrixGridTextGrey:
					{
						MatrixGridTextGrey matrixGridTextGrey = new MatrixGridTextGrey();
						matrixGridTextGrey.Row = r2;
						matrixGridTextGrey.Column = c2;
						matrixGridTextGrey.Text = item.TagValue;
						matrixGridTextGrey.Margin = margin;
						matrixGridTextGrey.SetBinding(MatrixGridText.TextProperty, new Binding("TagValue")
						{
							Source = item,
							Mode = BindingMode.TwoWay,
							UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
						});
						ele = matrixGridTextGrey;
						break;
					}
					case CellType.MatrixGridReadWrite:
					{
						MatrixGridReadWrite matrixGridReadWrite = new MatrixGridReadWrite();
						matrixGridReadWrite.Row = r2;
						matrixGridReadWrite.Column = c2;
						matrixGridReadWrite.TagName = item.TagName;
						matrixGridReadWrite.Text = item.TagValue;
						matrixGridReadWrite.Margin = margin;
						matrixGridReadWrite.SetBinding(TextBox.TextProperty, new Binding("TagValue")
						{
							Source = item,
							Mode = BindingMode.TwoWay,
							UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
						});
						matrixGridReadWrite.SetBinding(MatrixGridReadWrite.IsSelectedProperty, new Binding("IsSelected")
						{
							Source = item,
							Mode = BindingMode.TwoWay,
							UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
						});
						matrixGridReadWrite.SetBinding(Control.BackgroundProperty, new Binding("FillColor")
						{
							Source = item,
							Mode = BindingMode.TwoWay,
							UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
						});
						matrixGridReadWrite.DataChanged += Rw_ReadWriteDataChanged;
						matrixGridReadWrite.SelectChanged += Rw_SelectChanged;
						ele = matrixGridReadWrite;
						break;
					}
					case CellType.MatrixGridReadWriteBlack:
					{
						MatrixGridReadWriteBlack matrixGridReadWriteBlack = new MatrixGridReadWriteBlack();
						matrixGridReadWriteBlack.Row = r2;
						matrixGridReadWriteBlack.Column = c2;
						matrixGridReadWriteBlack.TagName = item.TagName;
						matrixGridReadWriteBlack.Text = item.TagValue;
						matrixGridReadWriteBlack.Margin = margin;
						matrixGridReadWriteBlack.SetBinding(TextBox.TextProperty, new Binding("TagValue")
						{
							Source = item,
							Mode = BindingMode.TwoWay,
							UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
						});
						matrixGridReadWriteBlack.SetBinding(MatrixGridReadWrite.IsSelectedProperty, new Binding("IsSelected")
						{
							Source = item,
							Mode = BindingMode.TwoWay,
							UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
						});
						matrixGridReadWriteBlack.SetBinding(Control.BackgroundProperty, new Binding("FillColor")
						{
							Source = item,
							Mode = BindingMode.TwoWay,
							UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
						});
						matrixGridReadWriteBlack.DataChanged += Rw_ReadWriteDataChanged;
						matrixGridReadWriteBlack.SelectChanged += Rw_SelectChanged;
						ele = matrixGridReadWriteBlack;
						break;
					}
					case CellType.MatrixGridReadWriteUpDown:
					{
						MatrixGridReadWriteUpDown matrixGridReadWriteUpDown = new MatrixGridReadWriteUpDown();
						matrixGridReadWriteUpDown.ID = item.ID;
						matrixGridReadWriteUpDown.Row = r2;
						matrixGridReadWriteUpDown.Column = c2;
						matrixGridReadWriteUpDown.TagName = item.TagName;
						matrixGridReadWriteUpDown.Text = item.TagValue;
						matrixGridReadWriteUpDown.AdjustmentValue = AdjustmentValue;
						matrixGridReadWriteUpDown.Margin = margin;
						matrixGridReadWriteUpDown.SetBinding(TextBox.TextProperty, new Binding("TagValue")
						{
							Source = item,
							Mode = BindingMode.TwoWay,
							UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
						});
						matrixGridReadWriteUpDown.SetBinding(MatrixGridReadWriteUpDown.IsSelectedProperty, new Binding("IsSelected")
						{
							Source = item,
							Mode = BindingMode.TwoWay,
							UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
						});
						matrixGridReadWriteUpDown.SetBinding(Control.BackgroundProperty, new Binding("FillColor")
						{
							Source = item,
							Mode = BindingMode.TwoWay,
							UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
						});
						matrixGridReadWriteUpDown.DataChanged += Rw_ReadWriteDataChanged;
						matrixGridReadWriteUpDown.SelectChanged += Rw_SelectChanged;
						ele = matrixGridReadWriteUpDown;
						break;
					}
					}
					if (ele != null)
					{
						Grid.SetRow(ele, r2);
						Grid.SetColumn(ele, c2);
						_grid.Children.Add(ele);
					}
				}
			}
		}
	}

	private void Rw_SelectChanged(object sender, RoutedEventArgs e)
	{
		object source = e.OriginalSource;
		if (source != null)
		{
			SelectChanged(source);
		}
	}

	private void Rw_ReadWriteDataChanged(object sender, RoutedEventArgs e)
	{
		object source = e.OriginalSource;
		if (source != null)
		{
			DataChanged(source);
		}
	}

	private void SubReadWriteEvent()
	{
		if (_grid == null)
		{
			return;
		}
		foreach (object item in _grid.Children)
		{
			if (item is MatrixGridReadWrite)
			{
				MatrixGridReadWrite obj = item as MatrixGridReadWrite;
				obj.DataChanged -= Rw_ReadWriteDataChanged;
				obj.SelectChanged -= Rw_SelectChanged;
			}
			else if (item is MatrixGridReadWriteUpDown)
			{
				MatrixGridReadWriteUpDown obj2 = item as MatrixGridReadWriteUpDown;
				obj2.DataChanged -= Rw_ReadWriteDataChanged;
				obj2.SelectChanged -= Rw_SelectChanged;
			}
		}
	}

	private void DataChanged(object argObj)
	{
		RoutedEventArgs args = new RoutedEventArgs(MatrixGridDataChangedEvent, argObj);
		RaiseEvent(args);
	}

	private void SelectChanged(object argObj)
	{
		RoutedEventArgs args = new RoutedEventArgs(MatrixGridSelectChangedEvent, argObj);
		RaiseEvent(args);
	}

	public virtual void SetDefaultMatrixGridDatas(int argRow = 7, int argColumn = 7)
	{
		CanRefreshMatrixGrid = false;
		TotalRow = argRow;
		RowGroupAmount = 1;
		RefreshMatrixGridRowDatas();
		TotalColumn = argColumn;
		ColumnGroupAmount = 1;
		RefreshMatrixGridColumnDatas();
		int rowAmount = RowGroupAmount + 1;
		int columnAmount = ColumnGroupAmount + 1;
		MatrixGridDataCollection list = new MatrixGridDataCollection();
		for (int i = 0; i < argRow; i++)
		{
			for (int j = 0; j < argColumn; j++)
			{
				if ((i + 1) % rowAmount != 0 && (j + 1) % columnAmount != 0)
				{
					list.Add(new MatrixGridData
					{
						Row = i,
						Column = j,
						CellType = CellType.MatrixGridText,
						FillColor = "#E9EFFD",
						FontColor = "#333333"
					});
				}
			}
		}
		MatrixGridDatas = list;
		CanRefreshMatrixGrid = true;
		RefreshMatrixGrid();
	}

	public void ClearMatrixGridDatas()
	{
		CanRefreshMatrixGrid = false;
		MatrixGridRowDatas = new MatrixGridRowDataCollection();
		MatrixGridColumnDatas = new MatrixGridColumnDataCollection();
		MatrixGridDatas = new MatrixGridDataCollection();
		CanRefreshMatrixGrid = true;
		RefreshMatrixGrid();
	}

	private void RefreshMatrixGridDependencyProperty(DependencyProperty dp, object value)
	{
		lock (this)
		{
			if (_grid == null)
			{
				return;
			}
			foreach (Control child in _grid.Children)
			{
				child?.SetValue(dp, value);
			}
		}
	}
}
