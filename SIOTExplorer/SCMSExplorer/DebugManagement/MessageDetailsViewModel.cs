using System;
using System.Runtime.CompilerServices;
using Stylet;

namespace SCMSExplorer.DebugManagement;

public class MessageDetailsViewModel : AutoScreen
{
	public string Text
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Text");
			}
		}
	}

	public MessageDetailsViewModel(string text)
	{
		Text = text;
	}
}
