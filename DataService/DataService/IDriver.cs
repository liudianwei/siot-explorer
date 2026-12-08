using System;
using System.Collections.Generic;

namespace DataService;

public interface IDriver : IDisposable
{
	Guid ID { get; }

	string Name { get; }

	string Supplier { get; set; }

	string Model { get; set; }

	string ServerName { get; set; }

	bool IsClosed { get; set; }

	int TimeOut { get; set; }

	IEnumerable<IGroup> Groups { get; }

	IDataServer Parent { get; }

	bool Connect();

	IGroup AddGroup(string name, Guid id, int updateRate, float deadBand = 0f, bool active = false);

	bool RemoveGroup(IGroup group);
}
