using System;
using System.Collections.Generic;

namespace DataService;

public interface IDataServer : IDisposable
{
	ITag this[Guid id] { get; }

	ITag this[string name] { get; }

	object SyncRoot { get; }

	IList<TagMetaData> MetaDataList { get; }

	IList<Scaling> ScalingList { get; }

	IEnumerable<IDriver> Drivers { get; }

	IDriver AddDriver(Guid id, string name, string supplier, string model, string assembly, string className);

	IGroup GetGroupByName(string name);

	int GetScaleByID(Guid id);

	int GetItemProperties(Guid id);

	bool RemoveDriver(IDriver device);

	bool AddItemIndex(string key, ITag value);

	bool RemoveItemIndex(string key);

	void ActiveItem(bool active, params ITag[] items);

	void DataChangeFunc(TimeOldData timeData);
}
