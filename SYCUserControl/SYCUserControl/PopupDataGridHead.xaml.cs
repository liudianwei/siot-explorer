using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SYCUserControl;

public partial class PopupDataGridHead : UserControl, IComponentConnector
{
	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Header", typeof(string), typeof(PopupDataGridHead), new PropertyMetadata(null));

	public static readonly RoutedEvent MyDataGridAscendingClickEvent = EventManager.RegisterRoutedEvent("DataGridAscending", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<object>), typeof(PopupDataGridHead));

	public static readonly RoutedEvent MyDataGridDescendingClickEvent = EventManager.RegisterRoutedEvent("DataGridDescending", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<object>), typeof(PopupDataGridHead));

	public string Header
	{
		get
		{
			return (string)GetValue(TextProperty);
		}
		set
		{
			SetValue(TextProperty, value);
		}
	}

	public event RoutedPropertyChangedEventHandler<object> DataGridAscending
	{
		add
		{
			AddHandler(MyDataGridAscendingClickEvent, value);
		}
		remove
		{
			RemoveHandler(MyDataGridAscendingClickEvent, value);
		}
	}

	public event RoutedPropertyChangedEventHandler<object> DataGridDescending
	{
		add
		{
			AddHandler(MyDataGridDescendingClickEvent, value);
		}
		remove
		{
			RemoveHandler(MyDataGridDescendingClickEvent, value);
		}
	}

	public PopupDataGridHead()
	{
		InitializeComponent();
	}

	public void MyDataGridAscending(object oldValue, object newValue)
	{
		RoutedPropertyChangedEventArgs<object> arg = new RoutedPropertyChangedEventArgs<object>(oldValue, newValue, MyDataGridAscendingClickEvent);
		RaiseEvent(arg);
	}

	public void MyDataGridDescending(object oldValue, object newValue)
	{
		RoutedPropertyChangedEventArgs<object> arg = new RoutedPropertyChangedEventArgs<object>(oldValue, newValue, MyDataGridDescendingClickEvent);
		RaiseEvent(arg);
	}
}
