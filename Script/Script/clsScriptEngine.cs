using System;
using MSScriptControl;

namespace Script;

public class clsScriptEngine : IDisposable
{
	private ScriptControl msc;

	public ScriptLanguage Language
	{
		get
		{
			return (ScriptLanguage)Enum.Parse(typeof(ScriptLanguage), msc.Language, ignoreCase: false);
		}
		set
		{
			msc.Language = value.ToString();
		}
	}

	public bool AllowUI
	{
		get
		{
			return msc.AllowUI;
		}
		set
		{
			msc.AllowUI = value;
		}
	}

	public bool UseSafeSubset
	{
		get
		{
			return msc.UseSafeSubset;
		}
		set
		{
			msc.UseSafeSubset = true;
		}
	}

	public event RunErrorHandler RunError;

	public event RunTimeoutHandler RunTimeout;

	public clsScriptEngine()
		: this(ScriptLanguage.VBScript)
	{
	}

	public clsScriptEngine(ScriptLanguage language)
	{
		msc = new ScriptControlClass();
		msc.Language = language.ToString();
		((IScriptControl)msc).Timeout = -1;
		((DScriptControlSource_Event)msc).Error += ScriptEngine_Error;
		((DScriptControlSource_Event)msc).Timeout += ScriptEngine_Timeout;
	}

	public clsScriptEngine(ScriptLanguage language, int timeout)
	{
		msc = new ScriptControlClass();
		msc.Language = language.ToString();
		msc.AllowUI = false;
		((IScriptControl)msc).Timeout = timeout;
		((DScriptControlSource_Event)msc).Error += ScriptEngine_Error;
		((DScriptControlSource_Event)msc).Timeout += ScriptEngine_Timeout;
	}

	public void Dispose()
	{
		if (msc != null)
		{
			((DScriptControlSource_Event)msc).Error -= ScriptEngine_Error;
			((DScriptControlSource_Event)msc).Timeout -= ScriptEngine_Timeout;
			msc.Reset();
			msc = null;
		}
	}

	public void AddCode(string code)
	{
		msc.AddCode(code);
	}

	public void AddObject(string name, object obj, bool addmember = false)
	{
		msc.AddObject(name, obj, addmember);
	}

	public object Eval(string expression)
	{
		return msc.Eval(expression);
	}

	public void ExecuteStatement(string statement)
	{
		msc.ExecuteStatement(statement);
	}

	public object Run(string functionname, object[] parameters)
	{
		return msc.Run(functionname, ref parameters);
	}

	public void Reset()
	{
		msc.Reset();
	}

	private void OnError()
	{
		if (RunError != null)
		{
			RunError();
		}
	}

	private void OnTimeout()
	{
		if (RunTimeout != null)
		{
			RunTimeout();
		}
	}

	private void ScriptEngine_Error()
	{
	}

	public ScriptError GetError()
	{
		Error error = ((IScriptControl)msc).Error;
		return new ScriptError
		{
			Column = error.Column,
			Description = error.Description,
			Line = error.Line,
			Number = error.Number,
			Source = error.Source,
			Text = error.Text
		};
	}

	private void ScriptEngine_Timeout()
	{
	}
}
