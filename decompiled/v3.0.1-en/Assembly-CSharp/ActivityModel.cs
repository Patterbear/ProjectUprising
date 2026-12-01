using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x020005A6 RID: 1446
[Serializable]
public class ActivityModel : BaseDataModel
{
	// Token: 0x170006AD RID: 1709
	// (get) Token: 0x06002E91 RID: 11921 RVA: 0x0010D2EC File Offset: 0x0010B4EC
	public GameObject ActivityMesh
	{
		get
		{
			if (this.activityMesh == null)
			{
				return null;
			}
			return this.activityMesh.Value as GameObject;
		}
	}

	// Token: 0x06002E92 RID: 11922 RVA: 0x0010D30C File Offset: 0x0010B50C
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06002E93 RID: 11923 RVA: 0x0010D314 File Offset: 0x0010B514
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x06002E94 RID: 11924 RVA: 0x0010D330 File Offset: 0x0010B530
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x06002E95 RID: 11925 RVA: 0x0010D338 File Offset: 0x0010B538
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x06002E96 RID: 11926 RVA: 0x0010D358 File Offset: 0x0010B558
	public override void Preload()
	{
		if (this.stageEffects != null)
		{
			for (int i = 0; i < this.stageEffects.Count; i++)
			{
				if (this.stageEffects[i].effect != null)
				{
					this.stageEffects[i].effect.Preload();
				}
			}
		}
		if (this.casting != null)
		{
			for (int j = 0; j < this.casting.Count; j++)
			{
				if (this.casting[j] != null)
				{
					this.casting[j].Preload();
				}
			}
		}
	}

	// Token: 0x06002E97 RID: 11927 RVA: 0x0010D410 File Offset: 0x0010B610
	public void ApplyStageEffect(int stage, GameObject owner, GameObject target)
	{
		foreach (ActivityModel.StageEffect stageEffect in this.stageEffects)
		{
			if (stageEffect != null)
			{
				if (!(stageEffect.effect == null))
				{
					if (stageEffect.stage == stage)
					{
						EffectContext effectContext = EffectContext.Create();
						effectContext.Initialize(owner, target, null);
						stageEffect.effect.CreateAndCast(owner, target, effectContext);
					}
				}
			}
		}
	}

	// Token: 0x06002E98 RID: 11928 RVA: 0x0010D4BC File Offset: 0x0010B6BC
	public void ApplyCastingEffects(GameObject owner, GameObject target)
	{
		foreach (EffectModel effectModel in this.casting)
		{
			if (!(effectModel == null))
			{
				EffectContext effectContext = EffectContext.Create();
				effectContext.Initialize(owner, target, null);
				effectModel.CreateAndCast(owner, target, effectContext);
			}
		}
	}

	// Token: 0x04003707 RID: 14087
	public const int InvalidActivity = -1;

	// Token: 0x04003708 RID: 14088
	[Parameter("Internal Name", "")]
	public string internalName = "New_Activity";

	// Token: 0x04003709 RID: 14089
	[Parameter("Activity Type", "")]
	public TreasureSpotData.eSpotType activityType = TreasureSpotData.eSpotType.Digging;

	// Token: 0x0400370A RID: 14090
	public int id;

	// Token: 0x0400370B RID: 14091
	[Parameter("Sorcerer Tool", "Equipment")]
	public EquipmentModel sorcererEquipment;

	// Token: 0x0400370C RID: 14092
	[Parameter("Barbarian Tool", "Equipment")]
	public EquipmentModel barbarianEquipment;

	// Token: 0x0400370D RID: 14093
	[Parameter("Sorcerer Treasure", "Equipment")]
	public EquipmentModel sorcererTreasureEquipment;

	// Token: 0x0400370E RID: 14094
	[Parameter("Barbarian Treasure", "Equipment")]
	public EquipmentModel barbarianTreasureEquipment;

	// Token: 0x0400370F RID: 14095
	[Parameter("Dialog Display Time", "")]
	public float dialogDisplayTime = 4f;

	// Token: 0x04003710 RID: 14096
	[Parameter("Fail-Safe Timeout", "")]
	public float failSafeTimeout = 10f;

	// Token: 0x04003711 RID: 14097
	[Parameter("Stage Effects", "Visuals")]
	public List<ActivityModel.StageEffect> stageEffects = new List<ActivityModel.StageEffect>();

	// Token: 0x04003712 RID: 14098
	[Parameter("Casting Effects", "Visuals")]
	public List<EffectModel> casting = new List<EffectModel>();

	// Token: 0x04003713 RID: 14099
	public ResourcesReference activityMesh = new ResourcesReference();

	// Token: 0x020005A7 RID: 1447
	[Serializable]
	public class StageEffect
	{
		// Token: 0x04003714 RID: 14100
		public int stage;

		// Token: 0x04003715 RID: 14101
		public EffectModel effect;
	}
}
