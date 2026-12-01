using System;

// Token: 0x0200057B RID: 1403
public static class GearUtils
{
	// Token: 0x06002D56 RID: 11606 RVA: 0x00107194 File Offset: 0x00105394
	public static int GetSlot(GearModel model)
	{
		if (model is ItemModel)
		{
			return (int)(model as ItemModel).slot;
		}
		if (model is AbilityModel)
		{
			return (int)(model as AbilityModel).slotNumber;
		}
		return -1;
	}

	// Token: 0x06002D57 RID: 11607 RVA: 0x001071C8 File Offset: 0x001053C8
	public static GearModel GetNextEvo(GearModel model)
	{
		if (model is ItemModel)
		{
			return (model as ItemModel).evolutionResult;
		}
		if (model is SpiritModel)
		{
			return (model as SpiritModel).evolutionResult;
		}
		return null;
	}

	// Token: 0x06002D58 RID: 11608 RVA: 0x001071FC File Offset: 0x001053FC
	public static GearInstance MakeInstance(GearModel model, int level)
	{
		if (model is ItemModel)
		{
			return new ItemInstance(model as ItemModel, level);
		}
		if (model is SpiritModel)
		{
			return new SpiritInstance(model.GetId(), level);
		}
		if (model is AbilityModel)
		{
			return new AbilityInstance(model.GetId());
		}
		return null;
	}

	// Token: 0x06002D59 RID: 11609 RVA: 0x00107254 File Offset: 0x00105454
	public static GearInstance MakeMaxLevelInstance(GearModel model)
	{
		return GearUtils.MakeInstance(model, GearUtils.GetMaxPowerUpLevel(model));
	}

	// Token: 0x06002D5A RID: 11610 RVA: 0x00107264 File Offset: 0x00105464
	public static int GetMaxPowerUpLevel(GearModel model)
	{
		if (model is ItemModel)
		{
			return (model as ItemModel).maxPowerUpLevel;
		}
		if (model is SpiritModel)
		{
			return (model as SpiritModel).maxLevel;
		}
		return 0;
	}

	// Token: 0x06002D5B RID: 11611 RVA: 0x00107298 File Offset: 0x00105498
	public static int GetUIStartingLevel(GearModel model)
	{
		if (model is ItemModel)
		{
			return (model as ItemModel).noInstanceUILevel;
		}
		if (model is SpiritModel)
		{
			return (model as SpiritModel).noInstanceUILevel;
		}
		return 0;
	}

	// Token: 0x06002D5C RID: 11612 RVA: 0x001072CC File Offset: 0x001054CC
	public static GearInstance GetMaxLevelOwnedGear(GearModel model)
	{
		if (model != null)
		{
			if (model is ItemModel)
			{
				return CharacterManager.Instance.CurrentCharacter.EquipmentRecord.GetItemMaxLevel(model as ItemModel);
			}
			if (model is SpiritModel)
			{
				return CharacterManager.Instance.CurrentCharacter.SpiritsRecord.GetSpiritMaxLevel(model as SpiritModel);
			}
			if (model is AbilityModel)
			{
				return CharacterManager.Instance.CurrentCharacter.AbilitiesRecord.GetAbilityForModel(model as AbilityModel);
			}
		}
		return null;
	}

	// Token: 0x06002D5D RID: 11613 RVA: 0x00107358 File Offset: 0x00105558
	public static bool IsMaxLevel(GearInstance instance)
	{
		if (instance is ItemInstance)
		{
			return (instance as ItemInstance).IsMaxLevel;
		}
		return !(instance is SpiritInstance) || (instance as SpiritInstance).IsMaxLevel;
	}

	// Token: 0x06002D5E RID: 11614 RVA: 0x0010738C File Offset: 0x0010558C
	public static int GetRarity(GearModel model)
	{
		if (model is ItemModel)
		{
			return (int)(model as ItemModel).rarity;
		}
		if (model is SpiritModel)
		{
			return (model as SpiritModel).rarity;
		}
		return -1;
	}

	// Token: 0x06002D5F RID: 11615 RVA: 0x001073C0 File Offset: 0x001055C0
	public static int GetTier(GearModel model)
	{
		if (model is ItemModel)
		{
			return (model as ItemModel).tier;
		}
		if (model is SpiritModel)
		{
			return (model as SpiritModel).tier;
		}
		return 1;
	}

	// Token: 0x06002D60 RID: 11616 RVA: 0x001073F4 File Offset: 0x001055F4
	public static int GetUniformRarity(GearModel model)
	{
		if (model is ItemModel)
		{
			return (int)(model as ItemModel).rarity;
		}
		if (model is SpiritModel)
		{
			return (model as SpiritModel).rarity - 1;
		}
		return -1;
	}

	// Token: 0x06002D61 RID: 11617 RVA: 0x00107428 File Offset: 0x00105628
	public static eItemRarity GetItemRarity(GearModel model)
	{
		if (model is ItemModel)
		{
			return (model as ItemModel).rarity;
		}
		if (model is SpiritModel)
		{
			return (model as SpiritModel).Rarity;
		}
		return eItemRarity.Invalid;
	}

	// Token: 0x06002D62 RID: 11618 RVA: 0x0010745C File Offset: 0x0010565C
	public static int GetLevel(GearInstance instance)
	{
		if (instance is ItemInstance)
		{
			return (instance as ItemInstance).PowerUpLevel;
		}
		if (instance is SpiritInstance)
		{
			return (instance as SpiritInstance).Level;
		}
		return 0;
	}

	// Token: 0x06002D63 RID: 11619 RVA: 0x00107490 File Offset: 0x00105690
	public static bool IsNew(GearInstance instance)
	{
		if (instance is ItemInstance)
		{
			return GameUtils.GetCurrentRecord().EquipmentRecord.IsItemNew(instance as ItemInstance);
		}
		return instance is SpiritInstance && GameUtils.GetCurrentRecord().SpiritsRecord.IsSpiritNew(instance as SpiritInstance);
	}
}
