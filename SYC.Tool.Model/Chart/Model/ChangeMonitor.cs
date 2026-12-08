using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using Ao;
using Chart.Model.Attributes;

namespace Chart.Model;

[DebuggerDisplay("ChangeMonitorRoot IsDeep:{Deep} Path:{string.Join(\".\",Path)} Parent:{Parent} PropertyCount:{Properties.Count}")]
public class ChangeMonitor : IChangeMonitor, IMonitorable, IDisposable
{
	private class MyAoAnalizedPropertyItem : AoAnalizedPropertyItemBase
	{
		public override string ValueName { get; }

		public override Type ValueType => Source?.GetType();

		public MyAoAnalizedPropertyItem(object source, string valueName)
			: base(source)
		{
			ValueName = valueName;
		}

		protected override AoMemberGetter<object> InitGetter()
		{
			return () => Source;
		}

		protected override AoMemberSetter<object> InitSetter()
		{
			throw new NotSupportedException();
		}
	}

	private class ChangeMonitorRoot : ChangeMonitor
	{
		private readonly INotifyPropertyChanged source;

		public override object CurrentValue => source;

		public override INotifyPropertyChanged Parent => source;

		public ChangeMonitorRoot(string[] basePath, string[] sourcePath, INotifyPropertyChanged parent, AoAnalizedPropertyItemBase propertyItem)
			: base(basePath, sourcePath, parent, propertyItem)
		{
			source = PropertyItem.Source as INotifyPropertyChanged;
		}

		protected override bool CanBuild()
		{
			if (source != null)
			{
				return source.GetType().GetInterface(typeof(ICollection).FullName) == null;
			}
			return false;
		}

		protected override object GetAnalizerObject()
		{
			return source;
		}

		protected override IChangeMonitor MakeMonitor(AoAnalizedPropertyItemBase item)
		{
			return new ChangeMonitor(GetActualPath(item), SoucePath, source, item);
		}

		protected override bool CanStepIn()
		{
			return !(source is ICollection);
		}

		protected override bool IsNotifyParent()
		{
			return source.GetType().GetCustomAttribute<ThrowupInnerChangedAttribute>() != null;
		}

		public override bool Subscribe()
		{
			if (!IsSubscribed && source != null)
			{
				source.PropertyChanged += OnPropertyChanged;
				foreach (KeyValuePair<string, IChangeMonitor> property in properties)
				{
					property.Value.SomethingChanged += Monitor_SomethingChanged;
				}
				isSubscribed = true;
				return true;
			}
			return false;
		}

		public override bool Unsubscribe()
		{
			if (IsSubscribed && source != null)
			{
				source.PropertyChanged -= OnPropertyChanged;
				foreach (KeyValuePair<string, IChangeMonitor> property in properties)
				{
					property.Value.SomethingChanged -= Monitor_SomethingChanged;
				}
				isSubscribed = false;
				return true;
			}
			return false;
		}
	}

	public static readonly string[] EmptyPath = new string[0];

	private WeakReference<object> sourceValue;

	private readonly Lazy<bool> canBuild;

	private readonly Lazy<DecorateAttribute[]> decorates;

	private readonly IDictionary<string, IChangeMonitor> properties;

	protected IChangeMonitor parentMonitor;

	private bool isSubscribed;

	private bool deep = true;

	public bool Deep
	{
		get
		{
			return deep;
		}
		set
		{
			if (deep != value)
			{
				deep = value;
				Unsubscribe();
				Build();
				Subscribe();
			}
		}
	}

	public AoAnalizedPropertyItemBase PropertyItem { get; }

	public bool IsSubscribed => isSubscribed;

	public string[] Path { get; }

	public string[] SoucePath { get; }

	public IChangeMonitor ParentMonitor => parentMonitor;

	public virtual INotifyPropertyChanged Parent { get; }

	public virtual object CurrentValue
	{
		get
		{
			if (PropertyItem.CanGet)
			{
				return PropertyItem.Getter();
			}
			return null;
		}
	}

	public DecorateAttribute[] Decorates => decorates.Value;

	public IReadOnlyDictionary<string, IChangeMonitor> Properties => new ReadOnlyDictionary<string, IChangeMonitor>(properties);

	public event SomethingChangedHandler SomethingChanged;

	public ChangeMonitor(string[] basePath, string[] sourcePath, INotifyPropertyChanged parent, AoAnalizedPropertyItemBase propertyItem)
	{
		if (basePath == null)
		{
			throw new ArgumentNullException("basePath");
		}
		Path = basePath;
		SoucePath = sourcePath.Concat(new string[1] { propertyItem.ValueName }).ToArray();
		Parent = parent;
		properties = new Dictionary<string, IChangeMonitor>();
		decorates = new Lazy<DecorateAttribute[]>(GetDecorate);
		PropertyItem = propertyItem;
		canBuild = new Lazy<bool>(CanBuild);
		sourceValue = new WeakReference<object>(CurrentValue);
	}

	protected internal DecorateAttribute[] GetDecorate()
	{
		if (PropertyItem == null)
		{
			return new DecorateAttribute[0];
		}
		return ((AoAnalizedPropertyItem)PropertyItem).Property.GetCustomAttributes<DecorateAttribute>().ToArray();
	}

	public virtual bool Subscribe()
	{
		if (!IsSubscribed)
		{
			INotifyPropertyChanged value = CurrentValue as INotifyPropertyChanged;
			INotifyPropertyChanging changingValue = value as INotifyPropertyChanging;
			INotifyCollectionChanged notifyCollection = value as INotifyCollectionChanged;
			if (value != null)
			{
				value.PropertyChanged += OnPropertyChanged;
				if (changingValue != null)
				{
					changingValue.PropertyChanging += OnPropertyChanging;
				}
				if (notifyCollection != null)
				{
					IEnumerator enu = ((IEnumerable)notifyCollection).GetEnumerator();
					while (enu.MoveNext())
					{
						if (enu.Current is INotifyPropertyChanged notifyer)
						{
							notifyer.PropertyChanged += Item_PropertyChanged;
						}
					}
					notifyCollection.CollectionChanged += OnCollectionChanged;
				}
				isSubscribed = true;
				foreach (KeyValuePair<string, IChangeMonitor> item in Properties)
				{
					item.Value.SomethingChanged += Monitor_SomethingChanged;
					item.Value.Subscribe();
				}
				return true;
			}
		}
		return true;
	}

	private void OnPropertyChanging(object sender, PropertyChangingEventArgs e)
	{
	}

	public virtual bool Unsubscribe()
	{
		if (IsSubscribed)
		{
			INotifyPropertyChanged value = CurrentValue as INotifyPropertyChanged;
			INotifyPropertyChanging changingValue = value as INotifyPropertyChanging;
			INotifyCollectionChanged notifyCollection = value as INotifyCollectionChanged;
			if (value != null)
			{
				value.PropertyChanged -= OnPropertyChanged;
				if (changingValue != null)
				{
					changingValue.PropertyChanging -= OnPropertyChanging;
				}
				if (notifyCollection != null)
				{
					notifyCollection.CollectionChanged -= OnCollectionChanged;
				}
				object tgr = null;
				if (sourceValue.TryGetTarget(out tgr) && tgr != value)
				{
					if (tgr is INotifyPropertyChanged oldVal)
					{
						oldVal.PropertyChanged -= OnPropertyChanged;
					}
					if (tgr is INotifyPropertyChanging oldChangin)
					{
						oldChangin.PropertyChanging -= OnPropertyChanging;
					}
					if (tgr is INotifyCollectionChanged oldColl)
					{
						IEnumerator enu = ((IEnumerable)oldColl).GetEnumerator();
						while (enu.MoveNext())
						{
							if (enu.Current is INotifyPropertyChanged notifyer)
							{
								notifyer.PropertyChanged -= Item_PropertyChanged;
							}
						}
						oldColl.CollectionChanged -= OnCollectionChanged;
					}
				}
				foreach (KeyValuePair<string, IChangeMonitor> item in Properties)
				{
					item.Value.SomethingChanged -= Monitor_SomethingChanged;
					item.Value.Unsubscribe();
				}
				isSubscribed = false;
				return true;
			}
		}
		return false;
	}

	private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Add)
		{
			foreach (INotifyPropertyChanged item in e.NewItems.OfType<INotifyPropertyChanged>())
			{
				item.PropertyChanged += Item_PropertyChanged;
			}
		}
		else if (e.Action == NotifyCollectionChangedAction.Remove)
		{
			foreach (INotifyPropertyChanged item2 in e.OldItems.OfType<INotifyPropertyChanged>())
			{
				item2.PropertyChanged -= Item_PropertyChanged;
			}
		}
		OnPropertyChanged(sender, new PropertyChangedEventArgs("Items"));
	}

	private void Item_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		OnPropertyChanged(sender, new PropertyChangedEventArgs("Items[]." + e.PropertyName));
	}

	protected virtual bool CanBuild()
	{
		if (Parent != null && PropertyItem.GetCustomAttribute<NotDeepAttribute>() == null && PropertyItem is AoAnalizedPropertyItem)
		{
			return ((AoAnalizedPropertyItem)PropertyItem).Property.PropertyType.GetInterface(typeof(INotifyPropertyChanged).FullName) != null;
		}
		return false;
	}

	protected virtual bool PropertyCanAnalize(AoAnalizedPropertyItem prop)
	{
		return prop.GetCustomAttribute<NotMonitorAttribute>() == null;
	}

	protected virtual object GetAnalizerObject()
	{
		return CurrentValue;
	}

	public virtual void Build()
	{
		if (!canBuild.Value)
		{
			return;
		}
		if (IsSubscribed)
		{
			throw new InvalidOperationException("请确保IsSubscribed为false,在生成过程中必须中断监听");
		}
		object obj = GetAnalizerObject();
		if (obj == null)
		{
			return;
		}
		AoAnalizedResual res = AoAnalizer.Default.Analize(obj, deep: false);
		foreach (ChangeMonitor value in properties.Values)
		{
			value.parentMonitor = null;
			value.Unsubscribe();
		}
		properties.Clear();
		AoAnalizedPropertyItemBase[] memberItems = res.MemberItems;
		for (int i = 0; i < memberItems.Length; i++)
		{
			AoAnalizedPropertyItem item = (AoAnalizedPropertyItem)memberItems[i];
			if (PropertyCanAnalize(item))
			{
				ChangeMonitor monitor = MakeMonitor(item) as ChangeMonitor;
				monitor.parentMonitor = this;
				properties.Add(item.ValueName, monitor);
			}
		}
		if (!Deep || !CanStepIn())
		{
			return;
		}
		foreach (IChangeMonitor value2 in properties.Values)
		{
			value2.Build();
			value2.Subscribe();
		}
	}

	protected virtual bool CanStepIn()
	{
		return ((AoAnalizedPropertyItem)PropertyItem).Property.PropertyType.GetInterface(typeof(ICollection).FullName) == null;
	}

	private void Monitor_SomethingChanged(IChangedToken context)
	{
		SomethingChanged?.Invoke(context);
	}

	protected virtual IChangeMonitor MakeMonitor(AoAnalizedPropertyItemBase item)
	{
		return new ChangeMonitor(GetActualPath(item), SoucePath, (INotifyPropertyChanged)CurrentValue, item);
	}

	protected string[] GetActualPath(AoAnalizedPropertyItemBase item)
	{
		string[] path = Path;
		RedirectAttribute redir = item.GetCustomAttribute<RedirectAttribute>();
		if (redir != null)
		{
			if (redir.Override)
			{
				return redir.Path;
			}
			return (from r in path.Concat(redir.Path)
				where r.Trim() != string.Empty
				select r).ToArray();
		}
		return path.Concat(new string[1] { item.ValueName }).ToArray();
	}

	public virtual void Dispose()
	{
		Unsubscribe();
	}

	protected virtual bool IsNotifyParent()
	{
		return PropertyItem.GetCustomAttribute<ThrowupInnerChangedAttribute>() != null;
	}

	protected void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName != null && properties.ContainsKey(e.PropertyName))
		{
			RaiseSomethingChanged(this, e.PropertyName);
			IChangeMonitor prop = properties[e.PropertyName];
			Type type = PropertyItem.ValueType;
			if (type == null)
			{
				type = CurrentValue?.GetType();
			}
			if (!(type != null) || !(type.GetInterface(typeof(ICollection).FullName) != null))
			{
				((ChangeMonitor)prop).sourceValue = new WeakReference<object>(prop.CurrentValue);
			}
		}
		else if (ParentMonitor != null)
		{
			RaiseSomethingChanged(ParentMonitor, PropertyItem.ValueName);
		}
	}

	protected void RaiseSomethingChanged(IChangeMonitor monitor, string propertyName)
	{
		IChangeMonitor property = monitor.Properties[propertyName];
		PropertyChangedContext ctx = new PropertyChangedContext
		{
			PropertyName = propertyName,
			ChangeMonitor = monitor,
			SourceMonitor = property
		};
		IChangedToken token = new ChangedToken(property.Path, property.SoucePath, property.CurrentValue, ctx);
		DecorateAttribute[] array = property.Decorates;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Decorate(ref token);
		}
		if (!token.Throw)
		{
			SomethingChanged?.Invoke(token);
		}
	}

	public static ChangeMonitor CreatRoot(INotifyPropertyChanged target)
	{
		return CreatRoot(target, target.GetType().Name);
	}

	public static ChangeMonitor CreatRoot(INotifyPropertyChanged target, string rootName)
	{
		return new ChangeMonitorRoot(EmptyPath, EmptyPath, null, new MyAoAnalizedPropertyItem(target, null));
	}
}
