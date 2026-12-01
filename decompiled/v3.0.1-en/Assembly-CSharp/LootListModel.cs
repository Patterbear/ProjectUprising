using System;
using System.Collections.Generic;
using EB.Sparx;
using Pathfinding.RVO;
using UnityEngine;

// Token: 0x02000594 RID: 1428
[TestWith("LootListTests")]
[Serializable]
public class LootListModel : BaseDataModel
{
	// Token: 0x17000690 RID: 1680
	// (get) Token: 0x06002E21 RID: 11809 RVA: 0x0010B670 File Offset: 0x00109870
	public string displayNameLocalizationKey
	{
		get
		{
			return string.Format("ID_LOOTLIST_{0}", this.GetName());
		}
	}

	// Token: 0x17000691 RID: 1681
	// (get) Token: 0x06002E22 RID: 11810 RVA: 0x0010B684 File Offset: 0x00109884
	public string localizationFile
	{
		get
		{
			return "items";
		}
	}

	// Token: 0x17000692 RID: 1682
	// (get) Token: 0x06002E23 RID: 11811 RVA: 0x0010B68C File Offset: 0x0010988C
	// (set) Token: 0x06002E24 RID: 11812 RVA: 0x0010B6AC File Offset: 0x001098AC
	public LootListExporter LootListExporter
	{
		get
		{
			if (this._exporter == null)
			{
				this._exporter = new LootListExporter(this);
			}
			return this._exporter;
		}
		set
		{
			this._exporter = value;
		}
	}

	// Token: 0x17000693 RID: 1683
	// (get) Token: 0x06002E25 RID: 11813 RVA: 0x0010B6B8 File Offset: 0x001098B8
	public string GetIconPath
	{
		get
		{
			if (!string.IsNullOrEmpty(this.iconRef.fileName))
			{
				return this.iconRef.fileName;
			}
			return "Bundles/UI/UI_HD/Icon_AwardedItemUnknown.png";
		}
	}

	// Token: 0x17000694 RID: 1684
	// (get) Token: 0x06002E26 RID: 11814 RVA: 0x0010B6EC File Offset: 0x001098EC
	public string DisplayName
	{
		get
		{
			if (!string.IsNullOrEmpty(this.displayName))
			{
				return this.displayName;
			}
			return this.listName;
		}
	}

	// Token: 0x17000695 RID: 1685
	// (get) Token: 0x06002E27 RID: 11815 RVA: 0x0010B70C File Offset: 0x0010990C
	public List<SpiritModel> FeaturedSpirits
	{
		get
		{
			return this.filter.GetFeaturedSpirits();
		}
	}

	// Token: 0x06002E28 RID: 11816 RVA: 0x0010B71C File Offset: 0x0010991C
	public override string GetName()
	{
		return this.listName;
	}

	// Token: 0x06002E29 RID: 11817 RVA: 0x0010B724 File Offset: 0x00109924
	public override void SetName(string newName)
	{
		if (this.listName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.listName = newName;
	}

	// Token: 0x06002E2A RID: 11818 RVA: 0x0010B744 File Offset: 0x00109944
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06002E2B RID: 11819 RVA: 0x0010B74C File Offset: 0x0010994C
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x06002E2C RID: 11820 RVA: 0x0010B768 File Offset: 0x00109968
	public static void DropLoot(List<SocketData.DropData> drops, Transform referenceTransform, Simulator rvoSimulator, FlippyComponent.FlippyDistributionArc distributionArc, float distributionDistance)
	{
		if (rvoSimulator == null)
		{
			DebugSystem.LogError("Could not drop loot, RVO Sim is null");
			return;
		}
		DungeonTelemetryManager dungeonTelemetryManager = DungeonTelemetryManager.Current();
		int num = 0;
		foreach (SocketData.DropData dropData in drops)
		{
			Vector3 distributedFlippyPosition = FlippyComponent.GetDistributedFlippyPosition(referenceTransform, num, rvoSimulator, distributionArc, distributionDistance);
			FlippyComponent flippyComponent = null;
			DebugSystem.Log("Drop.SpiritId = " + dropData.SpiritId, LogType.Log);
			DebugSystem.Log("Drop.Gold = " + dropData.Gold, LogType.Log);
			if (dropData.Gold > 0)
			{
				GameObject gameObject = (GameObject)ObjectManager.instance.GetNext("Bundles/VFX/FX_Gold_Drop", distributedFlippyPosition, Quaternion.identity, string.Empty);
				FusionAudio.PostEvent(FusionAudio.eEvent.SFX_Loot_Gold_Dropped, gameObject);
				flippyComponent = gameObject.GetComponent<FlippyComponent>();
				if (flippyComponent != null)
				{
					flippyComponent.SetGold(dropData.Gold);
				}
			}
			else if (dropData.SpiritId == 0)
			{
				ItemInstance itemInstance = new ItemInstance(dropData.ItemId, (eItemRarity)dropData.Rarity, dropData.AffixIds);
				itemInstance.PowerUpLevel = dropData.PowerUpLevel;
				itemInstance.UID = dropData.Uid;
				if (itemInstance != null && itemInstance.Model != null)
				{
					itemInstance.IsNewInDungeon = true;
					DebugSystem.Log("Dropped: " + itemInstance.Model.itemName, LogType.Log);
					DebugSystem.Log("Rarity: " + itemInstance.Rarity.ToString(), LogType.Log);
					DebugSystem.Log("Affixes:", LogType.Log);
					foreach (int num2 in itemInstance.AffixIds)
					{
						DebugSystem.Log(ItemAffixCatalog.Instance.GetModel(num2).affixName, LogType.Log);
					}
					GameObject gameObject2 = (GameObject)ObjectManager.instance.GetNext("Bundles/VFX/FX_Treasure_Flippy", distributedFlippyPosition, Quaternion.identity, string.Empty);
					flippyComponent = gameObject2.GetComponent<FlippyComponent>();
					if (flippyComponent != null)
					{
						flippyComponent.SetItem(itemInstance);
					}
				}
			}
			else
			{
				SpiritInstance spiritInstance = new SpiritInstance(dropData.SpiritId, dropData.Level, dropData.AffixIds);
				spiritInstance.UID = dropData.Uid;
				DebugSystem.Log("Dropped spirit: " + spiritInstance.Model.internalName, LogType.Log);
				GameObject gameObject3 = (GameObject)ObjectManager.instance.GetNext("Bundles/VFX/FX_Treasure_Flippy", distributedFlippyPosition, Quaternion.identity, string.Empty);
				flippyComponent = gameObject3.GetComponent<FlippyComponent>();
				DebugSystem.Log("Affixes:", LogType.Log);
				foreach (int num3 in spiritInstance.AffixIds)
				{
					DebugSystem.Log(SpiritAffixCatalog.Instance.GetModel(num3).affixName, LogType.Log);
				}
				if (flippyComponent != null)
				{
					flippyComponent.SetSpirit(spiritInstance);
				}
			}
			if (dungeonTelemetryManager != null && flippyComponent != null)
			{
				dungeonTelemetryManager.CountDrop(flippyComponent.type);
			}
			num++;
		}
	}

	// Token: 0x17000696 RID: 1686
	// (get) Token: 0x06002E2D RID: 11821 RVA: 0x0010BAF8 File Offset: 0x00109CF8
	public override bool ShouldBeExported
	{
		get
		{
			return !this.isChildOnly;
		}
	}

	// Token: 0x06002E2E RID: 11822 RVA: 0x0010BB04 File Offset: 0x00109D04
	public override OrderedHashtable GetServerData()
	{
		return base.GetServerData();
	}

	// Token: 0x06002E2F RID: 11823 RVA: 0x0010BB1C File Offset: 0x00109D1C
	public OrderedHashtable GetServerDataNoWeights()
	{
		return new OrderedHashtable();
	}

	// Token: 0x06002E30 RID: 11824 RVA: 0x0010BB30 File Offset: 0x00109D30
	public List<LootListFilter.LootDistribution> GetFirstQualifyingLootDistribution()
	{
		List<LootListFilter.LootDistribution> firstQualifyingLootDistribution = this.LootListExporter.GetFirstQualifyingLootDistribution();
		this.LootListExporter = null;
		return firstQualifyingLootDistribution;
	}

	// Token: 0x040036BC RID: 14012
	[ServerData]
	public string listName = "New Loot List";

	// Token: 0x040036BD RID: 14013
	public int id;

	// Token: 0x040036BE RID: 14014
	public float classGuarenteeRate;

	// Token: 0x040036BF RID: 14015
	public LootListFilter filter;

	// Token: 0x040036C0 RID: 14016
	public LootListModel.eLootListType lootListType;

	// Token: 0x040036C1 RID: 14017
	public bool isChildOnly;

	// Token: 0x040036C2 RID: 14018
	public string displayName = string.Empty;

	// Token: 0x040036C3 RID: 14019
	public eItemRarity itemRarity = eItemRarity.Invalid;

	// Token: 0x040036C4 RID: 14020
	public int spiritRarity;

	// Token: 0x040036C5 RID: 14021
	public string iconName;

	// Token: 0x040036C6 RID: 14022
	public ResourcesReference iconRef;

	// Token: 0x040036C7 RID: 14023
	private LootListExporter _exporter;

	// Token: 0x02000595 RID: 1429
	public enum eLootListType
	{
		// Token: 0x040036C9 RID: 14025
		Spirit,
		// Token: 0x040036CA RID: 14026
		Equipment
	}
}
