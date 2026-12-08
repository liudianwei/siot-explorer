using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using SIOTExplorer.NodeDb;

namespace SCMSExplorer.Pages.Puppages;

public class IntefaceConfigHelper
{
	private ScmsIntefaceHttp ScmsIntefaceHttp;

	private bool IsLocal;

	private static string[] TagSample = new string[3] { "tag1", "tag2", "tag3" };

	private bool IsHttpGet => ScmsIntefaceHttp.RequestType == "GET";

	public IntefaceConfigHelper(ScmsIntefaceHttp scmsIntefaceHttp, bool isLocal)
	{
		ScmsIntefaceHttp = scmsIntefaceHttp;
		IsLocal = isLocal;
	}

	public List<ScmsIntefaceHttpConfig> JsonToList(string json, string type)
	{
		List<ScmsIntefaceHttpConfig> list = new List<ScmsIntefaceHttpConfig>();
		JsonTextReader jsonTextReader = new JsonTextReader(new StringReader(json));
		bool flag = true;
		ScmsIntefaceHttpConfig scmsIntefaceHttpConfig = null;
		bool flag2 = false;
		while (jsonTextReader.Read())
		{
			if (flag)
			{
				flag = false;
				if (jsonTextReader.TokenType != JsonToken.StartObject)
				{
					throw new Exception("解析失败，只支持根节点为Object");
				}
				continue;
			}
			ScmsIntefaceHttpConfig scmsIntefaceHttpConfig2 = scmsIntefaceHttpConfig;
			if (scmsIntefaceHttpConfig?.Depth != jsonTextReader.Depth && !new JsonToken[3]
			{
				JsonToken.EndObject,
				JsonToken.EndArray,
				JsonToken.PropertyName
			}.Contains(jsonTextReader.TokenType) && !flag2)
			{
				ScmsIntefaceHttpConfig scmsIntefaceHttpConfig3 = AddNewEntity(jsonTextReader, list, type);
				if (scmsIntefaceHttpConfig3 != null)
				{
					scmsIntefaceHttpConfig = scmsIntefaceHttpConfig3;
				}
			}
			if (scmsIntefaceHttpConfig2 != scmsIntefaceHttpConfig && scmsIntefaceHttpConfig2?.NodeType == "array")
			{
				if (new JsonToken[2]
				{
					JsonToken.StartArray,
					JsonToken.StartObject
				}.Contains(jsonTextReader.TokenType))
				{
					scmsIntefaceHttpConfig.SetSystemType("Items", setNodeProperty: true);
				}
				else
				{
					scmsIntefaceHttpConfig.SetSystemType("@Tag", setNodeProperty: true);
				}
			}
			string text = jsonTextReader.Value?.ToString();
			switch (jsonTextReader.TokenType)
			{
			case JsonToken.StartArray:
				if (scmsIntefaceHttpConfig.SystemType != "@Tag")
				{
					scmsIntefaceHttpConfig.NodeType = "array";
					scmsIntefaceHttpConfig.Value = "——";
				}
				break;
			case JsonToken.EndArray:
				if (scmsIntefaceHttpConfig.SystemType == "Items")
				{
					scmsIntefaceHttpConfig.NodeType = "string";
					scmsIntefaceHttpConfig.SetSystemType("@Tag", setNodeProperty: true);
				}
				break;
			case JsonToken.StartObject:
				scmsIntefaceHttpConfig.NodeType = "object";
				scmsIntefaceHttpConfig.Value = "——";
				break;
			case JsonToken.PropertyName:
			{
				ScmsIntefaceHttpConfig scmsIntefaceHttpConfig4 = AddNewEntity(jsonTextReader, list, type);
				if (scmsIntefaceHttpConfig4 != null)
				{
					scmsIntefaceHttpConfig = scmsIntefaceHttpConfig4;
					scmsIntefaceHttpConfig.Key = text;
				}
				break;
			}
			case JsonToken.Float:
			case JsonToken.String:
			case JsonToken.Null:
				scmsIntefaceHttpConfig.NodeType = "string";
				scmsIntefaceHttpConfig.Value = text;
				break;
			case JsonToken.Integer:
				scmsIntefaceHttpConfig.NodeType = "integer";
				scmsIntefaceHttpConfig.Value = text?.ToLower();
				break;
			case JsonToken.Boolean:
				scmsIntefaceHttpConfig.NodeType = "boolean";
				scmsIntefaceHttpConfig.Value = text;
				break;
			case JsonToken.Date:
				scmsIntefaceHttpConfig.NodeType = "string";
				scmsIntefaceHttpConfig.Value = ((DateTime)jsonTextReader.Value).ToString("yyyy-MM-dd HH:mm:ss");
				break;
			}
			flag2 = jsonTextReader.TokenType == JsonToken.EndArray;
		}
		if (IsHttpGet)
		{
			foreach (ScmsIntefaceHttpConfig item in list.Where((ScmsIntefaceHttpConfig f) => f.SystemType == "@Tag"))
			{
				item.Parent = null;
			}
			list = list.Where((ScmsIntefaceHttpConfig f) => f.SystemType != "@Tag").ToList();
		}
		return list;
	}

	private ScmsIntefaceHttpConfig AddNewEntity(JsonTextReader reader, List<ScmsIntefaceHttpConfig> list, string type)
	{
		ScmsIntefaceHttpConfig scmsIntefaceHttpConfig = list.LastOrDefault((ScmsIntefaceHttpConfig e) => e.Depth == reader.Depth - 1);
		if (scmsIntefaceHttpConfig != null)
		{
			if (scmsIntefaceHttpConfig.NodeType == "array" && scmsIntefaceHttpConfig.HasChildren)
			{
				return null;
			}
			if (scmsIntefaceHttpConfig.Children.Any((ScmsIntefaceHttpConfig e) => e.Key == reader.Value?.ToString()))
			{
				return null;
			}
		}
		ScmsIntefaceHttpConfig scmsIntefaceHttpConfig2 = new ScmsIntefaceHttpConfig
		{
			Id = Guid.NewGuid(),
			IsRequired = true,
			Depth = reader.Depth,
			Type = type,
			IntefaceId = ScmsIntefaceHttp.Id,
			IsNew = true,
			NodeProperty = "default"
		};
		scmsIntefaceHttpConfig2.Parent = scmsIntefaceHttpConfig;
		list.Add(scmsIntefaceHttpConfig2);
		return scmsIntefaceHttpConfig2;
	}

	public void RefreshNode(ScmsIntefaceHttpConfig entity)
	{
		RefreshNodeType(entity);
		RefreshNodeProperty(entity);
		entity.Refresh();
	}

	private void RefreshNodeType(ScmsIntefaceHttpConfig entity)
	{
		List<string> result = NodeTypes.AllNodeTypes;
		if (IsHttpGet)
		{
			if (entity.Type == "responsebody" && entity.Parent?.NodeType == "array")
			{
				result = new List<string> { "array", "object" };
			}
		}
		else if (entity.Parent?.NodeType == "object" && (entity.Parent?.NodeProperty == "tag_name" || entity.Parent?.NodeProperty == "tags"))
		{
			result = new List<string> { "string", "integer", "boolean" };
		}
		MergeList(entity.NodeTypes, result, NodeTypes.AllNodeTypes);
		if (!entity.NodeTypes.Contains(entity.NodeType))
		{
			entity.NodeType = entity.NodeTypes.FirstOrDefault();
		}
	}

	private void RefreshNodeProperty(ScmsIntefaceHttpConfig entity)
	{
		List<string> list = new List<string>();
		if (IsHttpGet)
		{
			switch (entity.NodeType)
			{
			case "string":
				list = new List<string> { "default", "code", "time", "query_time" };
				break;
			case "boolean":
				list = new List<string> { "default", "code" };
				break;
			case "array":
				list = new List<string> { "default" };
				break;
			case "object":
				list = new List<string> { "default" };
				break;
			case "integer":
				list = new List<string> { "default", "code" };
				break;
			}
		}
		else if (entity.Parent?.NodeType == "object" && (entity.Parent?.NodeProperty == "tag_name" || entity.Parent?.NodeProperty == "tags"))
		{
			switch (entity.NodeType)
			{
			case "string":
				list = ((!(entity.Parent?.NodeProperty == "tags")) ? new List<string> { "tag_value", "tag_quality", "tag_desc", "tag_type" } : new List<string> { "tag_name", "tag_value", "tag_quality", "tag_desc", "tag_type" });
				break;
			case "boolean":
				list = new List<string> { "tag_value", "tag_quality" };
				break;
			case "integer":
				list = new List<string> { "tag_value", "tag_quality" };
				break;
			}
		}
		else
		{
			switch (entity.NodeType)
			{
			case "string":
				list = new List<string> { "default", "tag_name", "tag_value", "tag_quality", "tag_desc", "tag_type", "code", "time", "query_time" };
				break;
			case "boolean":
				list = new List<string> { "default", "tag_value", "tag_quality", "code" };
				break;
			case "array":
				list = new List<string> { "default" };
				break;
			case "object":
				list = ((!(entity.Parent?.NodeType == "array") || !(entity.NodeType == "object")) ? new List<string> { "default", "tag_name" } : new List<string> { "default", "tags" });
				break;
			case "integer":
				list = new List<string> { "default", "tag_value", "tag_quality", "code" };
				break;
			}
		}
		if (entity.Parent == null && entity.NodeType != "array" && entity.NodeType != "object")
		{
			string[] array = list.ToArray();
			foreach (string text in array)
			{
				if (NodePropertys.IsTag(text))
				{
					list.Remove(text);
				}
			}
		}
		if ((!IsLocal || !(entity.Type == "responsebody")) && !(ScmsIntefaceHttp.RequestType == "Publish"))
		{
			string[] array = list.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				_ = array[i];
				list.Remove("code");
				list.Remove("time");
			}
		}
		if ((!IsLocal || !(entity.Type == "requestbody")) && !(ScmsIntefaceHttp.RequestType == "Subscribe"))
		{
			string[] array = list.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				_ = array[i];
				list.Remove("query_time");
			}
		}
		MergeList(entity.NodeProperties, list, NodePropertys.AllNodeProperties);
		if (!entity.NodeProperties.Contains(entity.NodeProperty))
		{
			entity.NodeProperty = entity.NodeProperties.FirstOrDefault();
		}
	}

	private void MergeList(ObservableCollection<string> values, List<string> result, List<string> standradList)
	{
		string[] array;
		foreach (string item3 in result)
		{
			if (values.Contains(item3))
			{
				continue;
			}
			int num = 0;
			bool flag = false;
			array = values.ToArray();
			foreach (string item in array)
			{
				if (standradList.IndexOf(item3) < standradList.IndexOf(item))
				{
					values.Insert(num, item3);
					flag = true;
					break;
				}
				num++;
			}
			if (!flag)
			{
				values.Add(item3);
			}
		}
		array = values.ToArray();
		foreach (string item2 in array)
		{
			if (!result.Contains(item2))
			{
				values.Remove(item2);
			}
		}
	}

	public ScmsIntefaceHttpConfig AddItem(ScmsIntefaceHttpConfig selected, ObservableCollection<ScmsIntefaceHttpConfig> list, string type, bool isHeader = false, bool createChild = false, bool isItems = false)
	{
		ScmsIntefaceHttpConfig scmsIntefaceHttpConfig = new ScmsIntefaceHttpConfig
		{
			Id = Guid.NewGuid(),
			IsRequired = true,
			Type = type,
			IntefaceId = ScmsIntefaceHttp.Id,
			IsNew = true,
			NodeType = "string",
			NodeProperty = "default"
		};
		if (isItems)
		{
			scmsIntefaceHttpConfig.NodeType = "object";
			scmsIntefaceHttpConfig.SetSystemType("Items", setNodeProperty: true);
		}
		int num = 0;
		if (!isHeader)
		{
			if (createChild)
			{
				scmsIntefaceHttpConfig.Parent = selected;
				scmsIntefaceHttpConfig.Depth = selected.Depth + 1;
				num = list.IndexOf(selected) + 1;
			}
			else
			{
				scmsIntefaceHttpConfig.Parent = selected.Parent;
				scmsIntefaceHttpConfig.Depth = selected.Depth;
				for (int i = list.IndexOf(selected); i < list.Count; i++)
				{
					ScmsIntefaceHttpConfig scmsIntefaceHttpConfig2 = list[i];
					if (scmsIntefaceHttpConfig2.Depth < scmsIntefaceHttpConfig.Depth)
					{
						num = i;
						break;
					}
					if (scmsIntefaceHttpConfig2.Depth == scmsIntefaceHttpConfig.Depth && !scmsIntefaceHttpConfig2.HasChildren)
					{
						num = i;
						if (scmsIntefaceHttpConfig2 == selected)
						{
							num++;
						}
						break;
					}
				}
				if (num == 0)
				{
					num = list.Count;
				}
			}
		}
		else
		{
			num = list.Count;
		}
		if (type == "header" || type == "param")
		{
			string nodeType = (scmsIntefaceHttpConfig.NodeProperty = null);
			scmsIntefaceHttpConfig.NodeType = nodeType;
		}
		else
		{
			RefreshNode(scmsIntefaceHttpConfig);
		}
		list.Insert(num, scmsIntefaceHttpConfig);
		return scmsIntefaceHttpConfig;
	}

	public void DeleteItem(ObservableCollection<ScmsIntefaceHttpConfig> list, ScmsIntefaceHttpConfig entity)
	{
		foreach (ScmsIntefaceHttpConfig selectedIncludeChild in GetSelectedIncludeChildren(entity, list))
		{
			list.Remove(selectedIncludeChild);
			if (selectedIncludeChild.Parent != null)
			{
				if (selectedIncludeChild.Parent.NodeType == "array")
				{
					selectedIncludeChild.Parent.NodeType = "string";
				}
				selectedIncludeChild.Parent = null;
			}
		}
	}

	public List<ScmsIntefaceHttpConfig> GetSelectedIncludeChildren(ScmsIntefaceHttpConfig entity, ObservableCollection<ScmsIntefaceHttpConfig> list, bool includeSelf = true)
	{
		List<ScmsIntefaceHttpConfig> list2 = new List<ScmsIntefaceHttpConfig>();
		if (includeSelf)
		{
			list2.Add(entity);
		}
		foreach (ScmsIntefaceHttpConfig item in list)
		{
			if (item.ParentId == entity.Id)
			{
				list2.AddRange(GetSelectedIncludeChildren(item, list));
			}
		}
		return list2;
	}

	public void CorrectData(ObservableCollection<ScmsIntefaceHttpConfig> list, string type, Func<ScmsIntefaceHttpConfig, bool> func)
	{
		ScmsIntefaceHttpConfig[] array = list.ToArray();
		foreach (ScmsIntefaceHttpConfig scmsIntefaceHttpConfig in array)
		{
			switch (scmsIntefaceHttpConfig.NodeType)
			{
			case "array":
				scmsIntefaceHttpConfig.Value = "——";
				if (scmsIntefaceHttpConfig.Parent?.NodeType == "array")
				{
					scmsIntefaceHttpConfig.SetSystemType("Items", setNodeProperty: true);
				}
				if (!scmsIntefaceHttpConfig.HasChildren)
				{
					AddItem(scmsIntefaceHttpConfig, list, type, isHeader: false, createChild: true, isItems: true);
				}
				break;
			case "object":
				scmsIntefaceHttpConfig.Value = "——";
				if (scmsIntefaceHttpConfig.Parent?.NodeType == "array")
				{
					scmsIntefaceHttpConfig.SetSystemType("Items", setNodeProperty: true);
				}
				break;
			case "integer":
			{
				scmsIntefaceHttpConfig.SetSystemType(null);
				if (!func(scmsIntefaceHttpConfig))
				{
					scmsIntefaceHttpConfig.Value = "0";
				}
				ScmsIntefaceHttpConfig[] array2 = scmsIntefaceHttpConfig.Children.ToArray();
				foreach (ScmsIntefaceHttpConfig entity3 in array2)
				{
					DeleteItem(list, entity3);
				}
				break;
			}
			case "boolean":
			{
				scmsIntefaceHttpConfig.SetSystemType(null);
				if (!func(scmsIntefaceHttpConfig))
				{
					scmsIntefaceHttpConfig.Value = "true";
				}
				ScmsIntefaceHttpConfig[] array2 = scmsIntefaceHttpConfig.Children.ToArray();
				foreach (ScmsIntefaceHttpConfig entity2 in array2)
				{
					DeleteItem(list, entity2);
				}
				break;
			}
			case "string":
			{
				if (NodePropertys.IsTag(scmsIntefaceHttpConfig.NodeProperty) && scmsIntefaceHttpConfig.Parent?.NodeType == "object" && scmsIntefaceHttpConfig.Parent?.NodeProperty == "default")
				{
					scmsIntefaceHttpConfig.SetSystemType("@Tag");
				}
				else
				{
					scmsIntefaceHttpConfig.SetSystemType(null);
					if (scmsIntefaceHttpConfig.Value == "——")
					{
						scmsIntefaceHttpConfig.Value = null;
					}
				}
				ScmsIntefaceHttpConfig[] array2 = scmsIntefaceHttpConfig.Children.ToArray();
				foreach (ScmsIntefaceHttpConfig entity in array2)
				{
					DeleteItem(list, entity);
				}
				break;
			}
			}
			if (NodePropertys.IsStatic(scmsIntefaceHttpConfig.NodeProperty))
			{
				scmsIntefaceHttpConfig.Value = "——";
			}
			else if (NodePropertys.IsTag(scmsIntefaceHttpConfig.NodeProperty))
			{
				scmsIntefaceHttpConfig.SetSystemType("@Tag");
			}
			else if (scmsIntefaceHttpConfig.SystemType == "@Tag")
			{
				scmsIntefaceHttpConfig.SetSystemType(null);
			}
			RefreshNode(scmsIntefaceHttpConfig);
		}
	}

	public void UpdateCanAdd(ScmsIntefaceHttpConfig selected, out bool canAddBrother, out bool canAddChild)
	{
		canAddBrother = true;
		canAddChild = false;
		if (selected.NodeType == "object")
		{
			canAddChild = true;
		}
		else if (selected.SystemType == "Items")
		{
			if (selected.NodeType != "object")
			{
				canAddChild = !selected.HasChildren;
			}
		}
		else if (selected.NodeType == "array")
		{
			canAddChild = false;
		}
		if (selected.Parent?.NodeType == "array")
		{
			canAddBrother = false;
		}
	}

	public object ToJson(ScmsIntefaceHttpConfig current, ObservableCollection<ScmsIntefaceHttpConfig> all, object container = null, string tagSample = null)
	{
		if (container == null)
		{
			container = new Dictionary<string, object>();
		}
		foreach (ScmsIntefaceHttpConfig item in all.Where((ScmsIntefaceHttpConfig e) =>
		{
			Guid? parentId = e.ParentId;
			Guid? guid = current?.Id;
			if (parentId.HasValue != guid.HasValue)
			{
				return false;
			}
			return !parentId.HasValue || parentId.GetValueOrDefault() == guid.GetValueOrDefault();
		}))
		{
			object obj = item.Value;
			if (item.NodeProperty == "code" || item.NodeProperty == "tag_quality")
			{
				obj = "0";
			}
			else if (item.NodeProperty == "tag_value")
			{
				obj = "999";
			}
			bool flag = false;
			if (item.NodeProperty == "tag_name")
			{
				obj = ((!(item.Parent?.NodeType == "array")) ? ((object)tagSample) : ((object)TagSample));
			}
			if (NodePropertys.IsTag(item.NodeProperty) && item.Parent?.NodeType == "object" && item.Parent?.NodeProperty == "default")
			{
				flag = true;
				obj = TagSample;
			}
			else if (item.NodeProperty == "time" || item.NodeProperty == "query_time")
			{
				obj = DateTime.Now.ToString("yyyyMMddHHmmss");
			}
			else if (item.NodeProperty == "tag_desc")
			{
				obj = "Description";
			}
			else if (item.NodeProperty == "tag_type")
			{
				obj = "Type";
			}
			switch (item.NodeType)
			{
			case "string":
				if (flag && obj is IEnumerable<object> enumerable3)
				{
					ToJson(item, all);
					foreach (object item2 in enumerable3)
					{
						AddToContainer(container, item2?.ToString(), "abc");
					}
				}
				else
				{
					AddToContainer(container, item.Key, obj);
				}
				break;
			case "integer":
			{
				int.TryParse(obj?.ToString(), out var result2);
				if (flag && obj is IEnumerable<object> enumerable2)
				{
					ToJson(item, all);
					foreach (object item3 in enumerable2)
					{
						AddToContainer(container, item3?.ToString(), result2);
					}
				}
				else
				{
					AddToContainer(container, item.Key, result2);
				}
				break;
			}
			case "boolean":
			{
				bool.TryParse(obj?.ToString(), out var result);
				if (flag && obj is IEnumerable<object> enumerable)
				{
					ToJson(item, all);
					foreach (object item4 in enumerable)
					{
						AddToContainer(container, item4?.ToString(), result);
					}
				}
				else
				{
					AddToContainer(container, item.Key, result);
				}
				break;
			}
			case "object":
				if (item.NodeProperty == "tag_name" && item.SystemType == "@Tag" && item.NodeType == "object" && item.Parent?.NodeType != "array")
				{
					object value = ToJson(item, all);
					string[] tagSample2 = TagSample;
					foreach (string text in tagSample2)
					{
						AddToContainer(container, text.ToString(), value);
					}
				}
				else if (item.NodeProperty == "tags")
				{
					string[] tagSample2 = TagSample;
					foreach (string text2 in tagSample2)
					{
						object value2 = ToJson(item, all, null, text2);
						AddToContainer(container, text2.ToString(), value2);
					}
				}
				else
				{
					AddToContainer(container, item.Key, ToJson(item, all));
				}
				break;
			case "array":
				AddToContainer(container, item.Key, ToJson(item, all, new List<object>()), split: false);
				break;
			}
		}
		return container;
	}

	private void AddToContainer(object container, string key, object value, bool split = true)
	{
		if (container is Dictionary<string, object> dictionary)
		{
			dictionary.Add(key, value);
		}
		else if (container is List<object> list)
		{
			if (split && value is IEnumerable<object> collection)
			{
				list.AddRange(collection);
			}
			else
			{
				list.Add(value);
			}
		}
	}
}
