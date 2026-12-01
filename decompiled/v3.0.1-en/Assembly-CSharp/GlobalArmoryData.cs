using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000212 RID: 530
[System.Serializable]
public class GlobalArmoryData : ScriptableObject
{
	// Token: 0x170002A4 RID: 676
	// (get) Token: 0x06001251 RID: 4689 RVA: 0x0008C2AC File Offset: 0x0008A4AC
	public static GlobalArmoryData Instance
	{
		get
		{
			if (GlobalArmoryData._instance == null)
			{
				GlobalArmoryData._instance = FusionLoader.Load<GlobalArmoryData>("Bundles/DataModels/GlobalArmoryData", eFileExtension.ASSET);
				if (GlobalArmoryData._instance == null)
				{
					GlobalArmoryData._instance = ScriptableObject.CreateInstance<GlobalArmoryData>();
				}
				if (GlobalArmoryData._instance.BlueprintIndex != null)
				{
					GlobalArmoryData._instance.BlueprintIndex.RebuildDictionary();
				}
				if (GlobalArmoryData._instance.tabDataList == null)
				{
					GlobalArmoryData._instance.tabDataList = new List<GlobalArmoryData.ArmoryTabData>();
				}
				GlobalArmoryData._instance._tabDataDic = new Dictionary<ArmorySetModel.eArmorySetType, GlobalArmoryData.ArmoryTabData>();
				for (int i = 0; i < GlobalArmoryData._instance.tabDataList.Count; i++)
				{
					if (GlobalArmoryData._instance.tabDataList[i] != null)
					{
						GlobalArmoryData._instance._tabDataDic[GlobalArmoryData._instance.tabDataList[i].type] = GlobalArmoryData._instance.tabDataList[i];
					}
				}
				for (int j = 0; j < 4; j++)
				{
					ArmorySetModel.eArmorySetType eArmorySetType = (ArmorySetModel.eArmorySetType)j;
					if (!GlobalArmoryData._instance._tabDataDic.ContainsKey(eArmorySetType))
					{
						GlobalArmoryData.ArmoryTabData armoryTabData = new GlobalArmoryData.ArmoryTabData();
						armoryTabData.type = eArmorySetType;
						armoryTabData.tieredFilters = new List<ModelLoader.Filter>();
						armoryTabData.tieredLegendaryFilters = new List<ModelLoader.Filter>();
						GlobalArmoryData._instance.tabDataList.Add(armoryTabData);
						GlobalArmoryData._instance._tabDataDic[eArmorySetType] = armoryTabData;
					}
				}
			}
			return GlobalArmoryData._instance;
		}
	}

	// Token: 0x170002A5 RID: 677
	// (get) Token: 0x06001252 RID: 4690 RVA: 0x0008C41C File Offset: 0x0008A61C
	public int MaxTier
	{
		get
		{
			return Hub.Instance.GetManager<FusionGlobalSettingsManager>().Settings.ArmoryTierCap;
		}
	}

	// Token: 0x06001253 RID: 4691 RVA: 0x0008C434 File Offset: 0x0008A634
	public BlueprintModel GetBlueprintForModel(ArmorySetModel model)
	{
		return this.GetBlueprintForModel(model.GetId());
	}

	// Token: 0x06001254 RID: 4692 RVA: 0x0008C444 File Offset: 0x0008A644
	public BlueprintModel GetBlueprintForModel(int id)
	{
		return ModelLoader.Instance.GetByIndex<BlueprintModel>(this.BlueprintIndex, id);
	}

	// Token: 0x06001255 RID: 4693 RVA: 0x0008C458 File Offset: 0x0008A658
	public void GetArmoryListData(ArmorySetModel.eArmorySetType type, int bookmarkModelId, out GlobalArmoryData.ArmoryListData result)
	{
		CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
		int maxTier = this.MaxTier;
		int num = type.NumPerPage();
		GlobalArmoryData.ArmoryTabData armoryTabData = this._tabDataDic[type];
		result = default(GlobalArmoryData.ArmoryListData);
		armoryTabData.GetAllModelsForTier(maxTier, out result.models, out result.bookmarks);
		result.totalSlots = armoryTabData.GetNumItemsForTier(maxTier);
		switch (type)
		{
		case ArmorySetModel.eArmorySetType.Armor:
			result.discoveredSlots = currentRecord.ArmoryRecord.DiscoveredGearCount;
			result.completedSlots = currentRecord.ArmoryRecord.CompletedGearCount;
			break;
		case ArmorySetModel.eArmorySetType.Weapon:
			result.discoveredSlots = currentRecord.ArmoryRecord.DiscoveredWeaponCount;
			result.completedSlots = currentRecord.ArmoryRecord.CompletedWeaponCount;
			break;
		case ArmorySetModel.eArmorySetType.Crew:
			result.discoveredSlots = currentRecord.ArmoryRecord.DiscoveredCrewCount;
			result.completedSlots = currentRecord.ArmoryRecord.CompletedCrewCount;
			break;
		case ArmorySetModel.eArmorySetType.Ability:
			result.discoveredSlots = currentRecord.ArmoryRecord.DiscoveredAbilityCount;
			result.completedSlots = currentRecord.ArmoryRecord.DiscoveredAbilityCount;
			break;
		}
		int num2 = result.models.IndexOf(bookmarkModelId);
		result.requestedSetBookmark = ((num2 != -1) ? (num2 / num) : 0);
	}

	// Token: 0x06001256 RID: 4694 RVA: 0x0008C590 File Offset: 0x0008A790
	public List<int> GetArmoryModelIDs(ArmorySetModel.eArmorySetType type, bool meta = false)
	{
		int maxTier = this.MaxTier;
		List<int> result = null;
		List<int> list = null;
		if (type == ArmorySetModel.eArmorySetType.Armor && meta)
		{
			this.metaGearTabData.GetAllModelsForTier(maxTier, out result, out list);
		}
		else
		{
			this._tabDataDic[type].GetAllModelsForTier(maxTier, out result, out list);
		}
		return result;
	}

	// Token: 0x04000E34 RID: 3636
	public const int NumPerPage = 6;

	// Token: 0x04000E35 RID: 3637
	private static GlobalArmoryData _instance;

	// Token: 0x04000E36 RID: 3638
	public List<GlobalArmoryData.ArmoryTabData> tabDataList;

	// Token: 0x04000E37 RID: 3639
	public GlobalArmoryData.ArmoryTabData metaGearTabData = new GlobalArmoryData.ArmoryTabData();

	// Token: 0x04000E38 RID: 3640
	private Dictionary<ArmorySetModel.eArmorySetType, GlobalArmoryData.ArmoryTabData> _tabDataDic;

	// Token: 0x04000E39 RID: 3641
	public ModelLoader.Index BlueprintIndex = new ModelLoader.Index();

	// Token: 0x02000213 RID: 531
	[System.Serializable]
	public class ArmoryTabData
	{
		// Token: 0x06001258 RID: 4696 RVA: 0x0008C5E8 File Offset: 0x0008A7E8
		public void GetAllModelsForTier(int tier, out List<int> models, out List<int> bookmarks)
		{
			models = new List<int>();
			bookmarks = new List<int>();
			int num = this.type.NumPerPage();
			int num2 = Mathf.Min(tier, this.tieredFilters.Count);
			for (int i = 0; i < num2; i++)
			{
				bookmarks.Add(models.Count / num);
				models.AddRange(this.tieredFilters[i].Get());
			}
			if (this.tieredLegendaryFilters.Count > 0)
			{
				bookmarks.Add(models.Count / num);
				num2 = Mathf.Min(tier, this.tieredLegendaryFilters.Count);
				for (int j = 0; j < num2; j++)
				{
					models.AddRange(this.tieredLegendaryFilters[j].Get());
				}
			}
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x0008C6B8 File Offset: 0x0008A8B8
		public int GetNumItemsForTier(int tier)
		{
			int num = 0;
			int num2 = Mathf.Min(tier, this.slotCount.Count);
			for (int i = 0; i < num2; i++)
			{
				num += this.slotCount[i];
			}
			return num;
		}

		// Token: 0x04000E3A RID: 3642
		public ArmorySetModel.eArmorySetType type;

		// Token: 0x04000E3B RID: 3643
		public List<ModelLoader.Filter> tieredFilters;

		// Token: 0x04000E3C RID: 3644
		public List<ModelLoader.Filter> tieredLegendaryFilters;

		// Token: 0x04000E3D RID: 3645
		public List<int> slotCount;
	}

	// Token: 0x02000214 RID: 532
	public struct ArmoryListData
	{
		// Token: 0x04000E3E RID: 3646
		public List<int> models;

		// Token: 0x04000E3F RID: 3647
		public List<int> bookmarks;

		// Token: 0x04000E40 RID: 3648
		public int requestedSetBookmark;

		// Token: 0x04000E41 RID: 3649
		public int discoveredSlots;

		// Token: 0x04000E42 RID: 3650
		public int completedSlots;

		// Token: 0x04000E43 RID: 3651
		public int totalSlots;
	}
}
