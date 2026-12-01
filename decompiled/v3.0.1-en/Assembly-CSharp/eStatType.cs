using System;

// Token: 0x0200090E RID: 2318
public enum eStatType
{
	// Token: 0x04004B2C RID: 19244
	MaxHitPoints,
	// Token: 0x04004B2D RID: 19245
	HealthRegeneration,
	// Token: 0x04004B2E RID: 19246
	ArmorRating,
	// Token: 0x04004B2F RID: 19247
	ResistanceRating,
	// Token: 0x04004B30 RID: 19248
	DeflectionRating,
	// Token: 0x04004B31 RID: 19249
	Range,
	// Token: 0x04004B32 RID: 19250
	Damage = 8,
	// Token: 0x04004B33 RID: 19251
	AttackSpeedRating,
	// Token: 0x04004B34 RID: 19252
	CritRating,
	// Token: 0x04004B35 RID: 19253
	CritMagnitude,
	// Token: 0x04004B36 RID: 19254
	ArmorPenetration,
	// Token: 0x04004B37 RID: 19255
	MaxMana,
	// Token: 0x04004B38 RID: 19256
	MovementSpeed = 15,
	// Token: 0x04004B39 RID: 19257
	RecoveryRating,
	// Token: 0x04004B3A RID: 19258
	ExtraAutoAttackTargets = 20,
	// Token: 0x04004B3B RID: 19259
	MinHealth,
	// Token: 0x04004B3C RID: 19260
	MaxTempHitPoints,
	// Token: 0x04004B3D RID: 19261
	DamageReduction,
	// Token: 0x04004B3E RID: 19262
	MaxEnergy,
	// Token: 0x04004B3F RID: 19263
	ProtectionRating,
	// Token: 0x04004B40 RID: 19264
	BonusMovementSpeed = 31,
	// Token: 0x04004B41 RID: 19265
	Control,
	// Token: 0x04004B42 RID: 19266
	Affinity = 34,
	// Token: 0x04004B43 RID: 19267
	Resistance,
	// Token: 0x04004B44 RID: 19268
	PowerRating,
	// Token: 0x04004B45 RID: 19269
	ArmorPenetrationRating,
	// Token: 0x04004B46 RID: 19270
	AttackSpeed,
	// Token: 0x04004B47 RID: 19271
	Size,
	// Token: 0x04004B48 RID: 19272
	VitalityRating,
	// Token: 0x04004B49 RID: 19273
	ElementDamage,
	// Token: 0x04004B4A RID: 19274
	ElementProtection,
	// Token: 0x04004B4B RID: 19275
	AbilityDamage,
	// Token: 0x04004B4C RID: 19276
	SpiritAbilityPowerTypeBonus = 45,
	// Token: 0x04004B4D RID: 19277
	SpiritVitalityTypeBonus,
	// Token: 0x04004B4E RID: 19278
	SpiritRecoveryTypeBonus,
	// Token: 0x04004B4F RID: 19279
	SpiritAbilityPowerElementBonus,
	// Token: 0x04004B50 RID: 19280
	SpiritVitalityElementBonus,
	// Token: 0x04004B51 RID: 19281
	SpiritRecoveryElementBonus,
	// Token: 0x04004B52 RID: 19282
	UltimateEnergyRefund,
	// Token: 0x04004B53 RID: 19283
	AbilityPowerRating,
	// Token: 0x04004B54 RID: 19284
	HPFromHealthOrbs,
	// Token: 0x04004B55 RID: 19285
	BonusArmorRating,
	// Token: 0x04004B56 RID: 19286
	ManaRegeneration,
	// Token: 0x04004B57 RID: 19287
	ElementVsFireDamage,
	// Token: 0x04004B58 RID: 19288
	ElementVsIceDamage,
	// Token: 0x04004B59 RID: 19289
	ElementVsNatureDamage,
	// Token: 0x04004B5A RID: 19290
	ElementVsArcaneDamage,
	// Token: 0x04004B5B RID: 19291
	ElementVsVoidDamage,
	// Token: 0x04004B5C RID: 19292
	DeflectionMagnitude,
	// Token: 0x04004B5D RID: 19293
	StrongOnPowerUpXPMissions,
	// Token: 0x04004B5E RID: 19294
	StrongOnPowerUpMaterialMissions,
	// Token: 0x04004B5F RID: 19295
	StrongOnEvoMaterialMissions,
	// Token: 0x04004B60 RID: 19296
	StrongOnSpiritFinderMissions,
	// Token: 0x04004B61 RID: 19297
	StrongOnGearFinderMissions,
	// Token: 0x04004B62 RID: 19298
	StrongOnGoldFinderMissions,
	// Token: 0x04004B63 RID: 19299
	StrongOnConsumableFinderMissions,
	// Token: 0x04004B64 RID: 19300
	StrongOnShardFinderMissions,
	// Token: 0x04004B65 RID: 19301
	LuckyMissions,
	// Token: 0x04004B66 RID: 19302
	StrongOnCartelMissions,
	// Token: 0x04004B67 RID: 19303
	StrongOnBattleRunMissions,
	// Token: 0x04004B68 RID: 19304
	StrongOnResistanceMissions,
	// Token: 0x04004B69 RID: 19305
	StrongOnFactionMissions,
	// Token: 0x04004B6A RID: 19306
	LeadershipForSpiritType,
	// Token: 0x04004B6B RID: 19307
	LeadershipForBackground,
	// Token: 0x04004B6C RID: 19308
	StrongOnShipPartFinder,
	// Token: 0x04004B6D RID: 19309
	RotationSpeedMultipler,
	// Token: 0x04004B6E RID: 19310
	CooldownReduction,
	// Token: 0x04004B6F RID: 19311
	Dodge = 81,
	// Token: 0x04004B70 RID: 19312
	DodgeRating,
	// Token: 0x04004B71 RID: 19313
	Accuracy,
	// Token: 0x04004B72 RID: 19314
	AccuracyRating,
	// Token: 0x04004B73 RID: 19315
	ControlRating,
	// Token: 0x04004B74 RID: 19316
	Crit = 87,
	// Token: 0x04004B75 RID: 19317
	Deflection,
	// Token: 0x04004B76 RID: 19318
	StartingEnergy,
	// Token: 0x04004B77 RID: 19319
	StartingMana,
	// Token: 0x04004B78 RID: 19320
	ElementDamageRating = 93,
	// Token: 0x04004B79 RID: 19321
	ElementProtectionRating
}
