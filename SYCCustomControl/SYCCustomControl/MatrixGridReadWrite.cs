using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SYCCustomControl;

public class MatrixGridReadWrite : TextBox
{
	public static readonly RoutedEvent DataChangedEvent;

	public static readonly RoutedEvent SelectChangedEvent;

	public static readonly DependencyProperty TagNameProperty;

	public static readonly DependencyProperty IsSelectedProperty;

	public int Row { get; set; }

	public int Column { get; set; }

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

	static MatrixGridReadWrite()
	{
		DataChangedEvent = EventManager.RegisterRoutedEvent("DataChangedEvent", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventArgs<object>), typeof(MatrixGridReadWrite));
		SelectChangedEvent = EventManager.RegisterRoutedEvent("SelectChangedEvent", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventArgs<object>), typeof(MatrixGridReadWrite));
		TagNameProperty = DependencyProperty.Register("TagName", typeof(string), typeof(MatrixGridReadWrite), new PropertyMetadata(""));
		IsSelectedProperty = DependencyProperty.Register("IsSelected", typeof(bool), typeof(MatrixGridReadWrite), new PropertyMetadata(false));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(MatrixGridReadWrite), new FrameworkPropertyMetadata(typeof(MatrixGridReadWrite)));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		KeyUp += ReadWrite_KeyUp;
		PreviewMouseDown += MatrixGridReadWrite_PreviewMouseDown;
	}

	private void MatrixGridReadWrite_PreviewMouseDown(object sender, MouseButtonEventArgs e)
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
