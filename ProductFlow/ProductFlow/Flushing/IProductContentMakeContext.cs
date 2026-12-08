using System.Collections.Generic;
using System.Windows;
using ProductFlow.Settings;
using ProductFlow.Settings.Information;

namespace ProductFlow.Flushing;

public interface IProductContentMakeContext
{
	int Index { get; }

	int Row { get; }

	int Column { get; }

	ProductFlowElement Element { get; }

	UIElement SourceElement { get; }

	ShowInfo ShowInfo { get; }

	IReadOnlyDictionary<string, string> Datas { get; }

	IReadOnlyDictionary<int, CorrelationInfo[]> CorrelationInfoGroup { get; }

	CorrelationInfo[] CurrentCorrelationInfos { get; }
}
