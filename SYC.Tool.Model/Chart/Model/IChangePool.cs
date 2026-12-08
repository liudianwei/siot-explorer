using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Chart.Model;

public interface IChangePool
{
	IReadOnlyCollection<IChangedToken> ChangedTokens { get; }

	bool DeepSubscribe { get; set; }

	INotifyPropertyChanged Target { get; }

	event Action<IChangedToken> ChangedAdded;

	event Action<IChangedToken> ChangedHandled;

	IChangedToken GetOne();

	IChangedToken PeekOne();

	void PutChanged(IEnumerable<IChangedToken> token);
}
