using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Chart.Model.Converters;
using ProductFlow.Converters;

namespace ProductFlow.Flushing;

public class IndexProductContentAdapter : IProductContentAdapter
{
	private static readonly ProductIntervalConverter ProductIntervalConverter = new ProductIntervalConverter();

	private static readonly ColorBrushConverter ColorBrushConverter = new ColorBrushConverter();

	public Func<UIElement> MakeContent(IProductContentMakeContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return () =>
		{
			_ = context.ShowInfo;
			Border border = new Border
			{
				Width = context.Element.SizeInfo.SimulationWidth.Default.Value,
				Height = context.Element.SizeInfo.SimulationHeight.Default.Value,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};
			border.SetBinding(FrameworkElement.MarginProperty, new Binding("Interval")
			{
				Source = context.Element,
				Converter = ProductIntervalConverter,
				Mode = BindingMode.OneWay
			});
			border.SetBinding(Border.BackgroundProperty, new Binding("ProductColor")
			{
				Source = context.Element,
				Converter = ColorBrushConverter,
				Mode = BindingMode.OneWay
			});
			TextBlock textBlock = new TextBlock
			{
				Text = context.Index.ToString(),
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};
			ToolTip toolTip = (ToolTip)(textBlock.ToolTip = new ToolTip());
			toolTip.SetBinding(ContentControl.ContentProperty, new Binding
			{
				Source = textBlock,
				Path = new PropertyPath("Text")
			});
			textBlock.SetBinding(TextBlock.FontSizeProperty, new Binding("FontSize")
			{
				Source = context.Element,
				Mode = BindingMode.OneWay
			});
			textBlock.SetBinding(TextBlock.ForegroundProperty, new Binding("FontColor")
			{
				Source = context.Element,
				Converter = ColorBrushConverter,
				Mode = BindingMode.OneWay
			});
			border.Child = textBlock;
			OnCreatedElement(context, textBlock, toolTip);
			return border;
		};
	}

	public void UpdateContent(IProductContentMakeContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.SourceElement is Border)
		{
			Border tbx = (Border)context.SourceElement;
			tbx.Width = context.Element.SizeInfo.SimulationWidth.Default.Value;
			tbx.Height = context.Element.SizeInfo.SimulationHeight.Default.Value;
			if (tbx.Child is TextBlock)
			{
				TextBlock tb = (TextBlock)tbx.Child;
				SetContent(context, tbx, tb);
			}
		}
	}

	protected virtual void OnCreatedElement(IProductContentMakeContext context, TextBlock textBlock, ToolTip toolTip)
	{
	}

	protected virtual void SetContent(IProductContentMakeContext context, Border container, TextBlock textBlock)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (container == null)
		{
			throw new ArgumentNullException("container");
		}
		if (textBlock == null)
		{
			throw new ArgumentNullException("textBlock");
		}
		textBlock.Text = context.Index.ToString(CultureInfo.CurrentCulture);
	}
}
