using System;

namespace DataService;

public class InnerTag
{
	private Guid _id;

	private string _name;

	private string _desc;

	private DataType _dataType;

	private string _max;

	private string _min;

	private string _script;

	private string _scriptdesc;

	public Guid ID => _id;

	public string Name => _name;

	public string Desc => _desc;

	public DataType DataType => _dataType;

	public string Max => _max;

	public string Min => _min;

	public string Script => _script;

	public string ScriptDesc => _scriptdesc;

	public InnerTag(Guid id, string name, string desc, DataType dataType, string max, string min, string script, string scriptdesc)
	{
		_id = id;
		_name = name;
		_desc = desc;
		_dataType = dataType;
		_max = max;
		_min = min;
		_script = script;
		_scriptdesc = scriptdesc;
	}
}
