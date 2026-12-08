using System;
using System.Data;

namespace SYC.InfluxService;

public class InfluxHelper
{
	public static DataTable InfluxDataStrToDatatable(string result)
	{
		try
		{
			DataTable dt = new DataTable();
			int start = result.IndexOf("\"columns\":[") + 11;
			int end = result.IndexOf("],\"values\":");
			if (start == -1)
			{
				return null;
			}
			if (end == -1)
			{
				return dt;
			}
			string[] str_ = result.Substring(start, end - start).Replace("\"", "").Split(',');
			string[] columnsName = new string[str_.Length];
			for (int i = 0; i < str_.Length; i++)
			{
				columnsName[i] = str_[i].Replace("\\u0026", "&");
				dt.Columns.Add(columnsName[i], Type.GetType("System.String"));
			}
			start = result.IndexOf("\"values\":[") + 10;
			end = result.IndexOf("]}]}]}");
			if (end == -1)
			{
				end = result.IndexOf(",\"partial\"");
			}
			str_ = result.Substring(start, end - start).Replace("\"", "").Split(new string[1] { "],[" }, StringSplitOptions.None);
			for (int j = 0; j < str_.Length; j++)
			{
				DataRow newRow = dt.NewRow();
				string[] str__ = str_[j].Replace("[", "").Replace("]", "").Split(',');
				for (int k = 0; k < str__.Length; k++)
				{
					newRow[columnsName[k]] = str__[k];
				}
				dt.Rows.Add(newRow);
			}
			return dt;
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static DataTable InfluxDataStrToDatatable(string result, string database)
	{
		DataTable dt = new DataTable();
		dt.Columns.Add("name");
		dt.Columns.Add("query");
		try
		{
			string label = $"\"name\":\"{database}\"";
			string label_ = $"\"{database}\"";
			if (result.IndexOf(label) == -1)
			{
				return null;
			}
			string[] str = result.Split(new string[1] { "\"name\":" }, StringSplitOptions.None);
			for (int i = 1; i < str.Length; i++)
			{
				if (str[i].IndexOf(label_) != -1)
				{
					string result_ = str[i];
					int start = result_.IndexOf("\"values\":[");
					int end = result_.IndexOf("]}");
					if (start == -1 || end == -1)
					{
						return null;
					}
					string[] str_ = result_.Substring(start + 10, end - start - 10).Split(new string[1] { "],[" }, StringSplitOptions.None);
					for (int j = 0; j < str_.Length; j++)
					{
						DataRow newRow = dt.NewRow();
						string[] str__ = str_[j].Replace("[", "").Replace("]", "").Split(',');
						newRow["name"] = str__[0].Replace("\"", "");
						newRow["query"] = str__[1].Replace("\"", "");
						dt.Rows.Add(newRow);
					}
					return dt;
				}
			}
			return null;
		}
		catch (Exception)
		{
			return null;
		}
	}
}
