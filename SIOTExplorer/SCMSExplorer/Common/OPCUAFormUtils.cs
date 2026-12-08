using System;
using System.Collections.Generic;
using System.Text;
using Opc.Ua;
using Opc.Ua.Client;

namespace SCMSExplorer.Common;

public class OPCUAFormUtils
{
	private static string GetAccessLevelDisplayText(byte accessLevel)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (accessLevel == 0)
		{
			stringBuilder.Append("None");
		}
		if ((accessLevel & 1) == 1)
		{
			stringBuilder.Append("Read");
		}
		if ((accessLevel & 2) == 2)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(" | ");
			}
			stringBuilder.Append("Write");
		}
		if ((accessLevel & 4) == 4)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(" | ");
			}
			stringBuilder.Append("HistoryRead");
		}
		if ((accessLevel & 8) == 8)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(" | ");
			}
			stringBuilder.Append("HistoryWrite");
		}
		if ((accessLevel & 0x10) == 16)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(" | ");
			}
			stringBuilder.Append("SemanticChange");
		}
		return stringBuilder.ToString();
	}

	private static string GetEventNotifierDisplayText(byte eventNotifier)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (eventNotifier == 0)
		{
			stringBuilder.Append("None");
		}
		if ((eventNotifier & 1) == 1)
		{
			stringBuilder.Append("Subscribe");
		}
		if ((eventNotifier & 4) == 4)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(" | ");
			}
			stringBuilder.Append("HistoryRead");
		}
		if ((eventNotifier & 8) == 8)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(" | ");
			}
			stringBuilder.Append("HistoryWrite");
		}
		return stringBuilder.ToString();
	}

	private static string GetValueRankDisplayText(int valueRank)
	{
		return valueRank switch
		{
			-2 => "Any", 
			-1 => "Scalar", 
			-3 => "ScalarOrOneDimension", 
			0 => "OneOrMoreDimensions", 
			1 => "OneDimension", 
			2 => "TwoDimensions", 
			_ => valueRank.ToString(), 
		};
	}

	public static string GetAttributeDisplayText(Session session, uint attributeId, Variant value)
	{
		if (value == Variant.Null)
		{
			return string.Empty;
		}
		switch (attributeId)
		{
		case 17u:
		case 18u:
		{
			byte? b = value.Value as byte?;
			if (b.HasValue)
			{
				return GetAccessLevelDisplayText(b.Value);
			}
			break;
		}
		case 12u:
		{
			byte? b2 = value.Value as byte?;
			if (b2.HasValue)
			{
				return GetEventNotifierDisplayText(b2.Value);
			}
			break;
		}
		case 14u:
			return session.NodeCache.GetDisplayText(value.Value as NodeId);
		case 15u:
		{
			int? num2 = value.Value as int?;
			if (num2.HasValue)
			{
				return GetValueRankDisplayText(num2.Value);
			}
			break;
		}
		case 2u:
		{
			int? num = value.Value as int?;
			if (num.HasValue)
			{
				return ((NodeClass)num.Value/*cast due to constrained. prefix*/).ToString();
			}
			break;
		}
		case 1u:
		{
			NodeId nodeId = value.Value as NodeId;
			if (!NodeId.IsNull(nodeId))
			{
				return nodeId.ToString();
			}
			return "Null";
		}
		}
		if (value.Value is byte[])
		{
			return Utils.ToHexString(value.Value as byte[]);
		}
		return value.ToString();
	}

	public static IList<string> DiscoverServers(ApplicationConfiguration configuration)
	{
		List<string> list = new List<string>();
		EndpointConfiguration endpointConfiguration = EndpointConfiguration.Create(configuration);
		endpointConfiguration.OperationTimeout = 5000;
		using DiscoveryClient discoveryClient = DiscoveryClient.Create(new Uri("opc.tcp://localhost:4840"), endpointConfiguration);
		ApplicationDescriptionCollection applicationDescriptionCollection = discoveryClient.FindServers(null);
		for (int i = 0; i < applicationDescriptionCollection.Count; i++)
		{
			if (applicationDescriptionCollection[i].ApplicationType == ApplicationType.DiscoveryServer)
			{
				continue;
			}
			for (int j = 0; j < applicationDescriptionCollection[i].DiscoveryUrls.Count; j++)
			{
				string text = applicationDescriptionCollection[i].DiscoveryUrls[j];
				if (text.EndsWith("/discovery"))
				{
					text = text.Substring(0, text.Length - "/discovery".Length);
				}
				if (!list.Contains(text))
				{
					list.Add(text);
				}
			}
		}
		return list;
	}

	public static EndpointDescription SelectEndpoint(string discoveryUrl, bool useSecurity)
	{
		if (!discoveryUrl.StartsWith("opc.tcp") && !discoveryUrl.EndsWith("/discovery"))
		{
			discoveryUrl += "/discovery";
		}
		Uri uri = new Uri(discoveryUrl);
		EndpointConfiguration endpointConfiguration = EndpointConfiguration.Create();
		endpointConfiguration.OperationTimeout = 5000;
		EndpointDescription endpointDescription = null;
		using (DiscoveryClient discoveryClient = DiscoveryClient.Create(uri, endpointConfiguration))
		{
			EndpointDescriptionCollection endpoints = discoveryClient.GetEndpoints(null);
			for (int i = 0; i < endpoints.Count; i++)
			{
				EndpointDescription endpointDescription2 = endpoints[i];
				if (!endpointDescription2.EndpointUrl.StartsWith(uri.Scheme))
				{
					continue;
				}
				if (useSecurity)
				{
					if (endpointDescription2.SecurityMode == MessageSecurityMode.None)
					{
						continue;
					}
				}
				else if (endpointDescription2.SecurityMode != MessageSecurityMode.None)
				{
					continue;
				}
				if (endpointDescription == null)
				{
					endpointDescription = endpointDescription2;
				}
				if (endpointDescription2.SecurityLevel > endpointDescription.SecurityLevel)
				{
					endpointDescription = endpointDescription2;
				}
			}
			if (endpointDescription == null && endpoints.Count > 0)
			{
				endpointDescription = endpoints[0];
			}
		}
		Uri uri2 = Utils.ParseUri(endpointDescription.EndpointUrl);
		if (uri2 != null && uri2.Scheme == uri.Scheme)
		{
			UriBuilder uriBuilder = new UriBuilder(uri2);
			uriBuilder.Host = uri.DnsSafeHost;
			uriBuilder.Port = uri.Port;
			endpointDescription.EndpointUrl = uriBuilder.ToString();
		}
		return endpointDescription;
	}

	public static ReferenceDescriptionCollection Browse(Session session, BrowseDescriptionCollection nodesToBrowse, bool throwOnError)
	{
		try
		{
			ReferenceDescriptionCollection referenceDescriptionCollection = new ReferenceDescriptionCollection();
			BrowseDescriptionCollection browseDescriptionCollection = new BrowseDescriptionCollection();
			while (nodesToBrowse.Count > 0)
			{
				BrowseResultCollection results = null;
				DiagnosticInfoCollection diagnosticInfos = null;
				session.Browse(null, null, 0u, nodesToBrowse, out results, out diagnosticInfos);
				ClientBase.ValidateResponse(results, nodesToBrowse);
				ClientBase.ValidateDiagnosticInfos(diagnosticInfos, nodesToBrowse);
				ByteStringCollection byteStringCollection = new ByteStringCollection();
				for (int i = 0; i < nodesToBrowse.Count; i++)
				{
					if (StatusCode.IsBad(results[i].StatusCode))
					{
						if (results[i].StatusCode == 2152398848u)
						{
							browseDescriptionCollection.Add(nodesToBrowse[i]);
						}
					}
					else if (results[i].References.Count != 0)
					{
						referenceDescriptionCollection.AddRange(results[i].References);
						if (results[i].ContinuationPoint != null)
						{
							byteStringCollection.Add(results[i].ContinuationPoint);
						}
					}
				}
				ByteStringCollection byteStringCollection2 = new ByteStringCollection();
				while (byteStringCollection.Count > 0)
				{
					session.BrowseNext(null, releaseContinuationPoints: true, byteStringCollection, out results, out diagnosticInfos);
					ClientBase.ValidateResponse(results, byteStringCollection);
					ClientBase.ValidateDiagnosticInfos(diagnosticInfos, byteStringCollection);
					for (int j = 0; j < byteStringCollection.Count; j++)
					{
						if (!StatusCode.IsBad(results[j].StatusCode) && results[j].References.Count != 0)
						{
							referenceDescriptionCollection.AddRange(results[j].References);
							if (results[j].ContinuationPoint != null)
							{
								byteStringCollection2.Add(results[j].ContinuationPoint);
							}
						}
					}
					byteStringCollection2 = byteStringCollection;
				}
				nodesToBrowse = browseDescriptionCollection;
			}
			return referenceDescriptionCollection;
		}
		catch (Exception e)
		{
			if (throwOnError)
			{
				throw new ServiceResultException(e, 2147549184u);
			}
			return null;
		}
	}

	public static NodeId FindEventType(MonitoredItem monitoredItem, EventFieldList notification)
	{
		if (monitoredItem.Status.Filter is EventFilter eventFilter)
		{
			for (int i = 0; i < eventFilter.SelectClauses.Count; i++)
			{
				SimpleAttributeOperand simpleAttributeOperand = eventFilter.SelectClauses[i];
				if (simpleAttributeOperand.BrowsePath.Count == 1 && simpleAttributeOperand.BrowsePath[0] == "EventType")
				{
					return notification.EventFields[i].Value as NodeId;
				}
			}
		}
		return null;
	}

	public static ReferenceDescriptionCollection Browse(Session session, BrowseDescription nodeToBrowse, bool throwOnError)
	{
		try
		{
			ReferenceDescriptionCollection referenceDescriptionCollection = new ReferenceDescriptionCollection();
			BrowseDescriptionCollection browseDescriptionCollection = new BrowseDescriptionCollection();
			browseDescriptionCollection.Add(nodeToBrowse);
			BrowseResultCollection results = null;
			DiagnosticInfoCollection diagnosticInfos = null;
			session.Browse(null, null, 0u, browseDescriptionCollection, out results, out diagnosticInfos);
			ClientBase.ValidateResponse(results, browseDescriptionCollection);
			ClientBase.ValidateDiagnosticInfos(diagnosticInfos, browseDescriptionCollection);
			while (true)
			{
				if (StatusCode.IsBad(results[0].StatusCode))
				{
					throw new ServiceResultException(results[0].StatusCode);
				}
				for (int i = 0; i < results[0].References.Count; i++)
				{
					referenceDescriptionCollection.Add(results[0].References[i]);
				}
				if (results[0].References.Count == 0 || results[0].ContinuationPoint == null)
				{
					break;
				}
				ByteStringCollection byteStringCollection = new ByteStringCollection();
				byteStringCollection.Add(results[0].ContinuationPoint);
				session.BrowseNext(null, releaseContinuationPoints: false, byteStringCollection, out results, out diagnosticInfos);
				ClientBase.ValidateResponse(results, byteStringCollection);
				ClientBase.ValidateDiagnosticInfos(diagnosticInfos, byteStringCollection);
			}
			return referenceDescriptionCollection;
		}
		catch (Exception e)
		{
			if (throwOnError)
			{
				throw new ServiceResultException(e, 2147549184u);
			}
			return null;
		}
	}

	public static ReferenceDescriptionCollection BrowseSuperTypes(Session session, NodeId typeId, bool throwOnError)
	{
		ReferenceDescriptionCollection referenceDescriptionCollection = new ReferenceDescriptionCollection();
		try
		{
			BrowseDescription browseDescription = new BrowseDescription();
			browseDescription.NodeId = typeId;
			browseDescription.BrowseDirection = BrowseDirection.Inverse;
			browseDescription.ReferenceTypeId = ReferenceTypeIds.HasSubtype;
			browseDescription.IncludeSubtypes = false;
			browseDescription.NodeClassMask = 0u;
			browseDescription.ResultMask = 63u;
			ReferenceDescriptionCollection referenceDescriptionCollection2 = Browse(session, browseDescription, throwOnError);
			while (referenceDescriptionCollection2 != null && referenceDescriptionCollection2.Count > 0)
			{
				referenceDescriptionCollection.Add(referenceDescriptionCollection2[0]);
				if (referenceDescriptionCollection2[0].NodeId.IsAbsolute)
				{
					break;
				}
				browseDescription.NodeId = (NodeId)referenceDescriptionCollection2[0].NodeId;
				referenceDescriptionCollection2 = Browse(session, browseDescription, throwOnError);
			}
			return referenceDescriptionCollection;
		}
		catch (Exception e)
		{
			if (throwOnError)
			{
				throw new ServiceResultException(e, 2147549184u);
			}
			return null;
		}
	}

	public static BaseEventState ConstructEvent(Session session, MonitoredItem monitoredItem, EventFieldList notification, Dictionary<NodeId, Type> knownEventTypes, Dictionary<NodeId, NodeId> eventTypeMappings)
	{
		NodeId nodeId = FindEventType(monitoredItem, notification);
		if (nodeId == null)
		{
			return null;
		}
		Type value = null;
		NodeId value2 = null;
		if (eventTypeMappings.TryGetValue(nodeId, out value2))
		{
			value = knownEventTypes[value2];
		}
		if (value == null && knownEventTypes.TryGetValue(nodeId, out value))
		{
			value2 = nodeId;
			eventTypeMappings.Add(nodeId, nodeId);
		}
		if (value == null)
		{
			ReferenceDescriptionCollection referenceDescriptionCollection = BrowseSuperTypes(session, nodeId, throwOnError: false);
			if (referenceDescriptionCollection == null)
			{
				return null;
			}
			for (int i = 0; i < referenceDescriptionCollection.Count; i++)
			{
				NodeId nodeId2 = (NodeId)referenceDescriptionCollection[i].NodeId;
				if (knownEventTypes.TryGetValue(nodeId2, out value))
				{
					value2 = nodeId2;
					eventTypeMappings.Add(nodeId, nodeId2);
				}
				if (value2 != null)
				{
					break;
				}
			}
			if (value2 == null)
			{
				return null;
			}
		}
		BaseEventState baseEventState = (BaseEventState)Activator.CreateInstance(value, new object[1]);
		baseEventState.Update(fields: (monitoredItem.Status.Filter as EventFilter).SelectClauses, context: session.SystemContext, e: notification);
		baseEventState.Handle = notification;
		return baseEventState;
	}

	public static List<NodeId> TranslateBrowsePaths(Session session, NodeId startNodeId, NamespaceTable namespacesUris, params string[] relativePaths)
	{
		BrowsePathCollection browsePathCollection = new BrowsePathCollection();
		if (relativePaths != null)
		{
			for (int i = 0; i < relativePaths.Length; i++)
			{
				BrowsePath browsePath = new BrowsePath();
				browsePath.RelativePath = RelativePath.Parse(relativePaths[i], session.TypeTree, namespacesUris, session.NamespaceUris);
				browsePath.StartingNode = startNodeId;
				browsePathCollection.Add(browsePath);
			}
		}
		session.TranslateBrowsePathsToNodeIds(null, browsePathCollection, out var results, out var diagnosticInfos);
		ClientBase.ValidateResponse(results, browsePathCollection);
		ClientBase.ValidateDiagnosticInfos(diagnosticInfos, browsePathCollection);
		List<NodeId> list = new List<NodeId>();
		for (int j = 0; j < results.Count; j++)
		{
			if (StatusCode.IsBad(results[j].StatusCode))
			{
				list.Add(null);
				continue;
			}
			if (results[j].Targets.Count == 0)
			{
				list.Add(null);
				continue;
			}
			BrowsePathTarget browsePathTarget = results[j].Targets[0];
			if (browsePathTarget.RemainingPathIndex != uint.MaxValue)
			{
				list.Add(null);
			}
			else
			{
				list.Add(ExpandedNodeId.ToNodeId(browsePathTarget.TargetId, session.NamespaceUris));
			}
		}
		return list;
	}

	public static void CollectFieldsForType(Session session, NodeId typeId, SimpleAttributeOperandCollection fields, List<NodeId> fieldNodeIds)
	{
		ReferenceDescriptionCollection referenceDescriptionCollection = BrowseSuperTypes(session, typeId, throwOnError: false);
		if (referenceDescriptionCollection != null)
		{
			Dictionary<NodeId, QualifiedNameCollection> foundNodes = new Dictionary<NodeId, QualifiedNameCollection>();
			QualifiedNameCollection parentPath = new QualifiedNameCollection();
			for (int num = referenceDescriptionCollection.Count - 1; num >= 0; num--)
			{
				CollectFields(session, (NodeId)referenceDescriptionCollection[num].NodeId, parentPath, fields, fieldNodeIds, foundNodes);
			}
			CollectFields(session, typeId, parentPath, fields, fieldNodeIds, foundNodes);
		}
	}

	public static void CollectFieldsForInstance(Session session, NodeId instanceId, SimpleAttributeOperandCollection fields, List<NodeId> fieldNodeIds)
	{
		Dictionary<NodeId, QualifiedNameCollection> foundNodes = new Dictionary<NodeId, QualifiedNameCollection>();
		QualifiedNameCollection parentPath = new QualifiedNameCollection();
		CollectFields(session, instanceId, parentPath, fields, fieldNodeIds, foundNodes);
	}

	private static void CollectFields(Session session, NodeId nodeId, QualifiedNameCollection parentPath, SimpleAttributeOperandCollection fields, List<NodeId> fieldNodeIds, Dictionary<NodeId, QualifiedNameCollection> foundNodes)
	{
		BrowseDescription browseDescription = new BrowseDescription();
		browseDescription.NodeId = nodeId;
		browseDescription.BrowseDirection = BrowseDirection.Forward;
		browseDescription.ReferenceTypeId = ReferenceTypeIds.Aggregates;
		browseDescription.IncludeSubtypes = true;
		browseDescription.NodeClassMask = 3u;
		browseDescription.ResultMask = 63u;
		ReferenceDescriptionCollection referenceDescriptionCollection = Browse(session, browseDescription, throwOnError: false);
		if (referenceDescriptionCollection == null)
		{
			return;
		}
		for (int i = 0; i < referenceDescriptionCollection.Count; i++)
		{
			ReferenceDescription referenceDescription = referenceDescriptionCollection[i];
			if (!referenceDescription.NodeId.IsAbsolute)
			{
				QualifiedNameCollection qualifiedNameCollection = new QualifiedNameCollection(parentPath);
				qualifiedNameCollection.Add(referenceDescription.BrowseName);
				if (ContainsPath(fields, qualifiedNameCollection) < 0)
				{
					SimpleAttributeOperand simpleAttributeOperand = new SimpleAttributeOperand();
					simpleAttributeOperand.TypeDefinitionId = ObjectTypeIds.BaseEventType;
					simpleAttributeOperand.BrowsePath = qualifiedNameCollection;
					simpleAttributeOperand.AttributeId = ((referenceDescription.NodeClass != NodeClass.Variable) ? 1u : 13u);
					fields.Add(simpleAttributeOperand);
					fieldNodeIds.Add((NodeId)referenceDescription.NodeId);
				}
				NodeId key = (NodeId)referenceDescription.NodeId;
				if (!foundNodes.ContainsKey(key))
				{
					foundNodes.Add(key, qualifiedNameCollection);
					CollectFields(session, (NodeId)referenceDescription.NodeId, qualifiedNameCollection, fields, fieldNodeIds, foundNodes);
				}
			}
		}
	}

	private static int ContainsPath(SimpleAttributeOperandCollection selectClause, QualifiedNameCollection browsePath)
	{
		for (int i = 0; i < selectClause.Count; i++)
		{
			SimpleAttributeOperand simpleAttributeOperand = selectClause[i];
			if (simpleAttributeOperand.BrowsePath.Count != browsePath.Count)
			{
				continue;
			}
			bool flag = true;
			for (int j = 0; j < simpleAttributeOperand.BrowsePath.Count; j++)
			{
				if (simpleAttributeOperand.BrowsePath[j] != browsePath[j])
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return i;
			}
		}
		return -1;
	}
}
