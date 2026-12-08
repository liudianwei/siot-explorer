using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Chart.Model;
using Chart.Model.Datas;
using Chart.Model.Datas.Filters;
using Chart.Model.Identity.Filter;
using SYC.DataSetHelper;

namespace Chart.Pip.Services;

public class ExternalDataProvider : IDataProvider
{
	public string ProjectPath { get; }

	public string[] Fields { get; }

	public ExternalData ExternalData { get; }

	public IDataRowFilterCollection Filters { get; set; }

	public IControlPropertyNameProvider PropertyNameProvider { get; set; }

	public IControlProvider ControlProvider { get; set; }

	public bool SkipCombine { get; set; }

	public FilterControlGroup ControlGroup { get; set; }

	public ExternalDataProvider(string projectPath, string[] fields, ExternalData externalData)
	{
		if (fields == null)
		{
			throw new ArgumentNullException("fields");
		}
		if (string.IsNullOrEmpty(projectPath))
		{
			throw new ArgumentNullException("projectPath");
		}
		if (externalData == null)
		{
			throw new ArgumentNullException("externalData");
		}
		ProjectPath = projectPath;
		ExternalData = externalData;
		Fields = fields.Distinct().ToArray();
	}

	public Task<IDataView> GetAsync()
	{
		Chart.Model.Datas.DataView dv = new Chart.Model.Datas.DataView();
		using (DataTable tb = new DataHelper().GetDataById(Path.Combine(ProjectPath, "datasource", "data.ds"), ExternalData.DataSourceSet.ID))
		{
			System.Data.DataRow[] rows = tb.Rows.OfType<System.Data.DataRow>().ToArray();
			DataColumn[] column = tb.Columns.OfType<DataColumn>().ToArray();
			string xfield = ExternalData.ExternalXAxisSettings[0].Field;
			string.IsNullOrEmpty(xfield);
			Dictionary<string, int[]> dictionary = (from x in Enumerable.Range(0, rows.Length)
				group x by column.Any((DataColumn z) => z.ColumnName == xfield) ? rows[x][xfield]?.ToString() : string.Empty).ToDictionary((IGrouping<string, int> x) => x.Key, (IGrouping<string, int> x) => x.ToArray());
			int index = 0;
			foreach (KeyValuePair<string, int[]> item in dictionary)
			{
				Chart.Model.Datas.DataRow row = new Chart.Model.Datas.DataRow();
				System.Data.DataRow[] array = item.Value.Select((int x) => rows[x]).ToArray();
				Dictionary<string, List<StringValue>> dic = new Dictionary<string, List<StringValue>>();
				System.Data.DataRow[] array2 = array;
				foreach (System.Data.DataRow rw in array2)
				{
					for (int i = 0; i < Fields.Length; i++)
					{
						string field = Fields[i];
						StringValue value = new StringValue(rw[field]?.ToString());
						if (Filters != null)
						{
							bool throwData = false;
							foreach (KeyValuePair<string, IReadOnlyCollection<IDataRowFilter>> filter in Filters)
							{
								string data = rw[filter.Key]?.ToString();
								DataRowFilterContext ctx = new DataRowFilterContext
								{
									ControlProvider = ControlProvider,
									PropertyNameProvider = PropertyNameProvider,
									Row = new Chart.Model.Datas.DataRow
									{
										new KeyValuePair<StringValue, StringValue>(StringValue.Empty, data)
									}
								};
								if (ControlGroup == null)
								{
									foreach (IDataRowFilter item2 in filter.Value)
									{
										item2.Filter(ctx);
										if (ctx.Row.Count == 0)
										{
											break;
										}
									}
									if (ctx.Row.Count == 0)
									{
										throwData = true;
										break;
									}
									continue;
								}
								HashSet<string> groupNames = new HashSet<string>();
								foreach (IDataRowFilter val in filter.Value)
								{
									if (!string.IsNullOrEmpty(val.Group))
									{
										groupNames.Add(val.Group);
									}
								}
								if (groupNames.Count == 0)
								{
									foreach (IDataRowFilter item3 in filter.Value)
									{
										item3.Filter(ctx);
										if (ctx.Row.Count == 0)
										{
											break;
										}
									}
									if (ctx.Row.Count == 0)
									{
										throwData = true;
										break;
									}
								}
								else
								{
									HashSet<int> indexs = null;
									foreach (string gn in groupNames)
									{
										HashSet<int> innerindexs = null;
										List<IDataRowFilter> innerFilters = null;
										if (ControlGroup.TryGetValue(gn, out innerFilters))
										{
											foreach (IDataRowFilter item4 in innerFilters)
											{
												IReadOnlyList<int> removed = item4.GetFilteIndexes(ctx);
												if (innerindexs == null)
												{
													innerindexs = new HashSet<int>(removed);
												}
												else
												{
													innerindexs.IntersectWith(removed);
												}
											}
										}
										if (innerindexs == null)
										{
											continue;
										}
										if (indexs == null)
										{
											indexs = innerindexs;
											continue;
										}
										foreach (int idx in innerindexs)
										{
											indexs.Add(idx);
										}
									}
									if (indexs != null)
									{
										foreach (int idx2 in indexs.OrderByDescending((int x) => x))
										{
											ctx.Row.RemoveAt(idx2);
										}
									}
								}
								if (ctx.Row.Count == 0)
								{
									throwData = true;
									break;
								}
							}
							if (throwData)
							{
								continue;
							}
						}
						if (!dic.ContainsKey(field))
						{
							dic.Add(field, new List<StringValue>());
						}
						dic[field].Add(value);
					}
					index++;
				}
				if (SkipCombine)
				{
					foreach (KeyValuePair<string, List<StringValue>> r in dic)
					{
						Chart.Model.Datas.DataRow dataRow = new Chart.Model.Datas.DataRow();
						dataRow.AddRange(r.Value.Select((StringValue x) => new KeyValuePair<StringValue, StringValue>(r.Key, x)));
						dv.Add(r.Key, dataRow);
					}
					continue;
				}
				foreach (KeyValuePair<string, List<StringValue>> key in dic)
				{
					if (key.Value.Count != 0 && key.Value[0].OriginValueType == OriginValueTypes.DateTime)
					{
						row.AddRange(key.Value.Select((StringValue x) => new KeyValuePair<StringValue, StringValue>(key.Key, x)));
						continue;
					}
					decimal val2 = DataRowExtensions.Calculation(key.Value.Where((StringValue x) => x.DecimalValue.HasValue).Select((Func<StringValue, decimal>)((StringValue x) => x)).ToArray(), ExternalData.ValueMethod);
					row.Add(key.Key, val2);
				}
				if (row.Count != 0)
				{
					dv.Add(item.Key, row);
				}
			}
		}
		return Task.FromResult((IDataView)dv);
	}
}
