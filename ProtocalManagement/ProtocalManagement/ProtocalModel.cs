using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ProtocalManagement;

public class ProtocalModel
{
	private List<ProtocalParam> _allAdvancedParams;

	private List<ProtocalParam> _allProtocalParams;

	public string protocalKey { get; set; }

	public string protocalName { get; set; }

	public string protocalSupportDesc { get; set; }

	public bool protocalScanParam { get; set; }

	public List<ProtocalSuppiler> protocalSuppiler { get; set; }

	public List<ProtocalParam> protocalParams { get; set; }

	public List<ProtocalDatatype> protocalDataType { get; set; }

	public string protocalAddressRule { get; set; }

	public string protocalType { get; set; }

	public string protocalDeviceType { get; set; }

	public bool IsShowProtocalName { get; set; }

	public SiteParams siteParam { get; set; }

	public ProtocalAddressConfig protocalAddressConfig { get; set; }

	public List<AdvancedParams> advancedParams { get; set; }

	[JsonIgnore]
	public List<ProtocalParam> allAdvancedParams
	{
		get
		{
			if (_allAdvancedParams != null)
			{
				return _allAdvancedParams;
			}
			_allAdvancedParams = new List<ProtocalParam>();
			List<ProtocalParam> list = new List<ProtocalParam>();
			advancedParams?.ForEach((AdvancedParams p) =>
			{
				list.AddRange(p.moduleParams);
			});
			_allAdvancedParams = list;
			return _allAdvancedParams;
		}
	}

	[JsonIgnore]
	public List<ProtocalParam> allProtocalParams
	{
		get
		{
			if (_allProtocalParams != null)
			{
				return _allProtocalParams;
			}
			_allProtocalParams = new List<ProtocalParam>();
			List<ProtocalParam> list = new List<ProtocalParam>();
			advancedParams?.ForEach((AdvancedParams p) =>
			{
				list.AddRange(p.moduleParams);
			});
			_allProtocalParams = protocalParams.Union(list).ToList();
			return _allProtocalParams;
		}
	}

	public void ProcessBefore()
	{
		protocalAddressConfig = protocalAddressConfig ?? ProtocalAddressConfig.GetDefaultConfig();
		protocalAddressConfig.elements = protocalAddressConfig.elements ?? new List<Element>();
		if (!protocalAddressConfig.elements.Any((Element e) => e.key == "dataType"))
		{
			protocalAddressConfig.elements.Add(new Element
			{
				IsVirtual = true,
				type = "select",
				key = "dataType",
				SelectValues_Real = protocalDataType?.SelectMany((ProtocalDatatype e) => e.type).Distinct()?.Select((string e) => new Element_SelectValue
				{
					Key = e,
					Value = e
				}).ToList()
			});
		}
		foreach (Element element in protocalAddressConfig.elements)
		{
			if (element.IsStrLength)
			{
				element.valueRule = new ValueRule
				{
					defaultValue = "1",
					minValue = 1,
					maxValue = 255,
					rule = "^.+$"
				};
			}
			if (element.selectValues == null || element.SelectValues_Real != null)
			{
				continue;
			}
			element.SelectValues_Real = new List<Element_SelectValue>();
			foreach (JToken item in element.selectValues)
			{
				if (item.Type == JTokenType.Object)
				{
					element.SelectValues_Real.Add(new Element_SelectValue
					{
						Key = item["key"].ToString(),
						Value = item["name"].ToString()
					});
				}
				else
				{
					element.SelectValues_Real.Add(new Element_SelectValue
					{
						Key = item.ToString(),
						Value = item.ToString()
					});
				}
			}
		}
	}
}
