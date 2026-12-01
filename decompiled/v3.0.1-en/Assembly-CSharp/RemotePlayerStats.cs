using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000905 RID: 2309
public class RemotePlayerStats : IBasicPlayerStats
{
	// Token: 0x0600453A RID: 17722 RVA: 0x00167AE0 File Offset: 0x00165CE0
	public RemotePlayerStats(CharacterRecord record)
	{
		this._allStats = new Dictionary<int, Stat>();
		this._allMetaStats = new Dictionary<int, MetaStat>();
		this.Level = record.GeneralRecord.level;
		Dictionary<string, float> dictionary = new Dictionary<string, float>();
		dictionary.Add("Level", (float)this.Level);
		dictionary.Add("DungeonScalar", GameStateManager.Instance.GetDungeonScalars().metapowerScale);
		dictionary.Add("DungeonScalarMetapower", GameStateManager.Instance.GetDungeonScalars().metapowerScale);
		dictionary.Add("DungeonScalarDamage", GameStateManager.Instance.GetDungeonScalars().damageScale);
		dictionary.Add("DungeonScalarHealth", GameStateManager.Instance.GetDungeonScalars().healthScale);
		BasicStatsUtils.InitStats(this, this._allStats, this._allMetaStats);
		BasicStatsUtils.PullBasicStatsFromModel(this, record.GeneralRecord.CharacterModel, dictionary);
		foreach (Stat stat in this._allStats.Values)
		{
			stat.CharacterLevel = this.Level;
		}
		List<ItemInstance> itemList = record.EquipmentRecord.GetCurrentItemSet().GetItemList();
		if (record.EquipmentRecord.GetEquippedItemBySlot(eItemSlot.Weapon) == null)
		{
			itemList.Add(new ItemInstance(record.GeneralRecord.characterClass.GetDefaultWeapon().id, eItemRarity.Common, new int[0]));
		}
		for (int i = 0; i < itemList.Count; i++)
		{
			itemList[i].ApplyBonuses(this);
		}
		List<SpiritInstance> spiritList = record.SpiritsRecord.GetSpiritSet(record.SpiritsRecord.currentSpiritSet).GetSpiritList();
		for (int j = 0; j < spiritList.Count; j++)
		{
			List<StatModifier> modifiers = spiritList[j].GetModifiers();
			for (int k = 0; k < modifiers.Count; k++)
			{
				this.AddModifier(modifiers[k]);
			}
		}
		List<EffectModel> list = new List<EffectModel>(record.GeneralRecord.CharacterModel.abilities.GetForLevel(this.Level).passives);
		List<EffectStatModifierModel> list2 = new List<EffectStatModifierModel>();
		while (list.Count > 0)
		{
			EffectModel effectModel = list[0];
			list.RemoveAt(0);
			if (effectModel.GetType() == typeof(EffectStatModifierModel))
			{
				list2.Add(effectModel as EffectStatModifierModel);
			}
			else if (effectModel.GetType() == typeof(EffectProcModel))
			{
				continue;
			}
			list.AddRange(effectModel.GetSubEffects());
		}
		for (int l = 0; l < list2.Count; l++)
		{
			EffectStatModifierModel effectStatModifierModel = list2[l];
			if (effectStatModifierModel.statModifierModel != null)
			{
				this.AddModifier(new StatModifier("Stat Modifier Effect", effectStatModifierModel.statModifierModel.affectedStat, effectStatModifierModel.statModifierModel.amountFormula.CreateValue().Value, effectStatModifierModel.statModifierModel.combinationType)
				{
					MetaStatParameter = effectStatModifierModel.statModifierModel.parameter
				});
			}
		}
	}

	// Token: 0x17000B55 RID: 2901
	// (get) Token: 0x0600453B RID: 17723 RVA: 0x00167E38 File Offset: 0x00166038
	// (set) Token: 0x0600453C RID: 17724 RVA: 0x00167E40 File Offset: 0x00166040
	public int Level { get; set; }

	// Token: 0x17000B56 RID: 2902
	// (get) Token: 0x0600453D RID: 17725 RVA: 0x00167E4C File Offset: 0x0016604C
	// (set) Token: 0x0600453E RID: 17726 RVA: 0x00167E54 File Offset: 0x00166054
	public eDamageType ElementalType { get; set; }

	// Token: 0x17000B57 RID: 2903
	// (get) Token: 0x0600453F RID: 17727 RVA: 0x00167E60 File Offset: 0x00166060
	// (set) Token: 0x06004540 RID: 17728 RVA: 0x00167E68 File Offset: 0x00166068
	[Stat(eStatType.StartingEnergy, null)]
	public Stat StartingEnergy { get; set; }

	// Token: 0x17000B58 RID: 2904
	// (get) Token: 0x06004541 RID: 17729 RVA: 0x00167E74 File Offset: 0x00166074
	// (set) Token: 0x06004542 RID: 17730 RVA: 0x00167E7C File Offset: 0x0016607C
	[Stat(eStatType.StartingMana, null)]
	public Stat StartingMana { get; set; }

	// Token: 0x17000B59 RID: 2905
	// (get) Token: 0x06004543 RID: 17731 RVA: 0x00167E88 File Offset: 0x00166088
	// (set) Token: 0x06004544 RID: 17732 RVA: 0x00167E90 File Offset: 0x00166090
	[Stat(eStatType.HealthRegeneration, null)]
	public Stat HealthRegeneration { get; set; }

	// Token: 0x17000B5A RID: 2906
	// (get) Token: 0x06004545 RID: 17733 RVA: 0x00167E9C File Offset: 0x0016609C
	// (set) Token: 0x06004546 RID: 17734 RVA: 0x00167EA4 File Offset: 0x001660A4
	[Stat(eStatType.MaxHitPoints, null)]
	public Stat MaxHitPoints { get; set; }

	// Token: 0x17000B5B RID: 2907
	// (get) Token: 0x06004547 RID: 17735 RVA: 0x00167EB0 File Offset: 0x001660B0
	// (set) Token: 0x06004548 RID: 17736 RVA: 0x00167EB8 File Offset: 0x001660B8
	[Stat(eStatType.MaxTempHitPoints, null)]
	public Stat MaxTempHitPoints { get; set; }

	// Token: 0x17000B5C RID: 2908
	// (get) Token: 0x06004549 RID: 17737 RVA: 0x00167EC4 File Offset: 0x001660C4
	// (set) Token: 0x0600454A RID: 17738 RVA: 0x00167ECC File Offset: 0x001660CC
	[Stat(eStatType.ArmorRating, null)]
	public Stat ArmorRating { get; set; }

	// Token: 0x17000B5D RID: 2909
	// (get) Token: 0x0600454B RID: 17739 RVA: 0x00167ED8 File Offset: 0x001660D8
	// (set) Token: 0x0600454C RID: 17740 RVA: 0x00167EE0 File Offset: 0x001660E0
	[Stat(eStatType.DeflectionRating, null)]
	public Stat DeflectionRating { get; set; }

	// Token: 0x17000B5E RID: 2910
	// (get) Token: 0x0600454D RID: 17741 RVA: 0x00167EEC File Offset: 0x001660EC
	// (set) Token: 0x0600454E RID: 17742 RVA: 0x00167EF4 File Offset: 0x001660F4
	[Stat(eStatType.Size, null)]
	public Stat Size { get; set; }

	// Token: 0x17000B5F RID: 2911
	// (get) Token: 0x0600454F RID: 17743 RVA: 0x00167F00 File Offset: 0x00166100
	// (set) Token: 0x06004550 RID: 17744 RVA: 0x00167F08 File Offset: 0x00166108
	[Stat(eStatType.Range, null)]
	public Stat Range { get; set; }

	// Token: 0x17000B60 RID: 2912
	// (get) Token: 0x06004551 RID: 17745 RVA: 0x00167F14 File Offset: 0x00166114
	// (set) Token: 0x06004552 RID: 17746 RVA: 0x00167F1C File Offset: 0x0016611C
	[Stat(eStatType.Damage, null)]
	public Stat Damage { get; set; }

	// Token: 0x17000B61 RID: 2913
	// (get) Token: 0x06004553 RID: 17747 RVA: 0x00167F28 File Offset: 0x00166128
	// (set) Token: 0x06004554 RID: 17748 RVA: 0x00167F30 File Offset: 0x00166130
	[Stat(eStatType.AttackSpeed, null)]
	public Stat AttackSpeed { get; set; }

	// Token: 0x17000B62 RID: 2914
	// (get) Token: 0x06004555 RID: 17749 RVA: 0x00167F3C File Offset: 0x0016613C
	// (set) Token: 0x06004556 RID: 17750 RVA: 0x00167F44 File Offset: 0x00166144
	[Stat(eStatType.AttackSpeedRating, null)]
	public Stat AttackSpeedRating { get; set; }

	// Token: 0x17000B63 RID: 2915
	// (get) Token: 0x06004557 RID: 17751 RVA: 0x00167F50 File Offset: 0x00166150
	// (set) Token: 0x06004558 RID: 17752 RVA: 0x00167F58 File Offset: 0x00166158
	[Stat(eStatType.Accuracy, null)]
	public Stat Accuracy { get; set; }

	// Token: 0x17000B64 RID: 2916
	// (get) Token: 0x06004559 RID: 17753 RVA: 0x00167F64 File Offset: 0x00166164
	// (set) Token: 0x0600455A RID: 17754 RVA: 0x00167F6C File Offset: 0x0016616C
	[Stat(eStatType.AccuracyRating, null)]
	public Stat AccuracyRating { get; set; }

	// Token: 0x17000B65 RID: 2917
	// (get) Token: 0x0600455B RID: 17755 RVA: 0x00167F78 File Offset: 0x00166178
	// (set) Token: 0x0600455C RID: 17756 RVA: 0x00167F80 File Offset: 0x00166180
	[Stat(eStatType.CritRating, null)]
	public Stat CritRating { get; set; }

	// Token: 0x17000B66 RID: 2918
	// (get) Token: 0x0600455D RID: 17757 RVA: 0x00167F8C File Offset: 0x0016618C
	// (set) Token: 0x0600455E RID: 17758 RVA: 0x00167F94 File Offset: 0x00166194
	[Stat(eStatType.CritMagnitude, null)]
	public Stat CritMagnitude { get; set; }

	// Token: 0x17000B67 RID: 2919
	// (get) Token: 0x0600455F RID: 17759 RVA: 0x00167FA0 File Offset: 0x001661A0
	// (set) Token: 0x06004560 RID: 17760 RVA: 0x00167FA8 File Offset: 0x001661A8
	[Stat(eStatType.MaxEnergy, null)]
	public Stat MaxEnergy { get; set; }

	// Token: 0x17000B68 RID: 2920
	// (get) Token: 0x06004561 RID: 17761 RVA: 0x00167FB4 File Offset: 0x001661B4
	// (set) Token: 0x06004562 RID: 17762 RVA: 0x00167FBC File Offset: 0x001661BC
	[Stat(eStatType.MaxMana, null)]
	public Stat MaxMana { get; set; }

	// Token: 0x17000B69 RID: 2921
	// (get) Token: 0x06004563 RID: 17763 RVA: 0x00167FC8 File Offset: 0x001661C8
	// (set) Token: 0x06004564 RID: 17764 RVA: 0x00167FD0 File Offset: 0x001661D0
	[Stat(eStatType.MovementSpeed, null)]
	public Stat MovementSpeed { get; set; }

	// Token: 0x17000B6A RID: 2922
	// (get) Token: 0x06004565 RID: 17765 RVA: 0x00167FDC File Offset: 0x001661DC
	// (set) Token: 0x06004566 RID: 17766 RVA: 0x00167FE4 File Offset: 0x001661E4
	[Stat(eStatType.RotationSpeedMultipler, null)]
	public Stat RotationSpeedMultipler { get; set; }

	// Token: 0x17000B6B RID: 2923
	// (get) Token: 0x06004567 RID: 17767 RVA: 0x00167FF0 File Offset: 0x001661F0
	// (set) Token: 0x06004568 RID: 17768 RVA: 0x00167FF8 File Offset: 0x001661F8
	[Stat(eStatType.RecoveryRating, null)]
	public StatModifier RecoveryRating { get; set; }

	// Token: 0x17000B6C RID: 2924
	// (get) Token: 0x06004569 RID: 17769 RVA: 0x00168004 File Offset: 0x00166204
	// (set) Token: 0x0600456A RID: 17770 RVA: 0x0016800C File Offset: 0x0016620C
	[Stat(eStatType.ExtraAutoAttackTargets, null)]
	public Stat ExtraAutoAttackTargets { get; set; }

	// Token: 0x17000B6D RID: 2925
	// (get) Token: 0x0600456B RID: 17771 RVA: 0x00168018 File Offset: 0x00166218
	// (set) Token: 0x0600456C RID: 17772 RVA: 0x00168020 File Offset: 0x00166220
	[Stat(eStatType.MinHealth, null)]
	public Stat MinHealth { get; set; }

	// Token: 0x17000B6E RID: 2926
	// (get) Token: 0x0600456D RID: 17773 RVA: 0x0016802C File Offset: 0x0016622C
	// (set) Token: 0x0600456E RID: 17774 RVA: 0x00168034 File Offset: 0x00166234
	[Stat(eStatType.DamageReduction, null)]
	public Stat DamageReduction { get; set; }

	// Token: 0x17000B6F RID: 2927
	// (get) Token: 0x0600456F RID: 17775 RVA: 0x00168040 File Offset: 0x00166240
	// (set) Token: 0x06004570 RID: 17776 RVA: 0x00168048 File Offset: 0x00166248
	[Stat(eStatType.PowerRating, null)]
	public Stat PowerRating { get; set; }

	// Token: 0x17000B70 RID: 2928
	// (get) Token: 0x06004571 RID: 17777 RVA: 0x00168054 File Offset: 0x00166254
	// (set) Token: 0x06004572 RID: 17778 RVA: 0x0016805C File Offset: 0x0016625C
	[Stat(eStatType.ArmorPenetrationRating, null)]
	public Stat ArmorPenetrationRating { get; set; }

	// Token: 0x17000B71 RID: 2929
	// (get) Token: 0x06004573 RID: 17779 RVA: 0x00168068 File Offset: 0x00166268
	// (set) Token: 0x06004574 RID: 17780 RVA: 0x00168070 File Offset: 0x00166270
	[Stat(eStatType.ArmorPenetration, null)]
	public Stat ArmorPenetration { get; set; }

	// Token: 0x17000B72 RID: 2930
	// (get) Token: 0x06004575 RID: 17781 RVA: 0x0016807C File Offset: 0x0016627C
	// (set) Token: 0x06004576 RID: 17782 RVA: 0x00168084 File Offset: 0x00166284
	[Stat(eStatType.ProtectionRating, null)]
	public Stat ProtectionRating { get; set; }

	// Token: 0x17000B73 RID: 2931
	// (get) Token: 0x06004577 RID: 17783 RVA: 0x00168090 File Offset: 0x00166290
	// (set) Token: 0x06004578 RID: 17784 RVA: 0x00168098 File Offset: 0x00166298
	[Stat(eStatType.BonusMovementSpeed, null)]
	public StatModifier BonusMovementSpeed { get; set; }

	// Token: 0x17000B74 RID: 2932
	// (get) Token: 0x06004579 RID: 17785 RVA: 0x001680A4 File Offset: 0x001662A4
	// (set) Token: 0x0600457A RID: 17786 RVA: 0x001680AC File Offset: 0x001662AC
	[Stat(eStatType.Control, null)]
	public Stat Control { get; set; }

	// Token: 0x17000B75 RID: 2933
	// (get) Token: 0x0600457B RID: 17787 RVA: 0x001680B8 File Offset: 0x001662B8
	// (set) Token: 0x0600457C RID: 17788 RVA: 0x001680C0 File Offset: 0x001662C0
	[Stat(eStatType.Resistance, null)]
	public Stat Resistance { get; set; }

	// Token: 0x17000B76 RID: 2934
	// (get) Token: 0x0600457D RID: 17789 RVA: 0x001680CC File Offset: 0x001662CC
	// (set) Token: 0x0600457E RID: 17790 RVA: 0x001680D4 File Offset: 0x001662D4
	[Stat(eStatType.Affinity, null)]
	public Stat Affinity { get; set; }

	// Token: 0x17000B77 RID: 2935
	// (get) Token: 0x0600457F RID: 17791 RVA: 0x001680E0 File Offset: 0x001662E0
	// (set) Token: 0x06004580 RID: 17792 RVA: 0x001680E8 File Offset: 0x001662E8
	[Stat(eStatType.Dodge, null)]
	public Stat Dodge { get; set; }

	// Token: 0x17000B78 RID: 2936
	// (get) Token: 0x06004581 RID: 17793 RVA: 0x001680F4 File Offset: 0x001662F4
	// (set) Token: 0x06004582 RID: 17794 RVA: 0x001680FC File Offset: 0x001662FC
	[Stat(eStatType.DodgeRating, null)]
	public Stat DodgeRating { get; set; }

	// Token: 0x17000B79 RID: 2937
	// (get) Token: 0x06004583 RID: 17795 RVA: 0x00168108 File Offset: 0x00166308
	// (set) Token: 0x06004584 RID: 17796 RVA: 0x00168110 File Offset: 0x00166310
	[Stat(eStatType.ControlRating, null)]
	public Stat ControlRating { get; set; }

	// Token: 0x17000B7A RID: 2938
	// (get) Token: 0x06004585 RID: 17797 RVA: 0x0016811C File Offset: 0x0016631C
	// (set) Token: 0x06004586 RID: 17798 RVA: 0x00168124 File Offset: 0x00166324
	[Stat(eStatType.Crit, null)]
	public Stat Crit { get; set; }

	// Token: 0x17000B7B RID: 2939
	// (get) Token: 0x06004587 RID: 17799 RVA: 0x00168130 File Offset: 0x00166330
	// (set) Token: 0x06004588 RID: 17800 RVA: 0x00168138 File Offset: 0x00166338
	[Stat(eStatType.Deflection, null)]
	public Stat Deflection { get; set; }

	// Token: 0x17000B7C RID: 2940
	// (get) Token: 0x06004589 RID: 17801 RVA: 0x00168144 File Offset: 0x00166344
	// (set) Token: 0x0600458A RID: 17802 RVA: 0x0016814C File Offset: 0x0016634C
	[Stat(eStatType.ElementDamageRating, typeof(eElement))]
	public MetaStat ElementDamageRating { get; set; }

	// Token: 0x17000B7D RID: 2941
	// (get) Token: 0x0600458B RID: 17803 RVA: 0x00168158 File Offset: 0x00166358
	// (set) Token: 0x0600458C RID: 17804 RVA: 0x00168160 File Offset: 0x00166360
	[Stat(eStatType.ElementProtectionRating, typeof(eElement))]
	public MetaStat ElementProtectionRating { get; set; }

	// Token: 0x17000B7E RID: 2942
	// (get) Token: 0x0600458D RID: 17805 RVA: 0x0016816C File Offset: 0x0016636C
	// (set) Token: 0x0600458E RID: 17806 RVA: 0x00168174 File Offset: 0x00166374
	[Stat(eStatType.VitalityRating, null)]
	public StatModifier VitalityRating { get; set; }

	// Token: 0x17000B7F RID: 2943
	// (get) Token: 0x0600458F RID: 17807 RVA: 0x00168180 File Offset: 0x00166380
	// (set) Token: 0x06004590 RID: 17808 RVA: 0x00168188 File Offset: 0x00166388
	[Stat(eStatType.ElementDamage, typeof(eElement))]
	public MetaStat ElementDamage { get; set; }

	// Token: 0x17000B80 RID: 2944
	// (get) Token: 0x06004591 RID: 17809 RVA: 0x00168194 File Offset: 0x00166394
	// (set) Token: 0x06004592 RID: 17810 RVA: 0x0016819C File Offset: 0x0016639C
	[Stat(eStatType.ElementProtection, typeof(eElement))]
	public MetaStat ElementProtection { get; set; }

	// Token: 0x17000B81 RID: 2945
	// (get) Token: 0x06004593 RID: 17811 RVA: 0x001681A8 File Offset: 0x001663A8
	// (set) Token: 0x06004594 RID: 17812 RVA: 0x001681B0 File Offset: 0x001663B0
	[Stat(eStatType.AbilityDamage, typeof(AbilityModel))]
	public MetaStat AbilityDamage { get; set; }

	// Token: 0x17000B82 RID: 2946
	// (get) Token: 0x06004595 RID: 17813 RVA: 0x001681BC File Offset: 0x001663BC
	// (set) Token: 0x06004596 RID: 17814 RVA: 0x001681C4 File Offset: 0x001663C4
	[Stat(eStatType.ElementVsFireDamage, typeof(eElement))]
	public MetaStat ElementVsFireDamage { get; set; }

	// Token: 0x17000B83 RID: 2947
	// (get) Token: 0x06004597 RID: 17815 RVA: 0x001681D0 File Offset: 0x001663D0
	// (set) Token: 0x06004598 RID: 17816 RVA: 0x001681D8 File Offset: 0x001663D8
	[Stat(eStatType.ElementVsIceDamage, typeof(eElement))]
	public MetaStat ElementVsIceDamage { get; set; }

	// Token: 0x17000B84 RID: 2948
	// (get) Token: 0x06004599 RID: 17817 RVA: 0x001681E4 File Offset: 0x001663E4
	// (set) Token: 0x0600459A RID: 17818 RVA: 0x001681EC File Offset: 0x001663EC
	[Stat(eStatType.ElementVsNatureDamage, typeof(eElement))]
	public MetaStat ElementVsNatureDamage { get; set; }

	// Token: 0x17000B85 RID: 2949
	// (get) Token: 0x0600459B RID: 17819 RVA: 0x001681F8 File Offset: 0x001663F8
	// (set) Token: 0x0600459C RID: 17820 RVA: 0x00168200 File Offset: 0x00166400
	[Stat(eStatType.ElementVsArcaneDamage, typeof(eElement))]
	public MetaStat ElementVsArcaneDamage { get; set; }

	// Token: 0x17000B86 RID: 2950
	// (get) Token: 0x0600459D RID: 17821 RVA: 0x0016820C File Offset: 0x0016640C
	// (set) Token: 0x0600459E RID: 17822 RVA: 0x00168214 File Offset: 0x00166414
	[Stat(eStatType.ElementVsVoidDamage, typeof(eElement))]
	public MetaStat ElementVsVoidDamage { get; set; }

	// Token: 0x17000B87 RID: 2951
	// (get) Token: 0x0600459F RID: 17823 RVA: 0x00168220 File Offset: 0x00166420
	// (set) Token: 0x060045A0 RID: 17824 RVA: 0x00168228 File Offset: 0x00166428
	[Stat(eStatType.SpiritAbilityPowerTypeBonus, typeof(SpiritModel.eType))]
	public StatModifierMetaStat SpiritAbilityPowerTypeBonus { get; set; }

	// Token: 0x17000B88 RID: 2952
	// (get) Token: 0x060045A1 RID: 17825 RVA: 0x00168234 File Offset: 0x00166434
	// (set) Token: 0x060045A2 RID: 17826 RVA: 0x0016823C File Offset: 0x0016643C
	[Stat(eStatType.SpiritVitalityTypeBonus, typeof(SpiritModel.eType))]
	public StatModifierMetaStat SpiritVitalityTypeBonus { get; set; }

	// Token: 0x17000B89 RID: 2953
	// (get) Token: 0x060045A3 RID: 17827 RVA: 0x00168248 File Offset: 0x00166448
	// (set) Token: 0x060045A4 RID: 17828 RVA: 0x00168250 File Offset: 0x00166450
	[Stat(eStatType.SpiritRecoveryTypeBonus, typeof(SpiritModel.eType))]
	public StatModifierMetaStat SpiritRecoveryTypeBonus { get; set; }

	// Token: 0x17000B8A RID: 2954
	// (get) Token: 0x060045A5 RID: 17829 RVA: 0x0016825C File Offset: 0x0016645C
	// (set) Token: 0x060045A6 RID: 17830 RVA: 0x00168264 File Offset: 0x00166464
	[Stat(eStatType.SpiritAbilityPowerElementBonus, typeof(eElement))]
	public StatModifierMetaStat SpiritAbilityPowerElementBonus { get; set; }

	// Token: 0x17000B8B RID: 2955
	// (get) Token: 0x060045A7 RID: 17831 RVA: 0x00168270 File Offset: 0x00166470
	// (set) Token: 0x060045A8 RID: 17832 RVA: 0x00168278 File Offset: 0x00166478
	[Stat(eStatType.SpiritVitalityElementBonus, typeof(eElement))]
	public StatModifierMetaStat SpiritVitalityElementBonus { get; set; }

	// Token: 0x17000B8C RID: 2956
	// (get) Token: 0x060045A9 RID: 17833 RVA: 0x00168284 File Offset: 0x00166484
	// (set) Token: 0x060045AA RID: 17834 RVA: 0x0016828C File Offset: 0x0016648C
	[Stat(eStatType.SpiritRecoveryElementBonus, typeof(eElement))]
	public StatModifierMetaStat SpiritRecoveryElementBonus { get; set; }

	// Token: 0x17000B8D RID: 2957
	// (get) Token: 0x060045AB RID: 17835 RVA: 0x00168298 File Offset: 0x00166498
	// (set) Token: 0x060045AC RID: 17836 RVA: 0x001682A0 File Offset: 0x001664A0
	[Stat(eStatType.UltimateEnergyRefund, null)]
	public Stat UltimateEnergyRefund { get; set; }

	// Token: 0x17000B8E RID: 2958
	// (get) Token: 0x060045AD RID: 17837 RVA: 0x001682AC File Offset: 0x001664AC
	// (set) Token: 0x060045AE RID: 17838 RVA: 0x001682B4 File Offset: 0x001664B4
	[Stat(eStatType.AbilityPowerRating, null)]
	public Stat AbilityPowerRating { get; set; }

	// Token: 0x17000B8F RID: 2959
	// (get) Token: 0x060045AF RID: 17839 RVA: 0x001682C0 File Offset: 0x001664C0
	// (set) Token: 0x060045B0 RID: 17840 RVA: 0x001682C8 File Offset: 0x001664C8
	[Stat(eStatType.HPFromHealthOrbs, null)]
	public Stat HPFromHealthOrbs { get; set; }

	// Token: 0x17000B90 RID: 2960
	// (get) Token: 0x060045B1 RID: 17841 RVA: 0x001682D4 File Offset: 0x001664D4
	// (set) Token: 0x060045B2 RID: 17842 RVA: 0x001682DC File Offset: 0x001664DC
	[Stat(eStatType.BonusArmorRating, null)]
	public StatModifier BonusArmorRating { get; set; }

	// Token: 0x17000B91 RID: 2961
	// (get) Token: 0x060045B3 RID: 17843 RVA: 0x001682E8 File Offset: 0x001664E8
	// (set) Token: 0x060045B4 RID: 17844 RVA: 0x001682F0 File Offset: 0x001664F0
	[Stat(eStatType.ManaRegeneration, null)]
	public Stat ManaRegeneration { get; set; }

	// Token: 0x17000B92 RID: 2962
	// (get) Token: 0x060045B5 RID: 17845 RVA: 0x001682FC File Offset: 0x001664FC
	// (set) Token: 0x060045B6 RID: 17846 RVA: 0x00168304 File Offset: 0x00166504
	[Stat(eStatType.DeflectionMagnitude, null)]
	public Stat DeflectionMagnitude { get; set; }

	// Token: 0x17000B93 RID: 2963
	// (get) Token: 0x060045B7 RID: 17847 RVA: 0x00168310 File Offset: 0x00166510
	// (set) Token: 0x060045B8 RID: 17848 RVA: 0x00168318 File Offset: 0x00166518
	[Stat(eStatType.StrongOnPowerUpXPMissions, null)]
	public Stat StrongOnPowerUpXPMissions { get; set; }

	// Token: 0x17000B94 RID: 2964
	// (get) Token: 0x060045B9 RID: 17849 RVA: 0x00168324 File Offset: 0x00166524
	// (set) Token: 0x060045BA RID: 17850 RVA: 0x0016832C File Offset: 0x0016652C
	[Stat(eStatType.StrongOnPowerUpMaterialMissions, null)]
	public Stat StrongOnPowerUpMaterialMissions { get; set; }

	// Token: 0x17000B95 RID: 2965
	// (get) Token: 0x060045BB RID: 17851 RVA: 0x00168338 File Offset: 0x00166538
	// (set) Token: 0x060045BC RID: 17852 RVA: 0x00168340 File Offset: 0x00166540
	[Stat(eStatType.StrongOnEvoMaterialMissions, null)]
	public Stat StrongOnEvoMaterialMissions { get; set; }

	// Token: 0x17000B96 RID: 2966
	// (get) Token: 0x060045BD RID: 17853 RVA: 0x0016834C File Offset: 0x0016654C
	// (set) Token: 0x060045BE RID: 17854 RVA: 0x00168354 File Offset: 0x00166554
	[Stat(eStatType.StrongOnSpiritFinderMissions, null)]
	public Stat StrongOnSpiritFinderMissions { get; set; }

	// Token: 0x17000B97 RID: 2967
	// (get) Token: 0x060045BF RID: 17855 RVA: 0x00168360 File Offset: 0x00166560
	// (set) Token: 0x060045C0 RID: 17856 RVA: 0x00168368 File Offset: 0x00166568
	[Stat(eStatType.StrongOnGearFinderMissions, null)]
	public Stat StrongOnGearFinderMissions { get; set; }

	// Token: 0x17000B98 RID: 2968
	// (get) Token: 0x060045C1 RID: 17857 RVA: 0x00168374 File Offset: 0x00166574
	// (set) Token: 0x060045C2 RID: 17858 RVA: 0x0016837C File Offset: 0x0016657C
	[Stat(eStatType.StrongOnGoldFinderMissions, null)]
	public Stat StrongOnGoldFinderMissions { get; set; }

	// Token: 0x17000B99 RID: 2969
	// (get) Token: 0x060045C3 RID: 17859 RVA: 0x00168388 File Offset: 0x00166588
	// (set) Token: 0x060045C4 RID: 17860 RVA: 0x00168390 File Offset: 0x00166590
	[Stat(eStatType.StrongOnConsumableFinderMissions, null)]
	public Stat StrongOnConsumableFinderMissions { get; set; }

	// Token: 0x17000B9A RID: 2970
	// (get) Token: 0x060045C5 RID: 17861 RVA: 0x0016839C File Offset: 0x0016659C
	// (set) Token: 0x060045C6 RID: 17862 RVA: 0x001683A4 File Offset: 0x001665A4
	[Stat(eStatType.StrongOnShardFinderMissions, null)]
	public Stat StrongOnShardFinderMissions { get; set; }

	// Token: 0x060045C7 RID: 17863 RVA: 0x001683B0 File Offset: 0x001665B0
	public void AddModifier(StatModifier modifier)
	{
		Stat stat = this.GetStat(modifier.AffectedStat);
		if (stat == null)
		{
			MetaStat metaStat = this.GetMetaStat(modifier.AffectedStat);
			if (metaStat != null)
			{
				stat = metaStat.GetOrAddStat(modifier.MetaStatParameter);
			}
		}
		if (stat != null)
		{
			stat.AddModifier(modifier);
		}
		else
		{
			Debug.LogWarning("Could not find stat for modifier!");
		}
	}

	// Token: 0x060045C8 RID: 17864 RVA: 0x0016840C File Offset: 0x0016660C
	public Stat GetStat(eStatType stat)
	{
		if (this._allStats == null)
		{
			return null;
		}
		Stat result = null;
		this._allStats.TryGetValue((int)stat, out result);
		return result;
	}

	// Token: 0x060045C9 RID: 17865 RVA: 0x00168438 File Offset: 0x00166638
	public MetaStat GetMetaStat(eStatType stat)
	{
		if (this._allMetaStats == null)
		{
			return null;
		}
		MetaStat result = null;
		this._allMetaStats.TryGetValue((int)stat, out result);
		return result;
	}

	// Token: 0x04004AC2 RID: 19138
	private Dictionary<int, Stat> _allStats;

	// Token: 0x04004AC3 RID: 19139
	private Dictionary<int, MetaStat> _allMetaStats;
}
