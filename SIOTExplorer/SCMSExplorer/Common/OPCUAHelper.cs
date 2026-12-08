using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using Opc.Ua;
using Opc.Ua.Client;
using SYC.LogToFile;

namespace SCMSExplorer.Common;

public class OPCUAHelper
{
	private static string reject = null;

	private static string trust = null;

	private ApplicationConfiguration m_configuration;

	private IUserIdentity m_UserIdentity;

	private Session m_session;

	private bool connect;

	public static readonly int DefaultDiscoverTimeout = 5000;

	public static string RejectPath
	{
		get
		{
			if (reject == null)
			{
				reject = AppDomain.CurrentDomain.BaseDirectory + "..\\IOService\\CertificateStores\\RejectedCertificates\\certs";
				reject = Path.GetFullPath(reject);
			}
			return reject;
		}
	}

	public static string TrustedPath
	{
		get
		{
			if (trust == null)
			{
				trust = AppDomain.CurrentDomain.BaseDirectory + "..\\IOService\\CertificateStores\\TrustedPeerCertificates\\certs";
				trust = Path.GetFullPath(trust);
			}
			return trust;
		}
	}

	public bool Connected
	{
		get
		{
			if (m_session != null)
			{
				return connect;
			}
			return false;
		}
	}

	public OPCUAHelper()
	{
	}

	public OPCUAHelper(string userIdentity, string userName, string password)
	{
		m_configuration = CreateClientConfiguration();
		m_UserIdentity = InitUserIdentity(userIdentity, userName, password);
		if (m_UserIdentity == null)
		{
			throw new Exception("初始化身份失败");
		}
	}

	public void Connect(string serverName, string sessionName)
	{
		bool flag = false;
		flag = m_UserIdentity.TokenType != UserTokenType.Anonymous;
		EndpointDescription description = SelectEndpoint(serverName, flag);
		EndpointConfiguration.Create(m_configuration);
		ConfiguredEndpoint endpoint = new ConfiguredEndpoint(null, description, EndpointConfiguration.Create(m_configuration));
		m_configuration.CertificateValidator.Update(m_configuration);
		m_session = Session.Create(m_configuration, endpoint, updateBeforeConnect: false, checkDomain: false, sessionName, 120000u, m_UserIdentity, new string[0]);
		connect = true;
	}

	public void Dispose()
	{
		if (m_session != null)
		{
			m_session.Close(10000);
			m_session = null;
		}
	}

	private ApplicationConfiguration CreateClientConfiguration()
	{
		ApplicationConfiguration applicationConfiguration = new ApplicationConfiguration();
		applicationConfiguration.ApplicationName = "SYC IOService";
		applicationConfiguration.ApplicationType = ApplicationType.Client;
		applicationConfiguration.ApplicationUri = "http://www.shengyc.com";
		applicationConfiguration.ProductUri = "http://www.shengyc.com";
		string text = AppDomain.CurrentDomain.BaseDirectory + "..\\IOService\\";
		applicationConfiguration.SecurityConfiguration = new SecurityConfiguration();
		applicationConfiguration.SecurityConfiguration.ApplicationCertificate = new CertificateIdentifier();
		applicationConfiguration.SecurityConfiguration.ApplicationCertificate.StoreType = "Directory";
		applicationConfiguration.SecurityConfiguration.ApplicationCertificate.StorePath = text + "CertificateStores\\ApplicationCertificate";
		applicationConfiguration.SecurityConfiguration.ApplicationCertificate.SubjectName = applicationConfiguration.ApplicationName;
		applicationConfiguration.SecurityConfiguration.TrustedIssuerCertificates.StoreType = "Directory";
		applicationConfiguration.SecurityConfiguration.TrustedIssuerCertificates.StorePath = text + "CertificateStores\\TrustedIssuerCertificates";
		applicationConfiguration.SecurityConfiguration.TrustedPeerCertificates.StoreType = "Directory";
		applicationConfiguration.SecurityConfiguration.TrustedPeerCertificates.StorePath = text + "CertificateStores\\TrustedPeerCertificates";
		applicationConfiguration.SecurityConfiguration.RejectedCertificateStore = new CertificateStoreIdentifier();
		applicationConfiguration.SecurityConfiguration.RejectedCertificateStore.StoreType = "Directory";
		applicationConfiguration.SecurityConfiguration.RejectedCertificateStore.StorePath = text + "CertificateStores\\RejectedCertificates";
		if (applicationConfiguration.SecurityConfiguration.ApplicationCertificate.Find(needPrivateKey: true) == null)
		{
			List<string> localIpAddressAndDns = GetLocalIpAddressAndDns();
			ushort keySize = 2048;
			ushort lifetimeInMonths = 24;
			CertificateFactory.CreateCertificate(applicationConfiguration.SecurityConfiguration.ApplicationCertificate.StoreType, applicationConfiguration.SecurityConfiguration.ApplicationCertificate.StorePath, applicationConfiguration.ApplicationUri, applicationConfiguration.ApplicationName, null, localIpAddressAndDns, keySize, lifetimeInMonths);
		}
		applicationConfiguration.TransportQuotas = new TransportQuotas();
		applicationConfiguration.TransportQuotas.OperationTimeout = 360000;
		applicationConfiguration.TransportQuotas.MaxStringLength = 67108864;
		applicationConfiguration.TransportQuotas.MaxByteStringLength = 16777216;
		applicationConfiguration.ClientConfiguration = new ClientConfiguration();
		applicationConfiguration.ClientConfiguration.DefaultSessionTimeout = 360000;
		applicationConfiguration.Validate(ApplicationType.Client);
		return applicationConfiguration;
	}

	private List<string> GetLocalIpAddressAndDns()
	{
		List<string> list = new List<string>();
		try
		{
			IPAddress[] addressList = Dns.GetHostEntry(Dns.GetHostName()).AddressList;
			foreach (IPAddress iPAddress in addressList)
			{
				if (iPAddress.AddressFamily == AddressFamily.InterNetwork)
				{
					list.Add(iPAddress.ToString());
				}
			}
			list.Add(Dns.GetHostName());
			if (list.Count == 0)
			{
				throw new Exception("Local IP Address Not Found!");
			}
			return list;
		}
		catch (Exception exception)
		{
			SYCLog.Error("opc ua查找本地ip地址出错", exception);
			return list;
		}
	}

	private IUserIdentity InitUserIdentity(string userIdentity, string userName, string password)
	{
		IUserIdentity result = null;
		try
		{
			result = userIdentity switch
			{
				"匿名" => (IUserIdentity)new UserIdentity(), 
				"登录验证" => new UserIdentity(userName, password), 
				"证书验证" => new UserIdentity(new X509Certificate2(userName, password, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.Exportable)), 
				_ => throw new Exception("未知的opc ua登录方式"), 
			};
		}
		catch (Exception exception)
		{
			SYCLog.Error("构造opc ua客户端身份出错", exception);
		}
		return result;
	}

	public static EndpointDescription SelectEndpoint(string discoveryUrl, bool useSecurity)
	{
		return SelectEndpoint(discoveryUrl, useSecurity, DefaultDiscoverTimeout);
	}

	public static EndpointDescription SelectEndpoint(string discoveryUrl, bool useSecurity, int discoverTimeout)
	{
		Uri discoveryUrl2 = GetDiscoveryUrl(discoveryUrl);
		EndpointConfiguration endpointConfiguration = EndpointConfiguration.Create();
		endpointConfiguration.OperationTimeout = discoverTimeout;
		using DiscoveryClient discoveryClient = DiscoveryClient.Create(discoveryUrl2, endpointConfiguration);
		EndpointDescriptionCollection endpoints = discoveryClient.GetEndpoints(null);
		return SelectEndpoint(discoveryUrl2, endpoints, useSecurity);
	}

	public static EndpointDescription SelectEndpoint(Uri url, EndpointDescriptionCollection endpoints, bool useSecurity)
	{
		EndpointDescription endpointDescription = null;
		for (int i = 0; i < endpoints.Count; i++)
		{
			EndpointDescription endpointDescription2 = endpoints[i];
			if (!endpointDescription2.EndpointUrl.StartsWith(url.Scheme))
			{
				continue;
			}
			if (useSecurity)
			{
				if (endpointDescription2.SecurityMode == MessageSecurityMode.None || SecurityPolicies.GetDisplayName(endpointDescription2.SecurityPolicyUri) == null)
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
			if (endpointDescription2.SecurityMode > endpointDescription.SecurityMode || (endpointDescription2.SecurityMode == endpointDescription.SecurityMode && endpointDescription2.SecurityLevel > endpointDescription.SecurityLevel))
			{
				endpointDescription = endpointDescription2;
			}
		}
		if (endpointDescription == null && endpoints.Count > 0)
		{
			endpointDescription = endpoints.FirstOrDefault((EndpointDescription e) => e.EndpointUrl?.StartsWith(url.Scheme) ?? false);
		}
		return endpointDescription;
	}

	public static Uri GetDiscoveryUrl(string discoveryUrl)
	{
		if (discoveryUrl.StartsWith("http", StringComparison.Ordinal) && !discoveryUrl.EndsWith("/discovery", StringComparison.OrdinalIgnoreCase))
		{
			discoveryUrl += "/discovery";
		}
		return new Uri(discoveryUrl);
	}

	private void Session_KeepAlive(Session session, KeepAliveEventArgs e)
	{
		try
		{
			if (session == m_session && ServiceResult.IsBad(e.Status))
			{
				connect = false;
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("opc ua监测连接状态出错", exception);
		}
	}

	public static void CreateTrustedPath()
	{
		if (!Directory.Exists(TrustedPath))
		{
			Directory.CreateDirectory(TrustedPath);
		}
	}

	public ReferenceDescriptionCollection BrowseRoot()
	{
		try
		{
			m_session.Browse(null, null, ObjectIds.RootFolder, 0u, BrowseDirection.Forward, ReferenceTypeIds.HierarchicalReferences, includeSubtypes: true, 7u, out var _, out var references);
			return references;
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public ReferenceDescription[] BrowseNodeReference(string tag)
	{
		NodeId nodeId = new NodeId(tag);
		BrowseDescription browseDescription = new BrowseDescription();
		browseDescription.NodeId = nodeId;
		browseDescription.BrowseDirection = BrowseDirection.Forward;
		browseDescription.ReferenceTypeId = ReferenceTypeIds.Aggregates;
		browseDescription.IncludeSubtypes = true;
		browseDescription.NodeClassMask = 7u;
		browseDescription.ResultMask = 63u;
		BrowseDescription browseDescription2 = new BrowseDescription();
		browseDescription2.NodeId = nodeId;
		browseDescription2.BrowseDirection = BrowseDirection.Forward;
		browseDescription2.ReferenceTypeId = ReferenceTypeIds.Organizes;
		browseDescription2.IncludeSubtypes = true;
		browseDescription2.NodeClassMask = 3u;
		browseDescription2.ResultMask = 63u;
		BrowseDescriptionCollection browseDescriptionCollection = new BrowseDescriptionCollection();
		browseDescriptionCollection.Add(browseDescription);
		browseDescriptionCollection.Add(browseDescription2);
		ReferenceDescriptionCollection referenceDescriptionCollection = OPCUAFormUtils.Browse(m_session, browseDescriptionCollection, throwOnError: false);
		if (referenceDescriptionCollection == null)
		{
			return new ReferenceDescription[0];
		}
		return referenceDescriptionCollection.ToArray();
	}

	public Node ReadNode(string nodeIdString)
	{
		NodeId nodeId = new NodeId(nodeIdString);
		new Node();
		try
		{
			return m_session.ReadNode(nodeId);
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public DataValue ReadValue(string nodeIdString)
	{
		try
		{
			NodeId nodeId = new NodeId(nodeIdString);
			return m_session.ReadValue(nodeId);
		}
		catch (Exception)
		{
			return null;
		}
	}

	public void ReadDisplayName(List<NodeId> nodeIds, out List<string> displayNames, out List<ServiceResult> errors)
	{
		m_session.ReadDisplayName(nodeIds, out displayNames, out errors);
	}

	public List<OpcNodeAttribute> ReadNoteAttributes(string tag)
	{
		NodeId nodeId = new NodeId(tag);
		ReadValueIdCollection readValueIdCollection = new ReadValueIdCollection();
		for (uint num = 2u; num <= 22; num++)
		{
			ReadValueId readValueId = new ReadValueId();
			readValueId.NodeId = nodeId;
			readValueId.AttributeId = num;
			readValueIdCollection.Add(readValueId);
		}
		int count = readValueIdCollection.Count;
		BrowseDescription browseDescription = new BrowseDescription();
		browseDescription.NodeId = nodeId;
		browseDescription.BrowseDirection = BrowseDirection.Forward;
		browseDescription.ReferenceTypeId = ReferenceTypeIds.HasProperty;
		browseDescription.IncludeSubtypes = true;
		browseDescription.NodeClassMask = 0u;
		browseDescription.ResultMask = 63u;
		BrowseDescriptionCollection browseDescriptionCollection = new BrowseDescriptionCollection();
		browseDescriptionCollection.Add(browseDescription);
		ReferenceDescriptionCollection referenceDescriptionCollection = OPCUAFormUtils.Browse(m_session, browseDescriptionCollection, throwOnError: false);
		if (referenceDescriptionCollection == null)
		{
			return new List<OpcNodeAttribute>();
		}
		for (int i = 0; i < referenceDescriptionCollection.Count; i++)
		{
			if (!referenceDescriptionCollection[i].NodeId.IsAbsolute)
			{
				ReadValueId readValueId2 = new ReadValueId();
				readValueId2.NodeId = (NodeId)referenceDescriptionCollection[i].NodeId;
				readValueId2.AttributeId = 13u;
				readValueIdCollection.Add(readValueId2);
			}
		}
		DataValueCollection results = null;
		DiagnosticInfoCollection diagnosticInfos = null;
		m_session.Read(null, 0.0, TimestampsToReturn.Neither, readValueIdCollection, out results, out diagnosticInfos);
		ClientBase.ValidateResponse(results, readValueIdCollection);
		ClientBase.ValidateDiagnosticInfos(diagnosticInfos, readValueIdCollection);
		List<OpcNodeAttribute> list = new List<OpcNodeAttribute>();
		for (int j = 0; j < results.Count; j++)
		{
			OpcNodeAttribute opcNodeAttribute = new OpcNodeAttribute();
			if (j < count)
			{
				if (results[j].StatusCode == 2150957056u)
				{
					continue;
				}
				opcNodeAttribute.Name = Attributes.GetBrowseName(readValueIdCollection[j].AttributeId);
				if (StatusCode.IsBad(results[j].StatusCode))
				{
					opcNodeAttribute.Type = Utils.Format("{0}", Attributes.GetDataTypeId(readValueIdCollection[j].AttributeId));
					opcNodeAttribute.Value = Utils.Format("{0}", results[j].StatusCode);
				}
				else
				{
					TypeInfo typeInfo = TypeInfo.Construct(results[j].Value);
					opcNodeAttribute.Type = typeInfo.BuiltInType.ToString();
					if (typeInfo.ValueRank >= 0)
					{
						opcNodeAttribute.Type += "[]";
					}
					opcNodeAttribute.Value = results[j].Value;
				}
			}
			else
			{
				if (results[j].StatusCode == 2150891520u)
				{
					continue;
				}
				opcNodeAttribute.Name = Utils.Format("{0}", referenceDescriptionCollection[j - count]);
				if (StatusCode.IsBad(results[j].StatusCode))
				{
					opcNodeAttribute.Type = string.Empty;
					opcNodeAttribute.Value = Utils.Format("{0}", results[j].StatusCode);
				}
				else
				{
					TypeInfo typeInfo2 = TypeInfo.Construct(results[j].Value);
					opcNodeAttribute.Type = typeInfo2.BuiltInType.ToString();
					if (typeInfo2.ValueRank >= 0)
					{
						opcNodeAttribute.Type += "[]";
					}
					opcNodeAttribute.Value = results[j].Value;
				}
			}
			list.Add(opcNodeAttribute);
		}
		return list.ToList();
	}

	public List<DataValue> ReadNoteDataValueAttributes(string tag)
	{
		NodeId nodeId = new NodeId(tag);
		ReadValueIdCollection readValueIdCollection = new ReadValueIdCollection();
		for (uint num = 1u; num <= 22; num++)
		{
			ReadValueId readValueId = new ReadValueId();
			readValueId.NodeId = nodeId;
			readValueId.AttributeId = num;
			readValueIdCollection.Add(readValueId);
		}
		_ = readValueIdCollection.Count;
		BrowseDescription browseDescription = new BrowseDescription();
		browseDescription.NodeId = nodeId;
		browseDescription.BrowseDirection = BrowseDirection.Forward;
		browseDescription.ReferenceTypeId = ReferenceTypeIds.HasProperty;
		browseDescription.IncludeSubtypes = true;
		browseDescription.NodeClassMask = 0u;
		browseDescription.ResultMask = 63u;
		BrowseDescriptionCollection browseDescriptionCollection = new BrowseDescriptionCollection();
		browseDescriptionCollection.Add(browseDescription);
		ReferenceDescriptionCollection referenceDescriptionCollection = OPCUAFormUtils.Browse(m_session, browseDescriptionCollection, throwOnError: false);
		if (referenceDescriptionCollection == null)
		{
			return new List<DataValue>();
		}
		for (int i = 0; i < referenceDescriptionCollection.Count; i++)
		{
			if (!referenceDescriptionCollection[i].NodeId.IsAbsolute)
			{
				ReadValueId readValueId2 = new ReadValueId();
				readValueId2.NodeId = (NodeId)referenceDescriptionCollection[i].NodeId;
				readValueId2.AttributeId = 13u;
				readValueIdCollection.Add(readValueId2);
			}
		}
		DataValueCollection results = null;
		DiagnosticInfoCollection diagnosticInfos = null;
		m_session.Read(null, 0.0, TimestampsToReturn.Neither, readValueIdCollection, out results, out diagnosticInfos);
		ClientBase.ValidateResponse(results, readValueIdCollection);
		ClientBase.ValidateDiagnosticInfos(diagnosticInfos, readValueIdCollection);
		return results.ToList();
	}

	public static string GetNodeDataType(string dataType)
	{
		return dataType switch
		{
			"i=1" => "二进制变量", 
			"i=2" => "有符号8位整型", 
			"i=3" => "无符号8位整型", 
			"i=4" => "有符号16位整型", 
			"i=5" => "无符号16位整型", 
			"i=6" => "有符号32位整型", 
			"i=7" => "无符号32位整型", 
			"i=8" => "有符号64位整型", 
			"i=9" => "无符号64位整型", 
			"i=10" => "F32位浮点数IEEE754", 
			"i=11" => "F64位浮点数IEEE754", 
			"i=12" => "字符串", 
			"i=13" => "日期时间", 
			_ => null, 
		};
	}

	public static string GetNodeDataType2(string dataType)
	{
		if (dataType == null)
		{
			return null;
		}
		switch (dataType)
		{
		case "Boolean":
			return "二进制变量";
		case "SBYTE":
		case "SByte":
			return "有符号8位整型";
		case "CHAR":
		case "BYTE":
		case "Byte":
			return "无符号8位整型";
		case "Int16":
			return "有符号16位整型";
		case "WORD":
		case "WCHAR":
		case "UInt16":
			return "无符号16位整型";
		case "TIME":
		case "Int32":
			return "有符号32位整型";
		case "DWORD":
		case "UInt32":
			return "无符号32位整型";
		case "Int64":
			return "有符号64位整型";
		case "UInt64":
			return "无符号64位整型";
		case "Float":
			return "F32位浮点数IEEE754";
		case "Double":
			return "F64位浮点数IEEE754";
		case "STRING":
		case "String":
			return "字符串";
		case "DateTime":
			return "日期时间";
		case "DATE":
			return "日期";
		case "TOD":
			return "时间";
		case "BaseDataType":
			return "Default";
		default:
			return null;
		}
	}
}
