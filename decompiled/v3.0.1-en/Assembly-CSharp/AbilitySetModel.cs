using System;
using System.Collections.Generic;

// Token: 0x020001E5 RID: 485
[Serializable]
public class AbilitySetModel : BaseDataModel
{
	// Token: 0x0600109E RID: 4254 RVA: 0x00085B48 File Offset: 0x00083D48
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x0600109F RID: 4255 RVA: 0x00085B50 File Offset: 0x00083D50
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x060010A0 RID: 4256 RVA: 0x00085B6C File Offset: 0x00083D6C
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x060010A1 RID: 4257 RVA: 0x00085B74 File Offset: 0x00083D74
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x060010A2 RID: 4258 RVA: 0x00085B94 File Offset: 0x00083D94
	public ClassAbilitySet GetAbilitySetForClass(eClass classId)
	{
		foreach (ClassAbilitySet classAbilitySet in this.classAbilitySets)
		{
			if (classAbilitySet.classId == classId)
			{
				return classAbilitySet;
			}
		}
		ClassAbilitySet classAbilitySet2 = new ClassAbilitySet(classId);
		this.classAbilitySets.Add(classAbilitySet2);
		return classAbilitySet2;
	}

	// Token: 0x060010A3 RID: 4259 RVA: 0x00085C1C File Offset: 0x00083E1C
	public AbilityModel GetAbilityForClassAndSlot(eClass classId, eSlotNumber slotNumber)
	{
		return this.GetAbilitySetForClass(classId).GetAbilityForSlot(slotNumber);
	}

	// Token: 0x060010A4 RID: 4260 RVA: 0x00085C2C File Offset: 0x00083E2C
	public void SetAbilityForClassAndSlot(AbilityModel abilityModel, eClass classId, eSlotNumber slotNumber)
	{
		this.GetAbilitySetForClass(classId).SetAbilityForSlot(abilityModel, slotNumber);
	}

	// Token: 0x060010A5 RID: 4261 RVA: 0x00085C3C File Offset: 0x00083E3C
	public AutoAttackSetModel GetAutoAttackForClass(eClass classId)
	{
		return this.GetAbilitySetForClass(classId).autoAttack;
	}

	// Token: 0x060010A6 RID: 4262 RVA: 0x00085C4C File Offset: 0x00083E4C
	public EffectModel GetAutoAttackProcsForClass(eClass classId)
	{
		return this.GetAbilitySetForClass(classId).autoAttackProcs;
	}

	// Token: 0x060010A7 RID: 4263 RVA: 0x00085C5C File Offset: 0x00083E5C
	public void SetAutoAttackForClass(AutoAttackSetModel autoAttack, EffectModel autoAttackProcs, eClass classId)
	{
		ClassAbilitySet abilitySetForClass = this.GetAbilitySetForClass(classId);
		abilitySetForClass.autoAttack = autoAttack;
		abilitySetForClass.autoAttackProcs = autoAttackProcs;
	}

	// Token: 0x04000D60 RID: 3424
	public string internalName = "New_Ability_Set";

	// Token: 0x04000D61 RID: 3425
	[Localized(false)]
	public string displayName = "New Ability Set";

	// Token: 0x04000D62 RID: 3426
	public SpiritModel.eType abilitySetType;

	// Token: 0x04000D63 RID: 3427
	public eElement element;

	// Token: 0x04000D64 RID: 3428
	public List<ClassAbilitySet> classAbilitySets;

	// Token: 0x04000D65 RID: 3429
	public int id;
}
