using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020009F7 RID: 2551
public class LevelUpModalController : FusionScreenUI
{
	// Token: 0x140000D4 RID: 212
	// (add) Token: 0x06004DC4 RID: 19908 RVA: 0x0018FC88 File Offset: 0x0018DE88
	// (remove) Token: 0x06004DC5 RID: 19909 RVA: 0x0018FCA4 File Offset: 0x0018DEA4
	public event System.Action onContinue;

	// Token: 0x17000CB3 RID: 3251
	// (get) Token: 0x06004DC6 RID: 19910 RVA: 0x0018FCC0 File Offset: 0x0018DEC0
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000CB4 RID: 3252
	// (get) Token: 0x06004DC7 RID: 19911 RVA: 0x0018FCC4 File Offset: 0x0018DEC4
	public override bool HasUIBlocker
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06004DC8 RID: 19912 RVA: 0x0018FCC8 File Offset: 0x0018DEC8
	private void Awake()
	{
		this._statsList = new List<GameObject>();
		this._levelUpStatsAmount = new List<float>();
		this._fxPrefab = Assets.Load<GameObject>("UIPrefabs/General/FX_levelUpPortrait");
	}

	// Token: 0x06004DC9 RID: 19913 RVA: 0x0018FCFC File Offset: 0x0018DEFC
	protected override void OnDestroy()
	{
		base.OnDestroy();
		Assets.Unload(this._fxPrefab);
		this.levelUpStatPrefab.UnloadAsset();
		if (this.onContinue != null)
		{
			this.onContinue();
		}
	}

	// Token: 0x06004DCA RID: 19914 RVA: 0x0018FD34 File Offset: 0x0018DF34
	public void SetLevelUpModal(List<float> initStatsAmount, int currentLevel, int oldLevel)
	{
		this.levelUpContentContainer.alpha = 0f;
		this.slotUnlockInfo.SetActive(false);
		PlayerController playerController = PlayerManager.LocalPlayerController();
		if (playerController != null && playerController.Stats != null)
		{
			Dictionary<string, float> dictionary = new Dictionary<string, float>();
			dictionary.Add("Level", (float)currentLevel);
			this._stats = PlayerManager.LocalPlayerController().Stats;
			CharacterModel characterModel = this._stats.CharacterModel;
			this._levelUpStatsAmount.Add(characterModel.armorRatingFormula.CreateValue(dictionary).Value);
			this._levelUpStatsAmount.Add(characterModel.damageFormula.CreateValue(dictionary).Value);
			this._levelUpStatsAmount.Add(characterModel.maxHitPointsFormula.CreateValue(dictionary).Value);
			this._levelUpStatsAmount.Add((float)GlobalBalanceData.Instance.levelStaminaValues[currentLevel]);
			this._levelUpStatsAmount.Add((float)GlobalBalanceData.Instance.levelAffinityValues[currentLevel]);
		}
		for (int i = 0; i < this._levelUpStatsAmount.Count; i++)
		{
			if (this._levelUpStatsAmount[i] != initStatsAmount[i])
			{
				GameObject gameObject = NGUITools.AddChild(this.levelUpGrid.gameObject, this.levelUpStatPrefab.Value as GameObject);
				gameObject.name = "LevelUpStats_" + i;
				string title = string.Format("ID_UI_LEVELUPTITLE_{0}", Enum.GetName(typeof(LevelUpModalController.eLevelUpStatsType), i));
				gameObject.GetComponent<LevelUpStatController>().SetStats(title, this._levelUpStatsAmount[i] - initStatsAmount[i]);
				this._statsList.Add(gameObject);
			}
		}
		System.Action playAllStats = null;
		System.Action OnStatTweenFinished = delegate()
		{
			int num = 0;
			for (int j = 0; j < GlobalBalanceData.Instance.spiritSlotLevelUnlocks.Count; j++)
			{
				if (GlobalBalanceData.Instance.spiritSlotLevelUnlocks[j] > oldLevel && GlobalBalanceData.Instance.spiritSlotLevelUnlocks[j] <= currentLevel)
				{
					num = j;
					break;
				}
			}
			if (num > 0)
			{
				string text = string.Empty;
				switch (num)
				{
				case 1:
					text = "ID_UI_ABILITY_MOBILITY_SLOT_UNLOCK";
					break;
				case 2:
					text = CharacterManager.Instance.CurrentCharacter.GeneralRecord.characterClass.GetChargeSlotUnlockDescription();
					break;
				case 3:
					text = "ID_UI_ABILITY_AOE_SLOT_UNLOCK";
					break;
				case 4:
					text = "ID_UI_ABILITY_ULTIMATE_SLOT_UNLOCK";
					break;
				}
				this.slotUnlockLabel.text = text;
				this.slotUnlockInfo.SetActive(true);
				TweenPosition component = this.slotUnlockInfo.GetComponent<TweenPosition>();
				component.from = this.slotUnlockInfo.transform.localPosition + new Vector3(300f, 0f, 0f);
				component.to = this.slotUnlockInfo.transform.localPosition;
				UITweenActivator uitweenActivator2 = new UITweenActivator(this.gameObject, 9, true);
				uitweenActivator2.PlayForward();
			}
		};
		UIGrid.OnReposition onRepo = null;
		onRepo = delegate()
		{
			UIGrid uigrid2 = this.levelUpGrid;
			uigrid2.onReposition = (UIGrid.OnReposition)Delegate.Remove(uigrid2.onReposition, onRepo);
			for (int j = 0; j < this._statsList.Count; j++)
			{
				float num = (float)j * this.timeBetweenStats;
				LevelUpStatController component = this._statsList[j].GetComponent<LevelUpStatController>();
				component.SetTweenPos(num + 1f, (j != this._statsList.Count - 1) ? null : OnStatTweenFinished);
				playAllStats = (System.Action)Delegate.Combine(playAllStats, new System.Action(component.PlayTween));
				this._statsList[j].GetComponent<UIWidget>().alpha = 0f;
				DebugSystem.Log("Delay: " + num, LogType.Log);
			}
		};
		UIGrid uigrid = this.levelUpGrid;
		uigrid.onReposition = (UIGrid.OnReposition)Delegate.Combine(uigrid.onReposition, onRepo);
		Coroutines.NextFrame(delegate
		{
			if (this == null || this.levelUpGrid == null)
			{
				return;
			}
			this.levelUpGrid.Reposition();
		});
		this.levelLabel.SetLiteralText(oldLevel.ToString());
		UITweenActivator uitweenActivator = new UITweenActivator(base.gameObject, 6, true);
		UITweenActivator levelUpTween = new UITweenActivator(base.gameObject, 7, true);
		levelUpTween.SetGameObjectsInvisible();
		uitweenActivator.onFinished += delegate()
		{
			levelUpTween.onFinished += delegate()
			{
				GameObject parentObject = NGUITools.AddChild(this.levelLabel.gameObject, this._fxPrefab);
				GameUtils.ChangeChildrenLayers(parentObject, "ParticleFX");
				FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_Victory_XPLevelNumber, true);
				this.levelLabel.LiteralText = currentLevel.ToString();
				if (playAllStats != null)
				{
					playAllStats();
				}
			};
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_Victory_LevelUpEnter, true);
			levelUpTween.PlayForward();
		};
		uitweenActivator.PlayForward();
	}

	// Token: 0x06004DCB RID: 19915 RVA: 0x0018FFF8 File Offset: 0x0018E1F8
	public void OnContinueClick()
	{
		base.Close();
	}

	// Token: 0x06004DCC RID: 19916 RVA: 0x00190000 File Offset: 0x0018E200
	public override IEnumerator OnOpened()
	{
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_Victory_XPScreenEnter, true);
		yield return base.StartCoroutine(base.OnOpened());
		yield break;
	}

	// Token: 0x0400520B RID: 21003
	public UIGrid levelUpGrid;

	// Token: 0x0400520C RID: 21004
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference levelUpStatPrefab;

	// Token: 0x0400520D RID: 21005
	public UIWidget levelUpContentContainer;

	// Token: 0x0400520E RID: 21006
	public UILabel levelLabel;

	// Token: 0x0400520F RID: 21007
	public GameObject slotUnlockInfo;

	// Token: 0x04005210 RID: 21008
	public UILabel slotUnlockLabel;

	// Token: 0x04005211 RID: 21009
	public GameObject continueBtn;

	// Token: 0x04005212 RID: 21010
	public float timeBetweenStats = 0.3f;

	// Token: 0x04005213 RID: 21011
	private StatsComponent _stats;

	// Token: 0x04005214 RID: 21012
	private List<float> _levelUpStatsAmount;

	// Token: 0x04005215 RID: 21013
	private List<GameObject> _statsList;

	// Token: 0x04005216 RID: 21014
	private GameObject _fxPrefab;

	// Token: 0x020009F8 RID: 2552
	private enum eLevelUpStatsType
	{
		// Token: 0x04005219 RID: 21017
		Armor,
		// Token: 0x0400521A RID: 21018
		Damage,
		// Token: 0x0400521B RID: 21019
		Health,
		// Token: 0x0400521C RID: 21020
		Stamina,
		// Token: 0x0400521D RID: 21021
		SpiritCapacity
	}
}
