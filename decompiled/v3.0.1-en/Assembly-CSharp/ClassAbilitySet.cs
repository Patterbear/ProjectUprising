using System;
using UnityEngine;

// Token: 0x020001E6 RID: 486
[Serializable]
public class ClassAbilitySet
{
	// Token: 0x060010A8 RID: 4264 RVA: 0x00085C80 File Offset: 0x00083E80
	public ClassAbilitySet(eClass classId)
	{
		this.classId = classId;
		this.abilities = new AbilityModel[Enum.GetNames(typeof(eSlotNumber)).Length - 1];
	}

	// Token: 0x060010A9 RID: 4265 RVA: 0x00085CB0 File Offset: 0x00083EB0
	public AbilityModel GetAbilityForSlot(eSlotNumber slotNumber)
	{
		return this.abilities[ClassAbilitySet.ArrayIndexForSlot(slotNumber)];
	}

	// Token: 0x060010AA RID: 4266 RVA: 0x00085CC0 File Offset: 0x00083EC0
	public void SetAbilityForSlot(AbilityModel abilityModel, eSlotNumber slotNumber)
	{
		this.abilities[ClassAbilitySet.ArrayIndexForSlot(slotNumber)] = abilityModel;
	}

	// Token: 0x060010AB RID: 4267 RVA: 0x00085CD0 File Offset: 0x00083ED0
	private static int ArrayIndexForSlot(eSlotNumber slotNumber)
	{
		switch (slotNumber)
		{
		case eSlotNumber.Mobility:
			return 0;
		case eSlotNumber.Charge:
			return 1;
		case eSlotNumber.AOE:
			return 2;
		case eSlotNumber.Ultimate:
			return 3;
		case eSlotNumber.Passive:
			return 4;
		case eSlotNumber.Passive2:
			return 5;
		default:
			Debug.LogError("Bad slot number in ClassAbilitySet");
			return -1;
		}
	}

	// Token: 0x04000D66 RID: 3430
	public eClass classId;

	// Token: 0x04000D67 RID: 3431
	public AbilityModel[] abilities;

	// Token: 0x04000D68 RID: 3432
	public AutoAttackSetModel autoAttack;

	// Token: 0x04000D69 RID: 3433
	public EffectModel autoAttackProcs;
}
