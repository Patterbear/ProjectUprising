using System;
using UnityEngine;

// Token: 0x02000272 RID: 626
[Serializable]
public class StatPackageModel : BaseDataModel
{
	// Token: 0x0600144D RID: 5197 RVA: 0x00095B50 File Offset: 0x00093D50
	public override string GetName()
	{
		return this.packageName;
	}

	// Token: 0x0600144E RID: 5198 RVA: 0x00095B58 File Offset: 0x00093D58
	public override void SetName(string newName)
	{
		if (this.packageName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.packageName = newName;
	}

	// Token: 0x0600144F RID: 5199 RVA: 0x00095B78 File Offset: 0x00093D78
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06001450 RID: 5200 RVA: 0x00095B80 File Offset: 0x00093D80
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x06001451 RID: 5201 RVA: 0x00095B9C File Offset: 0x00093D9C
	public override OrderedHashtable GetServerData()
	{
		OrderedHashtable serverData = base.GetServerData();
		Debug.LogWarning("SERVER DATA: " + serverData);
		return serverData;
	}

	// Token: 0x040010E7 RID: 4327
	public static string[] AllowedVariables = new string[]
	{
		"Level",
		"DungeonScalar",
		"DungeonScalarMetapower",
		"DungeonScalarDamage",
		"DungeonScalarHealth"
	};

	// Token: 0x040010E8 RID: 4328
	[ServerData]
	public string packageName = "New Package";

	// Token: 0x040010E9 RID: 4329
	public int id;

	// Token: 0x040010EA RID: 4330
	[ServerData]
	[Parameter("Damage", "Offensive Stats")]
	public GenericFormulaValueModel damageFormula;

	// Token: 0x040010EB RID: 4331
	[Parameter("Crit Rating", "Offensive Stats")]
	[ServerData]
	public GenericFormulaValueModel critRatingFormula;

	// Token: 0x040010EC RID: 4332
	[ServerData]
	[Parameter("Crit Magnitude", "Offensive Stats")]
	public GenericFormulaValueModel critMagnitudeFormula;

	// Token: 0x040010ED RID: 4333
	[ServerData]
	[Parameter("Crit", "Offensive Stats")]
	public GenericFormulaValueModel critFormula;

	// Token: 0x040010EE RID: 4334
	[ServerData]
	[Parameter("Attack Speed Rating", "Offensive Stats")]
	public GenericFormulaValueModel attackSpeedRatingFormula;

	// Token: 0x040010EF RID: 4335
	[ServerData]
	[Parameter("Base Attack Speed", "Offensive Stats")]
	public float attackSpeed = 1f;

	// Token: 0x040010F0 RID: 4336
	[Parameter("Attack Speed Variation Per Character", "Offensive Stats")]
	[ServerData]
	public float attackSpeedVariation;

	// Token: 0x040010F1 RID: 4337
	[Parameter("Armor Penetration Rating", "Offensive Stats")]
	[ServerData]
	public GenericFormulaValueModel armorPenetrationRatingFormula;

	// Token: 0x040010F2 RID: 4338
	[Parameter("Armor Penetration", "Offensive Stats")]
	[ServerData]
	public GenericFormulaValueModel armorPenetrationFormula;

	// Token: 0x040010F3 RID: 4339
	[Parameter("Power Rating", "Offensive Stats")]
	[ServerData]
	public GenericFormulaValueModel powerRatingFormula;

	// Token: 0x040010F4 RID: 4340
	[Parameter("Accuracy Rating", "Offensive Stats")]
	[ServerData]
	public GenericFormulaValueModel accuracyRatingFormula;

	// Token: 0x040010F5 RID: 4341
	[Parameter("Accuracy", "Offensive Stats")]
	[ServerData]
	public GenericFormulaValueModel accuracyFormula;

	// Token: 0x040010F6 RID: 4342
	[Parameter("Max Health", "Defensive Stats")]
	[ServerData]
	public GenericFormulaValueModel maxHitPointsFormula;

	// Token: 0x040010F7 RID: 4343
	[ServerData]
	[Parameter("Armor Rating", "Defensive Stats")]
	public GenericFormulaValueModel armorRatingFormula;

	// Token: 0x040010F8 RID: 4344
	[ServerData]
	[Parameter("Deflection", "Defensive Stats")]
	public GenericFormulaValueModel deflectionFormula;

	// Token: 0x040010F9 RID: 4345
	[Parameter("Deflection Rating", "Defensive Stats")]
	[ServerData]
	public GenericFormulaValueModel deflectionRatingFormula;

	// Token: 0x040010FA RID: 4346
	[Parameter("Protection Rating", "Defensive Stats")]
	[ServerData]
	public GenericFormulaValueModel protectionRatingFormula;

	// Token: 0x040010FB RID: 4347
	[Parameter("Dodge Rating", "Defensive Stats")]
	[ServerData]
	public GenericFormulaValueModel dodgeRatingFormula;

	// Token: 0x040010FC RID: 4348
	[ServerData]
	[Parameter("Dodge", "Defensive Stats")]
	public GenericFormulaValueModel dodgeFormula;

	// Token: 0x040010FD RID: 4349
	[ServerData]
	[Parameter("Bonus Movement Speed", "Utility Stats")]
	public GenericFormulaValueModel bonusMovementSpeedFormula;

	// Token: 0x040010FE RID: 4350
	[Parameter("Control Rating", "Utility Stats")]
	[ServerData]
	public GenericFormulaValueModel controlRatingFormula;

	// Token: 0x040010FF RID: 4351
	[Parameter("Control", "Utility Stats")]
	[ServerData]
	public GenericFormulaValueModel controlFormula;

	// Token: 0x04001100 RID: 4352
	[ServerData]
	[Parameter("Resistance Rating", "Utility Stats")]
	public GenericFormulaValueModel resistanceRatingFormula;

	// Token: 0x04001101 RID: 4353
	[Parameter("Resistance", "Utility Stats")]
	[ServerData]
	public GenericFormulaValueModel resistanceFormula;

	// Token: 0x04001102 RID: 4354
	[Parameter("Recovery Rating", "Utility Stats")]
	[ServerData]
	public int recoveryRating;

	// Token: 0x04001103 RID: 4355
	[Parameter("Max Energy", "Utility Stats")]
	[ServerData]
	public int maxEnergy;

	// Token: 0x04001104 RID: 4356
	[ServerData]
	[Parameter("Starting Energy", "Utility Stats")]
	public int startingEnergy;

	// Token: 0x04001105 RID: 4357
	[Parameter("Max Mana", "Utility Stats")]
	[ServerData]
	public int maxMana;

	// Token: 0x04001106 RID: 4358
	[ServerData]
	[Parameter("Starting Mana", "Utility Stats")]
	public int startingMana;

	// Token: 0x04001107 RID: 4359
	[ServerData]
	[Parameter("Mana Regeneration", "Utility Stats")]
	public float manaRegen;

	// Token: 0x04001108 RID: 4360
	[ServerData]
	[Parameter("Health Regeneration", "Utility Stats")]
	public GenericFormulaValueModel healthRegenFormula;

	// Token: 0x04001109 RID: 4361
	[ServerData]
	[Parameter("Monster Type", "Loot")]
	public eMonsterType monsterType;

	// Token: 0x0400110A RID: 4362
	[Parameter("HP Reward Chance", "Loot")]
	[ServerData]
	public float hpRewardChance;

	// Token: 0x0400110B RID: 4363
	[ServerData]
	[Parameter("Mana Reward Chance", "Loot")]
	public float manaRewardChance;

	// Token: 0x0400110C RID: 4364
	[Parameter("XP Reward Radius", "Loot")]
	[ServerData]
	public float xpRewardRadius;

	// Token: 0x0400110D RID: 4365
	[Parameter("Drops Loot From Children", "Loot")]
	[ServerData]
	public bool onlyDropsLootFromChildren;

	// Token: 0x0400110E RID: 4366
	[ServerData]
	[Parameter("Speed", "Movement")]
	public float speed;

	// Token: 0x0400110F RID: 4367
	[ServerData]
	[Parameter("Angular Speed Multipler", "Movement")]
	public float angularSpeedMultipler = 1f;

	// Token: 0x04001110 RID: 4368
	[Parameter("Speed Variation Per Character", "Movement")]
	[ServerData]
	public float speedVariation;

	// Token: 0x04001111 RID: 4369
	[Parameter("Overworld Speed", "Movement")]
	[ServerData]
	public float overworldSpeed;

	// Token: 0x04001112 RID: 4370
	[Parameter("RVO Radius", "Movement")]
	[ServerData]
	public float rvoRadius;

	// Token: 0x04001113 RID: 4371
	[Parameter("Height Offset", "Movement")]
	[ServerData]
	public float heightOffset;

	// Token: 0x04001114 RID: 4372
	[ServerData]
	[Parameter("Size Scaling", "Movement")]
	public float sizeScale = 1f;

	// Token: 0x04001115 RID: 4373
	[ServerData]
	[Parameter("Disable RVO When Stopped", "Movement")]
	public bool disableRVOWhenStopped;
}
