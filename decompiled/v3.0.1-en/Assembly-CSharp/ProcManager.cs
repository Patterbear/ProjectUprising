using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000903 RID: 2307
public class ProcManager
{
	// Token: 0x0600452E RID: 17710 RVA: 0x00167908 File Offset: 0x00165B08
	public ProcManager()
	{
		foreach (object obj in Enum.GetValues(typeof(ProcEvent.eType)))
		{
			ProcEvent.eType eType = (ProcEvent.eType)((int)obj);
			this._events[eType] = new ProcEvent(eType);
		}
	}

	// Token: 0x0600452F RID: 17711 RVA: 0x0016799C File Offset: 0x00165B9C
	public void Subscribe(ProcEvent.eType eventType, ProcEvent.ProcEventHandler eventHandler)
	{
		if (!this._events.ContainsKey(eventType))
		{
			this._events.Add(eventType, new ProcEvent(eventType));
		}
		this._events[eventType].onFire += eventHandler;
	}

	// Token: 0x06004530 RID: 17712 RVA: 0x001679E0 File Offset: 0x00165BE0
	public void Unsubscribe(ProcEvent.eType eventType, ProcEvent.ProcEventHandler eventHandler)
	{
		if (!this._events.ContainsKey(eventType))
		{
			return;
		}
		this._events[eventType].onFire -= eventHandler;
	}

	// Token: 0x06004531 RID: 17713 RVA: 0x00167A14 File Offset: 0x00165C14
	public void FireEvent(ProcEvent.eType eventType, GameObject source, GameObject target, float amount)
	{
		if (!this._events.ContainsKey(eventType))
		{
			return;
		}
		this._events[eventType].Fire(eventType, source, target, amount);
	}

	// Token: 0x06004532 RID: 17714 RVA: 0x00167A4C File Offset: 0x00165C4C
	public float GetTimeSinceLastProc(ProcEvent.eType eventType)
	{
		return this._events[eventType].TimeSinceLastProc;
	}

	// Token: 0x04004ABF RID: 19135
	private Dictionary<ProcEvent.eType, ProcEvent> _events = new Dictionary<ProcEvent.eType, ProcEvent>();
}
