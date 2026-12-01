using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020003B9 RID: 953
[VisibleAtDesignLevel]
[Serializable]
public class EffectSystemEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x060020A6 RID: 8358 RVA: 0x000CFB60 File Offset: 0x000CDD60
	public EffectSystemEvent()
	{
		this.target = null;
		this.data = EffectSystemEvent.EEventType.None;
		this.targetPos = Vector3.zero;
	}

	// Token: 0x060020A7 RID: 8359 RVA: 0x000CFB84 File Offset: 0x000CDD84
	public EffectSystemEvent(GameObject target, EffectSystemEvent.EEventType data, Vector3 targetPos)
	{
		this.target = target;
		this.data = data;
		this.targetPos = targetPos;
	}

	// Token: 0x17000492 RID: 1170
	// (set) Token: 0x060020A8 RID: 8360 RVA: 0x000CFBA4 File Offset: 0x000CDDA4
	public GameObject Target
	{
		set
		{
			this.target = value;
		}
	}

	// Token: 0x060020A9 RID: 8361 RVA: 0x000CFBB0 File Offset: 0x000CDDB0
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[0];
	}

	// Token: 0x060020AA RID: 8362 RVA: 0x000CFBB8 File Offset: 0x000CDDB8
	public void UpdateFsmEventData()
	{
		Fsm.EventData.GameObjectData = this.target;
		Fsm.EventData.IntData = (int)this.data;
		Fsm.EventData.Vector3Data = this.targetPos;
	}

	// Token: 0x040018E2 RID: 6370
	private GameObject target;

	// Token: 0x040018E3 RID: 6371
	public Vector3 targetPos;

	// Token: 0x040018E4 RID: 6372
	[SerializeField]
	public EffectSystemEvent.EEventType data;

	// Token: 0x020003BA RID: 954
	public enum EEventType
	{
		// Token: 0x040018E6 RID: 6374
		None,
		// Token: 0x040018E7 RID: 6375
		BactaTankExplosion
	}
}
