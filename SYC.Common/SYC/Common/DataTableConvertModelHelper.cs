using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;

namespace SYC.Common;

public class DataTableConvertModelHelper<T> where T : new()
{
	public static IList<T> ConvertToModel(DataTable dt)
	{
		IList<T> ts = new List<T>();
		string tempName = "";
		foreach (DataRow dr in dt.Rows)
		{
			T t = new T();
			PropertyInfo[] properties = t.GetType().GetProperties();
			foreach (PropertyInfo pi in properties)
			{
				tempName = pi.Name;
				if (dt.Columns.Contains(tempName) && pi.CanWrite)
				{
					object value = dr[tempName];
					if (value != DBNull.Value)
					{
						pi.SetValue(t, value, null);
					}
				}
			}
			ts.Add(t);
		}
		return ts;
	}
}
