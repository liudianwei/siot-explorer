using System.ComponentModel;
using Chart.Model.Identity;
using Newtonsoft.Json.Linq;

namespace Chart.Model.Helpers;

public static class PackHelper
{
	public static readonly string DataKey = "data";

	public static readonly string XAxisDataKey = "xAxis";

	public static JToken PackSendData(string elementName, JToken token)
	{
		return new JObject
		{
			["name"] = elementName,
			["option"] = token
		};
	}

	public static JToken MakeJsonAndPackSend(string elementName, INotifyPropertyChanged obj, bool ignoreThrowupInnerChangedAttribute = false)
	{
		JToken objx = MakeJsonFrom(obj, ignoreThrowupInnerChangedAttribute);
		return PackSendData(elementName, objx);
	}

	public static JToken MakeJsonFrom(INotifyPropertyChanged obj, bool ignoreThrowupInnerChangedAttribute = false)
	{
		SafeChangedPool safeChangedPool = new SafeChangedPool(obj);
		safeChangedPool.Monitor.Build();
		IChangedToken[] changes = safeChangedPool.Monitor.MakeChangeAllTokens(ignoreThrowupInnerChangedAttribute);
		safeChangedPool.PutChanged(changes);
		AsObjectSetting setting = AsObjectSetting.Default;
		if (ignoreThrowupInnerChangedAttribute)
		{
			setting = new AsObjectSetting
			{
				EnumToString = true,
				IgnoreDecorator = true,
				IgnoreRedirect = true
			};
		}
		return safeChangedPool.ChangesAsJObject(null, setting);
	}

	public static JObject PackChart<TVariable, TId>(JToken source, ChartElement<TVariable, TId> element) where TVariable : VariableInfoBase<TId>
	{
		return new JObject
		{
			["name"] = element.ElementName,
			["x"] = element.Left,
			["y"] = element.Top,
			["width"] = element.Width,
			["height"] = element.Height,
			["option"] = source
		};
	}
}
