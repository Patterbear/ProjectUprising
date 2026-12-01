using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000AB3 RID: 2739
public class UISuccessDialogueXPWidget : UISuccessDialogueCountdownWidget
{
	// Token: 0x06005424 RID: 21540 RVA: 0x001B23F0 File Offset: 0x001B05F0
	public override bool ShouldDisplay()
	{
		GameObject gameObject = global::PlayerManager.LocalPlayerGameObject();
		MiscInventoryComponent miscInventoryComponent = (!(gameObject != null)) ? null : gameObject.GetComponent<MiscInventoryComponent>();
		return miscInventoryComponent != null && miscInventoryComponent.TemporaryXP > 0 && !miscInventoryComponent.IsAtMaxLevel;
	}

	// Token: 0x06005425 RID: 21541 RVA: 0x001B2440 File Offset: 0x001B0640
	protected override void InitializeValues()
	{
		this._isLevelUp = false;
		this._initStatsAmount = new List<float>();
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		if (null == playerController)
		{
			return;
		}
		CharacterRecord characterRecord = (CharacterManager.Instance == null) ? null : CharacterManager.Instance.CurrentCharacter;
		if (characterRecord == null)
		{
			return;
		}
		this._initialTotalValue = characterRecord.GeneralRecord.PreviousXP;
		this._initialGainedValue = characterRecord.GeneralRecord.xp - characterRecord.GeneralRecord.PreviousXP;
		this._currentLevel = MiscInventoryComponent.GetLevelFromXP(this._initialTotalValue);
		this._oldLevel = this._currentLevel;
		this._finalLevel = MiscInventoryComponent.GetLevelFromXP(this._initialGainedValue + this._initialTotalValue);
		this._isLevelUp = (this._finalLevel > this._oldLevel);
		string localizedString = GlobalStringData.GetLocalizedString("ID_UI_COLLECTED_XP", true);
		this.xpCollectedLabel.LiteralText = string.Format(localizedString, this._initialGainedValue.ToString());
		if (playerController.Stats != null)
		{
			Dictionary<string, float> dictionary = new Dictionary<string, float>();
			dictionary.Add("Level", (float)this._currentLevel);
			this._stats = playerController.Stats;
			CharacterModel characterModel = this._stats.CharacterModel;
			if (null != characterModel)
			{
				this._initStatsAmount.Add(characterModel.armorRatingFormula.CreateValue(dictionary).Value);
				this._initStatsAmount.Add(characterModel.damageFormula.CreateValue(dictionary).Value);
				this._initStatsAmount.Add(characterModel.maxHitPointsFormula.CreateValue(dictionary).Value);
			}
			this._initStatsAmount.Add((float)GlobalBalanceData.Instance.levelStaminaValues[this._currentLevel]);
			this._initStatsAmount.Add((float)GlobalBalanceData.Instance.levelAffinityValues[this._currentLevel]);
		}
		float num = (this._currentLevel != 1) ? ((float)MiscInventoryComponent.GetXPCapForLevel(this._currentLevel - 1)) : 0f;
		this.levelProgressBar.fillAmount = ((float)base._currentTotalValue - num) / ((float)MiscInventoryComponent.GetXPCapForLevel(this._currentLevel) - num);
		this._guildManager = Hub.Instance.GetManager<GuildManager>();
		if (this._guildManager != null && this._guildManager.CurrentGuild != null && this.nextGuildRankTitleLabel != null && this.nextGuildRankValueLabel != null)
		{
			GuildRankCurveData nextRank = this._guildManager.NextRank;
			if (nextRank == null)
			{
				this.nextGuildRankTitleLabel.gameObject.SetActive(false);
				this.nextGuildRankValueLabel.gameObject.SetActive(false);
			}
			else
			{
				this.nextGuildRankTitleLabel.gameObject.SetActive(true);
				this.nextGuildRankValueLabel.gameObject.SetActive(true);
				this.nextGuildRankValueLabel.LiteralText = nextRank.XpRequired.ToString();
			}
		}
		this.UpdateUI();
		this.soundFX = FusionAudio.eEvent.SFX_UI_Countdown_XP;
	}

	// Token: 0x06005426 RID: 21542 RVA: 0x001B273C File Offset: 0x001B093C
	protected override void OnBeginTweenFinished()
	{
		base.OnBeginTweenFinished();
		base.StartCoroutine(this.AnimateGuildXP());
	}

	// Token: 0x06005427 RID: 21543 RVA: 0x001B2754 File Offset: 0x001B0954
	protected override void OnUpdate()
	{
		int levelFromXP = MiscInventoryComponent.GetLevelFromXP(base._currentTotalValue);
		if (levelFromXP > this._currentLevel && this.levelUpVFXPrefab != null)
		{
			if (this._vfxGO == null)
			{
				this._vfxGO = NGUITools.AddChild(this.portraitSprite.gameObject, this.levelUpVFXPrefab.Value as GameObject);
				this._vfxGO.SetActive(true);
				NGUITools.SetLayer(this._vfxGO, LayerMask.NameToLayer("ParticleFX"));
			}
			if (this._vfxGO != null && this._vfxGO.GetComponent<ParticleSystem>() != null)
			{
				this._vfxGO.GetComponent<ParticleSystem>().Play(true);
			}
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_LevelUp, true);
			this._currentLevel = levelFromXP;
			this.UpdateUI();
		}
		MiscInventoryComponent.SetupLevelSliderAndLabel(base._currentTotalValue, this.levelProgressBar, this.totalValueLabel);
	}

	// Token: 0x06005428 RID: 21544 RVA: 0x001B2844 File Offset: 0x001B0A44
	protected override void PlayEndTween()
	{
		this.OnUpdate();
		if (this._isLevelUp)
		{
			base.StartCoroutine(this.CreateLevelUpModal());
		}
		else
		{
			base.PlayEndTween();
		}
	}

	// Token: 0x06005429 RID: 21545 RVA: 0x001B2870 File Offset: 0x001B0A70
	private IEnumerator CreateLevelUpModal()
	{
		yield return new WaitForSeconds(1.5f);
		GameObject prefab = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_LevelUpModal_Container");
		if (prefab != null)
		{
			GameObject modal = UIHierarchyHelper.Instance.LoadAndPlace(prefab, UIHierarchyHelper.eUIType.NewPanel, null);
			Assets.Unload(prefab);
			if (modal != null)
			{
				LevelUpModalController levelUpModal = modal.GetComponent<LevelUpModalController>();
				if (levelUpModal != null)
				{
					levelUpModal.SetLevelUpModal(this._initStatsAmount, this._finalLevel, this._oldLevel);
					levelUpModal.onContinue += delegate()
					{
						SpecialOffersUI.CheckAndShowOffers(SpecialOffersUI.eOfferType.Level, delegate
						{
							base.PlayEndTween();
						}, false);
					};
				}
			}
		}
		yield break;
	}

	// Token: 0x0600542A RID: 21546 RVA: 0x001B288C File Offset: 0x001B0A8C
	private IEnumerator AnimateGuildXP()
	{
		this._guildManager = Hub.Instance.GetManager<GuildManager>();
		if (this._guildManager.CurrentGuild != null)
		{
			this._initialGuildXP = this._guildManager.XPBeforeCompletingDungeon;
			this._guildXPGained = this._guildManager.XPEarnedFromDungeon;
		}
		if (this._guildXPGained <= 0)
		{
			this.guildXPValueLabel.gameObject.SetActive(false);
			this.guildXPTitleLabel.gameObject.SetActive(false);
			this.nextGuildRankTitleLabel.gameObject.SetActive(false);
			this.nextGuildRankValueLabel.gameObject.SetActive(false);
			yield break;
		}
		this.guildXPValueLabel.gameObject.SetActive(true);
		this.guildXPTitleLabel.gameObject.SetActive(true);
		this.guildXPValueLabel.LiteralText = 0.ToString();
		float time = this.maxTime;
		float speed = (float)this._guildXPGained / time;
		if (speed < this.minSpeed)
		{
			speed = this.minSpeed;
			time = (float)this._guildXPGained / speed;
		}
		float currentValue = (float)this._initialGuildXP;
		while (!this._interrupt && time > 0f)
		{
			yield return null;
			time -= UnityEngine.Time.deltaTime;
			currentValue += speed * UnityEngine.Time.deltaTime;
			this.guildXPValueLabel.LiteralText = ((int)currentValue).ToString();
		}
		this.guildXPValueLabel.LiteralText = (this._initialGuildXP + this._guildXPGained).ToString();
		yield break;
	}

	// Token: 0x0600542B RID: 21547 RVA: 0x001B28A8 File Offset: 0x001B0AA8
	private void UpdateUI()
	{
		this.levelLabel.SetLiteralText(this._currentLevel.ToString());
		float num = (this._currentLevel != 1) ? ((float)MiscInventoryComponent.GetXPCapForLevel(this._currentLevel - 1)) : 0f;
		this.totalValueLabel.SetFormattedText("ID_UI_AMT_OF_AMT_COLORED", new object[]
		{
			this.xpYellowColorHex,
			(int)((float)base._currentTotalValue - num),
			Mathf.RoundToInt((float)MiscInventoryComponent.GetXPCapForLevel(this._currentLevel) - num)
		});
	}

	// Token: 0x040058C7 RID: 22727
	public GameObject portraitSprite;

	// Token: 0x040058C8 RID: 22728
	public string xpYellowColorHex = "FCFB53";

	// Token: 0x040058C9 RID: 22729
	public UISprite levelProgressBar;

	// Token: 0x040058CA RID: 22730
	public UILabel levelLabel;

	// Token: 0x040058CB RID: 22731
	public UILabel guildXPTitleLabel;

	// Token: 0x040058CC RID: 22732
	public UILabel guildXPValueLabel;

	// Token: 0x040058CD RID: 22733
	public UILabel nextGuildRankTitleLabel;

	// Token: 0x040058CE RID: 22734
	public UILabel nextGuildRankValueLabel;

	// Token: 0x040058CF RID: 22735
	public UILabel xpCollectedLabel;

	// Token: 0x040058D0 RID: 22736
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference levelUpVFXPrefab;

	// Token: 0x040058D1 RID: 22737
	private int _oldLevel;

	// Token: 0x040058D2 RID: 22738
	private int _currentLevel;

	// Token: 0x040058D3 RID: 22739
	private int _finalLevel;

	// Token: 0x040058D4 RID: 22740
	private GameObject _vfxGO;

	// Token: 0x040058D5 RID: 22741
	private bool _isLevelUp;

	// Token: 0x040058D6 RID: 22742
	private StatsComponent _stats;

	// Token: 0x040058D7 RID: 22743
	private int _initialGuildXP;

	// Token: 0x040058D8 RID: 22744
	private int _guildXPGained;

	// Token: 0x040058D9 RID: 22745
	private GuildManager _guildManager;

	// Token: 0x040058DA RID: 22746
	private List<float> _initStatsAmount;
}
