using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000671 RID: 1649
public abstract class FUSION_EventListener<T> : FsmStateAction where T : GameEvent
{
	// Token: 0x06003396 RID: 13206 RVA: 0x001251A4 File Offset: 0x001233A4
	public override void OnEnter()
	{
		EventManager.instance.AddListener<T>(new EventManager.EventDelegate<T>(this.OnEvent), 0);
		base.OnEnter();
	}

	// Token: 0x06003397 RID: 13207 RVA: 0x001251C4 File Offset: 0x001233C4
	public override void OnExit()
	{
		EventManager.instance.RemoveListener<T>(new EventManager.EventDelegate<T>(this.OnEvent));
		this.evt = (T)((object)null);
		base.OnExit();
	}

	// Token: 0x06003398 RID: 13208 RVA: 0x001251FC File Offset: 0x001233FC
	private void OnEvent(T e)
	{
		if (e is IPlayMakerEvent && !this.ignoreRelevance)
		{
			IPlayMakerEvent playMakerEvent = (IPlayMakerEvent)((object)e);
			GameObject[] relevantGameObjects = playMakerEvent.GetRelevantGameObjects();
			if (relevantGameObjects != null && relevantGameObjects.Length >= 1 && Array.IndexOf<GameObject>(relevantGameObjects, base.Owner) == -1)
			{
				return;
			}
		}
		this.evt = e;
		this.OnEventReceived();
	}

	// Token: 0x06003399 RID: 13209
	protected abstract void OnEventReceived();

	// Token: 0x04003B8C RID: 15244
	protected T evt;

	// Token: 0x04003B8D RID: 15245
	public bool ignoreRelevance;
}
