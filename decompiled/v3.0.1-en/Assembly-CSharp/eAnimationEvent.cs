using System;

// Token: 0x0200023B RID: 571
public enum eAnimationEvent
{
	// Token: 0x04000F6C RID: 3948
	None = -1,
	// Token: 0x04000F6D RID: 3949
	Footstep = 1,
	// Token: 0x04000F6E RID: 3950
	Special = 5,
	// Token: 0x04000F6F RID: 3951
	WeaponSpecialOn,
	// Token: 0x04000F70 RID: 3952
	WeaponSpecialOff,
	// Token: 0x04000F71 RID: 3953
	VFX = 25,
	// Token: 0x04000F72 RID: 3954
	Sound,
	// Token: 0x04000F73 RID: 3955
	ShowWeapon = 30,
	// Token: 0x04000F74 RID: 3956
	HideWeapon,
	// Token: 0x04000F75 RID: 3957
	Hit = 51,
	// Token: 0x04000F76 RID: 3958
	InterruptCombo = 55,
	// Token: 0x04000F77 RID: 3959
	InterruptMove,
	// Token: 0x04000F78 RID: 3960
	ResetCombo = 60,
	// Token: 0x04000F79 RID: 3961
	LeaveGround = 70,
	// Token: 0x04000F7A RID: 3962
	HitGround,
	// Token: 0x04000F7B RID: 3963
	ShowComm = 101,
	// Token: 0x04000F7C RID: 3964
	HideComm
}
