using System;
using System.Collections.Generic;

namespace SIOTExplorer.NodeDb;

public class BusinessSession
{
	private static readonly object _lockObject = new object();

	public static Dictionary<Guid, BusinessSession> Dic = new Dictionary<Guid, BusinessSession>();

	public ScmsIntefaceGroupLogic ScmsIntefaceGroupLogic { get; set; }

	public ScmsIntefaceHttpLogic ScmsIntefaceHttpLogic { get; set; }

	public ScmsIntefaceHttpConfigLogic ScmsIntefaceHttpConfigLogic { get; set; }

	public ScmsIntefaceTagLogic ScmsIntefaceTagLogic { get; set; }

	public BusinessSession(Guid nodeId)
	{
		ScmsIntefaceGroupLogic = new ScmsIntefaceGroupLogic(nodeId);
		ScmsIntefaceHttpLogic = new ScmsIntefaceHttpLogic(nodeId);
		ScmsIntefaceHttpConfigLogic = new ScmsIntefaceHttpConfigLogic(nodeId);
		ScmsIntefaceTagLogic = new ScmsIntefaceTagLogic(nodeId);
	}

	public static BusinessSession Instance(Guid nodeId)
	{
		if (!Dic.TryGetValue(nodeId, out var instance))
		{
			lock (_lockObject)
			{
				if (!Dic.TryGetValue(nodeId, out instance))
				{
					BusinessSession businessSession = (Dic[nodeId] = new BusinessSession(nodeId));
					instance = businessSession;
					return instance;
				}
			}
		}
		return instance;
	}
}
