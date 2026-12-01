using System;
using UnityEngine;

// Token: 0x020001F5 RID: 501
public class AnimationEventListener : MonoBehaviour
{
	// Token: 0x06001131 RID: 4401 RVA: 0x00087B40 File Offset: 0x00085D40
	public void OnHitEvent()
	{
		this.SendEvent(eAnimationEvent.Hit);
	}

	// Token: 0x06001132 RID: 4402 RVA: 0x00087B4C File Offset: 0x00085D4C
	public void hit_e()
	{
		this.OnHitEvent();
	}

	// Token: 0x06001133 RID: 4403 RVA: 0x00087B54 File Offset: 0x00085D54
	public void OnLeaveGroundEvent()
	{
		this.SendEvent(eAnimationEvent.LeaveGround);
	}

	// Token: 0x06001134 RID: 4404 RVA: 0x00087B60 File Offset: 0x00085D60
	public void leaveground_e()
	{
		this.OnLeaveGroundEvent();
	}

	// Token: 0x06001135 RID: 4405 RVA: 0x00087B68 File Offset: 0x00085D68
	public void OnHitGroundEvent()
	{
		this.SendEvent(eAnimationEvent.HitGround);
	}

	// Token: 0x06001136 RID: 4406 RVA: 0x00087B74 File Offset: 0x00085D74
	public void hitground_e()
	{
		this.OnHitGroundEvent();
	}

	// Token: 0x06001137 RID: 4407 RVA: 0x00087B7C File Offset: 0x00085D7C
	public void OnVFXEvent()
	{
		this.SendEvent(eAnimationEvent.VFX);
	}

	// Token: 0x06001138 RID: 4408 RVA: 0x00087B88 File Offset: 0x00085D88
	public void vfx_e()
	{
		this.OnVFXEvent();
	}

	// Token: 0x06001139 RID: 4409 RVA: 0x00087B90 File Offset: 0x00085D90
	public void OnSoundEvent()
	{
		this.SendEvent(eAnimationEvent.Sound);
	}

	// Token: 0x0600113A RID: 4410 RVA: 0x00087B9C File Offset: 0x00085D9C
	public void sound_e()
	{
		this.OnSoundEvent();
	}

	// Token: 0x0600113B RID: 4411 RVA: 0x00087BA4 File Offset: 0x00085DA4
	public void OnFootstepEvent()
	{
		this.SendEvent(eAnimationEvent.Footstep);
	}

	// Token: 0x0600113C RID: 4412 RVA: 0x00087BB0 File Offset: 0x00085DB0
	public void footstep_e()
	{
		this.OnFootstepEvent();
	}

	// Token: 0x0600113D RID: 4413 RVA: 0x00087BB8 File Offset: 0x00085DB8
	public void OnSpecialEvent()
	{
		this.SendEvent(eAnimationEvent.Special);
	}

	// Token: 0x0600113E RID: 4414 RVA: 0x00087BC4 File Offset: 0x00085DC4
	public void special_e()
	{
		this.OnSpecialEvent();
	}

	// Token: 0x0600113F RID: 4415 RVA: 0x00087BCC File Offset: 0x00085DCC
	public void OnAnimationEffectEvent(int index)
	{
		if (this.animationController != null)
		{
			this.animationController.FireEffectEvent(index);
		}
	}

	// Token: 0x06001140 RID: 4416 RVA: 0x00087BEC File Offset: 0x00085DEC
	public void animationeffect_e(int index)
	{
		this.OnAnimationEffectEvent(index);
	}

	// Token: 0x06001141 RID: 4417 RVA: 0x00087BF8 File Offset: 0x00085DF8
	public void OnAnimationEvent(int index)
	{
		if (Enum.IsDefined(typeof(eAnimationEvent), index))
		{
			this.SendEvent((eAnimationEvent)index);
		}
		else
		{
			DebugSystem.LogWarning("Animation on {0} has OnAnimationEvent() with index of {1} undefined in eAnimationEvent", new object[]
			{
				base.gameObject.name,
				index.ToString()
			});
		}
	}

	// Token: 0x06001142 RID: 4418 RVA: 0x00087C54 File Offset: 0x00085E54
	private void SendEvent(eAnimationEvent evt)
	{
		if (this.animationController != null)
		{
			this.animationController.SendAnimationEvent(evt);
		}
	}

	// Token: 0x04000DA2 RID: 3490
	public AnimationController animationController;
}
