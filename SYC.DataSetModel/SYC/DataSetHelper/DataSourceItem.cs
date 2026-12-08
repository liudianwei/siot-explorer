using System;

namespace SYC.DataSetHelper;

[Serializable]
public class DataSourceItem
{
	public static readonly Guid sysId = Guid.Empty;

	public Guid ID { get; set; }

	public string Name { get; set; }

	public string Server { get; set; }

	public string DataBase { get; set; }

	public string UserName { get; set; }

	public string Password { get; set; }

	public string FilePath { get; set; }

	public DatabaseType Type { get; set; }
}
