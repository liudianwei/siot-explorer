using System;

namespace ProtocalManagement;

public class SelectedValueChangedEventArgs : EventArgs
{
	public string Key { get; set; }

	public string Value { get; set; }

	public SelectedValueChangedEventArgs(string key, string value)
	{
		Key = key;
		Value = value;
	}
}
