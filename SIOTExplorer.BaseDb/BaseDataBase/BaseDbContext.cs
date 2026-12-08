using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.IO;
using SYC.DBConnectionHelper;

namespace BaseDataBase;

public class BaseDbContext : DbContext
{
	public static string Path = string.Empty;

	public virtual DbSet<scmsAlarm> scmsAlarm { get; set; }

	public virtual DbSet<scmsAlarmArray> scmsAlarmArray { get; set; }

	public virtual DbSet<scmsAlarmType> scmsAlarmType { get; set; }

	public virtual DbSet<scmsTree> scmsTree { get; set; }

	public virtual DbSet<scmsExpressionPeriod> scmsExpressionPeriod { get; set; }

	public virtual DbSet<scmsScriptPeriodic> scmsScriptPeriodic { get; set; }

	public virtual DbSet<scmsScriptDataChange> scmsScriptDataChange { get; set; }

	public virtual DbSet<scmsScriptDCVariable> scmsScriptDCVariable { get; set; }

	public virtual DbSet<scmsScriptStart> scmsScriptStart { get; set; }

	public virtual DbSet<scmsScriptEnd> scmsScriptEnd { get; set; }

	public virtual DbSet<scmsBoard> scmsBoard { get; set; }

	public virtual DbSet<scmsBoardPage> scmsBoardPage { get; set; }

	public virtual DbSet<scmsTimeStatistics> scmsTimeStatistics { get; set; }

	public virtual DbSet<scmsShifts> scmsShifts { get; set; }

	public virtual DbSet<scmsGateway> scmsGateway { get; set; }

	public static string GetDbFilePath()
	{
		return System.IO.Path.Combine(Path, "datasource\\base.db");
	}

	public BaseDbContext()
		: base(EFHelper.GetSQLiteConnection(GetDbFilePath()), contextOwnsConnection: true)
	{
	}

	public BaseDbContext(string path)
		: base(EFHelper.GetSQLiteConnection(path), contextOwnsConnection: true)
	{
	}

	protected override void OnModelCreating(DbModelBuilder modelBuilder)
	{
		modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
		modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();
		modelBuilder.Conventions.Remove<ManyToManyCascadeDeleteConvention>();
		modelBuilder.Configurations.AddFromAssembly(typeof(BaseDbContext).Assembly);
		Database.SetInitializer(new BaseDbInitializer(modelBuilder));
	}
}
