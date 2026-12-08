using System;
using System.Collections.Generic;

namespace SYC.DataSetHelper;

[Serializable]
public class DataSetItem
{
	public Guid ID { get; set; }

	public string Name { get; set; }

	public Guid SourceID { get; set; }

	public string SqlQuery { get; set; }

	public List<Column> Columns { get; set; }
}
