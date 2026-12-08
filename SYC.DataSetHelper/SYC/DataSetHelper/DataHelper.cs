using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using SYC.DBConnectionHelper;
using SYC.LogToFile;

namespace SYC.DataSetHelper;

public class DataHelper
{
	protected virtual ZipHelper LoadData(string filePath, Guid dataSetId)
	{
		ZipHelper zipHelper = new ZipHelper();
		zipHelper.Load(filePath);
		return zipHelper;
	}

	public DataTable GetDataById(string filePath, Guid dataSetId)
	{
		try
		{
			DataTable dt = new DataTable();
			if (File.Exists(filePath))
			{
				ZipHelper zip = LoadData(filePath, dataSetId);
				DataSetItem datasetItem = new DataSetItem();
				DataSourceItem datasourceItem = new DataSourceItem();
				BinaryFormatter bf = new BinaryFormatter();
				using (Stream stream = zip.GetData("dataset"))
				{
					if (stream != null)
					{
						List<DataSetItem> dataSetList = (List<DataSetItem>)bf.Deserialize(stream);
						datasetItem = dataSetList.FirstOrDefault((DataSetItem s) => s.ID == dataSetId);
					}
				}
				if (datasetItem != null)
				{
					using (Stream stream2 = zip.GetData("datasource"))
					{
						if (stream2 != null)
						{
							datasourceItem = ((List<DataSourceItem>)bf.Deserialize(stream2)).FirstOrDefault((DataSourceItem s) => s.ID == datasetItem.SourceID);
						}
					}
					if (datasourceItem.Type == DatabaseType.MySQL)
					{
						MySqlHelper mySqlHelper = GetMySqlHelper(datasourceItem);
						if (mySqlHelper.IsConnect())
						{
							dt = mySqlHelper.GetQueryData(datasetItem.SqlQuery);
						}
						mySqlHelper.Dispose();
					}
					else if (datasourceItem.Type == DatabaseType.MSSQL)
					{
						MsSqlHelper msSqlHelper = GetMsSqlHelper(datasourceItem);
						if (msSqlHelper.IsConnect())
						{
							dt = msSqlHelper.GetQueryData(datasetItem.SqlQuery);
						}
						msSqlHelper.Dispose();
					}
					else if (datasourceItem.Type == DatabaseType.SQLite)
					{
						SqliteHelper sqliteHelper = GetSqliteHelper(datasourceItem);
						if (sqliteHelper.IsConnect())
						{
							dt = sqliteHelper.GetQueryData(datasetItem.SqlQuery);
						}
					}
					else if (datasourceItem.Type == DatabaseType.InfluxDB)
					{
						dt = InfluxDBHelper.InfluxDataStrToDatatable(GetInfluxdbHelper(datasourceItem).QueryPoints(datasetItem.SqlQuery));
					}
				}
			}
			return dt;
		}
		catch (Exception exception)
		{
			SYCLog.Error("根据数据集ID获取数据集", exception);
			return null;
		}
	}

	protected virtual MySqlHelper GetMySqlHelper(DataSourceItem datasourceItem)
	{
		return new MySqlHelper(datasourceItem.Server, datasourceItem.DataBase, datasourceItem.UserName, datasourceItem.Password);
	}

	protected virtual InfluxDBHelper GetInfluxdbHelper(DataSourceItem datasourceItem)
	{
		return new InfluxDBHelper(datasourceItem.Server, datasourceItem.DataBase, datasourceItem.UserName, datasourceItem.Password);
	}

	protected virtual MsSqlHelper GetMsSqlHelper(DataSourceItem datasourceItem)
	{
		return new MsSqlHelper(datasourceItem.Server, datasourceItem.DataBase, datasourceItem.UserName, datasourceItem.Password);
	}

	protected virtual SqliteHelper GetSqliteHelper(DataSourceItem datasourceItem)
	{
		return new SqliteHelper(datasourceItem.FilePath);
	}
}
