using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000925 RID: 2341
[Tutorial("Armory", null, null, false, -1, null)]
public class UIArmory : FusionScreenUI
{
	// Token: 0x17000BC5 RID: 3013
	// (get) Token: 0x06004698 RID: 18072 RVA: 0x0016B97C File Offset: 0x00169B7C
	public static bool IsUnlocked
	{
		get
		{
			return GameEngine.Instance.AreBundlesAvailable && GlobalUIData.Instance.allowArmoryCondition.EvaluateCondition();
		}
	}

	// Token: 0x17000BC6 RID: 3014
	// (get) Token: 0x06004699 RID: 18073 RVA: 0x0016B9B0 File Offset: 0x00169BB0
	// (set) Token: 0x0600469A RID: 18074 RVA: 0x0016B9B8 File Offset: 0x00169BB8
	public bool DoneClaimingRewards { get; set; }

	// Token: 0x0600469B RID: 18075 RVA: 0x0016B9C4 File Offset: 0x00169BC4
	public void GoToTierName()
	{
		if (this._pageOpenOnInit >= 0)
		{
			this.armory.SetCurrentPage(this._pageOpenOnInit, false);
			this._highestRarityModel = null;
			this._pageOpenOnInit = -1;
		}
		else
		{
			int index = this.tierSelectionList.items.IndexOf(this.tierSelectionList.value);
			this.armory.SetCurrentPage(this._bookmarks[index], false);
		}
	}

	// Token: 0x0600469C RID: 18076 RVA: 0x0016BA38 File Offset: 0x00169C38
	public void OnPageChanged()
	{
		int index = 0;
		for (int i = 0; i < this._bookmarks.Count; i++)
		{
			if (this.armory.CurrentPage >= this._bookmarks[i])
			{
				index = i;
			}
		}
		this.tierSelectionList.GetComponentInChildren<UILabel>().text = this.tierSelectionList.items[index];
	}

	// Token: 0x0600469D RID: 18077 RVA: 0x0016BAA4 File Offset: 0x00169CA4
	private void Awake()
	{
		List<SecureCharacterRecordEntryArmory.ArmorySlot> newlyCompletedGear = CharacterManager.Instance.CurrentCharacter.ArmoryRecord.newlyCompletedGear;
		int num = -1;
		for (int i = 0; i < newlyCompletedGear.Count; i++)
		{
			int num2 = -1;
			GearModel gear = newlyCompletedGear[i].GetGear();
			if (gear is ItemModel)
			{
				num2 = (int)(gear as ItemModel).rarity;
			}
			else if (gear is SpiritModel)
			{
				num2 = (gear as SpiritModel).rarity;
			}
			if (num2 > num)
			{
				num = num2;
				this._highestRarityModel = gear;
			}
		}
		if (this._highestRarityModel != null)
		{
			if (this._highestRarityModel is ItemModel && (this._highestRarityModel as ItemModel).slot == eItemSlot.Weapon)
			{
				this.buttons.defaultSelection = 1;
			}
			else if (this._highestRarityModel is SpiritModel)
			{
				this.buttons.defaultSelection = 2;
			}
		}
		this.armory.onPageUpdated += this.OnPageChanged;
	}

	// Token: 0x0600469E RID: 18078 RVA: 0x0016BBB8 File Offset: 0x00169DB8
	private void Start()
	{
		this.buttons.onTabSelection += this.SetType;
		this.buttons.enabled = true;
	}

	// Token: 0x0600469F RID: 18079 RVA: 0x0016BBE0 File Offset: 0x00169DE0
	public override IEnumerator OnOpened()
	{
		yield return base.StartCoroutine(base.OnOpened());
		this.ClaimRewards();
		while (TutorialInstructionsUI.IsShowing)
		{
			yield return null;
		}
		base.StartCoroutine(this.ShowRewardModals());
		yield break;
	}

	// Token: 0x060046A0 RID: 18080 RVA: 0x0016BBFC File Offset: 0x00169DFC
	private void ClaimRewards()
	{
		if (this._armoryManager == null)
		{
			this._armoryManager = Hub.Instance.GetManager<SparxFusionArmoryManager>();
		}
		this._armoryManager.ClaimRewards(CharacterManager.Instance.CurrentCharacter.Id, delegate(eResponseCode response, Hashtable data)
		{
			if (this == null)
			{
				return;
			}
			if (response.CheckAndShowModal(null))
			{
				Hashtable hashtable = Dot.Object("armory", data, null);
				if (hashtable != null)
				{
					CharacterManager.Instance.CurrentCharacter.ArmoryRecord.Load(hashtable);
				}
				this._discoveryRedeemers = Dot.List<RedeemerItem>("discoveryPrizes", data, null, false);
				this._completionRedeemers = Dot.List<RedeemerItem>("completionPrizes", data, null, false);
				this._setCompletionRedeemers = Dot.List<RedeemerItem>("setCompletionPrizes", data, null, false);
				this._rewardedSets = new List<IDisplayableArmoryItem>();
				this._unrewardedSets = new List<IDisplayableArmoryItem>();
				this.ProcessPrizes("discoveryPrizeArmorySets", data, ref this._rewardedDiscovery);
				this.ProcessPrizes("discoveryPrizeAlreadyClaimed", data, ref this._unrewardedDiscovery);
				this.ProcessPrizes("completionPrizeArmorySets", data, ref this._rewardedCompletion);
				this.ProcessPrizes("completionPrizesAlreadyClaimed", data, ref this._unrewardedCompletion);
				this.ProcessSets("setCompletionArmorySets", data, ref this._rewardedSets);
				this.ProcessSets("setCompletionPrizesAlreadyClaimed", data, ref this._unrewardedSets);
				this._doneClaimingRewards = true;
			}
		});
	}

	// Token: 0x060046A1 RID: 18081 RVA: 0x0016BC4C File Offset: 0x00169E4C
	private void ProcessPrizes(string rewardsObjectName, Hashtable data, ref List<GearModel> rewardedList)
	{
		ArrayList arrayList = Dot.Array(rewardsObjectName, data, null);
		if (arrayList != null)
		{
			for (int i = 0; i < arrayList.Count; i++)
			{
				object obj = arrayList[i];
				ArmorySetModel model = ArmorySetCatalog.Instance.GetModel(Dot.Integer("armorySetId", obj, 0));
				int slot = Dot.Integer("slot", obj, -1);
				if (model != null && slot != -1 && model.models != null && model.models.Count > 0)
				{
					List<GearModel> list = (model.Type != ArmorySetModel.eArmorySetType.Armor) ? ((model.Type != ArmorySetModel.eArmorySetType.Ability) ? model.models : new List<GearModel>
					{
						model.models[slot]
					}) : model.models.FindAll((GearModel m) => GearUtils.GetSlot(m) == slot);
					if (list != null && list.Count > 0)
					{
						GearModel gearModel = list[0];
						if (gearModel != null && (rewardedList == null || !rewardedList.Contains(gearModel)))
						{
							if (rewardedList == null)
							{
								rewardedList = new List<GearModel>();
							}
							rewardedList.Add(gearModel);
						}
					}
				}
			}
		}
	}

	// Token: 0x060046A2 RID: 18082 RVA: 0x0016BDA8 File Offset: 0x00169FA8
	private void ProcessSets(string rewardsObjectName, Hashtable data, ref List<IDisplayableArmoryItem> rewardedList)
	{
		ArrayList arrayList = Dot.Array(rewardsObjectName, data, null);
		if (arrayList != null)
		{
			for (int i = 0; i < arrayList.Count; i++)
			{
				IDisplayableArmoryItem displayableArmoryItem = ModelLoader.Instance.GetDataModel<BaseDataModel>(int.Parse((string)arrayList[i])) as IDisplayableArmoryItem;
				if (displayableArmoryItem != null && (rewardedList == null || !rewardedList.Contains(displayableArmoryItem)))
				{
					if (rewardedList == null)
					{
						rewardedList = new List<IDisplayableArmoryItem>();
					}
					rewardedList.Add(displayableArmoryItem);
				}
			}
		}
	}

	// Token: 0x060046A3 RID: 18083 RVA: 0x0016BE2C File Offset: 0x0016A02C
	private IEnumerator ShowRewardModals()
	{
		bool goOn = false;
		UIArmoryRewardsModalModel model = new UIArmoryRewardsModalModel();
		model.action = delegate(eModalButtons button)
		{
			goOn = true;
		};
		model.isCompleted = false;
		while (!this._doneClaimingRewards)
		{
			yield return null;
		}
		if (this._rewardedDiscovery != null && this._rewardedDiscovery.Count > 0)
		{
			model.models = this._rewardedDiscovery;
			model.redeemers = this._discoveryRedeemers;
			model.CreateAndShow();
			goOn = false;
			while (!goOn)
			{
				yield return null;
			}
		}
		if (this._unrewardedDiscovery != null && this._unrewardedDiscovery.Count > 0)
		{
			model.models = this._unrewardedDiscovery;
			model.redeemers = null;
			model.CreateAndShow();
			goOn = false;
			while (!goOn)
			{
				yield return null;
			}
		}
		model.isCompleted = true;
		if (this._rewardedCompletion != null && this._rewardedCompletion.Count > 0)
		{
			model.models = this._rewardedCompletion;
			model.redeemers = this._completionRedeemers;
			model.CreateAndShow();
			goOn = false;
			while (!goOn)
			{
				yield return null;
			}
		}
		if (this._unrewardedCompletion != null && this._unrewardedCompletion.Count > 0)
		{
			model.models = this._unrewardedCompletion;
			model.redeemers = null;
			model.CreateAndShow();
			goOn = false;
			while (!goOn)
			{
				yield return null;
			}
		}
		model.models = null;
		if (this._rewardedSets != null && this._rewardedSets.Count > 0)
		{
			model.redeemers = this._setCompletionRedeemers;
			for (int i = 0; i < this._rewardedSets.Count; i++)
			{
				model.setModel = (this._rewardedSets[i] as ArmorySetModel);
				model.CreateAndShow();
				goOn = false;
				while (!goOn)
				{
					yield return null;
				}
			}
		}
		if (this._unrewardedSets != null && this._unrewardedSets.Count > 0)
		{
			model.redeemers = null;
			for (int j = 0; j < this._unrewardedSets.Count; j++)
			{
				model.setModel = (this._unrewardedSets[j] as ArmorySetModel);
				model.CreateAndShow();
				goOn = false;
				while (!goOn)
				{
					yield return null;
				}
			}
		}
		model.redeemers = null;
		List<int> newlyCompletedSets = CharacterManager.Instance.CurrentCharacter.ArmoryRecord.newlyCompletedSets;
		HashSet<int> blueprintModalsShown = null;
		for (int completedSetIndex = 0; completedSetIndex < newlyCompletedSets.Count; completedSetIndex++)
		{
			ArmorySetModel set = ModelLoader.Instance.GetDataModel<ArmorySetModel>(newlyCompletedSets[completedSetIndex]);
			if (set != null)
			{
				if (set.Type == ArmorySetModel.eArmorySetType.Armor)
				{
					model.setModel = set;
					model.blueprintModel = null;
					model.CreateAndShow();
					goOn = false;
					while (!goOn)
					{
						yield return null;
					}
				}
				else if (set.Type == ArmorySetModel.eArmorySetType.Weapon)
				{
					int blueprintID = GlobalArmoryData.Instance.BlueprintIndex.Get(newlyCompletedSets[completedSetIndex]);
					if (blueprintID != 0 && (blueprintModalsShown == null || !blueprintModalsShown.Contains(blueprintID)))
					{
						BlueprintModel blueprint = BlueprintCatalog.Instance.GetModel(blueprintID);
						if (blueprint != null && !blueprint.IsCompleteWithoutSets(newlyCompletedSets))
						{
							if (blueprintModalsShown == null)
							{
								blueprintModalsShown = new HashSet<int>();
							}
							blueprintModalsShown.Add(blueprintID);
							model.blueprintModel = blueprint;
							model.setModel = null;
							model.CreateAndShow();
							goOn = false;
							while (!goOn)
							{
								yield return null;
							}
						}
					}
				}
			}
		}
		CharacterManager.Instance.CurrentCharacter.ArmoryRecord.ClearNewlyCompleted();
		this.DoneClaimingRewards = true;
		yield break;
	}

	// Token: 0x060046A4 RID: 18084 RVA: 0x0016BE48 File Offset: 0x0016A048
	private void SetType(int type)
	{
		this.SetType((ArmorySetModel.eArmorySetType)type);
	}

	// Token: 0x060046A5 RID: 18085 RVA: 0x0016BE54 File Offset: 0x0016A054
	private void SetType(ArmorySetModel.eArmorySetType type)
	{
		if (this._currentArmorySetType != ArmorySetModel.eArmorySetType.Invalid)
		{
			ArmorySetModel.eArmorySetType lastArmorySetType = this._currentArmorySetType;
			base.PushStackAction(delegate
			{
				this.buttons.SetSelectionInternal((int)lastArmorySetType);
			});
		}
		if (this._currentArmorySetType == ArmorySetModel.eArmorySetType.Ability)
		{
			this.armory.onPageUpdated -= this.UpdateTitleLabel;
		}
		this._currentArmorySetType = type;
		if (this._currentArmorySetType == ArmorySetModel.eArmorySetType.Ability)
		{
			this.armory.onPageUpdated += this.UpdateTitleLabel;
		}
		int bookmarkModelId = 0;
		if (this._highestRarityModel != null)
		{
			if (!(this._highestRarityModel is ItemModel) || (this._highestRarityModel as ItemModel).slot == eItemSlot.Weapon)
			{
				bookmarkModelId = this._highestRarityModel.MainSet.MetaSet.GetId();
			}
			else
			{
				bookmarkModelId = this._highestRarityModel.MainSet.GetId();
			}
		}
		GlobalArmoryData.ArmoryListData armoryListData;
		GlobalArmoryData.Instance.GetArmoryListData(this._currentArmorySetType, bookmarkModelId, out armoryListData);
		this.armory.SetItems(armoryListData.models, false, type == ArmorySetModel.eArmorySetType.Ability);
		this._bookmarks = armoryListData.bookmarks;
		this._pageOpenOnInit = armoryListData.requestedSetBookmark;
		string localizedName = type.GetLocalizedName();
		if (type == ArmorySetModel.eArmorySetType.Ability)
		{
			this.armory.SetItemsInPageFormat(localizedName);
		}
		else
		{
			this.armory.SetItemsInPageFormat(localizedName + " " + GlobalStringData.GetLocalizedString("ID_UIPREFAB_NUMBERRANGE", true));
		}
		this.armory.SetPageXOfYFormat(GlobalStringData.GetLocalizedString("ID_UIPREFAB_PAGEINDEX", true));
		this.discoveredLabel.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_AMT_OF_AMT", true), armoryListData.discoveredSlots, armoryListData.totalSlots);
		this.completedLabel.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_AMT_OF_AMT", true), armoryListData.completedSlots, armoryListData.totalSlots);
		this.discoveredContainer.SetActive(this._currentArmorySetType != ArmorySetModel.eArmorySetType.Ability);
		this.tierSelectionList.items.Clear();
		for (int i = 0; i < this._bookmarks.Count; i++)
		{
			if (i < this._bookmarks.Count - 1 || this._currentArmorySetType == ArmorySetModel.eArmorySetType.Crew)
			{
				this.tierSelectionList.items.Add(string.Format("ID_UI_ARMORY_Tier_{0}", i + 1));
			}
			else
			{
				this.tierSelectionList.items.Add("ID_UI_SPIRIT_RARITY_7");
			}
		}
		this.tierSelectionList.value = this.tierSelectionList.items[0];
		if (this.tierSelectionList.enabled)
		{
			this.armory.SetCurrentPage(0, false);
		}
		else
		{
			this.tierSelectionList.enabled = true;
		}
		this.UpdateTitleLabel();
	}

	// Token: 0x060046A6 RID: 18086 RVA: 0x0016C13C File Offset: 0x0016A33C
	private void UpdateTitleLabel()
	{
		if (this._currentArmorySetType == ArmorySetModel.eArmorySetType.Ability)
		{
			this.pageTitleLabel.LiteralText = this._currentArmorySetType.GetLocalizedName();
			ArmoryMetaSetModel model = ArmoryMetaSetCatalog.Instance.GetModel(this.armory.CurrentItemID);
			this.typeTitleLabel.LiteralText = GlobalStringData.GetLocalizedString(model.DisplayName, true);
		}
		else
		{
			this.pageTitleLabel.text = "ID_UI_ARMORY";
			this.typeTitleLabel.LiteralText = this._currentArmorySetType.GetLocalizedName();
		}
		this.typeTitleLabel.GetComponentInParent<UIFusionWidgetContainer>().Center();
		this.typeTitleLabel.GetComponentInParent<UIPanel>().IgnoreStatic(1);
	}

	// Token: 0x04004C02 RID: 19458
	private const string TierName = "ID_UI_ARMORY_Tier_{0}";

	// Token: 0x04004C03 RID: 19459
	public UILabel pageTitleLabel;

	// Token: 0x04004C04 RID: 19460
	public UILabel typeTitleLabel;

	// Token: 0x04004C05 RID: 19461
	public UIPaginatedArmory armory;

	// Token: 0x04004C06 RID: 19462
	public UITabButtons buttons;

	// Token: 0x04004C07 RID: 19463
	public UIPopupList tierSelectionList;

	// Token: 0x04004C08 RID: 19464
	public UILabel discoveredLabel;

	// Token: 0x04004C09 RID: 19465
	public UILabel completedLabel;

	// Token: 0x04004C0A RID: 19466
	public GameObject discoveredContainer;

	// Token: 0x04004C0B RID: 19467
	[DataModel(typeof(FlagsModel), "Wait for flag", false)]
	public int flagToWaitFor;

	// Token: 0x04004C0C RID: 19468
	private List<int> _bookmarks = new List<int>
	{
		0
	};

	// Token: 0x04004C0D RID: 19469
	private GearModel _highestRarityModel;

	// Token: 0x04004C0E RID: 19470
	private int _pageOpenOnInit = -1;

	// Token: 0x04004C0F RID: 19471
	private SparxFusionArmoryManager _armoryManager;

	// Token: 0x04004C10 RID: 19472
	private List<RedeemerItem> _discoveryRedeemers;

	// Token: 0x04004C11 RID: 19473
	private List<RedeemerItem> _completionRedeemers;

	// Token: 0x04004C12 RID: 19474
	private List<RedeemerItem> _setCompletionRedeemers;

	// Token: 0x04004C13 RID: 19475
	private List<GearModel> _rewardedDiscovery;

	// Token: 0x04004C14 RID: 19476
	private List<GearModel> _unrewardedDiscovery;

	// Token: 0x04004C15 RID: 19477
	private List<GearModel> _rewardedCompletion;

	// Token: 0x04004C16 RID: 19478
	private List<GearModel> _unrewardedCompletion;

	// Token: 0x04004C17 RID: 19479
	private List<IDisplayableArmoryItem> _rewardedSets;

	// Token: 0x04004C18 RID: 19480
	private List<IDisplayableArmoryItem> _unrewardedSets;

	// Token: 0x04004C19 RID: 19481
	private bool _doneClaimingRewards;

	// Token: 0x04004C1A RID: 19482
	private ArmorySetModel.eArmorySetType _currentArmorySetType = ArmorySetModel.eArmorySetType.Invalid;
}
