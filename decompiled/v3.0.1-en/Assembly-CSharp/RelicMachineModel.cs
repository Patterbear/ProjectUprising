using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x020008D4 RID: 2260
public class RelicMachineModel
{
	// Token: 0x17000AB6 RID: 2742
	// (get) Token: 0x0600435D RID: 17245 RVA: 0x00160E94 File Offset: 0x0015F094
	public string GroupName
	{
		get
		{
			return this._groupName;
		}
	}

	// Token: 0x17000AB7 RID: 2743
	// (get) Token: 0x0600435E RID: 17246 RVA: 0x00160E9C File Offset: 0x0015F09C
	public int HighestRarity
	{
		get
		{
			if (this.highestRarityFeatured < 0)
			{
				List<RelicMachineModel.RelicReward> gear = this.GetGear();
				for (int i = 0; i < gear.Count; i++)
				{
					if (gear[i].GetGearInstance() != null)
					{
						int starDisplayRarityValue = gear[i].GetGearInstance().StarDisplayRarityValue;
						if (starDisplayRarityValue > this.highestRarityFeatured)
						{
							this.highestRarityFeatured = starDisplayRarityValue;
						}
					}
				}
			}
			return this.highestRarityFeatured;
		}
	}

	// Token: 0x17000AB8 RID: 2744
	// (get) Token: 0x0600435F RID: 17247 RVA: 0x00160F18 File Offset: 0x0015F118
	public GachaSet GachaSet
	{
		get
		{
			return this._gachaSet;
		}
	}

	// Token: 0x17000AB9 RID: 2745
	// (get) Token: 0x06004360 RID: 17248 RVA: 0x00160F20 File Offset: 0x0015F120
	public GachaBox GachaBox
	{
		get
		{
			return this._gachaBox;
		}
	}

	// Token: 0x17000ABA RID: 2746
	// (get) Token: 0x06004361 RID: 17249 RVA: 0x00160F28 File Offset: 0x0015F128
	public string SparxPaymentString
	{
		get
		{
			if (this.hardCurrencyCost > 0)
			{
				return "hc";
			}
			return "sc";
		}
	}

	// Token: 0x17000ABB RID: 2747
	// (get) Token: 0x06004362 RID: 17250 RVA: 0x00160F44 File Offset: 0x0015F144
	public int Cost
	{
		get
		{
			if (this.hardCurrencyCost > 0)
			{
				return this.hardCurrencyCost;
			}
			return this.socialCurrencyCost;
		}
	}

	// Token: 0x17000ABC RID: 2748
	// (get) Token: 0x06004363 RID: 17251 RVA: 0x00160F60 File Offset: 0x0015F160
	public ProfileManager.eCurrencyType CurrencyType
	{
		get
		{
			if (this.hardCurrencyCost > 0)
			{
				return ProfileManager.eCurrencyType.Hard;
			}
			return ProfileManager.eCurrencyType.Social;
		}
	}

	// Token: 0x17000ABD RID: 2749
	// (get) Token: 0x06004364 RID: 17252 RVA: 0x00160F74 File Offset: 0x0015F174
	public int NumAvailableTries
	{
		get
		{
			int num = 0;
			int num2 = 0;
			if (this.hardCurrencyCost != 0)
			{
				num = this.hardCurrencyCost;
				num2 = ProfileManager.Instance.HardCurrency;
			}
			else if (this.socialCurrencyCost != 0)
			{
				num = this.socialCurrencyCost;
				num2 = ProfileManager.Instance.SocialCurrency;
			}
			return Mathf.Max((int)Mathf.Floor((float)(num2 / num)), 0);
		}
	}

	// Token: 0x17000ABE RID: 2750
	// (get) Token: 0x06004365 RID: 17253 RVA: 0x00160FD4 File Offset: 0x0015F1D4
	public int BalanceInMachineCurrency
	{
		get
		{
			ResourcesManager resourcesManager = Hub.Instance.ResourcesManager;
			resourcesManager.Fetch();
			if (this.hardCurrencyCost != 0)
			{
				return (int)resourcesManager.GetAmount("hc");
			}
			if (this.socialCurrencyCost != 0)
			{
				return (int)resourcesManager.GetAmount("sc");
			}
			return 0;
		}
	}

	// Token: 0x06004366 RID: 17254 RVA: 0x00161028 File Offset: 0x0015F228
	public List<RelicMachineModel.RelicReward> GetGear()
	{
		HashSet<RelicMachineModel.RelicReward> hashSet = new HashSet<RelicMachineModel.RelicReward>();
		if (this._gear != null)
		{
			for (int i = 0; i < this._gear.Count; i++)
			{
				hashSet.Add(this._gear[i]);
			}
		}
		return new List<RelicMachineModel.RelicReward>(hashSet);
	}

	// Token: 0x06004367 RID: 17255 RVA: 0x0016107C File Offset: 0x0015F27C
	public void LoadFromGachaSet(string groupName, GachaSet gachaSet, int index = 0)
	{
		this._groupName = groupName;
		this._gachaSet = gachaSet;
		this._gachaBox = null;
		if (this._gachaSet != null && this._gachaSet.Boxes.Count > index)
		{
			this._gachaBox = this._gachaSet.Boxes[index];
		}
		this.displayName = string.Format("ID_RELICMACHINENAME_{0}", groupName);
		this.description = string.Format("ID_RELICMACHINEDESCRIPTION_{0}", groupName.ToUpper());
		this.shortDescription = string.Format("ID_RELICMACHINESHORTDESCRIPTION_{0}", groupName.ToUpper());
		if (this._gachaBox != null)
		{
			if (!string.IsNullOrEmpty(this._gachaBox.DisplayName))
			{
				this.displayName = this._gachaBox.DisplayName;
			}
			if (!string.IsNullOrEmpty(this._gachaBox.Description))
			{
				this.description = this._gachaBox.Description;
			}
			if (!string.IsNullOrEmpty(this._gachaBox.BannerText))
			{
				this.bannerText = this._gachaBox.BannerText;
			}
			this.hardCurrencyCost = this._gachaBox.HardCurrency.Cost;
			this.socialCurrencyCost = this._gachaBox.SoftCurrency.Cost;
			this._gear = new List<RelicMachineModel.RelicReward>();
			if (this._gachaBox.FeaturedPrizes != null && this._gachaBox.FeaturedPrizes.Count > 0)
			{
				for (int i = 0; i < this._gachaBox.FeaturedPrizes.Count; i++)
				{
					RedeemerItem redeemer = this._gachaBox.FeaturedPrizes[i];
					if (redeemer.GetPrizeType() != PrizeData.PrizeType.LootList)
					{
						this._gear.Add(new RelicMachineModel.RelicReward(redeemer));
					}
					else
					{
						DebugSystem.LogError("Gacha box is using loot list prize. This is deprecated!");
					}
				}
			}
			else if (this._gachaBox.PossiblePrizes != null && this._gachaBox.PossiblePrizes.Count > 0)
			{
				for (int j = 0; j < this._gachaBox.PossiblePrizes.Count; j++)
				{
					RedeemerItem redeemer2 = this._gachaBox.PossiblePrizes[j];
					if (redeemer2.GetPrizeType() != PrizeData.PrizeType.LootList)
					{
						this._gear.Add(new RelicMachineModel.RelicReward(redeemer2));
					}
					else
					{
						DebugSystem.LogError("Gacha box is using loot list prize. This is deprecated!");
					}
				}
			}
		}
	}

	// Token: 0x06004368 RID: 17256 RVA: 0x001612D8 File Offset: 0x0015F4D8
	public static RelicMachineModel CreateFromGachaSet(string groupName, GachaSet gachaSet, int index = 0)
	{
		RelicMachineModel relicMachineModel = new RelicMachineModel();
		relicMachineModel.LoadFromGachaSet(groupName, gachaSet, index);
		return relicMachineModel;
	}

	// Token: 0x040049BB RID: 18875
	public string displayName = "New Relic Machine";

	// Token: 0x040049BC RID: 18876
	public string shortDescription = string.Empty;

	// Token: 0x040049BD RID: 18877
	public string description = string.Empty;

	// Token: 0x040049BE RID: 18878
	public string bannerText = string.Empty;

	// Token: 0x040049BF RID: 18879
	public int hardCurrencyCost;

	// Token: 0x040049C0 RID: 18880
	public int socialCurrencyCost;

	// Token: 0x040049C1 RID: 18881
	private List<RelicMachineModel.RelicReward> _gear;

	// Token: 0x040049C2 RID: 18882
	private GachaSet _gachaSet;

	// Token: 0x040049C3 RID: 18883
	private GachaBox _gachaBox;

	// Token: 0x040049C4 RID: 18884
	private string _groupName;

	// Token: 0x040049C5 RID: 18885
	private int highestRarityFeatured = -1;

	// Token: 0x020008D5 RID: 2261
	public struct RelicReward
	{
		// Token: 0x06004369 RID: 17257 RVA: 0x001612F8 File Offset: 0x0015F4F8
		public RelicReward(RedeemerItem redeemer)
		{
			this._redeemer = redeemer;
			this._model = null;
		}

		// Token: 0x0600436A RID: 17258 RVA: 0x00161308 File Offset: 0x0015F508
		public RelicReward(GearModel model)
		{
			this._model = model;
			this._redeemer = null;
		}

		// Token: 0x0600436B RID: 17259 RVA: 0x00161318 File Offset: 0x0015F518
		public RewardIcon CreateRewardIcon(GameObject parent)
		{
			RewardIcon rewardIcon = null;
			if (this._redeemer != null)
			{
				GearModel prizeGear = this._redeemer.GetPrizeGear();
				if (prizeGear != null)
				{
					rewardIcon = RewardIcon.Create(parent, prizeGear);
				}
			}
			else if (this._model != null)
			{
				rewardIcon = RewardIcon.Create(parent, this._model);
			}
			if (rewardIcon != null)
			{
				FusionDragDropItem componentInChildren = rewardIcon.GetComponentInChildren<FusionDragDropItem>();
				if (componentInChildren != null)
				{
					componentInChildren.enabled = false;
				}
			}
			return rewardIcon;
		}

		// Token: 0x0600436C RID: 17260 RVA: 0x001613A4 File Offset: 0x0015F5A4
		public void ReplaceRewardIcon(RewardIcon icon)
		{
			if (this._redeemer != null)
			{
				GearModel prizeGear = this._redeemer.GetPrizeGear();
				if (prizeGear != null)
				{
					icon.SetGearModel(prizeGear, this._redeemer.Quantity);
				}
			}
			else if (this._model != null)
			{
				icon.SetGearModel(this._model, 1);
			}
		}

		// Token: 0x0600436D RID: 17261 RVA: 0x00161410 File Offset: 0x0015F610
		public GearInstance GetGearInstance()
		{
			if (this._redeemer != null)
			{
				GearInstance gearInstance = this._redeemer.GetPrizeGearInstance();
				if (gearInstance == null)
				{
					GearModel prizeGear = this._redeemer.GetPrizeGear();
					gearInstance = this.InstanceFromModel(prizeGear);
				}
				return gearInstance;
			}
			if (this._model != null)
			{
				return this.InstanceFromModel(this._model);
			}
			return null;
		}

		// Token: 0x0600436E RID: 17262 RVA: 0x00161478 File Offset: 0x0015F678
		private GearInstance InstanceFromModel(GearModel model)
		{
			if (model != null)
			{
				if (model is SpiritModel)
				{
					return new SpiritInstance(model as SpiritModel);
				}
				if (model is ItemModel)
				{
					return new ItemInstance(model as ItemModel);
				}
			}
			return null;
		}

		// Token: 0x0600436F RID: 17263 RVA: 0x001614B8 File Offset: 0x0015F6B8
		public override bool Equals(object obj)
		{
			RelicMachineModel.RelicReward relicReward = (RelicMachineModel.RelicReward)obj;
			if (relicReward._model != this._model)
			{
				return false;
			}
			if (relicReward._redeemer != null && this._redeemer != null)
			{
				return relicReward._redeemer.Data == this._redeemer.Data;
			}
			return relicReward._redeemer == this._redeemer;
		}

		// Token: 0x06004370 RID: 17264 RVA: 0x00161538 File Offset: 0x0015F738
		public override int GetHashCode()
		{
			int num = (!(this._model != null)) ? 0 : this._model.GetHashCode();
			int num2 = (!(this._redeemer != null)) ? 0 : this._redeemer.Data.GetHashCode();
			return num ^ num2;
		}

		// Token: 0x040049C6 RID: 18886
		private RedeemerItem _redeemer;

		// Token: 0x040049C7 RID: 18887
		private GearModel _model;
	}
}
