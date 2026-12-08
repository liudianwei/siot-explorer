using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SCMSExplorer;

public partial class ViewItemView : UserControl, IComponentConnector
{
	public static readonly DependencyProperty HeaderImageProperty = DependencyProperty.Register("HeaderImage", typeof(ImageSource), typeof(ViewItemView), new PropertyMetadata(new BitmapImage(new Uri("pack://application:,,,/Image/ShowProjectPictures.png"))));

	public ImageSource HeaderImage
	{
		get
		{
			return (ImageSource)GetValue(HeaderImageProperty);
		}
		set
		{
			SetValue(HeaderImageProperty, value);
		}
	}

	public ViewItemView()
	{
		InitializeComponent();
	}
}
