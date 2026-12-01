using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000A83 RID: 2691
public class SpiritSetsUIController : SlotGroupController<SpiritInstance>
{
	// Token: 0x060052C4 RID: 21188 RVA: 0x001AAAB4 File Offset: 0x001A8CB4
	protected override SpiritInstance[] GetSlotContents()
	{
		if (this._spiritInventoryComponent != null)
		{
			return this._spiritInventoryComponent.GetActiveSpirits();
		}
		return this._record.SpiritsRecord.GetActiveSpirits(this._currentSetIndex);
	}

	// Token: 0x17000D32 RID: 3378
	// (get) Token: 0x060052C5 RID: 21189 RVA: 0x001AAAF4 File Offset: 0x001A8CF4
	// (set) Token: 0x060052C6 RID: 21190 RVA: 0x001AAAFC File Offset: 0x001A8CFC
	public int SetIndex
	{
		get
		{
			return this._currentSetIndex;
		}
		set
		{
			this._currentSetIndex = value;
		}
	}

	// Token: 0x17000D33 RID: 3379
	// (get) Token: 0x060052C7 RID: 21191 RVA: 0x001AAB08 File Offset: 0x001A8D08
	// (set) Token: 0x060052C8 RID: 21192 RVA: 0x001AAB10 File Offset: 0x001A8D10
	public eElement DungeonElement { get; set; }

	// Token: 0x060052C9 RID: 21193 RVA: 0x001AAB1C File Offset: 0x001A8D1C
	protected override void Awake()
	{
		base.Awake();
		this._statsValues = new float[StatsComponent.MaxStatIntValue + 1];
	}

	// Token: 0x060052CA RID: 21194 RVA: 0x001AAB38 File Offset: 0x001A8D38
	public void Start()
	{
		this._currentSetIndex = ((!(this._spiritInventoryComponent != null)) ? this._record.SpiritsRecord.currentSpiritSet : this._spiritInventoryComponent.CurrentSpiritSet);
		if (this._spiritInventoryComponent != null)
		{
			this._spiritInventoryComponent.SpiritActivatedEvent += this.OnSpiritActivated;
			this._spiritInventoryComponent.SpiritDeactivatedEvent += this.OnSpiritDeactivated;
		}
		else
		{
			SpiritSet spiritSet = this._record.SpiritsRecord.GetSpiritSet(this._currentSetIndex);
			List<SpiritInstance> spiritList = spiritSet.GetSpiritList();
			for (int i = 0; i < spiritList.Count; i++)
			{
				spiritList[i].FakeApplyBonuses();
			}
		}
		this.UpdateStatValues();
		this.UpdateLabels();
		this.UpdateInventory();
	}

	// Token: 0x060052CB RID: 21195 RVA: 0x001AAC14 File Offset: 0x001A8E14
	public void OnDestroy()
	{
		if (CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord.IsDirty)
		{
			CharacterManager.Instance.UpdateCharacter(CharacterManager.Instance.CurrentCharacter, false, null, true, false);
		}
		if (this._spiritInventoryComponent != null)
		{
			this._spiritInventoryComponent.SpiritActivatedEvent -= this.OnSpiritActivated;
			this._spiritInventoryComponent.SpiritDeactivatedEvent -= this.OnSpiritDeactivated;
		}
	}

	// Token: 0x060052CC RID: 21196 RVA: 0x001AAC94 File Offset: 0x001A8E94
	public void UpdateInventory()
	{
		if (null != this._spiritInventoryComponent)
		{
			this._currentSetIndex = this._spiritInventoryComponent.CurrentSpiritSet;
		}
		this.spiritSetPanel.Refresh();
		this.UpdateLabels();
		this.UpdateSlots();
		foreach (SpiritSlotUIController spiritSlotUIController in this.equipSpiritSlots)
		{
			spiritSlotUIController.SetLevelRestriction();
		}
	}

	// Token: 0x060052CD RID: 21197 RVA: 0x001AAD00 File Offset: 0x001A8F00
	public void UpdateLabels()
	{
		int numSpiritSets = this._record.SpiritsRecord.NumSpiritSets;
		if (this.setLabel != null)
		{
			this.setLabel.SetFormattedText("ID_UI_LIST_INDEX", new object[]
			{
				this._currentSetIndex + 1,
				numSpiritSets
			});
		}
		this.setTitleLabel.SetFormattedText("ID_UI_SINGLE_SPIRIT_SET", new object[]
		{
			this._currentSetIndex + 1
		});
		if (this.armorLabel != null && this.healthLabel != null && this.manaLabel != null)
		{
			this.armorLabel.SetLiteralText("0");
			this.healthLabel.SetLiteralText("0");
			this.manaLabel.SetLiteralText("0");
		}
		if (null != this.fireLabel)
		{
			this.fireLabel.SetLiteralText("0");
		}
		if (null != this.iceLabel)
		{
			this.iceLabel.SetLiteralText("0");
		}
		if (null != this.natureLabel)
		{
			this.natureLabel.SetLiteralText("0");
		}
		if (null != this.arcaneLabel)
		{
			this.arcaneLabel.SetLiteralText("0");
		}
		if (null != this.voidLabel)
		{
			this.voidLabel.SetLiteralText("0");
		}
		List<StatModifier> combinedSpiritStatModifiers = SpiritInventoryComponent.GetCombinedSpiritStatModifiers(this.GetSlotContents());
		foreach (StatModifier statModifier in combinedSpiritStatModifiers)
		{
			UILabel uilabel = null;
			eStatType affectedStat = statModifier.AffectedStat;
			if (affectedStat != eStatType.RecoveryRating)
			{
				if (affectedStat != eStatType.VitalityRating)
				{
					if (affectedStat == eStatType.AbilityPowerRating)
					{
						uilabel = this.armorLabel;
					}
				}
				else
				{
					uilabel = this.healthLabel;
				}
			}
			else
			{
				uilabel = this.manaLabel;
			}
			if (uilabel != null)
			{
				this.FlourishLabel(uilabel, statModifier);
				uilabel.SetLiteralText(Mathf.Floor(statModifier.Value).ToString());
			}
			this._statsValues[(int)statModifier.AffectedStat] = statModifier.Value;
		}
		if (this.costLabel != null)
		{
			this.costLabel.SetFormattedText("ID_UI_LIST_INDEX", new object[]
			{
				this._spiritInventoryComponent.SpiritCost.ToString(),
				this._spiritInventoryComponent.MaxSpiritCost.ToString()
			});
		}
		this.UpdateStatValues();
	}

	// Token: 0x060052CE RID: 21198 RVA: 0x001AAFD8 File Offset: 0x001A91D8
	private void OnSpiritActivated(SpiritInstance instance, eSlotNumber slot)
	{
		this.UpdateInventory();
	}

	// Token: 0x060052CF RID: 21199 RVA: 0x001AAFE0 File Offset: 0x001A91E0
	private void OnSpiritDeactivated(eSlotNumber slot)
	{
		this.UpdateInventory();
	}

	// Token: 0x060052D0 RID: 21200 RVA: 0x001AAFE8 File Offset: 0x001A91E8
	private void FlourishLabel(UILabel label, StatModifier stat)
	{
		if (stat.Value > this._statsValues[(int)stat.AffectedStat])
		{
			TweenScale component = label.GetComponent<TweenScale>();
			component.tweenFactor = 0f;
			component.PlayForward();
		}
	}

	// Token: 0x060052D1 RID: 21201 RVA: 0x001AB028 File Offset: 0x001A9228
	private void UpdateStatValues()
	{
		if (null != this._spiritInventoryComponent)
		{
			List<StatModifier> combinedSpiritStatModifiers = this._spiritInventoryComponent.GetCombinedSpiritStatModifiers();
			foreach (StatModifier statModifier in combinedSpiritStatModifiers)
			{
				this._statsValues[(int)statModifier.AffectedStat] = statModifier.Value;
			}
		}
	}

	// Token: 0x060052D2 RID: 21202 RVA: 0x001AB0B4 File Offset: 0x001A92B4
	private bool CheckSwapAvailability()
	{
		if (!GameStateManager.Instance.IsInHostileDungeon)
		{
			return true;
		}
		if (this._spiritInventoryComponent != null)
		{
			for (int i = 0; i <= 4; i++)
			{
				if (!this._spiritInventoryComponent.SlotCanSwap(i))
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x060052D3 RID: 21203 RVA: 0x001AB10C File Offset: 0x001A930C
	private void ShowSwapWarning()
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
		uimodalModel.textTitle = "ID_UI_WARNING";
		uimodalModel.textBody = "ID_UI_NO_SPIRIT_SETS_MODIFY_WHILE_ACTIVE";
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_OK";
		uimodalModel.CreateAndShow();
	}

	// Token: 0x060052D4 RID: 21204 RVA: 0x001AB15C File Offset: 0x001A935C
	public void OnLeftArrowClick()
	{
		base.StartCoroutine(this.OnArrowClick(true));
	}

	// Token: 0x060052D5 RID: 21205 RVA: 0x001AB16C File Offset: 0x001A936C
	public void OnRightArrowClick()
	{
		base.StartCoroutine(this.OnArrowClick(false));
	}

	// Token: 0x060052D6 RID: 21206 RVA: 0x001AB17C File Offset: 0x001A937C
	private IEnumerator OnArrowClick(bool isLeft)
	{
		if (!this._safeToSwitchSets)
		{
			yield break;
		}
		if (this.CheckSwapAvailability())
		{
			foreach (SpiritSlotUIController slot in this.equipSpiritSlots)
			{
				slot.ClearVFX();
			}
			yield return null;
			int numSpiritSets = this._record.SpiritsRecord.NumSpiritSets;
			GameObject setsIconClone = NGUITools.AddChild(this.setsIconContainer.transform.parent.gameObject, this.setsIconContainer);
			if (isLeft)
			{
				if (this._currentSetIndex > 0)
				{
					this._currentSetIndex--;
				}
				else
				{
					this._currentSetIndex = numSpiritSets - 1;
				}
				this.setsIconContainer.GetComponent<TweenPosition>().from = new Vector3((float)(-(float)this.scrollAmount), 0f, 0f);
				this.setsIconContainer.GetComponent<TweenPosition>().to = Vector3.zero;
				setsIconClone.GetComponent<TweenPosition>().from = Vector3.zero;
				setsIconClone.GetComponent<TweenPosition>().to = new Vector3((float)this.scrollAmount, 0f, 0f);
			}
			else
			{
				if (this._currentSetIndex + 1 < numSpiritSets)
				{
					this._currentSetIndex++;
				}
				else
				{
					this._currentSetIndex = 0;
				}
				this.setsIconContainer.GetComponent<TweenPosition>().from = new Vector3((float)this.scrollAmount, 0f, 0f);
				this.setsIconContainer.GetComponent<TweenPosition>().to = Vector3.zero;
				setsIconClone.GetComponent<TweenPosition>().from = Vector3.zero;
				setsIconClone.GetComponent<TweenPosition>().to = new Vector3((float)(-(float)this.scrollAmount), 0f, 0f);
			}
			if (this._spiritInventoryComponent != null)
			{
				this._spiritInventoryComponent.CurrentSpiritSet = this._currentSetIndex;
				this._spiritInventoryComponent.UpdateSpiritInSetFlags();
			}
			else
			{
				SpiritSet set = this._record.SpiritsRecord.GetSpiritSet(this._currentSetIndex);
				List<SpiritInstance> spirits = set.GetSpiritList();
				for (int i = 0; i < spirits.Count; i++)
				{
					spirits[i].FakeApplyBonuses();
				}
				this.UpdateInventory();
			}
			this.UpdateLabels();
			setsIconClone.GetComponent<TweenPosition>().tweenFactor = 0f;
			setsIconClone.GetComponent<TweenPosition>().PlayForward();
			this.setsIconContainer.GetComponent<TweenPosition>().tweenFactor = 0f;
			this.setsIconContainer.GetComponent<TweenPosition>().PlayForward();
			this._safeToSwitchSets = false;
			EventDelegate.Set(setsIconClone.GetComponent<TweenPosition>().onFinished, delegate()
			{
				UnityEngine.Object.Destroy(setsIconClone);
				this._safeToSwitchSets = true;
			});
		}
		else
		{
			this.ShowSwapWarning();
		}
		yield break;
	}

	// Token: 0x060052D7 RID: 21207 RVA: 0x001AB1A8 File Offset: 0x001A93A8
	public IEnumerator UnlockSlotCoroutine(SpiritSlotUIController slotUI)
	{
		this._safeToSwitchSets = false;
		slotUI.lockGestureIcon.gameObject.SetActive(true);
		bool wasFirstUnlock = !this._isAnimatingUnlock;
		while (this._isAnimatingUnlock)
		{
			yield return null;
		}
		this._isAnimatingUnlock = true;
		NGUITools.SetActive(this.inputBlocker, true);
		slotUI.levelRequirementsLabel.enabled = true;
		if (wasFirstUnlock)
		{
			yield return new WaitForSeconds(1f);
		}
		slotUI.levelRequirementsLabel.color = Color.white;
		slotUI.levelRequirementsLabel.text = "ID_UI_OPEN";
		GameUtils.PulseUI(slotUI.levelRequirementsLabel.gameObject, 0.4f);
		GameObject prefab = FusionLoader.Load("Bundles/VFX/FX_UI_Buttons/FX_UI_SpiritPanel_Lock", eFileExtension.PREFAB) as GameObject;
		GameObject unlock = NGUITools.AddChild(slotUI.unlockAniTarget, prefab);
		slotUI.newBanner.SetActive(true);
		yield return new WaitForSeconds(0.25f);
		slotUI.lockGestureIcon.gameObject.SetActive(false);
		yield return new WaitForSeconds(0.5f);
		UnityEngine.Object.Destroy(unlock);
		Assets.Unload(prefab);
		if (UIWindowingSystem.Instance == null || UIWindowingSystem.Instance.IsLocked)
		{
			this._isAnimatingUnlock = false;
			slotUI.SetLevelRestriction();
		}
		else
		{
			UIModalWindow window = new UIModalModel
			{
				visualStyle = eModalVisualStyle.AbilitySlotUnlock,
				textTitle = string.Format("ID_UI_SPIRIT_ABILITY_UNLOCK_INSTRUCTIONS_{0}", slotUI.slot),
				textBody = string.Format("ID_UI_SPIRIT_ABILITY_UNLOCK_{0}", slotUI.slot),
				iconSprite = ((eSlotNumber)slotUI.slot).GetAssociatedUISprite(),
				action = delegate(eModalButtons button)
				{
					this._isAnimatingUnlock = false;
					slotUI.SetLevelRestriction();
				}
			}.CreateAndShow();
			window.SetButtonsEnabled(eModalButtons.Cancel, false);
		}
		NGUITools.SetActive(this.inputBlocker, false);
		this._safeToSwitchSets = true;
		yield break;
	}

	// Token: 0x060052D8 RID: 21208 RVA: 0x001AB1D4 File Offset: 0x001A93D4
	protected override void EquipGearOnSlot(SpiritInstance instance, int slot)
	{
		if (this._spiritInventoryComponent == null)
		{
			return;
		}
		if (!GameStateManager.Instance.IsInHostileDungeon || (this._spiritInventoryComponent.SpiritCanSwap(instance) && this._spiritInventoryComponent.SlotCanSwap(slot)))
		{
			if (instance != null)
			{
				SpiritInstance spirit = this._spiritInventoryComponent.GetSpirit(slot, this.SetIndex);
				int num = (spirit == null) ? 0 : spirit.Model.cost;
				int num2 = (!instance.IsInCurrentSet(this._spiritInventoryComponent)) ? 0 : instance.Model.cost;
				if (this._spiritInventoryComponent.SpiritCost - num - num2 + instance.Model.cost > this._spiritInventoryComponent.MaxSpiritCost)
				{
					this.ShowOverCostConfirmation();
					return;
				}
				int num3 = Array.IndexOf<SpiritInstance>(this._spiritInventoryComponent.GetActiveSpirits(), instance);
				if (this._spiritInventoryComponent.SetSpirit(slot, instance, -1) && (slot == 0 || this._abilityComponent.ActiveAbilities[slot - 1] != null))
				{
					this.equipSpiritSlots[slot].PlayElementFX();
				}
				if (num3 >= 0 && spirit != null && this._spiritInventoryComponent.SetSpirit(num3, spirit, -1) && (num3 == 0 || this._abilityComponent.ActiveAbilities[num3 - 1] != null))
				{
					this.equipSpiritSlots[num3].PlayElementFX();
				}
				EventManager.instance.Raise(new SpiritEquippedEvent(instance, (eSpiritEquipSlotType)slot));
			}
			else
			{
				this._spiritInventoryComponent.RemoveSpiritInSlot(slot, -1);
			}
		}
		else if (this.swapDialogue == null)
		{
			UIModalModel uimodalModel = new UIModalModel();
			uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
			uimodalModel.textTitle = "ID_UI_WARNING";
			uimodalModel.textBody = "ID_UI_NO_SPIRIT_SETS_MODIFY_WHILE_ACTIVE";
			uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_OK";
			this.swapDialogue = uimodalModel.CreateAndShow();
		}
	}

	// Token: 0x060052D9 RID: 21209 RVA: 0x001AB3CC File Offset: 0x001A95CC
	private void ShowOverCostConfirmation()
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
		uimodalModel.textTitle = "ID_UI_WARNING";
		uimodalModel.textBody = "ID_UI_EQUIPSPIRIT_OVERCAPACITY";
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_OK";
		uimodalModel.CreateAndShow();
	}

	// Token: 0x04005744 RID: 22340
	public int scrollAmount = 1500;

	// Token: 0x04005745 RID: 22341
	public UILabel setLabel;

	// Token: 0x04005746 RID: 22342
	public UILabel setTitleLabel;

	// Token: 0x04005747 RID: 22343
	public UILabel costLabel;

	// Token: 0x04005748 RID: 22344
	public UILabel armorLabel;

	// Token: 0x04005749 RID: 22345
	public UILabel healthLabel;

	// Token: 0x0400574A RID: 22346
	public UILabel manaLabel;

	// Token: 0x0400574B RID: 22347
	public UILabel fireLabel;

	// Token: 0x0400574C RID: 22348
	public UILabel iceLabel;

	// Token: 0x0400574D RID: 22349
	public UILabel natureLabel;

	// Token: 0x0400574E RID: 22350
	public UILabel arcaneLabel;

	// Token: 0x0400574F RID: 22351
	public UILabel voidLabel;

	// Token: 0x04005750 RID: 22352
	public bool cannotDrag;

	// Token: 0x04005751 RID: 22353
	public bool canShowUnlockAnimation;

	// Token: 0x04005752 RID: 22354
	public GameObject setsIconContainer;

	// Token: 0x04005753 RID: 22355
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference inventoryItemPrefab;

	// Token: 0x04005754 RID: 22356
	public SpiritSlotUIController[] equipSpiritSlots;

	// Token: 0x04005755 RID: 22357
	public FusionInventoryFilterToggle[] filters;

	// Token: 0x04005756 RID: 22358
	public FusionDragDropInventory inventory;

	// Token: 0x04005757 RID: 22359
	public UIPanel spiritSetPanel;

	// Token: 0x04005758 RID: 22360
	public GameObject inputBlocker;

	// Token: 0x04005759 RID: 22361
	public bool dragEnabled = true;

	// Token: 0x0400575A RID: 22362
	private float[] _statsValues;

	// Token: 0x0400575B RID: 22363
	private int _currentSetIndex;

	// Token: 0x0400575C RID: 22364
	private bool _isAnimatingUnlock;

	// Token: 0x0400575D RID: 22365
	private bool _safeToSwitchSets = true;

	// Token: 0x0400575E RID: 22366
	private UIModalWindow swapDialogue;
}
