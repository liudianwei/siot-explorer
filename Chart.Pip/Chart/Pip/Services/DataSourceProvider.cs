using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using SYC.Common;
using SYC.DataSetHelper;

namespace Chart.Pip.Services;

public class DataSourceProvider
{
	private Lazy<List<DataSourceItem>> dataSourceItems;

	public static string DataFilePath => Path.Combine(ConfigurationManagerHelper.Read("ProjectPath"), "datasource", "data.ds");

	public DataSourceItem[] DataSourceItems => dataSourceItems.Value.ToArray();

	public DataSourceProvider()
	{
		Reset();
	}

	public void Reset()
	{
		dataSourceItems = new Lazy<List<DataSourceItem>>(GetDataSourceItems);
	}

	private List<DataSourceItem> GetDataSourceItems()
	{
		if (!File.Exists(DataFilePath))
		{
			throw new FileNotFoundException(DataFilePath);
		}
		ZipHelper zipHelper = new ZipHelper();
		BinaryFormatter bf = new BinaryFormatter();
		zipHelper.Load(DataFilePath);
		using (Stream datasourcestream = zipHelper.GetData("datasource"))
		{
			if (datasourcestream != null)
			{
				return (List<DataSourceItem>)bf.Deserialize(datasourcestream);
			}
		}
		return new List<DataSourceItem>();
	}
}
