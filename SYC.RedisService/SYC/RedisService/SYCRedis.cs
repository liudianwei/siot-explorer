using System;
using SYC.Common;
using SYC.RedisService.Builders;

namespace SYC.RedisService;

public class SYCRedis
{
	private static readonly Lazy<RedisClient> instanceDAServer = new Lazy<RedisClient>(() =>
	{
		string ip = ConfigurationManagerHelper.Read("ServerName");
		string s = ConfigurationManagerHelper.Read("RedisConnectionPort");
		int result = 6379;
		if (!int.TryParse(s, out result))
		{
			throw new Exception("create redis port error");
		}
		return new RedisClientBuilder().WithIPAndPort(ip, result).Build();
	});

	public static RedisClient RedisClient => instanceDAServer.Value;

	~SYCRedis()
	{
		if (instanceDAServer != null)
		{
			instanceDAServer.Value?.Dispose();
		}
	}
}
