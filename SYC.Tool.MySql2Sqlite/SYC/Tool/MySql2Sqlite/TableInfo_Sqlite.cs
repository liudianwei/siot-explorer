using System.Collections.Generic;
using System.Text;

namespace SYC.Tool.MySql2Sqlite;

public class TableInfo_Sqlite
{
	public string TableName { get; set; }

	public List<ColumnInfo> ColumnInfos { get; set; }

	public List<RowInfo> RowInfos { get; set; }

	public virtual IEnumerable<string> ToSql
	{
		get
		{
			List<string> result = new List<string>();
			StringBuilder sb = new StringBuilder();
			sb.Append("create table " + TableName + " (");
			foreach (ColumnInfo columnInfo in ColumnInfos)
			{
				sb.Append(columnInfo.COLUMN_NAME + " " + columnInfo.COLUMN_TYPE + " " + (columnInfo.IsPrimaryKey ? "PRIMARY KEY" : "") + " " + (columnInfo.IS_NULLABLE ? "" : "NOT NULL") + ",");
			}
			sb.Remove(sb.Length - 1, 1);
			sb.Append(")");
			result.Add(sb.ToString());
			foreach (RowInfo rowInfo in RowInfos)
			{
				sb.Clear();
				sb.Append("insert into " + TableName + " values(");
				foreach (object item in rowInfo)
				{
					if (item == null)
					{
						sb.Append("NULL,");
					}
					else
					{
						sb.Append($"'{item}',");
					}
				}
				sb.Remove(sb.Length - 1, 1);
				sb.Append(")");
				result.Add(sb.ToString());
			}
			return result;
		}
	}

	public TableInfo_Sqlite()
	{
		ColumnInfos = new List<ColumnInfo>();
		RowInfos = new List<RowInfo>();
	}
}
