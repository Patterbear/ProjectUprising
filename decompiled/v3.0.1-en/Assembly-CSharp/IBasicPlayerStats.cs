using System;

// Token: 0x020008E7 RID: 2279
public interface IBasicPlayerStats
{
	// Token: 0x17000AF6 RID: 2806
	// (get) Token: 0x06004423 RID: 17443
	// (set) Token: 0x06004424 RID: 17444
	int Level { get; set; }

	// Token: 0x17000AF7 RID: 2807
	// (get) Token: 0x06004425 RID: 17445
	// (set) Token: 0x06004426 RID: 17446
	Stat Damage { get; set; }

	// Token: 0x17000AF8 RID: 2808
	// (get) Token: 0x06004427 RID: 17447
	// (set) Token: 0x06004428 RID: 17448
	Stat CritRating { get; set; }

	// Token: 0x17000AF9 RID: 2809
	// (get) Token: 0x06004429 RID: 17449
	// (set) Token: 0x0600442A RID: 17450
	Stat CritMagnitude { get; set; }

	// Token: 0x17000AFA RID: 2810
	// (get) Token: 0x0600442B RID: 17451
	// (set) Token: 0x0600442C RID: 17452
	Stat Crit { get; set; }

	// Token: 0x17000AFB RID: 2811
	// (get) Token: 0x0600442D RID: 17453
	// (set) Token: 0x0600442E RID: 17454
	Stat ControlRating { get; set; }

	// Token: 0x17000AFC RID: 2812
	// (get) Token: 0x0600442F RID: 17455
	// (set) Token: 0x06004430 RID: 17456
	Stat Control { get; set; }

	// Token: 0x17000AFD RID: 2813
	// (get) Token: 0x06004431 RID: 17457
	// (set) Token: 0x06004432 RID: 17458
	Stat DodgeRating { get; set; }

	// Token: 0x17000AFE RID: 2814
	// (get) Token: 0x06004433 RID: 17459
	// (set) Token: 0x06004434 RID: 17460
	Stat Dodge { get; set; }

	// Token: 0x17000AFF RID: 2815
	// (get) Token: 0x06004435 RID: 17461
	// (set) Token: 0x06004436 RID: 17462
	Stat DeflectionMagnitude { get; set; }

	// Token: 0x17000B00 RID: 2816
	// (get) Token: 0x06004437 RID: 17463
	// (set) Token: 0x06004438 RID: 17464
	Stat PowerRating { get; set; }

	// Token: 0x17000B01 RID: 2817
	// (get) Token: 0x06004439 RID: 17465
	// (set) Token: 0x0600443A RID: 17466
	Stat ProtectionRating { get; set; }

	// Token: 0x17000B02 RID: 2818
	// (get) Token: 0x0600443B RID: 17467
	// (set) Token: 0x0600443C RID: 17468
	Stat AttackSpeedRating { get; set; }

	// Token: 0x17000B03 RID: 2819
	// (get) Token: 0x0600443D RID: 17469
	// (set) Token: 0x0600443E RID: 17470
	Stat AttackSpeed { get; set; }

	// Token: 0x17000B04 RID: 2820
	// (get) Token: 0x0600443F RID: 17471
	// (set) Token: 0x06004440 RID: 17472
	Stat Accuracy { get; set; }

	// Token: 0x17000B05 RID: 2821
	// (get) Token: 0x06004441 RID: 17473
	// (set) Token: 0x06004442 RID: 17474
	Stat AccuracyRating { get; set; }

	// Token: 0x17000B06 RID: 2822
	// (get) Token: 0x06004443 RID: 17475
	// (set) Token: 0x06004444 RID: 17476
	Stat ArmorRating { get; set; }

	// Token: 0x17000B07 RID: 2823
	// (get) Token: 0x06004445 RID: 17477
	// (set) Token: 0x06004446 RID: 17478
	Stat DeflectionRating { get; set; }

	// Token: 0x17000B08 RID: 2824
	// (get) Token: 0x06004447 RID: 17479
	// (set) Token: 0x06004448 RID: 17480
	Stat Deflection { get; set; }

	// Token: 0x17000B09 RID: 2825
	// (get) Token: 0x06004449 RID: 17481
	// (set) Token: 0x0600444A RID: 17482
	Stat ArmorPenetrationRating { get; set; }

	// Token: 0x17000B0A RID: 2826
	// (get) Token: 0x0600444B RID: 17483
	// (set) Token: 0x0600444C RID: 17484
	Stat ArmorPenetration { get; set; }

	// Token: 0x17000B0B RID: 2827
	// (get) Token: 0x0600444D RID: 17485
	// (set) Token: 0x0600444E RID: 17486
	Stat MaxHitPoints { get; set; }

	// Token: 0x17000B0C RID: 2828
	// (get) Token: 0x0600444F RID: 17487
	// (set) Token: 0x06004450 RID: 17488
	Stat AbilityPowerRating { get; set; }

	// Token: 0x17000B0D RID: 2829
	// (get) Token: 0x06004451 RID: 17489
	// (set) Token: 0x06004452 RID: 17490
	Stat MaxEnergy { get; set; }

	// Token: 0x17000B0E RID: 2830
	// (get) Token: 0x06004453 RID: 17491
	// (set) Token: 0x06004454 RID: 17492
	Stat StartingEnergy { get; set; }

	// Token: 0x17000B0F RID: 2831
	// (get) Token: 0x06004455 RID: 17493
	// (set) Token: 0x06004456 RID: 17494
	Stat MaxMana { get; set; }

	// Token: 0x17000B10 RID: 2832
	// (get) Token: 0x06004457 RID: 17495
	// (set) Token: 0x06004458 RID: 17496
	Stat StartingMana { get; set; }

	// Token: 0x17000B11 RID: 2833
	// (get) Token: 0x06004459 RID: 17497
	// (set) Token: 0x0600445A RID: 17498
	Stat MovementSpeed { get; set; }

	// Token: 0x17000B12 RID: 2834
	// (get) Token: 0x0600445B RID: 17499
	// (set) Token: 0x0600445C RID: 17500
	Stat Resistance { get; set; }

	// Token: 0x17000B13 RID: 2835
	// (get) Token: 0x0600445D RID: 17501
	// (set) Token: 0x0600445E RID: 17502
	Stat ManaRegeneration { get; set; }

	// Token: 0x17000B14 RID: 2836
	// (get) Token: 0x0600445F RID: 17503
	// (set) Token: 0x06004460 RID: 17504
	Stat HealthRegeneration { get; set; }

	// Token: 0x17000B15 RID: 2837
	// (get) Token: 0x06004461 RID: 17505
	// (set) Token: 0x06004462 RID: 17506
	Stat Affinity { get; set; }

	// Token: 0x17000B16 RID: 2838
	// (get) Token: 0x06004463 RID: 17507
	// (set) Token: 0x06004464 RID: 17508
	Stat Range { get; set; }

	// Token: 0x17000B17 RID: 2839
	// (get) Token: 0x06004465 RID: 17509
	// (set) Token: 0x06004466 RID: 17510
	Stat Size { get; set; }

	// Token: 0x17000B18 RID: 2840
	// (get) Token: 0x06004467 RID: 17511
	// (set) Token: 0x06004468 RID: 17512
	Stat ExtraAutoAttackTargets { get; set; }

	// Token: 0x17000B19 RID: 2841
	// (get) Token: 0x06004469 RID: 17513
	// (set) Token: 0x0600446A RID: 17514
	MetaStat AbilityDamage { get; set; }

	// Token: 0x17000B1A RID: 2842
	// (get) Token: 0x0600446B RID: 17515
	// (set) Token: 0x0600446C RID: 17516
	MetaStat ElementDamage { get; set; }

	// Token: 0x17000B1B RID: 2843
	// (get) Token: 0x0600446D RID: 17517
	// (set) Token: 0x0600446E RID: 17518
	MetaStat ElementDamageRating { get; set; }

	// Token: 0x17000B1C RID: 2844
	// (get) Token: 0x0600446F RID: 17519
	// (set) Token: 0x06004470 RID: 17520
	MetaStat ElementProtection { get; set; }

	// Token: 0x17000B1D RID: 2845
	// (get) Token: 0x06004471 RID: 17521
	// (set) Token: 0x06004472 RID: 17522
	MetaStat ElementProtectionRating { get; set; }

	// Token: 0x17000B1E RID: 2846
	// (get) Token: 0x06004473 RID: 17523
	// (set) Token: 0x06004474 RID: 17524
	MetaStat ElementVsFireDamage { get; set; }

	// Token: 0x17000B1F RID: 2847
	// (get) Token: 0x06004475 RID: 17525
	// (set) Token: 0x06004476 RID: 17526
	MetaStat ElementVsIceDamage { get; set; }

	// Token: 0x17000B20 RID: 2848
	// (get) Token: 0x06004477 RID: 17527
	// (set) Token: 0x06004478 RID: 17528
	MetaStat ElementVsNatureDamage { get; set; }

	// Token: 0x17000B21 RID: 2849
	// (get) Token: 0x06004479 RID: 17529
	// (set) Token: 0x0600447A RID: 17530
	MetaStat ElementVsArcaneDamage { get; set; }

	// Token: 0x17000B22 RID: 2850
	// (get) Token: 0x0600447B RID: 17531
	// (set) Token: 0x0600447C RID: 17532
	MetaStat ElementVsVoidDamage { get; set; }

	// Token: 0x17000B23 RID: 2851
	// (get) Token: 0x0600447D RID: 17533
	// (set) Token: 0x0600447E RID: 17534
	StatModifier VitalityRating { get; set; }

	// Token: 0x17000B24 RID: 2852
	// (get) Token: 0x0600447F RID: 17535
	// (set) Token: 0x06004480 RID: 17536
	StatModifier BonusArmorRating { get; set; }

	// Token: 0x17000B25 RID: 2853
	// (get) Token: 0x06004481 RID: 17537
	// (set) Token: 0x06004482 RID: 17538
	StatModifier BonusMovementSpeed { get; set; }

	// Token: 0x17000B26 RID: 2854
	// (get) Token: 0x06004483 RID: 17539
	// (set) Token: 0x06004484 RID: 17540
	StatModifier RecoveryRating { get; set; }

	// Token: 0x17000B27 RID: 2855
	// (get) Token: 0x06004485 RID: 17541
	// (set) Token: 0x06004486 RID: 17542
	eDamageType ElementalType { get; set; }

	// Token: 0x06004487 RID: 17543
	void AddModifier(StatModifier modifier);

	// Token: 0x06004488 RID: 17544
	Stat GetStat(eStatType stat);

	// Token: 0x06004489 RID: 17545
	MetaStat GetMetaStat(eStatType stat);
}
