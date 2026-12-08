using System;
using System.Collections.Generic;
using System.ComponentModel;
using Ao;
using Chart.Model.Attributes;

namespace Chart.Model;

public interface IChangeMonitor : IMonitorable, IDisposable
{
	bool Deep { get; set; }

	string[] Path { get; }

	string[] SoucePath { get; }

	DecorateAttribute[] Decorates { get; }

	AoAnalizedPropertyItemBase PropertyItem { get; }

	IChangeMonitor ParentMonitor { get; }

	INotifyPropertyChanged Parent { get; }

	object CurrentValue { get; }

	IReadOnlyDictionary<string, IChangeMonitor> Properties { get; }

	event SomethingChangedHandler SomethingChanged;

	void Build();
}
