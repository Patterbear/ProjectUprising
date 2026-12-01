using System;
using UnityEngine;

// Token: 0x020003A8 RID: 936
public class BuffEffectEvent : GameEvent
{
	// Token: 0x0600207C RID: 8316 RVA: 0x000CF880 File Offset: 0x000CDA80
	public BuffEffectEvent(GameObject source, GameObject target, EffectBuff.eEditorBuffType type)
	{
		this.buffer = source;
		this.buffed = target;
		this.buffType = type;
	}

	// Token: 0x040018C2 RID: 6338
	public GameObject buffer;

	// Token: 0x040018C3 RID: 6339
	public GameObject buffed;

	// Token: 0x040018C4 RID: 6340
	public EffectBuff.eEditorBuffType buffType;
}
