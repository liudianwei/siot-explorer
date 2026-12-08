using System;
using System.Collections.Generic;

namespace Script;

public class VBSScript
{
	private static object VBSScript_Lock = new object();

	private static clsScriptEngine _Singleton = null;

	private static object Singleton_Lock = new object();

	public static clsScriptEngine CreateInstance()
	{
		if (_Singleton == null)
		{
			lock (Singleton_Lock)
			{
				if (_Singleton == null)
				{
					_Singleton = new clsScriptEngine();
				}
			}
		}
		return _Singleton;
	}

	public static bool RunVBSScriptInSingleton(string argScript, ref ScriptError argScriptError, Dictionary<string, object> argObjs = null)
	{
		if (string.IsNullOrEmpty(argScript))
		{
			return true;
		}
		bool result = true;
		try
		{
			lock (VBSScript_Lock)
			{
				clsScriptEngine scriptEngine = CreateInstance();
				try
				{
					scriptEngine.Reset();
					scriptEngine.Language = (ScriptLanguage)Enum.Parse(typeof(ScriptLanguage), "VBScript");
					object[] objParameter = new object[0];
					if (argObjs != null)
					{
						foreach (KeyValuePair<string, object> item in argObjs)
						{
							scriptEngine.AddObject(item.Key, item.Value);
						}
					}
					scriptEngine.AddCode(argScript);
					scriptEngine.Run("program", objParameter);
				}
				catch
				{
					argScriptError = scriptEngine.GetError();
					result = false;
				}
			}
		}
		catch (Exception ex)
		{
			argScriptError = new ScriptError
			{
				Description = ex.Message
			};
			result = false;
		}
		return result;
	}

	public static bool RunVBSScript(string argScript, ref ScriptError argScriptError, Dictionary<string, object> argObjs = null)
	{
		if (string.IsNullOrEmpty(argScript))
		{
			return true;
		}
		bool result = true;
		try
		{
			using clsScriptEngine scriptEngine = new clsScriptEngine();
			try
			{
				scriptEngine.Reset();
				scriptEngine.Language = (ScriptLanguage)Enum.Parse(typeof(ScriptLanguage), "VBScript");
				object[] objParameter = new object[0];
				if (argObjs != null)
				{
					foreach (KeyValuePair<string, object> item in argObjs)
					{
						scriptEngine.AddObject(item.Key, item.Value);
					}
				}
				scriptEngine.AddCode(argScript);
				scriptEngine.Run("program", objParameter);
			}
			catch
			{
				argScriptError = scriptEngine.GetError();
				result = false;
			}
		}
		catch (Exception ex)
		{
			argScriptError = new ScriptError
			{
				Description = ex.Message
			};
			result = false;
		}
		return result;
	}
}
