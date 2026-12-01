using System;
using UnityEngine;

// Token: 0x020004B4 RID: 1204
[Serializable]
public class ShardModel : GearModel
{
	// Token: 0x1700057D RID: 1405
	// (get) Token: 0x0600271D RID: 10013 RVA: 0x000E91AC File Offset: 0x000E73AC
	public override eGearType GearType
	{
		get
		{
			return eGearType.Shard;
		}
	}

	// Token: 0x1700057E RID: 1406
	// (get) Token: 0x0600271E RID: 10014 RVA: 0x000E91B0 File Offset: 0x000E73B0
	public string RewardTexturePath
	{
		get
		{
			return (this.rewardIconTexture != null && !(this.rewardIconTexture.fileName == string.Empty)) ? this.rewardIconTexture.fileName : this.iconTexture.fileName;
		}
	}

	// Token: 0x1700057F RID: 1407
	// (get) Token: 0x0600271F RID: 10015 RVA: 0x000E9200 File Offset: 0x000E7400
	public override string TexturePath
	{
		get
		{
			return this.iconTexture.fileName;
		}
	}

	// Token: 0x17000580 RID: 1408
	// (get) Token: 0x06002720 RID: 10016 RVA: 0x000E9210 File Offset: 0x000E7410
	public override string DefaultSpriteName
	{
		get
		{
			return "Icon_AwardedItemUnknown";
		}
	}

	// Token: 0x17000581 RID: 1409
	// (get) Token: 0x06002721 RID: 10017 RVA: 0x000E9218 File Offset: 0x000E7418
	public override string DisplayName
	{
		get
		{
			return this.displayName;
		}
	}

	// Token: 0x06002722 RID: 10018 RVA: 0x000E9220 File Offset: 0x000E7420
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x06002723 RID: 10019 RVA: 0x000E9228 File Offset: 0x000E7428
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x06002724 RID: 10020 RVA: 0x000E9248 File Offset: 0x000E7448
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06002725 RID: 10021 RVA: 0x000E9250 File Offset: 0x000E7450
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x0400316D RID: 12653
	public int id;

	// Token: 0x0400316E RID: 12654
	[Parameter("Internal Name", "Basics")]
	[ServerData]
	public string internalName = "Shard/New Shard";

	// Token: 0x0400316F RID: 12655
	[Localized(false)]
	[Parameter("Display Name", "Basics")]
	public string displayName;

	// Token: 0x04003170 RID: 12656
	[Localized(false)]
	[Parameter("Description", "Basics")]
	public string description;

	// Token: 0x04003171 RID: 12657
	[Parameter("Icon", "Art")]
	[ResourcesReference(typeof(Texture2D), false)]
	public ResourcesReference iconTexture;

	// Token: 0x04003172 RID: 12658
	[Parameter("Reward Icon", "Art")]
	[ResourcesReference(typeof(Texture2D), false)]
	public ResourcesReference rewardIconTexture;

	// Token: 0x04003173 RID: 12659
	[Parameter("Max Limit", "Details")]
	[ServerData]
	public int maximumLimit = 999;

	// Token: 0x04003174 RID: 12660
	[ServerData]
	[Parameter("Is Master Shard", "Details")]
	public bool isMasterShard;
}
