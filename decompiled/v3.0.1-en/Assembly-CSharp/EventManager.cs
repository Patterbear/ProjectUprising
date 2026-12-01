using System;
using System.Collections.Generic;
using EB.Replication;
using UnityEngine;

// Token: 0x020003A5 RID: 933
public class EventManager
{
	// Token: 0x1700048D RID: 1165
	// (get) Token: 0x0600206F RID: 8303 RVA: 0x000CF2E4 File Offset: 0x000CD4E4
	public static EventManager instance
	{
		get
		{
			if (EventManager.instanceInternal == null)
			{
				EventManager.instanceInternal = new EventManager();
			}
			return EventManager.instanceInternal;
		}
	}

	// Token: 0x1700048E RID: 1166
	// (get) Token: 0x06002070 RID: 8304 RVA: 0x000CF300 File Offset: 0x000CD500
	public static bool HasBeenCreated
	{
		get
		{
			return EventManager.instanceInternal != null;
		}
	}

	// Token: 0x06002071 RID: 8305 RVA: 0x000CF310 File Offset: 0x000CD510
	public void AddListener<T>(EventManager.EventDelegate<T> originalDelegate, bool addAsFirst) where T : GameEvent
	{
		int priority = 0;
		SortedList<float, EventManager.EventDelegate> sortedList;
		if (addAsFirst && this.delegates.TryGetValue(typeof(T), out sortedList) && sortedList.Count > 0)
		{
			priority = (int)Mathf.Round(sortedList.Keys[0]) - 1;
		}
		this.AddListener<T>(originalDelegate, priority);
	}

	// Token: 0x06002072 RID: 8306 RVA: 0x000CF36C File Offset: 0x000CD56C
	public void AddListener<T>(EventManager.EventDelegate<T> originalDelegate, int priority = 0) where T : GameEvent
	{
		EventManager.EventDelegate internalDelegate = delegate(GameEvent e)
		{
			originalDelegate((T)((object)e));
		};
		this.AddListener(typeof(T), originalDelegate, internalDelegate, priority);
	}

	// Token: 0x06002073 RID: 8307 RVA: 0x000CF3AC File Offset: 0x000CD5AC
	private void AddListener(Type eventType, Delegate originalDelegate, EventManager.EventDelegate internalDelegate, int priority = 0)
	{
		if (this._isRaising)
		{
			this._queuedOperations.Enqueue(new EventManager.QueuedOperation(EventManager.QueuedOperation.Type.Add, eventType, originalDelegate, internalDelegate, priority, null));
			return;
		}
		if (this.delegateLookup.ContainsKey(originalDelegate))
		{
			return;
		}
		this.delegateLookup[originalDelegate] = internalDelegate;
		SortedList<float, EventManager.EventDelegate> sortedList;
		if (this.delegates.TryGetValue(eventType, out sortedList))
		{
			float num = (float)priority;
			while (sortedList.ContainsKey(num))
			{
				num = num * 1.00001f + ((num < 0f) ? -1E-05f : 1E-05f);
			}
			sortedList.Add(num, internalDelegate);
		}
		else
		{
			sortedList = new SortedList<float, EventManager.EventDelegate>();
			sortedList.Add((float)priority, internalDelegate);
			this.delegates[eventType] = sortedList;
		}
	}

	// Token: 0x06002074 RID: 8308 RVA: 0x000CF470 File Offset: 0x000CD670
	public void RemoveListener<T>(EventManager.EventDelegate<T> del) where T : GameEvent
	{
		this.RemoveListener(typeof(T), del);
	}

	// Token: 0x06002075 RID: 8309 RVA: 0x000CF484 File Offset: 0x000CD684
	public void RemoveListener(Type eventType, Delegate originalDelegate)
	{
		if (this._isRaising)
		{
			this._queuedOperations.Enqueue(new EventManager.QueuedOperation(EventManager.QueuedOperation.Type.Remove, eventType, originalDelegate, null, 0, null));
			return;
		}
		EventManager.EventDelegate value;
		if (this.delegateLookup.TryGetValue(originalDelegate, out value))
		{
			SortedList<float, EventManager.EventDelegate> sortedList;
			if (this.delegates.TryGetValue(eventType, out sortedList))
			{
				sortedList.RemoveAt(sortedList.IndexOfValue(value));
				if (sortedList.Count == 0)
				{
					this.delegates.Remove(eventType);
				}
			}
			this.delegateLookup.Remove(originalDelegate);
		}
	}

	// Token: 0x06002076 RID: 8310 RVA: 0x000CF50C File Offset: 0x000CD70C
	public void Raise(GameEvent e)
	{
		if (e == null)
		{
			return;
		}
		if (this._isRaising)
		{
			this._queuedOperations.Enqueue(new EventManager.QueuedOperation(EventManager.QueuedOperation.Type.Raise, null, null, null, 0, e));
			return;
		}
		if (e is ReplicatedEvent && ((ReplicatedEvent)e).ShouldReplicate)
		{
			if (Manager.IsHost)
			{
				this.RaiseInternal(e);
				Manager.RPC("OnReplicatedEventRPC", RPCMode.Others, new object[]
				{
					e
				});
			}
		}
		else
		{
			this.RaiseInternal(e);
		}
	}

	// Token: 0x06002077 RID: 8311 RVA: 0x000CF594 File Offset: 0x000CD794
	[FusionRPC]
	public static void OnReplicatedEventRPC(ReplicatedEvent evt)
	{
		EventManager.instance.RaiseInternal(evt);
	}

	// Token: 0x06002078 RID: 8312 RVA: 0x000CF5A4 File Offset: 0x000CD7A4
	private void RaiseInternal(GameEvent e)
	{
		this._isRaising = true;
		if (e.GetType().GetCustomAttributes(typeof(VisibleAtDesignLevelAttribute), false).Length > 0)
		{
			if (e is IPlayMakerEvent)
			{
				((IPlayMakerEvent)e).UpdateFsmEventData();
				GameObject[] relevantGameObjects = ((IPlayMakerEvent)e).GetRelevantGameObjects();
				this.BroadcastToPlayMaker(e, (relevantGameObjects != null) ? new List<GameObject>(relevantGameObjects) : null);
			}
			else
			{
				this.BroadcastToPlayMaker(e, null);
			}
		}
		SortedList<float, EventManager.EventDelegate> sortedList;
		if (this.delegates.TryGetValue(e.GetType(), out sortedList))
		{
			foreach (KeyValuePair<float, EventManager.EventDelegate> keyValuePair in sortedList)
			{
				keyValuePair.Value(e);
				if (e.IsUsed())
				{
					break;
				}
			}
		}
		this._isRaising = false;
		this.ProcessQueuedOperations();
	}

	// Token: 0x06002079 RID: 8313 RVA: 0x000CF6AC File Offset: 0x000CD8AC
	private void ProcessQueuedOperations()
	{
		while (this._queuedOperations.Count > 0)
		{
			EventManager.QueuedOperation queuedOperation = this._queuedOperations.Dequeue();
			switch (queuedOperation.operationType)
			{
			case EventManager.QueuedOperation.Type.Raise:
				this.RaiseInternal(queuedOperation.evt);
				break;
			case EventManager.QueuedOperation.Type.Remove:
				this.RemoveListener(queuedOperation.eventType, queuedOperation.originalDelegate);
				break;
			case EventManager.QueuedOperation.Type.Add:
				this.AddListener(queuedOperation.eventType, queuedOperation.originalDelegate, queuedOperation.internalDelegate, queuedOperation.priority);
				break;
			}
		}
	}

	// Token: 0x0600207A RID: 8314 RVA: 0x000CF74C File Offset: 0x000CD94C
	private void BroadcastToPlayMaker(GameEvent e, List<GameObject> relevantTargets = null)
	{
		if (relevantTargets == null)
		{
			PlayMakerFSM[] array = PlayMakerFSM.FsmList.ToArray();
			foreach (PlayMakerFSM playMakerFSM in array)
			{
				playMakerFSM.SendEvent("FUSION_" + e.GetType().Name);
			}
			return;
		}
		foreach (GameObject gameObject in relevantTargets)
		{
			if (gameObject != null)
			{
				PlayMakerFSM[] componentsInChildren = gameObject.GetComponentsInChildren<PlayMakerFSM>();
				if (componentsInChildren != null)
				{
					foreach (PlayMakerFSM playMakerFSM2 in componentsInChildren)
					{
						playMakerFSM2.SendEvent("FUSION_" + e.GetType().Name);
					}
				}
			}
		}
	}

	// Token: 0x040018B3 RID: 6323
	private static EventManager instanceInternal;

	// Token: 0x040018B4 RID: 6324
	private Dictionary<Type, SortedList<float, EventManager.EventDelegate>> delegates = new Dictionary<Type, SortedList<float, EventManager.EventDelegate>>();

	// Token: 0x040018B5 RID: 6325
	private Dictionary<Delegate, EventManager.EventDelegate> delegateLookup = new Dictionary<Delegate, EventManager.EventDelegate>();

	// Token: 0x040018B6 RID: 6326
	private bool _isRaising;

	// Token: 0x040018B7 RID: 6327
	private Queue<EventManager.QueuedOperation> _queuedOperations = new Queue<EventManager.QueuedOperation>();

	// Token: 0x020003A6 RID: 934
	private struct QueuedOperation
	{
		// Token: 0x0600207B RID: 8315 RVA: 0x000CF850 File Offset: 0x000CDA50
		public QueuedOperation(EventManager.QueuedOperation.Type operationType, System.Type eventType = null, Delegate originalDelegate = null, EventManager.EventDelegate internalDelegate = null, int priority = 0, GameEvent evt = null)
		{
			this.operationType = operationType;
			this.eventType = eventType;
			this.originalDelegate = originalDelegate;
			this.internalDelegate = internalDelegate;
			this.evt = evt;
			this.priority = priority;
		}

		// Token: 0x040018B8 RID: 6328
		public EventManager.QueuedOperation.Type operationType;

		// Token: 0x040018B9 RID: 6329
		public System.Type eventType;

		// Token: 0x040018BA RID: 6330
		public Delegate originalDelegate;

		// Token: 0x040018BB RID: 6331
		public EventManager.EventDelegate internalDelegate;

		// Token: 0x040018BC RID: 6332
		public GameEvent evt;

		// Token: 0x040018BD RID: 6333
		public int priority;

		// Token: 0x020003A7 RID: 935
		public enum Type
		{
			// Token: 0x040018BF RID: 6335
			Raise,
			// Token: 0x040018C0 RID: 6336
			Remove,
			// Token: 0x040018C1 RID: 6337
			Add
		}
	}

	// Token: 0x02000B7C RID: 2940
	// (Invoke) Token: 0x0600592C RID: 22828
	public delegate void EventDelegate<T>(T e) where T : GameEvent;

	// Token: 0x02000B7D RID: 2941
	// (Invoke) Token: 0x06005930 RID: 22832
	private delegate void EventDelegate(GameEvent e);
}
