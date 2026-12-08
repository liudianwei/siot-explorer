using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StackExchange.Redis;

namespace SYC.RedisService;

public class RedisClient : IDisposable
{
	private ConnectionMultiplexer redis;

	public bool IsConnected
	{
		get
		{
			if (redis != null)
			{
				return redis.IsConnected;
			}
			return false;
		}
	}

	public IDatabase Database
	{
		get
		{
			if (redis != null)
			{
				return redis.GetDatabase();
			}
			return null;
		}
	}

	public ISubscriber Subscriber
	{
		get
		{
			if (redis != null)
			{
				return redis.GetSubscriber();
			}
			return null;
		}
	}

	public RedisClient(string _configuration)
	{
		redis = ConnectionMultiplexer.Connect(_configuration);
	}

	public RedisClient(ConfigurationOptions configurationOptions)
	{
		redis = ConnectionMultiplexer.Connect(configurationOptions);
	}

	public bool StringSet(RedisKey key, RedisValue value)
	{
		return Database.StringSet(key, value);
	}

	public RedisValue StringGet(RedisKey key)
	{
		return Database.StringGet(key);
	}

	public bool StringSetDateTime(RedisKey key, DateTime dt)
	{
		return Database.StringSet(key, dt.ToString());
	}

	public DateTime StringGetDateTime(RedisKey key)
	{
		RedisValue redisValue = Database.StringGet(key);
		DateTime dt = DateTime.Now;
		if (DateTime.TryParse(redisValue, out dt))
		{
			return dt;
		}
		return DateTime.Now;
	}

	public List<RedisValue> GetList(RedisKey listId, long start = 0L, long stop = -1L)
	{
		return Database.ListRange(listId, start, stop).ToList();
	}

	public long Enqueue(RedisKey listId, RedisValue value)
	{
		return Database.ListRightPush(listId, value);
	}

	public RedisValue Dequeue(RedisKey listId)
	{
		return Database.ListLeftPop(listId);
	}

	public long GetListLength(RedisKey listId)
	{
		return Database.ListLength(listId);
	}

	public void ClearList(RedisKey listId)
	{
		Database.ListTrim(listId, 1L, 0L);
	}

	public bool BatchSet(Dictionary<RedisKey, RedisValue> list)
	{
		bool result = false;
		if (IsConnected)
		{
			IBatch batch = Database.CreateBatch();
			foreach (KeyValuePair<RedisKey, RedisValue> item in list)
			{
				batch.StringSetAsync(item.Key, item.Value);
			}
			batch.Execute();
			result = true;
		}
		return result;
	}

	public Dictionary<string, string> BatchGet(List<string> list)
	{
		List<RedisKey> keys = ((IEnumerable<string>)list).Select((Func<string, RedisKey>)((string l) => l)).ToList();
		return BatchGet(keys).ToDictionary((KeyValuePair<RedisKey, RedisValue> l) => l.Key.ToString(), (KeyValuePair<RedisKey, RedisValue> l) => l.Value.ToString());
	}

	public Dictionary<RedisKey, RedisValue> BatchGet(List<RedisKey> list)
	{
		Dictionary<RedisKey, RedisValue> res = new Dictionary<RedisKey, RedisValue>();
		if (IsConnected)
		{
			IBatch batch = Database.CreateBatch();
			RedisKey[] keys = list.ToArray();
			Task<RedisValue[]> values = batch.StringGetAsync(keys);
			batch.Execute();
			for (int i = 0; i < values.Result.Count(); i++)
			{
				res.Add(keys[i], values.Result[i]);
			}
		}
		return res;
	}

	public void Dispose()
	{
		if (redis != null)
		{
			redis.Close();
			redis.Dispose();
		}
	}
}
