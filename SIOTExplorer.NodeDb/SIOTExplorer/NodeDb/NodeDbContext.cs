using System;
using System.Collections.Concurrent;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SIOTExplorer.NodeDb.Entity;
using SYC.Common;
using SYC.DBConnectionHelper;

namespace SIOTExplorer.NodeDb;

public class NodeDbContext : DbContext
{
	private static ConcurrentQueue<string> _fileDeleteQueue;

	public Guid NodeId { get; }

	public static string Path { get; set; }

	public virtual DbSet<scmsCloud> scmsCloud { get; set; }

	public virtual DbSet<scmsCloudDevice> scmsCloudDevice { get; set; }

	public virtual DbSet<scmsCloudVariable> scmsCloudVariable { get; set; }

	public virtual DbSet<scmsMqtt> scmsMqtt { get; set; }

	public virtual DbSet<scmsRemote> scmsRemote { get; set; }

	public virtual DbSet<scmsExpressionPeriod> scmsExpressionPeriod { get; set; }

	public virtual DbSet<scmsInnerVariable> scmsInnerVariable { get; set; }

	public virtual DbSet<scmsInnerVariableArray> scmsInnerVariableArray { get; set; }

	public virtual DbSet<scmsVariable> scmsVariable { get; set; }

	public virtual DbSet<scmsVariableArray> scmsVariableArray { get; set; }

	public virtual DbSet<scmsPLC> scmsPLC { get; set; }

	public virtual DbSet<scmsPLCInfo> scmsPLCInfo { get; set; }

	public virtual DbSet<scmsPLCMonitor> scmsPLCMonitor { get; set; }

	public virtual DbSet<scmsConfig> scmsConfig { get; set; }

	public virtual DbSet<scmsTreeNode> scmsTreeNode { get; set; }

	public virtual DbSet<ScmsIntefaceGroup> ScmsIntefaceGroups { get; set; }

	public virtual DbSet<ScmsIntefaceHttp> ScmsIntefaceHttps { get; set; }

	public virtual DbSet<ScmsIntefaceHttpConfig> ScmsIntefaceHttpConfigs { get; set; }

	public virtual DbSet<ScmsIntefaceTag> ScmsIntefaceTags { get; set; }

	public virtual DbSet<ScmsAlarmLock> ScmsAlarmLocks { get; set; }

	public virtual DbSet<scmsOpcUaConfig> ScmsOpcUaConfigs { get; set; }

	public virtual DbSet<ScmsOpcuaServerUser> ScmsOpcuaServerUsers { get; set; }

	public virtual DbSet<ScmsOpcuaServerVariable> ScmsOpcuaServerVariables { get; set; }

	public virtual DbSet<scmsBasicConfig> ScmsBasicConfigs { get; set; }

	public virtual DbSet<scmsBasicConfigInfo> ScmsBasicConfigInfos { get; set; }

	static NodeDbContext()
	{
		_fileDeleteQueue = new ConcurrentQueue<string>();
		string path = "";
		Task.Run(() =>
		{
			while (true)
			{
				try
				{
					if (!_fileDeleteQueue.TryDequeue(out path))
					{
						Thread.Sleep(10);
					}
					else if (File.Exists(path))
					{
						File.Delete(path);
						Thread.Sleep(10);
					}
				}
				catch
				{
					if (!string.IsNullOrWhiteSpace(path))
					{
						_fileDeleteQueue.Enqueue(path);
					}
					Thread.Sleep(100);
				}
			}
		});
	}

	public NodeDbContext(Guid nodeId)
		: base(EFHelper.GetSQLiteConnection(GetPath(nodeId)), contextOwnsConnection: true)
	{
		NodeId = nodeId;
	}

	public NodeDbContext(string dbFilePaths, Guid nodeId)
		: base(EFHelper.GetSQLiteConnection(dbFilePaths), contextOwnsConnection: true)
	{
		NodeId = nodeId;
	}

	protected override void OnModelCreating(DbModelBuilder modelBuilder)
	{
		modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
		modelBuilder.Configurations.AddFromAssembly(typeof(NodeDbContext).Assembly);
		Database.SetInitializer(new NodeDbInitializer(modelBuilder));
	}

	public static string GetPath(Guid nodeId)
	{
		string projectPath = null;
		try
		{
			projectPath = ConfigurationManagerHelper.Read("ProjectPath");
		}
		catch
		{
		}
		return System.IO.Path.Combine(projectPath ?? Path, "datasource", nodeId.ToString() + ".db");
	}

	public static void EnqueueFileDelete(Guid nodeId)
	{
		_fileDeleteQueue.Enqueue(GetPath(nodeId));
	}
}
