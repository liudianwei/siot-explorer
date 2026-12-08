using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SYC.Common;

namespace ProtocalManagement;

public class Element : BaseNotifyPropertyChanged
{
	private ValueRule _valueRule;

	public string key { get; set; }

	public string name { get; set; }

	public string type { get; set; }

	[JsonIgnore]
	public bool IsSelect => type == "select";

	[JsonIgnore]
	public bool IsValue => type == "value";

	[JsonIgnore]
	public bool IsVirtual { get; set; }

	public List<JToken> selectValues { get; set; }

	public string selectValue { get; set; }

	[JsonIgnore]
	public List<Element_SelectValue> SelectValues_Real { get; set; }

	public ValueRule valueRule
	{
		get
		{
			if (_valueRule == null)
			{
				_valueRule = new ValueRule
				{
					defaultValue = string.Empty,
					rule = "^\\d+$"
				};
			}
			return _valueRule;
		}
		set
		{
			_valueRule = value;
		}
	}

	public string systemType { get; set; }

	[JsonIgnore]
	public bool IsStrLength => systemType == "StrLength";

	public void Overwrite(JObject jObject)
	{
		if (jObject.TryGetValue(key + "_Advanced", out JToken value))
		{
			Advanced advanced = JsonConvert.DeserializeObject<Advanced>(value?.ToString() ?? string.Empty);
			if (advanced != null && advanced.valueRule != null)
			{
				Mapper(advanced.valueRule, valueRule);
			}
		}
	}

	public void Mapper(object source, object target)
	{
		foreach (PropertyInfo sp in from e in source.GetType().GetProperties()
			where e.CanWrite && e.CanRead
			select e)
		{
			object sourceObj = sp.GetValue(source);
			if (sourceObj != null)
			{
				object targetObj = sp.GetValue(target);
				if (targetObj == null && IsCustomType(sp.PropertyType))
				{
					targetObj = Activator.CreateInstance(sp.PropertyType);
				}
				if (IsCustomType(sp.PropertyType))
				{
					sp.SetValue(target, targetObj);
					Mapper(sourceObj, targetObj);
				}
				else
				{
					sp.SetValue(target, sourceObj);
				}
			}
		}
	}

	public bool IsCustomType(Type type)
	{
		if (type != typeof(object) && Type.GetTypeCode(type) == TypeCode.Object)
		{
			return type.IsClass;
		}
		return false;
	}

	public Element CopySth()
	{
		Element obj = MemberwiseClone() as Element;
		obj.valueRule = JsonConvert.DeserializeObject<ValueRule>(JsonConvert.SerializeObject(valueRule));
		return obj;
	}
}
