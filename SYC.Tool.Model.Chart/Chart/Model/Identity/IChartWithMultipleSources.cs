namespace Chart.Model.Identity;

public interface IChartWithMultipleSources : IVariablesProvider, IControlControllable, IMultipleDataElement, IMultipleDataStatus, IInfluxQLBuilder, IIdentityElement
{
}
