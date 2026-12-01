using System;

// Token: 0x02000201 RID: 513
public class NPCAnimationSwapSystem : AnimationSwapSystem
{
	// Token: 0x060011DC RID: 4572 RVA: 0x0008AC6C File Offset: 0x00088E6C
	protected override bool CheckAnimatorController()
	{
		return true;
	}

	// Token: 0x060011DD RID: 4573 RVA: 0x0008AC70 File Offset: 0x00088E70
	protected override eGender GetCharacterGender()
	{
		return eGender.Male;
	}

	// Token: 0x060011DE RID: 4574 RVA: 0x0008AC74 File Offset: 0x00088E74
	protected override void SerializeAnimatorProperties()
	{
		if (this._playerAnimator == null)
		{
			return;
		}
		if (!this._playerAnimator.isActiveAndEnabled)
		{
			return;
		}
		if (!this._playerAnimator.gameObject.activeSelf)
		{
			return;
		}
		if (!AnimationController.IsAnimationPlaying(this._playerAnimator, 0))
		{
			return;
		}
		base.SerializeAnimatorProperties();
	}

	// Token: 0x060011DF RID: 4575 RVA: 0x0008ACD4 File Offset: 0x00088ED4
	protected override void RestoreAnimatorProperties()
	{
		base.RestoreAnimatorProperties();
	}
}
