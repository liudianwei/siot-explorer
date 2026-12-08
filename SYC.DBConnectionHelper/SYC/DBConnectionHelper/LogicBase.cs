using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using SYC.Common;

namespace SYC.DBConnectionHelper;

public abstract class LogicBase<T, TID> where T : EntityBase, new()
{
	protected virtual string[] KeepSpace => null;

	public abstract DbContext DbContext { get; }

	protected abstract Expression<Func<T, TID>> IdSelector { get; }

	protected virtual Func<T, object> OrderBySelector => null;

	public virtual IEnumerable<T> GetByIds(IEnumerable<TID> ids, bool simple = true, DbContext dbContext = null)
	{
		return Where(ExpressionHelper.Contains<T, TID>(ids, ExpressionHelper.GetPropertyName(IdSelector)), simple, dbContext);
	}

	public T CreateNewItem()
	{
		return new T
		{
			IsNew = true
		};
	}

	public IEnumerable<T> Where(Expression<Func<T, bool>> predicate, bool simple = true, DbContext dbContext = null)
	{
		IEnumerable<T> entities = null;
		DbContext db = dbContext ?? DbContext;
		try
		{
			entities = BaseQuery(db).Where(predicate);
			if (OrderBySelector != null)
			{
				entities = entities.OrderBy(OrderBySelector);
			}
			entities = entities.ToList();
		}
		finally
		{
			if (dbContext == null)
			{
				db.Dispose();
			}
		}
		if (!simple)
		{
			PostProcessing(entities);
		}
		return entities;
	}

	public bool Any(Expression<Func<T, bool>> selector)
	{
		using DbContext db = DbContext;
		return BaseQuery(db).Any(selector);
	}

	public T FirstOrDefault(Expression<Func<T, bool>> selector, bool simple = true, DbContext dbContext = null)
	{
		T result = null;
		DbContext db = dbContext ?? DbContext;
		try
		{
			result = BaseQuery(db).FirstOrDefault(selector);
		}
		finally
		{
			if (dbContext == null)
			{
				db.Dispose();
			}
		}
		if (!simple && result != null)
		{
			PostProcessing(new T[1] { result });
		}
		return result;
	}

	public void Save(T entity, DbContext dbContext = null)
	{
		if (entity != null)
		{
			Save(new T[1] { entity }, dbContext);
		}
	}

	public virtual void Save(IEnumerable<T> entities, DbContext dbContext = null)
	{
		if (entities == null || !entities.Any())
		{
			return;
		}
		using (new SQLiteConnectionEx(ref dbContext, DbContext))
		{
			PropertyInfo[] propertyInfos = (from e in typeof(T).GetProperties()
				where e.PropertyType == typeof(string) && e.CanWrite && e.CanRead
				select e).ToArray();
			foreach (T entity in entities)
			{
				PropertyInfo[] array = propertyInfos;
				foreach (PropertyInfo propertyInfo in array)
				{
					if (KeepSpace == null || !KeepSpace.Contains(propertyInfo.Name))
					{
						object value = propertyInfo.GetValue(entity);
						if (value != null)
						{
							propertyInfo.SetValue(entity, value.ToString().Trim());
						}
					}
				}
			}
			List<T> addItems = entities.Where((T e) => e.IsNew).ToList();
			if (addItems.Any())
			{
				foreach (T item in addItems)
				{
					dbContext.Entry(item).State = EntityState.Added;
				}
				dbContext.SaveChanges();
			}
			List<T> updateItems = entities.Where((T e) => !e.IsNew && e.IsDirty).ToList();
			if (updateItems.Any())
			{
				foreach (T item2 in updateItems)
				{
					dbContext.Entry(item2).State = EntityState.Modified;
				}
				dbContext.SaveChanges();
			}
			List<T> unknowItems = entities.Where((T e) => !e.IsNew && !e.IsDirty).ToList();
			if (unknowItems.Any())
			{
				Func<T, TID> funcId = IdSelector.Compile();
				List<T> dbs = GetByIds(unknowItems.Select((T e) => funcId(e)), simple: true, dbContext).ToList();
				foreach (T item3 in unknowItems)
				{
					if (dbs.Any((T e) => object.Equals(funcId(e), funcId(item3))))
					{
						dbContext.Entry(item3).State = EntityState.Modified;
					}
					else
					{
						dbContext.Entry(item3).State = EntityState.Added;
					}
				}
				dbContext.SaveChanges();
			}
		}
		foreach (T item4 in entities)
		{
			bool isNew = (item4.IsDirty = false);
			item4.IsNew = isNew;
		}
	}

	protected DbQuery<T> BaseQuery(DbContext db)
	{
		return db.Set<T>().AsNoTracking();
	}

	public virtual void PostProcessing(IEnumerable<T> entities)
	{
	}

	public virtual void Delete(IEnumerable<T> entities, DbContext dbContext = null)
	{
		if (entities == null || !entities.Any())
		{
			return;
		}
		DbContext db = dbContext ?? DbContext;
		try
		{
			foreach (T item in entities)
			{
				db.Entry(item).State = EntityState.Deleted;
			}
			db.SaveChanges();
		}
		finally
		{
			if (dbContext == null)
			{
				db.Dispose();
			}
		}
	}

	public virtual void Delete(Expression<Func<T, bool>> predicate = null, DbContext dbContext = null)
	{
		Delete(Where(predicate, simple: true, dbContext), dbContext);
	}

	public virtual IEnumerable<T> GetAll(bool simple = true)
	{
		IEnumerable<T> entities;
		using (DbContext db = DbContext)
		{
			entities = BaseQuery(db);
			if (OrderBySelector != null)
			{
				entities = entities.OrderBy(OrderBySelector);
			}
			entities = entities.ToList();
		}
		if (entities.Count() > 0 && !simple)
		{
			PostProcessing(entities);
		}
		return entities;
	}

	public virtual bool IsUnique(T entity, DbContext dbContext = null)
	{
		return true;
	}
}
