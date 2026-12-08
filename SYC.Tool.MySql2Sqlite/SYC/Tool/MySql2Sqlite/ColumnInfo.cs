namespace SYC.Tool.MySql2Sqlite;

public class ColumnInfo
{
	public string COLUMN_NAME { get; set; }

	public string COLUMN_TYPE { get; set; }

	public bool IS_NULLABLE { get; set; }

	public bool IsPrimaryKey { get; set; }
}
