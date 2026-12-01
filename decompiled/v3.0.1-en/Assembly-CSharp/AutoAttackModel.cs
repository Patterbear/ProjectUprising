using System;
using UnityEngine;

// Token: 0x0200027E RID: 638
[Serializable]
public class AutoAttackModel : ScriptableObject
{
	// Token: 0x170002F3 RID: 755
	// (get) Token: 0x0600148F RID: 5263 RVA: 0x00097688 File Offset: 0x00095888
	[HideInInspector]
	public AnimationClip maleAttackAnimationClip
	{
		get
		{
			return this.maleAttackAnimation.Value as AnimationClip;
		}
	}

	// Token: 0x170002F4 RID: 756
	// (get) Token: 0x06001490 RID: 5264 RVA: 0x0009769C File Offset: 0x0009589C
	[HideInInspector]
	public AnimationClip femaleAttackAnimationClip
	{
		get
		{
			return this.femaleAttackAnimation.Value as AnimationClip;
		}
	}

	// Token: 0x06001491 RID: 5265 RVA: 0x000976B0 File Offset: 0x000958B0
	public void Preload()
	{
		if (this.startAttackEffectModel != null)
		{
			this.startAttackEffectModel.Preload();
		}
		if (this.attackEffectModel != null)
		{
			this.attackEffectModel.Preload();
		}
		if (this.startChargeEffectModel != null)
		{
			this.startChargeEffectModel.Preload();
		}
		if (this.chargeEffectModel != null)
		{
			this.chargeEffectModel.Preload();
		}
		if (!string.IsNullOrEmpty(this.maleAttackAnimation.fileName))
		{
			AnimationClip animationClip = this.maleAttackAnimation.Value as AnimationClip;
		}
		if (!string.IsNullOrEmpty(this.femaleAttackAnimation.fileName))
		{
			AnimationClip animationClip2 = this.femaleAttackAnimation.Value as AnimationClip;
		}
	}

	// Token: 0x0400115E RID: 4446
	public bool isExpanded = true;

	// Token: 0x0400115F RID: 4447
	public EffectModel startAttackEffectModel;

	// Token: 0x04001160 RID: 4448
	public EffectModel attackEffectModel;

	// Token: 0x04001161 RID: 4449
	public float attackAnimationVariety;

	// Token: 0x04001162 RID: 4450
	public ResourcesReference maleAttackAnimation;

	// Token: 0x04001163 RID: 4451
	public ResourcesReference femaleAttackAnimation;

	// Token: 0x04001164 RID: 4452
	public int maxVictims = 3;

	// Token: 0x04001165 RID: 4453
	public bool canCharge;

	// Token: 0x04001166 RID: 4454
	public bool fireAtMaxTime = true;

	// Token: 0x04001167 RID: 4455
	public float maxChargeTime = 2f;

	// Token: 0x04001168 RID: 4456
	public EffectModel startChargeEffectModel;

	// Token: 0x04001169 RID: 4457
	public EffectModel chargeEffectModel;
}
