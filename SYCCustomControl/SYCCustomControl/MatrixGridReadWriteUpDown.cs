using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SYCCustomControl;

public class MatrixGridReadWriteUpDown : TextBox
{
	public static readonly RoutedEvent DataChangedEvent;

	public static readonly RoutedEvent SelectChangedEvent;

	public static readonly DependencyProperty AdjustmentValueProperty;

	public static readonly DependencyProperty IDProperty;

	public static readonly DependencyProperty TagNameProperty;

	public static readonly DependencyProperty IsSelectedProperty;

	private Button addButton;

	private Button subButton;

	public int Row { get; set; }

	public int Column { get; set; }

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

	public Guid ID
	{
		get
		{
			return (Guid)GetValue(IDProperty);
		}
		set
		{
			SetValue(IDProperty, value);
		}
	}

	public string TagName
	{
		get
		{
			return (string)GetValue(TagNameProperty);
		}
		set
		{
			SetValue(TagNameProperty, value);
		}
	}

	public bool IsSelected
	{
		get
		{
			return (bool)GetValue(IsSelectedProperty);
		}
		set
		{
			SetValue(IsSelectedProperty, value);
		}
	}

	public event RoutedEventHandler DataChanged
	{
		add
		{
			AddHandler(DataChangedEvent, value);
		}
		remove
		{
			RemoveHandler(DataChangedEvent, value);
		}
	}

	public event RoutedEventHandler SelectChanged
	{
		add
		{
			AddHandler(SelectChangedEvent, value);
		}
		remove
		{
			RemoveHandler(SelectChangedEvent, value);
		}
	}

	static MatrixGridReadWriteUpDown()
	{
		DataChangedEvent = EventManager.RegisterRoutedEvent("DataChangedEvent", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventArgs<object>), typeof(MatrixGridReadWriteUpDown));
		SelectChangedEvent = EventManager.RegisterRoutedEvent("SelectChangedEvent", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventArgs<object>), typeof(MatrixGridReadWriteUpDown));
		AdjustmentValueProperty = DependencyProperty.Register("AdjustmentValue", typeof(double), typeof(MatrixGridReadWriteUpDown), new PropertyMetadata(1.0));
		IDProperty = DependencyProperty.Register("ID", typeof(Guid), typeof(MatrixGridReadWriteUpDown), new PropertyMetadata(Guid.Empty));
		TagNameProperty = DependencyProperty.Register("TagName", typeof(string), typeof(MatrixGridReadWriteUpDown), new PropertyMetadata(""));
		IsSelectedProperty = DependencyProperty.Register("IsSelected", typeof(bool), typeof(MatrixGridReadWriteUpDown), new PropertyMetadata(false));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(MatrixGridReadWriteUpDown), new FrameworkPropertyMetadata(typeof(MatrixGridReadWriteUpDown)));
	}

	~MatrixGridReadWriteUpDown()
	{
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		KeyUp += ReadWrite_KeyUp;
		PreviewMouseDown += MatrixGridReadWriteUpDown_PreviewMouseDown;
		GotFocus += MatrixGridReadWrite_GotFocus;
		LostFocus += MatrixGridReadWrite_LostFocus;
		addButton = Template.FindName("addButton", this) as Button;
		subButton = Template.FindName("subButton", this) as Button;
		if (addButton != null)
		{
			addButton.Click += AddButton_Click;
		}
		if (subButton != null)
		{
			subButton.Click += SubButton_Click;
		}
	}

	private void MatrixGridReadWrite_GotFocus(object sender, RoutedEventArgs e)
	{
		IsSelected = true;
	}

	private void MatrixGridReadWrite_LostFocus(object sender, RoutedEventArgs e)
	{
		IsSelected = false;
	}

	private void MatrixGridReadWriteUpDown_PreviewMouseDown(object sender, MouseButtonEventArgs e)
	{
		RaiseSelectChanged();
	}

	private void ReadWrite_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			RaiseDataChanged();
		}
	}

	private void SubButton_Click(object sender, RoutedEventArgs e)
	{
		string text = Text;
		double value = 0.0;
		if (!string.IsNullOrEmpty(text))
		{
			double.TryParse(text, out value);
		}
		Text = (value - AdjustmentValue).ToString();
		RaiseDataChanged();
	}

	private void AddButton_Click(object sender, RoutedEventArgs e)
	{
		string text = Text;
		double value = 0.0;
		if (!string.IsNullOrEmpty(text))
		{
			double.TryParse(text, out value);
		}
		Text = (value + AdjustmentValue).ToString();
		RaiseDataChanged();
	}

	private void RaiseSelectChanged()
	{
		RoutedEventArgs args = new RoutedEventArgs(SelectChangedEvent, this);
		RaiseEvent(args);
	}

	private void RaiseDataChanged()
	{
		RoutedEventArgs args = new RoutedEventArgs(DataChangedEvent, this);
		RaiseEvent(args);
	}
}
