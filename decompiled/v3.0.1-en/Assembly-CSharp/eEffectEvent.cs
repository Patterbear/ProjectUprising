using System;

// Token: 0x020004E3 RID: 1251
[Flags]
public enum eEffectEvent
{
	// Token: 0x040032D3 RID: 13011
	AbilityPreparingStart = 1,
	// Token: 0x040032D4 RID: 13012
	AbilityPreparingCancel = 2,
	// Token: 0x040032D5 RID: 13013
	AbilityCastingStart = 4,
	// Token: 0x040032D6 RID: 13014
	AbilityHitEvent = 8,
	// Token: 0x040032D7 RID: 13015
	AutoAttackStart = 16,
	// Token: 0x040032D8 RID: 13016
	AutoAttackHit = 32,
	// Token: 0x040032D9 RID: 13017
	AutoAttackCancel = 64,
	// Token: 0x040032DA RID: 13018
	ChargeAttackStart = 128,
	// Token: 0x040032DB RID: 13019
	ChargeAttackHit = 256,
	// Token: 0x040032DC RID: 13020
	ChargeAttackCancel = 512,
	// Token: 0x040032DD RID: 13021
	AbilityInterrupt = 1024,
	// Token: 0x040032DE RID: 13022
	AbilityEnd = 2048,
	// Token: 0x040032DF RID: 13023
	AutoAttackChanged = 4096,
	// Token: 0x040032E0 RID: 13024
	EndPassives = 8192,
	// Token: 0x040032E1 RID: 13025
	AnimEvent = 16384,
	// Token: 0x040032E2 RID: 13026
	EnterCombat = 32768,
	// Token: 0x040032E3 RID: 13027
	LeaveCombat = 65536,
	// Token: 0x040032E4 RID: 13028
	StartedMoving = 131072,
	// Token: 0x040032E5 RID: 13029
	StoppedMoving = 262144,
	// Token: 0x040032E6 RID: 13030
	TakeDamage = 524288
}
