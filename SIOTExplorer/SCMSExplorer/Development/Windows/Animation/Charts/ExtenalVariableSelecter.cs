using Chart.Model.Identity.Filter;

namespace SCMSExplorer.Development.Windows.Animation.Charts;

public delegate bool ExtenalVariableSelecter(ref string variableName, out int decimalDigit, FilterTypes type);
