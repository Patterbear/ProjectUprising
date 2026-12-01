using System;
using UnityEngine;

// Token: 0x02000507 RID: 1287
public class EffectPull : EffectDisplace
{
	// Token: 0x06002A61 RID: 10849 RVA: 0x000FA8A0 File Offset: 0x000F8AA0
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectPullModel effectPullModel = model as EffectPullModel;
		this._useTimeOverride = effectPullModel.pullTimeOverride;
		this._offsetVector = effectPullModel.pullOffset;
		this._endAtDestination = effectPullModel.endPullAtDestination;
		this._ignoreImmunity = effectPullModel.ignorePullImmunity;
		this._displaceSpeed = effectPullModel.pullSpeed;
	}

	// Token: 0x06002A62 RID: 10850 RVA: 0x000FA8FC File Offset: 0x000F8AFC
	protected override Vector3 GetStartPosition()
	{
		return base.Target.transform.position;
	}

	// Token: 0x06002A63 RID: 10851 RVA: 0x000FA910 File Offset: 0x000F8B10
	protected override Vector3 GetTargetPosition(float speed, float duration)
	{
		return base.Context.OriginPosition;
	}

	// Token: 0x06002A64 RID: 10852 RVA: 0x000FA920 File Offset: 0x000F8B20
	protected override bool HasImmunity()
	{
		CharacterComponent component = base.Target.GetComponent<CharacterComponent>();
		ConditionComponent component2 = base.Target.GetComponent<ConditionComponent>();
		if (component != null && component2 != null && component.Model.pullImmunity)
		{
			component2.ShowPullImmunityText();
			return true;
		}
		return false;
	}
}
