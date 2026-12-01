using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020008F9 RID: 2297
[System.Serializable]
public class GlobalBuffData : ScriptableObject
{
	// Token: 0x17000B44 RID: 2884
	// (get) Token: 0x060044F0 RID: 17648 RVA: 0x00166B00 File Offset: 0x00164D00
	public static GlobalBuffData Instance
	{
		get
		{
			if (GlobalBuffData._instance == null)
			{
				GlobalBuffData._instance = FusionLoader.Load<GlobalBuffData>("Bundles/DataModels/GlobalBuffData", eFileExtension.ASSET);
			}
			return GlobalBuffData._instance;
		}
	}

	// Token: 0x060044F1 RID: 17649 RVA: 0x00166B28 File Offset: 0x00164D28
	public void Preload()
	{
		foreach (GlobalBuffDataElement globalBuffDataElement in this.buffData)
		{
			globalBuffDataElement.BuildStackEffects();
			if (globalBuffDataElement.vfxModel != null)
			{
				globalBuffDataElement.vfxModel.Preload();
			}
		}
		foreach (GlobalConditionDataElement globalConditionDataElement in this.conditionData)
		{
			if (globalConditionDataElement.vfxModel != null)
			{
				globalConditionDataElement.vfxModel.Preload();
			}
		}
		foreach (GlobalDoTDataElement globalDoTDataElement in this.dotData)
		{
			globalDoTDataElement.BuildStackEffects();
			if (globalDoTDataElement.vfxModel != null)
			{
				globalDoTDataElement.vfxModel.Preload();
			}
		}
	}

	// Token: 0x060044F2 RID: 17650 RVA: 0x00166C8C File Offset: 0x00164E8C
	public GlobalBuffDataElement GetBuffData(BuffCondition.eBuffType buffType, int stacks)
	{
		EffectBuff.eEditorBuffType eEditorBuffType = EffectBuff.eEditorBuffType.Strengthen;
		switch (buffType)
		{
		case BuffCondition.eBuffType.Damage:
			eEditorBuffType = ((stacks <= 0) ? EffectBuff.eEditorBuffType.Weaken : EffectBuff.eEditorBuffType.Strengthen);
			break;
		case BuffCondition.eBuffType.Speed:
			eEditorBuffType = ((stacks <= 0) ? EffectBuff.eEditorBuffType.Slow : EffectBuff.eEditorBuffType.Haste);
			break;
		case BuffCondition.eBuffType.Armor:
			eEditorBuffType = ((stacks <= 0) ? EffectBuff.eEditorBuffType.Imperil : EffectBuff.eEditorBuffType.Armor);
			break;
		case BuffCondition.eBuffType.Chilled:
			eEditorBuffType = EffectBuff.eEditorBuffType.Chilled;
			break;
		case BuffCondition.eBuffType.Dodge:
			eEditorBuffType = ((stacks <= 0) ? EffectBuff.eEditorBuffType.Marked : EffectBuff.eEditorBuffType.Obscured);
			break;
		case BuffCondition.eBuffType.Accuracy:
			eEditorBuffType = ((stacks <= 0) ? EffectBuff.eEditorBuffType.Inaccurate : EffectBuff.eEditorBuffType.Accuracy);
			break;
		}
		foreach (GlobalBuffDataElement globalBuffDataElement in this.buffData)
		{
			if (globalBuffDataElement.type == eEditorBuffType)
			{
				return globalBuffDataElement;
			}
		}
		return null;
	}

	// Token: 0x060044F3 RID: 17651 RVA: 0x00166D98 File Offset: 0x00164F98
	public GlobalDoTDataElement GetDoTData(EffectDoT.eType dotType)
	{
		foreach (GlobalDoTDataElement globalDoTDataElement in this.dotData)
		{
			if (globalDoTDataElement.type == dotType)
			{
				return globalDoTDataElement;
			}
		}
		return null;
	}

	// Token: 0x060044F4 RID: 17652 RVA: 0x00166E10 File Offset: 0x00165010
	public GameObject GetVFXIconForBuff(BuffCondition.eBuffType buffType, int stacks)
	{
		if (stacks == 0)
		{
			return null;
		}
		GlobalBuffDataElement globalBuffDataElement = this.GetBuffData(buffType, stacks);
		if (globalBuffDataElement == null)
		{
			DebugSystem.LogError(string.Concat(new object[]
			{
				"Could not find vfx for buff: ",
				buffType,
				" with stacks: ",
				stacks
			}));
			return null;
		}
		return (globalBuffDataElement._buffIcon == null) ? null : ((GameObject)globalBuffDataElement._buffIcon.Value);
	}

	// Token: 0x060044F5 RID: 17653 RVA: 0x00166E8C File Offset: 0x0016508C
	public EffectModel GetVFXModelForBuff(BuffCondition.eBuffType buffType, int stacks)
	{
		if (stacks == 0)
		{
			return null;
		}
		GlobalBuffDataElement globalBuffDataElement = this.GetBuffData(buffType, stacks);
		if (globalBuffDataElement == null)
		{
			DebugSystem.LogError(string.Concat(new object[]
			{
				"Could not find vfx for buff: ",
				buffType,
				" with stacks: ",
				stacks
			}));
			return null;
		}
		List<EffectModel> buffStackEffects = globalBuffDataElement.BuffStackEffects;
		int index = Mathf.Clamp(Math.Abs(stacks) - 1, 0, buffStackEffects.Count - 1);
		return buffStackEffects[index];
	}

	// Token: 0x060044F6 RID: 17654 RVA: 0x00166F0C File Offset: 0x0016510C
	public EffectModel GetVFXModelForDoT(EffectDoT.eType dotType, int stacks)
	{
		if (stacks == 0)
		{
			return null;
		}
		GlobalDoTDataElement doTData = this.GetDoTData(dotType);
		if (doTData == null)
		{
			DebugSystem.LogError(string.Concat(new object[]
			{
				"Could not find vfx for DoT: ",
				dotType,
				" with stacks: ",
				stacks
			}));
			return null;
		}
		List<EffectModel> stackEffects = doTData.StackEffects;
		int index = Mathf.Clamp(Math.Abs(stacks) - 1, 0, stackEffects.Count - 1);
		return stackEffects[index];
	}

	// Token: 0x060044F7 RID: 17655 RVA: 0x00166F88 File Offset: 0x00165188
	public EffectModel GetVFXModelForCondition(ConditionComponent.eCondition condition)
	{
		foreach (GlobalConditionDataElement globalConditionDataElement in this.conditionData)
		{
			if (globalConditionDataElement.condition == condition)
			{
				return globalConditionDataElement.vfxModel;
			}
		}
		return null;
	}

	// Token: 0x04004A88 RID: 19080
	public int maxBuffStacks = 3;

	// Token: 0x04004A89 RID: 19081
	public int maxDoTStacks = 3;

	// Token: 0x04004A8A RID: 19082
	public List<GlobalBuffDataElement> buffData;

	// Token: 0x04004A8B RID: 19083
	public List<GlobalConditionDataElement> conditionData;

	// Token: 0x04004A8C RID: 19084
	public List<GlobalDoTDataElement> dotData;

	// Token: 0x04004A8D RID: 19085
	public int buffDisplayHeightOffset = 2;

	// Token: 0x04004A8E RID: 19086
	public int buffDisplaySpacing = 40;

	// Token: 0x04004A8F RID: 19087
	public EffectModel playerPassive;

	// Token: 0x04004A90 RID: 19088
	[Parameter("Health Regen", "Miscellaneous")]
	public EffectModel healthRegen;

	// Token: 0x04004A91 RID: 19089
	public static GlobalBuffData _instance;
}
