using System;
using System.Runtime.CompilerServices;
using SIOTExplorer.NodeDb;
using Stylet;

namespace SCMSExplorer;

public class AutoUCScreenNode : AutoUCScreen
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

	public AutoUCScreenNode(Guid siotId)
	{
		SiotId = siotId;
	}

	public AutoUCScreenNode(Guid siotId, Guid systemVariableGroupId)
		: this(siotId)
	{
		SystemVariableGroupId = systemVariableGroupId;
	}
}
