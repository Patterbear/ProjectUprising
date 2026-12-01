using System;
using UnityEngine;

// Token: 0x02000515 RID: 1301
public class EffectWait : Effect
{
	// Token: 0x06002AC9 RID: 10953 RVA: 0x000FC610 File Offset: 0x000FA810
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectWaitModel effectWaitModel = model as EffectWaitModel;
		if (effectWaitModel.isRandomDuration)
		{
			base.Duration = UnityEngine.Random.Range(0f, model.Duration);
		}
	}

	// Token: 0x06002ACA RID: 10954 RVA: 0x000FC650 File Offset: 0x000FA850
	protected override void Reset()
	{
		base.Reset();
	}

	// Token: 0x06002ACB RID: 10955 RVA: 0x000FC658 File Offset: 0x000FA858
	protected override void ApplyToTarget(GameObject target)
	{
		Debug.LogWarning("EffectWait should be used with a duration, not as an instant effect. Owner is = " + base.Owner.name);
	}

	// Token: 0x06002ACC RID: 10956 RVA: 0x000FC674 File Offset: 0x000FA874
	protected override void ApplyAtPosition(Vector3 targetPosition)
	{
		Debug.LogWarning("EffectWait should be used with a duration, not as an instant effect. Owner is = " + base.Owner.name);
	}
}
