using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SCMSExplorer.Development.Windows;
using SCMSExplorerData;
using SIOTExplorer.NodeDb;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class ExpressionManageViewModel : AutoScreen, IHandle<SelectVariableUCResultEvent>, IHandle, IHandle<SelectVariableUCFocusEvent>
{
	private TextBox TextBox;

	private ScrollViewer FormulaTextScrollViewer;

	private ScrollViewer FormulaDescribeTextScrollViewer;

	private Guid ArrayId;

	private List<InnerVariableDataItem> DataItems;

	private string TagName;

	private Hashtable hash;

	private string Mark = "InternalFormula";

	private int Focusfalg = 2;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private readonly Guid _siotId;

	public string FormulaText
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("FormulaText");
			}
		}
	}

	public string FormulaDescribeText
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("FormulaDescribeText");
			}
		}
	}

	public string CurrentVariableName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("CurrentVariableName");
			}
		}
	}

	public string CurrentVariableDescription
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("CurrentVariableDescription");
			}
		}
	}

	public SelectVariableUCViewModel CurrentSelectVariableUCViewModel
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentSelectVariableUCViewModel");
			}
		}
	}

	public ExpressionManageViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, Guid arrayId, List<InnerVariableDataItem> dataItems, InnerVariableDataItem tag, Guid siotId)
	{
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		EventAggregator.Subscribe(this);
		Mark = "InternalFormula" + Guid.NewGuid().ToString();
		List<string> nmericalDataType = ProtocolDataType.GetNmericalDataType();
		CurrentSelectVariableUCViewModel = new SelectVariableUCViewModel(argEventAggregator, Mark, nmericalDataType);
		ArrayId = arrayId;
		DataItems = dataItems;
		TagName = tag.Name;
		FormulaText = tag.Expression;
		FormulaDescribeText = tag.ExpressionDesc;
		_siotId = siotId;
	}

	~ExpressionManageViewModel()
	{
		EventAggregator.Unsubscribe(this);
	}

	public void Handle(SelectVariableUCResultEvent argMessage)
	{
		if (argMessage != null && argMessage.Mark == Mark)
		{
			CurrentVariableName = argMessage.TagName;
			CurrentVariableDescription = argMessage.TagDesc;
			string formulaText = FormulaText;
			string text;
			if (string.IsNullOrEmpty(formulaText))
			{
				text = "";
			}
			else
			{
				text = ((!(formulaText.Substring(formulaText.Length - 1) == "+") && !(formulaText.Substring(formulaText.Length - 1) == "-") && !(formulaText.Substring(formulaText.Length - 1) == "*") && !(formulaText.Substring(formulaText.Length - 1) == "/") && !(formulaText.Substring(formulaText.Length - 1) == "(")) ? "+" : "");
			}
			FormulaText = FormulaText + text + "[" + CurrentVariableName + "]";
			if (string.IsNullOrEmpty(CurrentVariableDescription))
			{
				FormulaDescribeText = FormulaDescribeText + text + "[" + CurrentVariableName + "]";
			}
			else
			{
				FormulaDescribeText = FormulaDescribeText + text + "[" + CurrentVariableDescription + "]";
			}
			ScrollToBottom();
		}
	}

	public void Handle(SelectVariableUCFocusEvent argMessage)
	{
		if (argMessage != null && argMessage.Mark == Mark)
		{
			Focusfalg = argMessage.falg;
		}
	}

	public new void TextBox_Loaded(object sender, RoutedEventArgs e)
	{
		TextBox = sender as TextBox;
	}

	public void FormulaText_Loaded(object sender, RoutedEventArgs e)
	{
		FormulaTextScrollViewer = sender as ScrollViewer;
	}

	public void FormulaDescribeText_Loaded(object sender, RoutedEventArgs e)
	{
		FormulaDescribeTextScrollViewer = sender as ScrollViewer;
	}

	public void Button_Click(object sender, RoutedEventArgs e)
	{
		if (Focusfalg == 1)
		{
			return;
		}
		Button button = sender as Button;
		FormulaText = ZeroPadding(FormulaText, button.Content.ToString());
		FormulaDescribeText = ZeroPadding(FormulaDescribeText, button.Content.ToString());
		if (JudgeInputFormat(button.Content.ToString()))
		{
			if (button.Content.ToString() == "←")
			{
				FormulaText = Delete(FormulaText);
				FormulaDescribeText = Delete(FormulaDescribeText);
			}
			else
			{
				FormulaText += button.Content.ToString();
				FormulaDescribeText += button.Content.ToString();
			}
			ScrollToBottom();
		}
	}

	public void Window_KeyDown(object sender, KeyEventArgs e)
	{
		if (Focusfalg == 1)
		{
			return;
		}
		string text = "";
		switch (e.Key)
		{
		case Key.D0:
		case Key.NumPad0:
			text += "0";
			break;
		case Key.D1:
		case Key.NumPad1:
			text += "1";
			break;
		case Key.D2:
		case Key.NumPad2:
			text += "2";
			break;
		case Key.D3:
		case Key.NumPad3:
			text += "3";
			break;
		case Key.D4:
		case Key.NumPad4:
			text += "4";
			break;
		case Key.D5:
		case Key.NumPad5:
			text += "5";
			break;
		case Key.D6:
		case Key.NumPad6:
			text += "6";
			break;
		case Key.D7:
		case Key.NumPad7:
			text += "7";
			break;
		case Key.D8:
		case Key.NumPad8:
			text += "8";
			break;
		case Key.D9:
		case Key.NumPad9:
			text += "9";
			break;
		case Key.Add:
			text += "+";
			break;
		case Key.Subtract:
			text += "-";
			break;
		case Key.Multiply:
			text += "*";
			break;
		case Key.Divide:
			text += "/";
			break;
		case Key.Decimal:
			text += ".";
			break;
		case Key.Back:
			FormulaText = Delete(FormulaText);
			FormulaDescribeText = Delete(FormulaDescribeText);
			break;
		}
		if (e.KeyStates == Keyboard.GetKeyStates(Key.D9) && e.KeyboardDevice.Modifiers.HasFlag(ModifierKeys.Shift))
		{
			text = "(";
		}
		else if (e.KeyStates == Keyboard.GetKeyStates(Key.D0) && e.KeyboardDevice.Modifiers.HasFlag(ModifierKeys.Shift))
		{
			text = ")";
		}
		if (!string.IsNullOrEmpty(text))
		{
			FormulaText = ZeroPadding(FormulaText, text);
			FormulaDescribeText = ZeroPadding(FormulaDescribeText, text);
			if (!JudgeInputFormat(text))
			{
				return;
			}
			FormulaText += text;
			FormulaDescribeText += text;
		}
		ScrollToBottom();
	}

	public void InsertCommand()
	{
		string formulaText = FormulaText;
		string text;
		if (string.IsNullOrEmpty(formulaText))
		{
			text = "";
		}
		else
		{
			text = ((!(formulaText.Substring(formulaText.Length - 1) == "+") && !(formulaText.Substring(formulaText.Length - 1) == "-") && !(formulaText.Substring(formulaText.Length - 1) == "*") && !(formulaText.Substring(formulaText.Length - 1) == "/") && !(formulaText.Substring(formulaText.Length - 1) == "(")) ? "+" : "");
		}
		FormulaText = FormulaText + text + "[" + CurrentVariableName + "]";
		if (string.IsNullOrEmpty(CurrentVariableDescription))
		{
			FormulaDescribeText = FormulaDescribeText + text + "[" + CurrentVariableName + "]";
		}
		else
		{
			FormulaDescribeText = FormulaDescribeText + text + "[" + CurrentVariableDescription + "]";
		}
		ScrollToBottom();
	}

	public void ClearCommand()
	{
		FormulaText = "";
		FormulaDescribeText = "";
	}

	public void FormulaText_ScrollChanged(object sender, ScrollChangedEventArgs e)
	{
		if (e.OriginalSource is ScrollViewer scrollViewer && FormulaDescribeTextScrollViewer != null)
		{
			FormulaDescribeTextScrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset);
		}
	}

	public void FormulaDescribeText_ScrollChanged(object sender, ScrollChangedEventArgs e)
	{
		if (e.OriginalSource is ScrollViewer scrollViewer && FormulaTextScrollViewer != null)
		{
			FormulaTextScrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset);
		}
	}

	public void SaveAndCloseWindow()
	{
		if (!string.IsNullOrEmpty(FormulaText))
		{
			string value = $"[{TagName}]";
			if (FormulaText.Contains(value))
			{
				SYCMessageBox.Show("公式不能引用本身变量名，请重新配置！");
				return;
			}
		}
		if (JudgeFormulaFormat(FormulaText))
		{
			if (JudgeFormulaLoop(FormulaText) != null)
			{
				SYCMessageBox.Show("公式存在变量之间循环引用，请重新配置！");
			}
			else
			{
				RequestClose(true);
			}
		}
	}

	public string Delete(string argText)
	{
		string text = argText;
		if (!string.IsNullOrEmpty(argText))
		{
			if (argText.Substring(argText.Length - 1) == "]")
			{
				string[] array = argText.Split('[');
				int num = array[array.Count() - 1].Length + 1;
				text = text.Substring(0, text.Length - num);
			}
			else
			{
				text = text.Substring(0, text.Length - 1);
			}
		}
		return text;
	}

	public string ZeroPadding(string argText, string argDown)
	{
		string text = argText;
		switch (argDown)
		{
		case "+":
		case "-":
		case "*":
		case "/":
			if (string.IsNullOrEmpty(text))
			{
				text = "0";
			}
			break;
		case ".":
		{
			string text2 = text;
			if (string.IsNullOrEmpty(text))
			{
				text += "0";
			}
			else if (Regex.IsMatch(text2.Substring(text2.Length - 1), "^[\\+\\-\\*\\/\\(]+$"))
			{
				text += "0";
			}
			break;
		}
		}
		return text;
	}

	public bool JudgeInputFormat(string arg)
	{
		if (arg == "0")
		{
			string formulaText = FormulaText;
			if (formulaText.Substring(formulaText.Length - 1) == "/")
			{
				return false;
			}
		}
		switch (arg)
		{
		case "+":
		case "-":
		case "*":
		case "/":
		{
			string formulaText4 = FormulaText;
			if (string.IsNullOrEmpty(formulaText4))
			{
				return false;
			}
			if (!Regex.IsMatch(formulaText4.Substring(formulaText4.Length - 1), "^[0-9)\\]]+$"))
			{
				return false;
			}
			break;
		}
		case "(":
		{
			string formulaText5 = FormulaText;
			if (string.IsNullOrEmpty(formulaText5))
			{
				return true;
			}
			if (!Regex.IsMatch(formulaText5.Substring(formulaText5.Length - 1), "^[\\+\\-\\*\\/]+$"))
			{
				return false;
			}
			break;
		}
		case ")":
		{
			string formulaText6 = FormulaText;
			if (string.IsNullOrEmpty(formulaText6))
			{
				return false;
			}
			if (!Regex.IsMatch(formulaText6.Substring(formulaText6.Length - 1), "^[0-9\\]]+$"))
			{
				return false;
			}
			int num = formulaText6.Split('(').Count() - 1;
			int num2 = formulaText6.Split(')').Count() - 1;
			if (num <= num2)
			{
				return false;
			}
			break;
		}
		default:
			if (Regex.IsMatch(arg, "^[0-9]+$"))
			{
				string formulaText2 = FormulaText;
				if (string.IsNullOrEmpty(formulaText2))
				{
					return true;
				}
				if (!Regex.IsMatch(formulaText2.Substring(formulaText2.Length - 1), "^[0-9\\+\\-\\*\\/\\(\\.]+$"))
				{
					return false;
				}
			}
			else
			{
				if (!(arg == "."))
				{
					break;
				}
				string formulaText3 = FormulaText;
				if (string.IsNullOrEmpty(formulaText3))
				{
					return false;
				}
				if (!Regex.IsMatch(formulaText3.Substring(formulaText3.Length - 1), "^[0-9]+$"))
				{
					return false;
				}
				string[] array = formulaText3.Split('.');
				if (array.Count() > 1)
				{
					string text = array[array.Count() - 1];
					if (!text.Contains("+") && !text.Contains("-") && !text.Contains("*") && !text.Contains("/"))
					{
						return false;
					}
				}
			}
			break;
		}
		return true;
	}

	public void ScrollToBottom()
	{
		FormulaTextScrollViewer.ScrollToEnd();
		FormulaDescribeTextScrollViewer.ScrollToEnd();
	}

	public bool JudgeFormulaFormat(string arg)
	{
		if (!string.IsNullOrEmpty(arg))
		{
			if (Regex.IsMatch(arg.Substring(arg.Length - 1), "^[\\+\\-\\*\\/\\.]+$"))
			{
				SYCMessageBox.Show("抱歉,保存失败,公式不能以运算符、小数点结尾,请检查！");
				return false;
			}
			int num = arg.Split('(').Count() - 1;
			int num2 = arg.Split(')').Count() - 1;
			if (num != num2)
			{
				SYCMessageBox.Show("抱歉,保存失败,公式左右小括号数不相等,请检查！");
				return false;
			}
		}
		return true;
	}

	private string JudgeFormulaLoop(string expression)
	{
		hash = new Hashtable();
		hash.Add(TagName, expression);
		if (DataItems != null)
		{
			foreach (InnerVariableDataItem dataItem in DataItems)
			{
				if (!hash.ContainsKey(dataItem.Name))
				{
					hash.Add(dataItem.Name, dataItem.Expression);
				}
			}
		}
		List<scmsInnerVariable> list;
		using (NodeDbContext nodeDbContext = new NodeDbContext(_siotId))
		{
			list = nodeDbContext.scmsInnerVariable.Where((scmsInnerVariable l) => l.vArrayId != ArrayId && l.vExpression != null && l.vExpression.Trim() != "").ToList();
		}
		foreach (scmsInnerVariable item in list)
		{
			if (!hash.ContainsKey(item.vName))
			{
				hash.Add(item.vName, item.vExpression);
			}
		}
		List<string> refrencePath = new List<string>();
		return Recursion(refrencePath, TagName, expression);
	}

	private string Recursion(List<string> refrencePath, string tagName, string expression)
	{
		refrencePath.Add(tagName);
		while (true)
		{
			int num = expression.IndexOf("[");
			int num2 = expression.IndexOf("]");
			if (num == -1 || num2 == -1)
			{
				break;
			}
			string text = expression.Substring(num, num2 - num + 1);
			string text2 = text.Replace("[", "").Replace("]", "");
			if (text2 != tagName && hash.ContainsKey(text2))
			{
				List<string> list = new List<string>();
				list.AddRange(refrencePath);
				if (list.Contains(text2))
				{
					string text3 = "开始";
					foreach (string item in list)
					{
						text3 = text3 + "->【" + item + "】";
					}
					text3 = text3 + "->【" + text2 + "】";
					return $"公式存在变量之间循环引用，引用路径：{text3}";
				}
				string text4 = Recursion(list, text2, hash[text2].ToString());
				if (text4 != null)
				{
					return text4;
				}
			}
			expression = expression.Replace(text, "");
		}
		return null;
	}
}
