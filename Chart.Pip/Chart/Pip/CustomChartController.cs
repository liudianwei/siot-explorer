using System;
using System.Collections.Generic;
using System.Linq;
using Chart.Model;
using Chart.Model.Datas;
using Chart.Model.Helpers;
using Chart.Model.Identity;
using Newtonsoft.Json.Linq;

namespace Chart.Pip;

public abstract class CustomChartController<TElement, TVariable, TId> : IDisposable where TElement : ChartElement<TVariable, TId> where TVariable : VariableInfoBase<TId>
{
	public SafeChangedPool Pool { get; }

	public TElement Element { get; }

	public event Action<JToken> ReceivedData;

	public event Action Inited;

	public event Action SendChanged;

	public CustomChartController(TElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		Element = element;
		Pool = new SafeChangedPool(Element);
	}

	public void Init()
	{
		Pool.Subscribe();
		IChangedToken[] tks = Pool.Monitor.MakeChangeAllTokens(ignoreThrowupInnerChangedAttribute: true);
		Pool.PutChanged(tks.ToArray());
		Pool.ChangedAdded += Pool_ChangedAdded;
		Pool_ChangedAdded(null);
		Inited?.Invoke();
	}

	public virtual void SendData(IDataView dv)
	{
		JToken ydata = MakeChangeHelper.DataViewAsJobject(dv, Element.Variables);
		JToken xdata = MakeChangeHelper.MakeXAxis(dv);
		SendData(ydata, xdata);
	}

	public virtual void SendChange(JToken token)
	{
		JToken tk = PackHelper.PackSendData(Element.ElementName, token);
		ReceivedData?.Invoke(tk);
	}

	public virtual void SendChange(string token)
	{
		JToken value = JToken.FromObject(token);
		SendChange(value);
	}

	public virtual void SendData(JToken yaxis, JToken xdata)
	{
		JObject obj = new JObject();
		obj["YDataCollection"] = yaxis;
		obj["XData"] = xdata;
		JToken sendObj = PackHelper.PackSendData(Element.ElementName, obj);
		ReceivedData?.Invoke(sendObj);
	}

	public virtual void SendData(string[][] ydatas, string[] xdatas)
	{
		JToken[][] y = ydatas.Select((string[] t) => t.Select((string q) => JToken.FromObject(q)).ToArray()).ToArray();
		JToken[] x = xdatas.Select((string t) => JToken.FromObject(t)).ToArray();
		SendData(y, x);
	}

	public virtual void SendData(JToken[][] ydatas, JToken[] xdatas)
	{
		if (ydatas.Length != Element.Variables.Count)
		{
			throw new ArgumentException("ydatas数量和变量数量不一致，请使用SendData(Dictionary<string, string[]> ydatas,string[] xdatas)");
		}
		Dictionary<JToken, JToken[]> dic = (from x in Enumerable.Range(0, ydatas.Length)
			select new
			{
				ydata = ydatas[x],
				var = Element.Variables[x]
			}).ToDictionary(x => JToken.FromObject(x.var.DimensionName), x => x.ydata);
		SendData(dic, xdatas);
	}

	public virtual void SendData(Dictionary<string, string[]> ydatas, string[] xdatas)
	{
		Dictionary<JToken, JToken[]> y = ydatas.ToDictionary((KeyValuePair<string, string[]> t) => JToken.FromObject(t.Key), (KeyValuePair<string, string[]> t) => t.Value.Select((string q) => (q != null) ? JToken.FromObject(q) : ((JToken)string.Empty)).ToArray());
		JToken[] x = xdatas.Select((string t) => JToken.FromObject(t)).ToArray();
		SendData(y, x);
	}

	public virtual void SendData(Dictionary<JToken, JToken[]> ydatas, JToken[] xdatas)
	{
		JToken ys = MakeYAxisData(ydatas);
		SendData(ys, JArray.FromObject(xdatas));
	}

	public virtual JToken MakeYAxisData(Dictionary<JToken, JToken[]> ydatas)
	{
		JArray arr = new JArray();
		foreach (KeyValuePair<JToken, JToken[]> item in ydatas)
		{
			JObject entity = new JObject();
			entity["name"] = item.Key;
			entity["YData"] = JArray.FromObject(item.Value);
			arr.Add(entity);
		}
		return arr;
	}

	public void Send(JToken token)
	{
		ReceivedData?.Invoke(token);
	}

	private void Pool_ChangedAdded(IChangedToken obj)
	{
		Pool.MergeChanged();
		JObject jarry = Pool.ChangesAsJObject(null, new AsObjectSetting
		{
			EnumToString = true,
			IgnoreDecorator = true,
			IgnoreRedirect = true
		});
		JToken sendData = PackHelper.PackSendData(Element.ElementName, jarry);
		ReceivedData?.Invoke(sendData);
		SendChanged?.Invoke();
	}

	public virtual void Dispose()
	{
		Pool.ChangedAdded -= Pool_ChangedAdded;
		Pool.Unsubscribe();
	}
}
