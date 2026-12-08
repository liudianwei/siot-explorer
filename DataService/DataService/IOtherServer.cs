using System;
using System.Collections.Generic;

namespace DataService;

public interface IOtherServer
{
	IDataServer Parent { get; }

	string Name { get; }

	bool IsActive { get; set; }

	int Level { get; }

	int DelayTime { get; }

	ServiceMessage SendMessage { get; set; }

	bool OnService();

	bool OffService();

	void InitService();

	bool RestartService();

	void ExitService();

	void DataChange(string argName, object argValue, DateTime argTime);

	void DataChange(Dictionary<string, object> argValues, DateTime argTime);

	void RemovePara(string argName);
}
