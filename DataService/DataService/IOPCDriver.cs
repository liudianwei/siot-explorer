using System;
using System.Collections.Generic;

namespace DataService;

public interface IOPCDriver : IDriver, IDisposable
{
	ItemData<T> Read<T>(string tagName);

	int Write<T>(string tagName, T tagValue);

	void AddMonitor(Dictionary<string, int> dic, Action<string, object, QUALITIES> dataChangeAction);

	void Init(List<string> list);
}
