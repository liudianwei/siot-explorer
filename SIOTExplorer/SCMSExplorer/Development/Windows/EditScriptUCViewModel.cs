using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.Document;
using SCMSExplorer.Pages.Puppages;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Development.Windows;

public class EditScriptUCViewModel : Screen
{
	private TextEditor TextEditor;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	public string Script
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Script");
			}
		}
	}

	public string TextEditorText
	{
		get
		{
			if (TextEditor != null)
			{
				return TextEditor.Text;
			}
			return null;
		}
	}

	public EditScriptUCViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argScript = null)
	{
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		Script = argScript;
	}

	private void RefreshTextEditorText()
	{
		if (string.IsNullOrEmpty(Script))
		{
			Script = "'程序入口\r\nfunction program()\r\n\r\n\r\nend function";
		}
		SetEditorText(Script);
	}

	public bool SetEditorText(string argText)
	{
		if (TextEditor != null)
		{
			TextEditor.Text = argText;
			return true;
		}
		return false;
	}

	public void TextEditor_Loaded(object sender, RoutedEventArgs e)
	{
		TextEditor = sender as TextEditor;
		RefreshTextEditorText();
	}

	public void RefreshCommentSelectedText()
	{
		int selectionStart = TextEditor.SelectionStart;
		int offset = TextEditor.Document.GetLineByOffset(selectionStart).Offset;
		int offset2 = selectionStart + TextEditor.SelectionLength;
		DocumentLine lineByOffset = TextEditor.Document.GetLineByOffset(offset2);
		int offset3 = lineByOffset.Offset;
		TextEditor.SelectionStart = offset;
		TextEditor.SelectionLength = offset3 - offset + lineByOffset.Length;
		TextEditor.CaretOffset = offset3 + lineByOffset.Length;
	}

	public void OpenScript()
	{
		string text = FileHelper.OpenFileDialog("*.vbs|*.vbs|*.txt|*.txt|All files(*.*)|*.*");
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		try
		{
			if (File.Exists(text))
			{
				Script = File.ReadAllText(text, TxtEncoding.GetEncoding(text));
				RefreshTextEditorText();
			}
			else
			{
				SYCMessageBox.Show("文件不存在");
			}
		}
		catch (Exception exception)
		{
			SYCMessageBox.Show($"打开文件<{text}>失败！");
			SYCLog.Error($"打开文件<{text}>失败", exception);
		}
	}

	public void Undo()
	{
		if (TextEditor != null)
		{
			TextEditor.Undo();
		}
	}

	public void Redo()
	{
		if (TextEditor != null)
		{
			TextEditor.Redo();
		}
	}

	public void AddComment()
	{
		if (TextEditor != null)
		{
			RefreshCommentSelectedText();
			TextEditor.SelectedText = "'" + TextEditor.SelectedText.Replace(Environment.NewLine, Environment.NewLine + "'");
		}
	}

	public void CancelComment()
	{
		if (TextEditor != null)
		{
			RefreshCommentSelectedText();
			string text = TextEditor.SelectedText;
			if (text.StartsWith("'"))
			{
				text = text.Remove(0, 1);
			}
			TextEditor.SelectedText = text.Replace(Environment.NewLine + "'", Environment.NewLine);
		}
	}

	public void Indent()
	{
		if (TextEditor != null)
		{
			RefreshCommentSelectedText();
			TextEditor.SelectedText = "\t" + TextEditor.SelectedText.Replace(Environment.NewLine, Environment.NewLine + "\t");
		}
	}

	public void Retract()
	{
		if (TextEditor != null)
		{
			RefreshCommentSelectedText();
			string text = TextEditor.SelectedText;
			if (text.StartsWith("\t"))
			{
				text = text.Remove(0, 1);
			}
			TextEditor.SelectedText = text.Replace(Environment.NewLine + "\t", Environment.NewLine);
		}
	}

	public void ReferenceVariable()
	{
		ScriptVariableRefrenceViewModel scriptVariableRefrenceViewModel = new ScriptVariableRefrenceViewModel(WindowManager, ViewManager, EventAggregator);
		if (WindowManager.ShowDialog(scriptVariableRefrenceViewModel) == true)
		{
			bool isWrite = scriptVariableRefrenceViewModel.IsWrite;
			string tagName = scriptVariableRefrenceViewModel.TagName;
			string text = null;
			text = ((!isWrite) ? $"DA.Read(\"{tagName}\")" : $"call DA.Write(\"{tagName}\",0)");
			Reference(text);
		}
	}

	public void ReferenceDatabase()
	{
		ScriptDatabaseRefrenceViewModel scriptDatabaseRefrenceViewModel = new ScriptDatabaseRefrenceViewModel(1);
		if (WindowManager.ShowDialog(scriptDatabaseRefrenceViewModel) == true)
		{
			string argText = null;
			if (scriptDatabaseRefrenceViewModel.CurrentType.Type == "Sqlite")
			{
				string filePath = scriptDatabaseRefrenceViewModel.FilePath;
				argText = "'定义连接数据库变量\r\n\tDim Cnxn, strCnxn\r\n\tDim rs, strSQL\r\n\t'创建ADO连接数据库对象\r\n\tSet Cnxn = CreateObject(\"ADODB.Connection\")\r\n\t'数据库连接字符串\r\n\tstrCnxn = \"Provider=MSDASQL.1;Persist Security Info=False;Extended Properties=\"\"DSN=SQLite3 Datasource;Database=" + filePath + ";StepAPI=0;SyncPragma=NORMAL;NoTXN=0;Timeout=100000;ShortNames=0;LongNames=0;NoCreat=0;NoWCHAR=0;FKSupport=0;JournalMode=;OEMCP=0;LoadExt=;BigInt=0;JDConv=0;\"\"\"\r\n\t'打开数据库\r\n\tCnxn.Open strCnxn\r\n\t\r\n\t''创建接收查询结果的返回对象\r\n\t'Set rs = CreateObject(\"ADODB.Recordset\") \r\n\t''用户自定义查询语句\r\n\t'strSQL = \"select scmsusername from scmsuser\"\r\n\t''执行查询操作\r\n\t'Set rs = Cnxn.Execute(strSQL)\r\n\t''对返回结果进行操作\r\n\t'Dim res\r\n\t'If rs.BOF and rs.EOF Then \r\n\t'\tres = \"\"\r\n\t'else\r\n\t'\trs.MoveFirst\r\n\t'\tres = rs(\"scmsusername\")\r\n\t'End If \r\n\r\n\t'关闭清理数据库\r\n\tIf rs.State = adStateOpen then\r\n\t\trs.Close\r\n\tEnd If\r\n\tIf Cnxn.State = adStateOpen then\r\n\t\tCnxn.Close\r\n\tEnd If\r\n\tSet rs = Nothing\r\n\tSet Cnxn = Nothing\r\n";
			}
			else if (scriptDatabaseRefrenceViewModel.CurrentType.Type == "MySQL")
			{
				string server = scriptDatabaseRefrenceViewModel.Server;
				string user = scriptDatabaseRefrenceViewModel.User;
				string password = scriptDatabaseRefrenceViewModel.Password;
				string dataBase = scriptDatabaseRefrenceViewModel.DataBase;
				argText = "'定义连接数据库变量\r\n\tDim Cnxn, strCnxn\r\n\tDim rs, strSQL\r\n\t'创建ADO连接数据库对象\r\n\tSet Cnxn = CreateObject(\"ADODB.Connection\")\r\n\t'数据库连接字符串\r\n\tstrCnxn = \"Provider=MSDASQL.1;Persist Security Info=True;Extended Properties=\"\"DSN = Mysql; SERVER = " + server + "; UID = " + user + "; PWD = " + password + "; DATABASE = " + dataBase + "; PORT = 3306\"\"\"\r\n\t'打开数据库\r\n\tCnxn.Open strCnxn\r\n\t\r\n\t''创建接收查询结果的返回对象\r\n\t'Set rs = CreateObject(\"ADODB.Recordset\") \r\n\t''用户自定义查询语句\r\n\t'strSQL = \"select scmsusername from scmsuser\"\r\n\t''执行查询操作\r\n\t'Set rs = Cnxn.Execute(strSQL)\r\n\t''对返回结果进行操作\r\n\t'Dim res\r\n\t'If rs.BOF and rs.EOF Then \r\n\t'\tres = \"\"\r\n\t'else\r\n\t'\trs.MoveFirst\r\n\t'\tres = rs(\"scmsusername\")\r\n\t'End If \r\n\r\n\t'关闭清理数据库\r\n\tIf rs.State = adStateOpen then\r\n\t\trs.Close\r\n\tEnd If\r\n\tIf Cnxn.State = adStateOpen then\r\n\t\tCnxn.Close\r\n\tEnd If\r\n\tSet rs = Nothing\r\n\tSet Cnxn = Nothing\r\n";
			}
			Reference(argText);
		}
	}

	public void Reference(string argText)
	{
		if (TextEditor != null)
		{
			TextEditor.SelectedText = argText;
		}
	}
}
