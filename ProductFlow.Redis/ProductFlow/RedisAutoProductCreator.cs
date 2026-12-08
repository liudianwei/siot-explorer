using System;
using System.Collections.Generic;
using System.Linq;
using SYC.DataService;
using SYC.RedisService;
using StackExchange.Redis;

namespace ProductFlow;

public abstract class RedisAutoProductCreator : RelayAutoProductCreator
{
	public override IReadOnlyDictionary<string, double> GetSpeeds(List<string> variables)
	{
		if (variables == null)
		{
			throw new ArgumentNullException("variables");
		}
		List<RedisKey> keys = variables.Distinct().Select((Func<string, RedisKey>)((string l) => l)).ToList();
		return SYCRedis.RedisClient.BatchGet(keys).ToDictionary((KeyValuePair<RedisKey, RedisValue> l) => l.Key.ToString(), (KeyValuePair<RedisKey, RedisValue> l) => (double)l.Value);
	}

	public override IReadOnlyDictionary<string, bool> GetTriggerStatus()
	{
		List<RedisKey> keys = ((IEnumerable<string>)EntryVariables.Keys.ToList()).Select((Func<string, RedisKey>)((string l) => l)).ToList();
		return SYCRedis.RedisClient.BatchGet(keys).ToDictionary((KeyValuePair<RedisKey, RedisValue> l) => l.Key.ToString(), (KeyValuePair<RedisKey, RedisValue> l) => (bool)l.Value);
	}

	public override void ClearTriggerStatus(IEnumerable<string> variables)
	{
		DAService daSer = new DAService();
		string[] array = variables.Where((string x) => DAService.TagList.ContainsKey(x)).ToArray();
		foreach (string item in array)
		{
			daSer.Write(item, false);
		}
	}
}
