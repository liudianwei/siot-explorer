using ProductFlow.Settings.Information;

namespace ProductFlow.Settings;

public static class ProductFlowElementExtensions
{
	public static void FillCorrelationInfoVariables(this ProductFlowElementBase productFlowElement, string variableName)
	{
		foreach (CorrelationInfo correlationInfo in productFlowElement.CorrelationInfos)
		{
			correlationInfo.Info.VariableName = variableName;
		}
	}
}
