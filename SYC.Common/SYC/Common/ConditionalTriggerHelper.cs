namespace SYC.Common;

public class ConditionalTriggerHelper
{
	public static string GetOperator(ConditionalEnum conditional)
	{
		string res = "";
		switch (conditional)
		{
		case ConditionalEnum.DataChange:
			res = "";
			break;
		case ConditionalEnum.Equals:
			res = "=";
			break;
		case ConditionalEnum.GreaterThanOrEquals:
			res = ">=";
			break;
		case ConditionalEnum.LessThanOrEquals:
			res = "<=";
			break;
		case ConditionalEnum.NotEquals:
			res = "<>";
			break;
		case ConditionalEnum.GreaterThan:
			res = ">";
			break;
		case ConditionalEnum.LessThan:
			res = "<";
			break;
		}
		return res;
	}

	public static string GetLogicalOperator(LogicalOperationEnum logical)
	{
		string res = "";
		switch (logical)
		{
		case LogicalOperationEnum.And:
			res = "and";
			break;
		case LogicalOperationEnum.Or:
			res = "or";
			break;
		}
		return res;
	}
}
