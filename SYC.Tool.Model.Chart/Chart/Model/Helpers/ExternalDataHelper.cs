using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using SYC.DataSetHelper;

namespace Chart.Model.Helpers;

public static class ExternalDataHelper
{
	public static ZipHelper LoadZip(string projectPath)
	{
		string path = Path.Combine(projectPath, "datasource", "data.ds");
		if (File.Exists(path))
		{
			ZipHelper zipHelper = new ZipHelper();
			zipHelper.Load(path);
			return zipHelper;
		}
		return null;
	}

	public static Tuple<DataSourceItem[], DataSetItem[]> GetDataSources(string projectPath)
	{
		return GetDataSources(LoadZip(projectPath) ?? throw new InvalidOperationException("当前数据获取失败"));
	}

	public static Tuple<DataSourceItem[], DataSetItem[]> GetDataSources(ZipHelper helper)
	{
		if (helper != null)
		{
			BinaryFormatter bf = new BinaryFormatter();
			using Stream sourceStream = helper.GetData("datasource");
			using Stream setStream = helper.GetData("dataset");
			List<DataSourceItem> sources = null;
			List<DataSetItem> sets = null;
			if (sourceStream != null)
			{
				sources = (List<DataSourceItem>)bf.Deserialize(sourceStream);
			}
			if (setStream != null)
			{
				sets = (List<DataSetItem>)bf.Deserialize(setStream);
			}
			return new Tuple<DataSourceItem[], DataSetItem[]>(sources?.ToArray(), sets?.ToArray());
		}
		return null;
	}
}
