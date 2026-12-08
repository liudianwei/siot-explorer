using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using Chart.Model;
using Chart.Model.Converters;
using Chart.Model.Datas.Filters;
using SCMSExplorerData.ControlEntities;
using SYCCustomControl;

namespace SYCUserControl;

public partial class AssociateNumerical : UserControl, IComponentConnector
{
	private AssociateNumericalEntity currentVm;

	public static readonly DependencyProperty OuterShadowProperty = DependencyProperty.Register("OuterShadow", typeof(DropShadowEffect), typeof(AssociateNumerical), new PropertyMetadata(null));

	public static readonly DependencyProperty InnerShadowProperty = DependencyProperty.Register("InnerShadow", typeof(DropShadowEffect), typeof(AssociateNumerical), new PropertyMetadata(null));

	public static readonly DependencyProperty InnerShadowThicknessProperty = DependencyProperty.Register("InnerShadowThickness", typeof(Thickness), typeof(AssociateNumerical), new PropertyMetadata(new Thickness(0.0)));

	public static readonly DependencyProperty GlobalBorderBrushProperty = DependencyProperty.Register("GlobalBorderBrush", typeof(Brush), typeof(AssociateNumerical), new PropertyMetadata(Brushes.Black));

	public static readonly DependencyProperty GlobalBorderThicknessProperty = DependencyProperty.Register("GlobalBorderThickness", typeof(Thickness), typeof(AssociateNumerical), new PropertyMetadata(new Thickness(1.0)));

	public static readonly DependencyProperty TextDecorationsProperty = DependencyProperty.Register("TextDecorations", typeof(TextDecorationCollection), typeof(AssociateNumerical), new PropertyMetadata(null));

	public Func<string, bool> Check { get; set; }

	public static StringValueConverter StringValueConverter { get; } = new StringValueConverter();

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

	public Thickness GlobalBorderThickness
	{
		get
		{
			return (Thickness)GetValue(GlobalBorderThicknessProperty);
		}
		set
		{
			SetValue(GlobalBorderThicknessProperty, value);
		}
	}

	public Brush GlobalBorderBrush
	{
		get
		{
			return (Brush)GetValue(GlobalBorderBrushProperty);
		}
		set
		{
			SetValue(GlobalBorderBrushProperty, value);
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
			if (value != null)
			{
				value.ShadowDepth = 0.0;
			}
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

	[EditorBrowsable(EditorBrowsableState.Never)]
	public AssociateNumericalEntity ViewModel
	{
		get
		{
			return currentVm;
		}
		set
		{
			if (currentVm != null)
			{
				currentVm.ComparerTypeChanged -= CurrentVm_ComparerTypeChanged;
			}
			currentVm = value;
			if (value == null)
			{
				return;
			}
			if (currentVm != null)
			{
				currentVm.ComparerTypeChanged += CurrentVm_ComparerTypeChanged;
				RefreshGrid();
			}
			Grid obj = Content as Grid;
			Grid grid = (Grid)obj.Children[0];
			grid.SetBinding(Panel.BackgroundProperty, new Binding("Background")
			{
				Source = this
			});
			grid.SetBinding(UIElement.EffectProperty, new Binding("OuterShadow")
			{
				Source = this
			});
			obj.OpacityMask = new VisualBrush
			{
				Visual = grid
			};
			ComboBox cbx = grid.Children.OfType<ComboBox>().FirstOrDefault((ComboBox x) => x.Tag?.ToString() == "source");
			if (cbx != null)
			{
				cbx.Items.Clear();
				cbx.SetBinding(ItemsControl.ItemsSourceProperty, new Binding("SelectableComparerTypeDescs")
				{
					Source = value,
					Mode = BindingMode.OneWay,
					UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
				});
				cbx.SetBinding(Selector.SelectedItemProperty, new Binding("SelectedComparerType")
				{
					Source = value,
					Mode = BindingMode.TwoWay,
					UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
					Converter = SharedConverters.NumericalComparerTypeConverter
				});
				cbx.SetBinding(Control.FontStyleProperty, new Binding("FontStyle")
				{
					Source = this
				});
				cbx.SetBinding(Control.ForegroundProperty, new Binding("Foreground")
				{
					Source = this
				});
				cbx.SetBinding(Control.FontSizeProperty, new Binding("FontSize")
				{
					Source = this
				});
				cbx.SetBinding(Control.FontFamilyProperty, new Binding("FontFamily")
				{
					Source = this
				});
				cbx.SetBinding(Control.BackgroundProperty, new Binding("Background")
				{
					Source = this
				});
				cbx.SetBinding(Control.BorderBrushProperty, new Binding("GlobalBorderBrush")
				{
					Source = this
				});
				cbx.SetBinding(Control.BorderThicknessProperty, new Binding("GlobalBorderThickness")
				{
					Source = this
				});
			}
			FrameworkElement value2 = grid.Children.OfType<FrameworkElement>().FirstOrDefault((FrameworkElement x) => x.Tag?.ToString() == "value1");
			if (value2 != null)
			{
				value2.SetBinding(TextBox.TextProperty, new Binding("Value1")
				{
					Source = value,
					Mode = BindingMode.TwoWay,
					UpdateSourceTrigger = UpdateSourceTrigger.LostFocus,
					Converter = StringValueConverter
				});
				value2.SetBinding(Control.FontStyleProperty, new Binding("FontStyle")
				{
					Source = this
				});
				value2.SetBinding(Control.ForegroundProperty, new Binding("Foreground")
				{
					Source = this
				});
				value2.SetBinding(Control.FontSizeProperty, new Binding("FontSize")
				{
					Source = this
				});
				value2.SetBinding(Control.FontFamilyProperty, new Binding("FontFamily")
				{
					Source = this
				});
				value2.SetBinding(TextBox.TextDecorationsProperty, new Binding("TextDecorations")
				{
					Source = this
				});
				value2.SetBinding(Control.BorderBrushProperty, new Binding("GlobalBorderBrush")
				{
					Source = this
				});
				value2.SetBinding(Control.BorderThicknessProperty, new Binding("GlobalBorderThickness")
				{
					Source = this
				});
			}
			FrameworkElement value3 = grid.Children.OfType<FrameworkElement>().FirstOrDefault((FrameworkElement x) => x.Tag?.ToString() == "value2");
			if (value3 != null)
			{
				value3.SetBinding(TextBox.TextProperty, new Binding("Value2")
				{
					Source = value,
					Mode = BindingMode.TwoWay,
					UpdateSourceTrigger = UpdateSourceTrigger.LostFocus,
					Converter = StringValueConverter
				});
				value3.SetBinding(Control.FontStyleProperty, new Binding("FontStyle")
				{
					Source = this
				});
				value3.SetBinding(Control.ForegroundProperty, new Binding("Foreground")
				{
					Source = this
				});
				value3.SetBinding(Control.FontSizeProperty, new Binding("FontSize")
				{
					Source = this
				});
				value3.SetBinding(Control.FontFamilyProperty, new Binding("FontFamily")
				{
					Source = this
				});
				value3.SetBinding(TextBox.TextDecorationsProperty, new Binding("TextDecorations")
				{
					Source = this
				});
				value3.SetBinding(Control.BorderBrushProperty, new Binding("GlobalBorderBrush")
				{
					Source = this
				});
				value3.SetBinding(Control.BorderThicknessProperty, new Binding("GlobalBorderThickness")
				{
					Source = this
				});
			}
			if (obj.Children[1] is Border sborder)
			{
				Border innerBorder = (Border)sborder.Child;
				if (innerBorder != null)
				{
					innerBorder.SetBinding(UIElement.EffectProperty, new Binding("InnerShadow")
					{
						Source = this
					});
					innerBorder.SetBinding(Border.BorderThicknessProperty, new Binding("InnerShadowThickness")
					{
						Source = this
					});
					innerBorder.SetBinding(FrameworkElement.MarginProperty, new Binding("InnerShadowThickness")
					{
						Converter = new InnerShadowMarginConverter(),
						Source = this
					});
				}
			}
		}
	}

	private void CurrentVm_ComparerTypeChanged(AssociateNumericalEntity argANE, NumericalComparerTypes argNCT)
	{
		RefreshGrid();
	}

	public AssociateNumerical()
	{
		InitializeComponent();
		DataContextChanged += AssociateNumerical_DataContextChanged;
		MouseDown += AssociateNumerical_MouseDown;
	}

	public void StyleCopy(AssociateNumerical num)
	{
		num.Foreground = Foreground;
		num.FontFamily = FontFamily;
		num.FontSize = FontSize;
		num.FontWeight = FontWeight;
		num.Background = Background;
		num.TextDecorations = TextDecorations;
		num.GlobalBorderBrush = GlobalBorderBrush;
		num.GlobalBorderThickness = GlobalBorderThickness;
		num.OuterShadow = OuterShadow;
		num.InnerShadow = InnerShadow;
		num.InnerShadowThickness = InnerShadowThickness;
	}

	private void AssociateNumerical_MouseDown(object sender, MouseButtonEventArgs e)
	{
		CheckInput();
	}

	public void SetAllEnable(bool enable)
	{
		Grid grid = Content as Grid;
		if (grid.Children[0] is Grid)
		{
			grid = grid.Children[0] as Grid;
		}
		foreach (FrameworkElement child in grid.Children)
		{
			child.IsEnabled = enable;
		}
	}

	private void AssociateNumerical_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue is AssociateNumericalEntity oldEntity)
		{
			oldEntity.SelectableComparerTypes.CollectionChanged -= SelectableComparerTypes_CollectionChanged;
		}
		if (e.NewValue is AssociateNumericalEntity newEntity)
		{
			newEntity.SelectableComparerTypes.CollectionChanged += SelectableComparerTypes_CollectionChanged;
		}
	}

	private void SelectableComparerTypes_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		ViewModel?.FlushComparers();
	}

	private bool CheckInput()
	{
		if (Check != null)
		{
			bool flag = Check(currentVm.ElementName);
			if (!flag)
			{
				currentVm.Value1 = StringValue.Empty;
				currentVm.Value2 = StringValue.Empty;
			}
			return flag;
		}
		return true;
	}

	private void TextBox_GotFocus(object sender, RoutedEventArgs e)
	{
		CheckInput();
	}

	private void TextBox_GotFocus_1(object sender, RoutedEventArgs e)
	{
		CheckInput();
	}

	private void ComboBox_GotFocus(object sender, RoutedEventArgs e)
	{
		CheckInput();
	}

	private void RefreshGrid()
	{
		if (ViewModel == null)
		{
			return;
		}
		Grid grid = (Grid)(Content as Grid).Children[0];
		FrameworkElement value1 = grid.Children.OfType<FrameworkElement>().FirstOrDefault((FrameworkElement x) => x.Tag?.ToString() == "value1");
		Rectangle spe = grid.Children.OfType<Rectangle>().FirstOrDefault();
		FrameworkElement value2 = grid.Children.OfType<FrameworkElement>().FirstOrDefault((FrameworkElement x) => x.Tag?.ToString() == "value2");
		if (ViewModel.SelectedComparerType != NumericalComparerTypes.Section)
		{
			if (value1 != null)
			{
				Grid.SetColumnSpan(value1, 3);
			}
			if (spe != null)
			{
				spe.Visibility = Visibility.Hidden;
			}
			if (value2 != null)
			{
				value2.Visibility = Visibility.Hidden;
			}
		}
		else
		{
			if (value1 != null)
			{
				Grid.SetColumnSpan(value1, 1);
			}
			if (spe != null)
			{
				spe.Visibility = Visibility.Visible;
			}
			if (value2 != null)
			{
				value2.Visibility = Visibility.Visible;
			}
		}
	}
}
