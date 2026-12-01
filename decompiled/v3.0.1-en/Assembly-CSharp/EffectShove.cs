using System;
using UnityEngine;

// Token: 0x0200050E RID: 1294
public class EffectShove : EffectDisplace
{
	// Token: 0x06002A9A RID: 10906 RVA: 0x000FB724 File Offset: 0x000F9924
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectShoveModel effectShoveModel = model as EffectShoveModel;
		this._useTimeOverride = false;
		this._offsetVector = effectShoveModel.shoveOffset;
		this._endAtDestination = effectShoveModel.endShoveAtDestination;
		this._ignoreImmunity = effectShoveModel.ignoreShoveImmunity;
		this._displaceSpeed = effectShoveModel.shoveSpeed;
	}

	// Token: 0x06002A9B RID: 10907 RVA: 0x000FB778 File Offset: 0x000F9978
	protected override Vector3 GetStartPosition()
	{
		return base.Target.transform.position;
	}

	// Token: 0x06002A9C RID: 10908 RVA: 0x000FB78C File Offset: 0x000F998C
	protected override Vector3 GetTargetPosition(float speed, float duration)
	{
		Vector3 a = (base.Target.transform.position - base.Context.SourcePosition).normalized * speed;
		return this.GetStartPosition() + a * duration;
	}

	// Token: 0x06002A9D RID: 10909 RVA: 0x000FB7DC File Offset: 0x000F99DC
	protected override bool HasImmunity()
	{
		CharacterComponent component = base.Target.GetComponent<CharacterComponent>();
		ConditionComponent component2 = base.Target.GetComponent<ConditionComponent>();
		if (component != null && component2 != null && component.Model.shoveImmunity)
		{
			component2.ShowShoveImmunityText();
			return true;
		}
		return false;
	}
}
