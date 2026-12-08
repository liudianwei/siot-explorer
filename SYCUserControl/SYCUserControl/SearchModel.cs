namespace SYCUserControl;

public class SearchModel
{
	private string _id = string.Empty;

	private string _name = string.Empty;

	private string _searchField = string.Empty;

	private object _tag;

	public string Id
	{
		get
		{
			return _id;
		}
		set
		{
			_id = value;
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	public string SearchField
	{
		get
		{
			return _searchField;
		}
		set
		{
			_searchField = value;
		}
	}

	public object Tag
	{
		get
		{
			return _tag;
		}
		set
		{
			_tag = value;
		}
	}
}
