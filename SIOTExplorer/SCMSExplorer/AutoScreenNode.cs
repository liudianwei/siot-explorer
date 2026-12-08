using System;
using System.Runtime.CompilerServices;
using SIOTExplorer.NodeDb;
using Stylet;

namespace SCMSExplorer;

public class AutoScreenNode : AutoScreen
{
	public Guid SiotId
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("BusinessSession");
				OnPropertyChanged("SiotId");
			}
		}
	}

	public Guid SystemVariableGroupId
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("SystemVariableGroupId");
			}
		}
	}

	public BusinessSession BusinessSession => BusinessSession.Instance(SiotId);

	public AutoScreenNode(Guid siotId)
	{
		SiotId = siotId;
	}

	public AutoScreenNode(Guid siotId, Guid systemVariableGroupId)
		: this(siotId)
	{
		SystemVariableGroupId = systemVariableGroupId;
	}
}
