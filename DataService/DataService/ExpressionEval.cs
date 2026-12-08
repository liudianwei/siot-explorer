using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;

namespace DataService;

public class ExpressionEval : IDisposable
{
	private Expression _param1;

	private List<ITag> _tagList = new List<ITag>();

	private IDataServer _server;

	private MethodInfo _boolinfo = typeof(ExpressionEval).GetMethod("GetBool");

	private MethodInfo _floatinfo = typeof(ExpressionEval).GetMethod("GetFloat");

	private MethodInfo _intinfo = typeof(ExpressionEval).GetMethod("GetInt");

	private MethodInfo _stringinfo = typeof(ExpressionEval).GetMethod("GetString");

	public List<ITag> TagList => _tagList;

	public ExpressionEval(IDataServer server)
	{
		_server = server;
		_param1 = Expression.Constant(this);
	}

	public Delegate Eval(string expression)
	{
		if (string.IsNullOrEmpty(expression))
		{
			return null;
		}
		return ComplieRpnExp(RpnExpression(expression))?.Compile();
	}

	public Delegate WriteEval(string expression)
	{
		if (_server == null || string.IsNullOrEmpty(expression))
		{
			return null;
		}
		if (_server[expression.ToUpper()] != null)
		{
			return (Func<object, int>)((object value) => WriteTag(expression, value));
		}
		return null;
	}

	public Func<int> WriteEval(string expression1, string expression2)
	{
		if (_server == null || string.IsNullOrEmpty(expression2))
		{
			return null;
		}
		if (_server[expression1.ToUpper()] != null)
		{
			Delegate dele = Eval(expression2);
			Func<bool> funcbool = dele as Func<bool>;
			if (funcbool != null)
			{
				return () => WriteTag(expression1, funcbool());
			}
			Func<int> funcint = dele as Func<int>;
			if (funcint != null)
			{
				return () => WriteTag(expression1, funcint());
			}
			Func<float> funcfloat = dele as Func<float>;
			if (funcfloat != null)
			{
				return () => WriteTag(expression1, funcfloat());
			}
			Func<string> funcstring = dele as Func<string>;
			if (funcstring != null)
			{
				return () => WriteTag(expression1, funcstring());
			}
		}
		return null;
	}

	public static bool ValidationExpression(string expression)
	{
		return true;
	}

	private static byte GetOperatorLevel(char strOperator)
	{
		switch (strOperator)
		{
		case '~':
			return 10;
		case '%':
		case '*':
		case '/':
			return 9;
		case '+':
		case '-':
			return 8;
		case '<':
		case '>':
			return 7;
		case '&':
			return 6;
		case '^':
			return 5;
		case '|':
			return 4;
		case '!':
		case '=':
		case '?':
			return 3;
		case '(':
			return 2;
		case ')':
			return 1;
		default:
			return 0;
		}
	}

	public static List<string> RpnExpression(string expression)
	{
		string[] strNum = expression.Split('~', '%', '>', '<', '=', '!', '&', '|', '?', '#', '^', '+', '-', '*', '/', '(', ')');
		if (strNum.Length < 2)
		{
			return new List<string> { expression };
		}
		Stack<Operator> oper = new Stack<Operator>();
		List<string> output = new List<string>();
		int i = 0;
		int n = -1;
		Operator op = default;
		int intStackCount = 0;
		while (i < expression.Length)
		{
			char strChar = expression[i];
			if (strChar == '#')
			{
				i++;
				continue;
			}
			byte intLevel = GetOperatorLevel(strChar);
			if (intLevel == 0)
			{
				while (n++ < strNum.Length)
				{
					if (strNum[n] != "")
					{
						output.Add(strNum[n]);
						i += strNum[n].Length;
						break;
					}
				}
				continue;
			}
			if (oper.Count == 0)
			{
				oper.Push(new Operator(strChar, intLevel));
				i++;
				continue;
			}
			if (intLevel > oper.Peek().Level || intLevel == 2)
			{
				oper.Push(new Operator(strChar, intLevel));
				i++;
				continue;
			}
			intStackCount = oper.Count;
			for (int m = 0; m < intStackCount; m++)
			{
				op = oper.Peek();
				if (op.Level >= intLevel)
				{
					char o = op.OperatorStack;
					if (o != ')' && o != '(')
					{
						output.Add(o.ToString());
					}
					oper.Pop();
					if (op.Level == 2)
					{
						i++;
						break;
					}
					continue;
				}
				oper.Push(new Operator(strChar, intLevel));
				i++;
				break;
			}
		}
		intStackCount = oper.Count;
		for (int j = 0; j < intStackCount; j++)
		{
			output.Add(oper.Peek().OperatorStack.ToString());
			oper.Pop();
		}
		return output;
	}

	public LambdaExpression ComplieRpnExp(List<string> strNum)
	{
		_tagList.Clear();
		int intLenth = strNum.Count;
		if (intLenth == 0)
		{
			return null;
		}
		try
		{
			Stack<Expression> number = new Stack<Expression>();
			for (int i = 0; i < intLenth; i++)
			{
				string expr = strNum[i];
				switch (expr)
				{
				case "~":
					if (number.Count > 0)
					{
						Expression left8 = number.Pop();
						number.Push(Expression.Not(left8));
					}
					continue;
				case "*":
				{
					if (number.Count <= 1)
					{
						continue;
					}
					Expression right2 = number.Pop();
					Expression left2 = number.Pop();
					if (left2.Type != right2.Type)
					{
						if (left2.Type != typeof(float))
						{
							left2 = Expression.Convert(left2, typeof(float));
						}
						if (right2.Type != typeof(float))
						{
							right2 = Expression.Convert(right2, typeof(float));
						}
					}
					number.Push(Expression.Multiply(left2, right2));
					continue;
				}
				case "/":
				{
					if (number.Count <= 1)
					{
						continue;
					}
					Expression right8 = number.Pop();
					Expression left9 = number.Pop();
					if (left9.Type != right8.Type)
					{
						if (left9.Type != typeof(float))
						{
							left9 = Expression.Convert(left9, typeof(float));
						}
						if (right8.Type != typeof(float))
						{
							right8 = Expression.Convert(right8, typeof(float));
						}
					}
					number.Push(Expression.Divide(left9, right8));
					continue;
				}
				case "%":
				{
					if (number.Count <= 1)
					{
						continue;
					}
					Expression right9 = number.Pop();
					Expression left10 = number.Pop();
					if (left10.Type != right9.Type)
					{
						if (left10.Type != typeof(int))
						{
							left10 = Expression.Convert(left10, typeof(int));
						}
						if (right9.Type != typeof(int))
						{
							right9 = Expression.Convert(right9, typeof(int));
						}
					}
					number.Push(Expression.Modulo(left10, right9));
					continue;
				}
				case "+":
				{
					if (number.Count <= 1)
					{
						continue;
					}
					Expression right13 = number.Pop();
					Expression left14 = number.Pop();
					if (left14.Type == typeof(string) || right13.Type == typeof(string))
					{
						if (left14.Type != typeof(string))
						{
							left14 = Expression.Convert(left14, typeof(object));
						}
						if (right13.Type != typeof(string))
						{
							right13 = Expression.Convert(right13, typeof(object));
						}
						number.Push(Expression.Call(typeof(string).GetMethod("Concat", new Type[2]
						{
							typeof(object),
							typeof(object)
						}), left14, right13));
						continue;
					}
					if (left14.Type != right13.Type)
					{
						if (left14.Type != typeof(float))
						{
							left14 = Expression.Convert(left14, typeof(float));
						}
						if (right13.Type != typeof(float))
						{
							right13 = Expression.Convert(right13, typeof(float));
						}
					}
					number.Push(Expression.Add(left14, right13));
					continue;
				}
				case "-":
				{
					if (number.Count <= 1)
					{
						continue;
					}
					Expression right7 = number.Pop();
					Expression left7 = number.Pop();
					if (left7.Type != right7.Type)
					{
						if (left7.Type != typeof(float))
						{
							left7 = Expression.Convert(left7, typeof(float));
						}
						if (right7.Type != typeof(float))
						{
							right7 = Expression.Convert(right7, typeof(float));
						}
					}
					number.Push(Expression.Subtract(left7, right7));
					continue;
				}
				case ">":
				{
					if (number.Count <= 1)
					{
						continue;
					}
					Expression right10 = number.Pop();
					Expression left11 = number.Pop();
					if (left11.Type != right10.Type)
					{
						if (left11.Type != typeof(float))
						{
							left11 = Expression.Convert(left11, typeof(float));
						}
						if (right10.Type != typeof(float))
						{
							right10 = Expression.Convert(right10, typeof(float));
						}
					}
					number.Push(Expression.GreaterThan(left11, right10));
					continue;
				}
				case "<":
				{
					if (number.Count <= 1)
					{
						continue;
					}
					Expression right12 = number.Pop();
					Expression left13 = number.Pop();
					if (left13.Type != right12.Type)
					{
						if (left13.Type != typeof(float))
						{
							left13 = Expression.Convert(left13, typeof(float));
						}
						if (right12.Type != typeof(float))
						{
							right12 = Expression.Convert(right12, typeof(float));
						}
					}
					number.Push(Expression.LessThan(left13, right12));
					continue;
				}
				case "&":
					if (number.Count > 1)
					{
						Expression right3 = number.Pop();
						Expression left3 = number.Pop();
						number.Push(Expression.And(left3, right3));
					}
					continue;
				case "^":
					if (number.Count > 1)
					{
						Expression right = number.Pop();
						Expression left = number.Pop();
						number.Push(Expression.ExclusiveOr(left, right));
					}
					continue;
				case "|":
					if (number.Count > 1)
					{
						Expression right4 = number.Pop();
						Expression left4 = number.Pop();
						number.Push(Expression.Or(left4, right4));
					}
					continue;
				case "=":
				{
					if (number.Count <= 1)
					{
						continue;
					}
					Expression right6 = number.Pop();
					Expression left6 = number.Pop();
					if (left6.Type != right6.Type)
					{
						if (left6.Type != typeof(float))
						{
							left6 = Expression.Convert(left6, typeof(float));
						}
						if (right6.Type != typeof(float))
						{
							right6 = Expression.Convert(right6, typeof(float));
						}
					}
					number.Push(Expression.Equal(left6, right6));
					continue;
				}
				case "!":
				{
					if (number.Count <= 1)
					{
						continue;
					}
					Expression right11 = number.Pop();
					Expression left12 = number.Pop();
					if (left12.Type != right11.Type)
					{
						if (left12.Type != typeof(float))
						{
							left12 = Expression.Convert(left12, typeof(float));
						}
						if (right11.Type != typeof(float))
						{
							right11 = Expression.Convert(right11, typeof(float));
						}
					}
					number.Push(Expression.NotEqual(left12, right11));
					continue;
				}
				case "?":
				{
					if (number.Count <= 1)
					{
						continue;
					}
					Expression right5 = number.Pop();
					Expression left5 = number.Pop();
					if (left5.Type != right5.Type)
					{
						if (left5.Type != typeof(float))
						{
							left5 = Expression.Convert(left5, typeof(float));
						}
						if (right5.Type != typeof(float))
						{
							right5 = Expression.Convert(right5, typeof(float));
						}
					}
					Expression test = number.Pop();
					number.Push(Expression.Condition(test, left5, right5));
					continue;
				}
				}
				if (expr[0] == '@')
				{
					switch (expr.Substring(1).ToUpper())
					{
					case "TIME":
					{
						Expression<Func<string>> f8 = () => DateTime.Now.ToShortTimeString();
						number.Push(f8.Body);
						continue;
					}
					case "DATE":
					{
						Expression<Func<string>> f7 = () => DateTime.Now.ToShortDateString();
						number.Push(f7.Body);
						continue;
					}
					case "DATETIME":
					{
						Expression<Func<string>> f6 = () => DateTime.Now.ToString();
						number.Push(f6.Body);
						continue;
					}
					case "APP":
					{
						Expression<Func<string>> f5 = () => AppDomain.CurrentDomain.FriendlyName;
						number.Push(f5.Body);
						continue;
					}
					case "NAME":
					{
						Expression<Func<string>> f4 = () => Environment.MachineName;
						number.Push(f4.Body);
						continue;
					}
					case "PATH":
					{
						Expression<Func<string>> f3 = () => AppDomain.CurrentDomain.BaseDirectory;
						number.Push(f3.Body);
						continue;
					}
					case "USER":
					{
						Expression<Func<string>> f2 = () => Environment.UserName;
						number.Push(f2.Body);
						continue;
					}
					case "REGION":
					{
						Expression<Func<string>> f = () => CultureInfo.CurrentCulture.Name;
						number.Push(f.Body);
						continue;
					}
					}
				}
				if (IsConstant(expr, out var result))
				{
					number.Push(Expression.Constant(result));
				}
				else
				{
					number.Push(GetTagExpression(expr));
				}
			}
			return Expression.Lambda(number.Pop());
		}
		catch (Exception)
		{
			return null;
		}
	}

	public Expression GetTagExpression(string tagName)
	{
		if (_server == null)
		{
			return Expression.Empty();
		}
		switch (_server[tagName].Address.VarType)
		{
		case DataType.BOOL:
			return Expression.Call(_param1, _boolinfo, Expression.Constant(tagName));
		case DataType.BYTE:
		case DataType.INT16:
		case DataType.UINT16:
		case DataType.UINT32:
		case DataType.INT32:
			return Expression.Call(_param1, _intinfo, Expression.Constant(tagName));
		case DataType.FLOAT:
			return Expression.Call(_param1, _floatinfo, Expression.Constant(tagName));
		case DataType.STR:
			return Expression.Call(_param1, _stringinfo, Expression.Constant(tagName));
		default:
			return Expression.Empty();
		}
	}

	public bool GetBool(string tagName)
	{
		if (_server == null)
		{
			return false;
		}
		ITag tag = _server[tagName];
		return tag.Address.VarType switch
		{
			DataType.BOOL => tag.Value.Boolean, 
			DataType.BYTE => Convert.ToBoolean(tag.Value.Byte), 
			DataType.UINT16 => Convert.ToBoolean(tag.Value.UInt16), 
			DataType.INT16 => Convert.ToBoolean(tag.Value.Int16), 
			DataType.UINT32 => Convert.ToBoolean(tag.Value.UInt32), 
			DataType.INT32 => Convert.ToBoolean(tag.Value.Int32), 
			DataType.FLOAT => Convert.ToBoolean(tag.Value.Float), 
			DataType.STR => Convert.ToBoolean(tag.ToString()), 
			_ => false, 
		};
	}

	public float GetFloat(string tagName)
	{
		if (_server == null)
		{
			return 0f;
		}
		ITag tag = _server[tagName];
		return tag.ScaleToValue(tag.Value);
	}

	public int GetInt(string tagName)
	{
		if (_server == null)
		{
			return 0;
		}
		ITag tag = _server[tagName];
		switch (tag.Address.VarType)
		{
		case DataType.BOOL:
			if (!tag.Value.Boolean)
			{
				return 0;
			}
			return 1;
		case DataType.BYTE:
			return tag.Value.Byte;
		case DataType.UINT16:
			return tag.Value.UInt16;
		case DataType.INT16:
			return tag.Value.Int16;
		case DataType.UINT32:
			return (int)tag.Value.UInt32;
		case DataType.INT32:
			return tag.Value.Int32;
		case DataType.FLOAT:
			return Convert.ToInt32(tag.Value.Float);
		case DataType.STR:
			return int.Parse(tag.ToString());
		default:
			return 0;
		}
	}

	public string GetString(string tagName)
	{
		if (_server != null)
		{
			return _server[tagName].ToString();
		}
		return null;
	}

	public int WriteTag(string tagName, object value)
	{
		if (_server == null || value == null)
		{
			return -1;
		}
		ITag tag = _server[tagName];
		if (tag.Address.VarType == DataType.BOOL || tag.Address.VarType == DataType.STR)
		{
			return tag.Write(value);
		}
		float temp;
		if (!(value is string str))
		{
			temp = Convert.ToSingle(value);
		}
		else if (!float.TryParse(str, out temp))
		{
			return -1;
		}
		return tag.Write(tag.ValueToScale(temp));
	}

	private bool IsConstant(string str, out object value)
	{
		if (((str.Length > 1) & (str[0] == '\'')) && str[str.Length - 1] == '\'')
		{
			value = str.Trim('\'');
			return true;
		}
		string upp = str.ToUpper();
		if (upp == "TRUE")
		{
			value = true;
			return true;
		}
		if (upp == "FALSE")
		{
			value = false;
			return true;
		}
		if (_server != null)
		{
			ITag tag = _server[upp];
			if (tag != null)
			{
				if (!_tagList.Contains(tag))
				{
					_tagList.Add(tag);
				}
				value = null;
				return false;
			}
		}
		int dotcount = 0;
		foreach (char opr in str)
		{
			if (opr < '0' || opr > '9')
			{
				if (opr != '.')
				{
					value = str;
					return true;
				}
				if (dotcount > 0)
				{
					value = str;
					return true;
				}
				dotcount++;
			}
		}
		if (dotcount == 0)
		{
			value = int.Parse(str);
		}
		else
		{
			value = float.Parse(str);
		}
		return true;
	}

	public void Clear()
	{
		_tagList.Clear();
	}

	public void Dispose()
	{
		_param1 = null;
		if (_tagList != null)
		{
			_tagList.Clear();
			_tagList = null;
		}
		_boolinfo = (_floatinfo = (_stringinfo = null));
	}
}
