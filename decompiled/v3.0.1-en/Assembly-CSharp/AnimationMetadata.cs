using System;

// Token: 0x020001F6 RID: 502
[Serializable]
public class AnimationMetadata
{
	// Token: 0x06001144 RID: 4420 RVA: 0x00087D38 File Offset: 0x00085F38
	public float GetEventTime(eAnimationEvent eventType)
	{
		switch (eventType)
		{
		case eAnimationEvent.Footstep:
			return this.footstepTime;
		default:
			switch (eventType)
			{
			case eAnimationEvent.VFX:
				return this.vfxTime;
			case eAnimationEvent.Sound:
				return this.soundTime;
			default:
				switch (eventType)
				{
				case eAnimationEvent.InterruptCombo:
					return this.interruptComboTime;
				case eAnimationEvent.InterruptMove:
					return this.interruptMoveTime;
				default:
					if (eventType == eAnimationEvent.LeaveGround)
					{
						return this.leaveGroundTime;
					}
					if (eventType == eAnimationEvent.HitGround)
					{
						return this.hitGroundTime;
					}
					if (eventType == eAnimationEvent.ShowComm)
					{
						return this.showCommTime;
					}
					if (eventType == eAnimationEvent.HideComm)
					{
						return this.hideCommTime;
					}
					if (eventType != eAnimationEvent.Hit)
					{
						return -1f;
					}
					return this.hitTime;
				case eAnimationEvent.ResetCombo:
					return this.resetComboTime;
				}
				break;
			case eAnimationEvent.ShowWeapon:
				return this.weaponShow;
			case eAnimationEvent.HideWeapon:
				return this.weaponHide;
			}
			break;
		case eAnimationEvent.Special:
			return this.specialTime;
		case eAnimationEvent.WeaponSpecialOn:
			return this.weaponSpecialOnTime;
		case eAnimationEvent.WeaponSpecialOff:
			return this.weaponSpecialOffTime;
		}
	}

	// Token: 0x04000DA3 RID: 3491
	public string name;

	// Token: 0x04000DA4 RID: 3492
	public float length;

	// Token: 0x04000DA5 RID: 3493
	public float hitTime = -1f;

	// Token: 0x04000DA6 RID: 3494
	public float leaveGroundTime = -1f;

	// Token: 0x04000DA7 RID: 3495
	public float hitGroundTime = -1f;

	// Token: 0x04000DA8 RID: 3496
	public float interruptComboTime = -1f;

	// Token: 0x04000DA9 RID: 3497
	public float resetComboTime = -1f;

	// Token: 0x04000DAA RID: 3498
	public float interruptMoveTime = -1f;

	// Token: 0x04000DAB RID: 3499
	public float vfxTime = -1f;

	// Token: 0x04000DAC RID: 3500
	public float soundTime = -1f;

	// Token: 0x04000DAD RID: 3501
	public float footstepTime = -1f;

	// Token: 0x04000DAE RID: 3502
	public float specialTime = -1f;

	// Token: 0x04000DAF RID: 3503
	public float showCommTime = -1f;

	// Token: 0x04000DB0 RID: 3504
	public float hideCommTime = -1f;

	// Token: 0x04000DB1 RID: 3505
	public float weaponSpecialOnTime = -1f;

	// Token: 0x04000DB2 RID: 3506
	public float weaponSpecialOffTime = -1f;

	// Token: 0x04000DB3 RID: 3507
	public float weaponShow = -1f;

	// Token: 0x04000DB4 RID: 3508
	public float weaponHide = -1f;
}
