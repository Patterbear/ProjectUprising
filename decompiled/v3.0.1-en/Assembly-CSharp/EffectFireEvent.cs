using System;
using UnityEngine;

// Token: 0x020004FB RID: 1275
public class EffectFireEvent : Effect
{
	// Token: 0x06002A0D RID: 10765 RVA: 0x000F75B8 File Offset: 0x000F57B8
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		this._event = (model as EffectFireEventModel).eventToFire;
		this._event.Target = context.Target;
	}

	// Token: 0x06002A0E RID: 10766 RVA: 0x000F75E8 File Offset: 0x000F57E8
	protected override void ApplyAtPosition(Vector3 targetPosition)
	{
		this._event.targetPos = targetPosition;
		EventManager.instance.Raise(this._event);
	}

	// Token: 0x04003376 RID: 13174
	private EffectSystemEvent _event;
}
