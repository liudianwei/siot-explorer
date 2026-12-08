using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SYCCustomControl;

public class ReadWrite : TextBox
{
	public static readonly RoutedEvent ReadWriteDataChangedEvent;

	public static readonly DependencyProperty TagNameProperty;

	private Button addButton;

	private Button subButton;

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

	public event RoutedEventHandler ReadWriteDataChanged
	{
		add
		{
			AddHandler(ReadWriteDataChangedEvent, value);
		}
		remove
		{
			RemoveHandler(ReadWriteDataChangedEvent, value);
		}
	}

	static ReadWrite()
	{
		ReadWriteDataChangedEvent = EventManager.RegisterRoutedEvent("ReadWriteDataChangedEvent", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventArgs<object>), typeof(ReadWrite));
		TagNameProperty = DependencyProperty.Register("TagName", typeof(string), typeof(ReadWrite), new PropertyMetadata(""));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ReadWrite), new FrameworkPropertyMetadata(typeof(ReadWrite)));
	}

	~ReadWrite()
	{
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		KeyUp += ReadWrite_KeyUp;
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

	private void ReadWrite_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			DataChanged();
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
		Text = (value - 1.0).ToString();
		DataChanged();
	}

	private void AddButton_Click(object sender, RoutedEventArgs e)
	{
		string text = Text;
		double value = 0.0;
		if (!string.IsNullOrEmpty(text))
		{
			double.TryParse(text, out value);
		}
		Text = (value + 1.0).ToString();
		DataChanged();
	}

	private void DataChanged()
	{
		RoutedEventArgs args = new RoutedEventArgs(ReadWriteDataChangedEvent, TagName);
		RaiseEvent(args);
	}
}
