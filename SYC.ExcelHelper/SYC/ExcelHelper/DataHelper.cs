using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Reflection;
using NPOI.SS.Formula.Functions;

namespace SYC.ExcelHelper;

public class DataHelper
{
	public static List<T> DataTableToEntity(DataTable dt)
	{
		if (dt == null || dt.Rows.Count == 0)
		{
			return null;
		}
		List<T> result = new List<T>();
		foreach (DataRow dr in dt.Rows)
		{
			try
			{
				T res = new T();
				for (int i = 0; i < dr.Table.Columns.Count; i++)
				{
					PropertyInfo propertyInfo = res.GetType().GetProperty(dr.Table.Columns[i].ColumnName, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public);
					if (propertyInfo != null && dr[i] != DBNull.Value)
					{
						object value = dr[i];
						switch (propertyInfo.PropertyType.FullName)
						{
						case "System.Decimal":
							propertyInfo.SetValue(res, Convert.ToDecimal(value), null);
							break;
						case "System.String":
							propertyInfo.SetValue(res, value, null);
							break;
						case "System.Int32":
							propertyInfo.SetValue(res, Convert.ToInt32(value), null);
							break;
						default:
							propertyInfo.SetValue(res, value, null);
							break;
						}
					}
				}
				result.Add(res);
			}
			catch (Exception)
			{
			}
		}
		return result;
	}

	public static DataTable EntityToDataTable<T>(IEnumerable<T> modelList)
	{
		if (modelList == null || modelList.Count() == 0)
		{
			return null;
		}
		DataTable dt = new DataTable(typeof(T).Name);
		PropertyInfo[] properties = typeof(T).GetProperties();
		foreach (PropertyInfo p in properties)
		{
			dt.Columns.Add(new DataColumn(p.Name, p.PropertyType));
		}
		foreach (T model in modelList)
		{
			DataRow dr = dt.NewRow();
			properties = typeof(T).GetProperties();
			foreach (PropertyInfo p2 in properties)
			{
				dr[p2.Name] = p2.GetValue(model, null);
			}
			dt.Rows.Add(dr);
		}
		return dt;
	}

	public static DataTable EntityToDataTableFilterDesc<T>(IEnumerable<T> modelList, string tableName = null)
	{
		if (modelList == null || modelList.Count() == 0)
		{
			return null;
		}
		DataTable dt = new DataTable(tableName ?? typeof(T).Name);
		foreach (PropertyInfo p in from element in typeof(T).GetProperties()
			where element.GetCustomAttributes<DescriptionAttribute>().Count() > 0
			select element)
		{
			dt.Columns.Add(new DataColumn(p.GetCustomAttributes<DescriptionAttribute>().FirstOrDefault().Description, p.PropertyType));
		}
		foreach (T model in modelList)
		{
			DataRow dr = dt.NewRow();
			foreach (PropertyInfo p2 in from element in typeof(T).GetProperties()
				where element.GetCustomAttributes<DescriptionAttribute>().Count() > 0
				select element)
			{
				dr[p2.GetCustomAttributes<DescriptionAttribute>().FirstOrDefault().Description] = p2.GetValue(model, null);
			}
			dt.Rows.Add(dr);
		}
		return dt;
	}
}
