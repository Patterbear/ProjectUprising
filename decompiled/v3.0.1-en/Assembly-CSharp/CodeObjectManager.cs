using System;
using System.Collections.Generic;

// Token: 0x02000470 RID: 1136
public class CodeObjectManager
{
	// Token: 0x0600248B RID: 9355 RVA: 0x000DDBBC File Offset: 0x000DBDBC
	public static CodeObjectManager.InternalObjManagerNonGeneric GetEffectManager(Type t)
	{
		CodeObjectManager objectManager = GameStateManager.Instance.ObjectManager;
		if (!objectManager._effectManagers.ContainsKey(t))
		{
			objectManager._effectManagers.Add(t, new CodeObjectManager.InternalObjManagerNonGeneric(t));
		}
		return objectManager._effectManagers[t];
	}

	// Token: 0x0600248C RID: 9356 RVA: 0x000DDC04 File Offset: 0x000DBE04
	public static CodeObjectManager.InternalObjManagerNonGeneric GetCharacterStateManager(Type t)
	{
		CodeObjectManager objectManager = GameStateManager.Instance.ObjectManager;
		if (!objectManager._characterStateManagers.ContainsKey(t))
		{
			objectManager._characterStateManagers.Add(t, new CodeObjectManager.InternalObjManagerNonGeneric(t));
		}
		return objectManager._characterStateManagers[t];
	}

	// Token: 0x0600248D RID: 9357 RVA: 0x000DDC4C File Offset: 0x000DBE4C
	public static CodeObjectManager.InternalObjManagerNonGeneric GetEventManager(Type t)
	{
		CodeObjectManager objectManager = GameStateManager.Instance.ObjectManager;
		if (!objectManager._eventManagers.ContainsKey(t))
		{
			objectManager._eventManagers.Add(t, new CodeObjectManager.InternalObjManagerNonGeneric(t));
		}
		return objectManager._eventManagers[t];
	}

	// Token: 0x17000512 RID: 1298
	// (get) Token: 0x0600248E RID: 9358 RVA: 0x000DDC94 File Offset: 0x000DBE94
	public static CodeObjectManager.InternalObjManager<DamageComputation> DamageComputation
	{
		get
		{
			return GameStateManager.Instance.ObjectManager._damageManager;
		}
	}

	// Token: 0x17000513 RID: 1299
	// (get) Token: 0x0600248F RID: 9359 RVA: 0x000DDCA8 File Offset: 0x000DBEA8
	public static CodeObjectManager.InternalObjManager<EffectContext> EffectContext
	{
		get
		{
			return GameStateManager.Instance.ObjectManager._contextManager;
		}
	}

	// Token: 0x06002490 RID: 9360 RVA: 0x000DDCBC File Offset: 0x000DBEBC
	public void Start()
	{
	}

	// Token: 0x06002491 RID: 9361 RVA: 0x000DDCC0 File Offset: 0x000DBEC0
	public void End()
	{
	}

	// Token: 0x0400303F RID: 12351
	private Dictionary<Type, CodeObjectManager.InternalObjManagerNonGeneric> _effectManagers = new Dictionary<Type, CodeObjectManager.InternalObjManagerNonGeneric>();

	// Token: 0x04003040 RID: 12352
	private Dictionary<Type, CodeObjectManager.InternalObjManagerNonGeneric> _characterStateManagers = new Dictionary<Type, CodeObjectManager.InternalObjManagerNonGeneric>();

	// Token: 0x04003041 RID: 12353
	private Dictionary<Type, CodeObjectManager.InternalObjManagerNonGeneric> _eventManagers = new Dictionary<Type, CodeObjectManager.InternalObjManagerNonGeneric>();

	// Token: 0x04003042 RID: 12354
	private CodeObjectManager.InternalObjManager<DamageComputation> _damageManager = new CodeObjectManager.InternalObjManager<DamageComputation>();

	// Token: 0x04003043 RID: 12355
	private CodeObjectManager.InternalObjManager<EffectContext> _contextManager = new CodeObjectManager.InternalObjManager<EffectContext>();

	// Token: 0x02000471 RID: 1137
	public class InternalObjManager<T> where T : IPoolable, new()
	{
		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06002493 RID: 9363 RVA: 0x000DDCE4 File Offset: 0x000DBEE4
		public int TotalCount
		{
			get
			{
				return this._inactive.Count + this._active.Count;
			}
		}

		// Token: 0x06002494 RID: 9364 RVA: 0x000DDD00 File Offset: 0x000DBF00
		public T GetNext()
		{
			T t = default(T);
			T t2;
			if (this._inactive.Count == 0)
			{
				t2 = ((default(T) == null) ? Activator.CreateInstance<T>() : default(T));
			}
			else
			{
				t2 = this._inactive.Dequeue();
			}
			t2.OnPoolActivate();
			this._active.Add(t2);
			return t2;
		}

		// Token: 0x06002495 RID: 9365 RVA: 0x000DDD78 File Offset: 0x000DBF78
		public void Destroy(T obj)
		{
			GameUtils.FastRemove<T>(this._active, obj);
			this._inactive.Enqueue(obj);
			obj.OnPoolDeactivate();
		}

		// Token: 0x04003044 RID: 12356
		private Queue<T> _inactive = new Queue<T>();

		// Token: 0x04003045 RID: 12357
		private List<T> _active = new List<T>();
	}

	// Token: 0x02000472 RID: 1138
	public class InternalObjManagerNonGeneric
	{
		// Token: 0x06002496 RID: 9366 RVA: 0x000DDDAC File Offset: 0x000DBFAC
		public InternalObjManagerNonGeneric(Type t)
		{
			this._type = t;
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06002497 RID: 9367 RVA: 0x000DDDD4 File Offset: 0x000DBFD4
		public int TotalCount
		{
			get
			{
				return this._inactive.Count + this._active.Count;
			}
		}

		// Token: 0x06002498 RID: 9368 RVA: 0x000DDDF0 File Offset: 0x000DBFF0
		public object GetNext()
		{
			object obj;
			if (this._inactive.Count == 0)
			{
				obj = Activator.CreateInstance(this._type);
			}
			else
			{
				obj = this._inactive.Dequeue();
			}
			(obj as IPoolable).OnPoolActivate();
			this._active.Add(obj);
			return obj;
		}

		// Token: 0x06002499 RID: 9369 RVA: 0x000DDE44 File Offset: 0x000DC044
		public void Destroy(object obj)
		{
			GameUtils.FastRemove<object>(this._active, obj);
			this._inactive.Enqueue(obj);
			(obj as IPoolable).OnPoolDeactivate();
		}

		// Token: 0x04003046 RID: 12358
		private Queue<object> _inactive = new Queue<object>();

		// Token: 0x04003047 RID: 12359
		private List<object> _active = new List<object>();

		// Token: 0x04003048 RID: 12360
		private Type _type;
	}
}
