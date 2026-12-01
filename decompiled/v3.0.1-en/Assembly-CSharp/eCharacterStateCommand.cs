using System;

// Token: 0x0200023E RID: 574
public enum eCharacterStateCommand
{
	// Token: 0x04000FDB RID: 4059
	Idle,
	// Token: 0x04000FDC RID: 4060
	Locomotion,
	// Token: 0x04000FDD RID: 4061
	Attack,
	// Token: 0x04000FDE RID: 4062
	Death,
	// Token: 0x04000FDF RID: 4063
	PreparingToCast,
	// Token: 0x04000FE0 RID: 4064
	Casting,
	// Token: 0x04000FE1 RID: 4065
	ChargeAttack,
	// Token: 0x04000FE2 RID: 4066
	Transform = 8,
	// Token: 0x04000FE3 RID: 4067
	IdleCustomize,
	// Token: 0x04000FE4 RID: 4068
	Interrupt,
	// Token: 0x04000FE5 RID: 4069
	Interact,
	// Token: 0x04000FE6 RID: 4070
	SpecialAnimation = 14,
	// Token: 0x04000FE7 RID: 4071
	Dialogue,
	// Token: 0x04000FE8 RID: 4072
	DodgeRight,
	// Token: 0x04000FE9 RID: 4073
	DodgeLeft,
	// Token: 0x04000FEA RID: 4074
	DodgeForward,
	// Token: 0x04000FEB RID: 4075
	DodgeBack
}
