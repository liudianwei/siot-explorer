using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using ProductFlow.Settings.Information;

namespace ProductFlow.Flushing;

public class DirectProductContentAdapter : IProductContentAdapter
{
	public static readonly string DefaultAppendFormater = "{0}: {1}";

	public string AppendFormater { get; }

	public DirectProductContentAdapter(string appendFormater)
	{
		if (string.IsNullOrEmpty(appendFormater))
		{
			throw new ArgumentNullException("appendFormater");
		}
		AppendFormater = appendFormater;
	}

	public Func<UIElement> MakeContent(IProductContentMakeContext context)
	{
		return () =>
		{
			_ = context.ShowInfo;
			TextBlock textBlock = new TextBlock
			{
				TextWrapping = TextWrapping.NoWrap,
				VerticalAlignment = VerticalAlignment.Top,
				HorizontalAlignment = HorizontalAlignment.Left,
				Margin = context.Element.Interval.AsThickness()
			};
			UpdateElement(textBlock, context);
			textBlock.Background = new SolidColorBrush(context.Element.ProductColor);
			textBlock.Foreground = new SolidColorBrush(context.Element.FontColor);
			textBlock.FontSize = context.Element.FontSize;
			ToolTip toolTip = new ToolTip();
			toolTip.SetBinding(ContentControl.ContentProperty, new Binding("Text")
			{
				Source = textBlock
			});
			textBlock.ToolTip = toolTip;
			return textBlock;
		};
	}

	protected virtual void UpdateElement(TextBlock target, IProductContentMakeContext context)
	{
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		_ = context.ShowInfo;
		string text = MakeText(context);
		target.Text = text;
		CorrelationInfo[] infos = context.CurrentCorrelationInfos;
		float width = context.Element.SizeInfo.SimulationWidth.Default.Value;
		float height = context.Element.SizeInfo.SimulationHeight.Default.Value;
		if (infos != null && context.Datas != null)
		{
			Func<SizeInfoTypes, float, float?> func = (SizeInfoTypes type, float source) =>
			{
				float? num = null;
				CorrelationInfo correlationInfo = infos.Where((CorrelationInfo x) => x.Info is SizeInfo).FirstOrDefault((CorrelationInfo x) => ((SizeInfo)x.Info).InfoType == type);
				if (correlationInfo?.Info != null)
				{
					if (!string.IsNullOrWhiteSpace(correlationInfo.Info.VariableName))
					{
						string value = string.Empty;
						double result = 0.0;
						if (context.Datas.TryGetValue(correlationInfo.Info.VariableName, out value) && double.TryParse(value, out result))
						{
							num = (int)result;
							double? coefficient = context.Element.Scale.Coefficient;
							if (coefficient.HasValue)
							{
								return num * (float)coefficient.Value;
							}
						}
					}
					else
					{
						num = source;
					}
				}
				return num;
			};
			float? widthVar = func(SizeInfoTypes.Width, width);
			if (widthVar.HasValue)
			{
				width = widthVar.Value;
			}
			float? heightVar = func(SizeInfoTypes.Height, height);
			if (heightVar.HasValue)
			{
				height = heightVar.Value;
			}
		}
		width = Math.Max(0f, width);
		height = Math.Max(0f, height);
		if (target.Width != (double)width)
		{
			SetWidth(context, target, width);
		}
		if (target.Height != (double)height)
		{
			SetHeight(context, target, height);
		}
		OnUpdatedElement(target, context);
	}

	protected virtual void OnUpdatedElement(TextBlock target, IProductContentMakeContext context)
	{
	}

	protected virtual void SetWidth(IProductContentMakeContext context, TextBlock textBlock, double width)
	{
		textBlock.Width = width;
	}

	protected virtual void SetHeight(IProductContentMakeContext context, TextBlock textBlock, double height)
	{
		textBlock.Height = height;
	}

	protected virtual string MakeText(IProductContentMakeContext context)
	{
		StringBuilder strBuilder = new StringBuilder();
		for (int i = 0; i < context.Element.ShowInfos.Count; i++)
		{
			string value = string.Empty;
			ShowInfo showInfo = context.Element.ShowInfos[i];
			if (context.CurrentCorrelationInfos != null)
			{
				CorrelationInfo corr = context.CurrentCorrelationInfos.Where((CorrelationInfo x) => x.Info is ShowInfo).FirstOrDefault((CorrelationInfo x) => ((ShowInfo)x.Info).PromptText == showInfo.PromptText);
				if (context.Datas != null && corr != null && !string.IsNullOrEmpty(corr.Info.VariableName))
				{
					context.Datas.TryGetValue(corr.Info.VariableName, out value);
				}
			}
			value = value ?? string.Empty;
			string line = Foramt(showInfo, value);
			strBuilder.AppendLine(line);
		}
		return strBuilder.ToString();
	}

	protected virtual string Foramt(ShowInfo showInfo, string value)
	{
		return string.Format(AppendFormater, showInfo.PromptText, value);
	}

	public void UpdateContent(IProductContentMakeContext context)
	{
		if (context.SourceElement is TextBlock)
		{
			UpdateElement((TextBlock)context.SourceElement, context);
		}
	}

	public static DirectProductContentAdapter FromDefault()
	{
		return new DirectProductContentAdapter(DefaultAppendFormater);
	}
}
