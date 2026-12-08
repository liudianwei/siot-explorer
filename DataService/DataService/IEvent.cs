using System;

namespace DataService;

public interface IEvent
{
	bool IsEnabled { get; set; }

	bool IsAcked { get; set; }

	bool IsActived { get; set; }

	Severity Severity { get; }

	EventType EventType { get; }

	DateTime LastActive { get; set; }

	string Comment { get; }
}
