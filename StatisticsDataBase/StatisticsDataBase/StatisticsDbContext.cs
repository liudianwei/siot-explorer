using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using MySql.Data.Entity;
using SYC.DBConnectionHelper;

namespace StatisticsDataBase;

[DbConfigurationType(typeof(MySqlEFConfiguration))]
public class StatisticsDbContext : DbContext
{
	public static string databaseString;

	public virtual DbSet<StatisticsDayData> StatisticsDayData { get; set; }

	public virtual DbSet<StatisticsHourData> StatisticsHourData { get; set; }

	public virtual DbSet<StatisticsMonthData> StatisticsMonthData { get; set; }

	public virtual DbSet<StatisticsQuarterData> StatisticsQuarterData { get; set; }

	public virtual DbSet<StatisticsWeekData> StatisticsWeekData { get; set; }

	public virtual DbSet<StatisticsYearData> StatisticsYearData { get; set; }

	public StatisticsDbContext()
		: base(EFHelper.GetEntityMySqlConnectionString(databaseString))
	{
		Database.SetInitializer(new CreateDatabaseIfNotExists<StatisticsDbContext>());
	}

	protected override void OnModelCreating(DbModelBuilder modelBuilder)
	{
		modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
		modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();
		modelBuilder.Conventions.Remove<ManyToManyCascadeDeleteConvention>();
	}
}
