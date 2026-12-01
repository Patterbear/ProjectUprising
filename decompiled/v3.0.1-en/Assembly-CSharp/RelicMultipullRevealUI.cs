using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A55 RID: 2645
public class RelicMultipullRevealUI : FusionScreenUI
{
	// Token: 0x140000DD RID: 221
	// (add) Token: 0x0600509D RID: 20637 RVA: 0x0019E498 File Offset: 0x0019C698
	// (remove) Token: 0x0600509E RID: 20638 RVA: 0x0019E4B4 File Offset: 0x0019C6B4
	public event Action ContinueEvent;

	// Token: 0x17000D06 RID: 3334
	// (get) Token: 0x0600509F RID: 20639 RVA: 0x0019E4D0 File Offset: 0x0019C6D0
	public override bool AutoCloseWindow
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060050A0 RID: 20640 RVA: 0x0019E4D4 File Offset: 0x0019C6D4
	public void SetPullAgain(int cost, int count, ProfileManager.eCurrencyType type, bool isGrabAll)
	{
		this.pullAgainLabel.text = ((!isGrabAll) ? "ID_UIPREFAB_PULLAGAIN" : "ID_UIPREFAB_ALL");
		this.pullAgainLabel.LiteralText = string.Concat(new object[]
		{
			this.pullAgainLabel.text,
			" (",
			count,
			")"
		});
		if (this.pullAgainButton != null)
		{
			string spriteName = null;
			switch (type)
			{
			case ProfileManager.eCurrencyType.Hard:
				spriteName = "SWK_Icon_Currency_MoonStone";
				break;
			case ProfileManager.eCurrencyType.Social:
				spriteName = "Icon_RequisitionTicket";
				break;
			}
			if (this.pullAgainCost != null)
			{
				this.pullAgainCost.SetLiteralText(cost.ToString());
			}
			if (this.pullAgainCurrency != null)
			{
				this.pullAgainCurrency.spriteName = spriteName;
			}
		}
		this._currencyType = type;
	}

	// Token: 0x060050A1 RID: 20641 RVA: 0x0019E5C8 File Offset: 0x0019C7C8
	public void OnEnable()
	{
		if (this.gachaWidget != null)
		{
			this.gachaWidget.GearRevealStartEvent += this.OnRevealStart;
			this.gachaWidget.GearRevealEndEvent += this.OnRevealEnd;
		}
		else if (this.spiritsWidget != null)
		{
			this.spiritsWidget.SpiritRevealStartEvent += this.OnRevealStart;
			this.spiritsWidget.SpiritRevealEndEvent += this.OnRevealEnd;
		}
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
	}

	// Token: 0x060050A2 RID: 20642 RVA: 0x0019E670 File Offset: 0x0019C870
	public void OnDisable()
	{
		if (this.gachaWidget != null)
		{
			this.gachaWidget.GearRevealStartEvent -= this.OnRevealStart;
			this.gachaWidget.GearRevealEndEvent -= this.OnRevealEnd;
		}
		else if (this.spiritsWidget != null)
		{
			this.spiritsWidget.SpiritRevealStartEvent -= this.OnRevealStart;
			this.spiritsWidget.SpiritRevealEndEvent -= this.OnRevealEnd;
		}
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
	}

	// Token: 0x060050A3 RID: 20643 RVA: 0x0019E718 File Offset: 0x0019C918
	public void OnContinue()
	{
		if (this.gachaWidget != null && !this.gachaWidget.IsDone)
		{
			this.gachaWidget.Interrupt();
		}
		else if (this.spiritsWidget != null && !this.spiritsWidget.IsDone)
		{
			this.spiritsWidget.Interrupt();
		}
		else
		{
			this.MarkGearSeen();
			if (this.ContinueEvent != null)
			{
				this.ContinueEvent();
				this.PullAgainEvent = null;
				this.ContinueEvent = null;
			}
		}
	}

	// Token: 0x060050A4 RID: 20644 RVA: 0x0019E7B4 File Offset: 0x0019C9B4
	public void OnPullAgain()
	{
		if ((this.gachaWidget != null && !this.gachaWidget.IsDone) || (this.spiritsWidget != null && !this.spiritsWidget.IsDone))
		{
			return;
		}
		if (this.PullAgainEvent != null && this.PullAgainEvent())
		{
			this.MarkGearSeen();
			this.PullAgainEvent = null;
			this.ContinueEvent = null;
		}
	}

	// Token: 0x060050A5 RID: 20645 RVA: 0x0019E834 File Offset: 0x0019CA34
	private void MarkGearSeen()
	{
		if (this._gear != null && CharacterManager.HasBeenCreated && CharacterManager.Instance.CurrentCharacter != null)
		{
			bool flag = false;
			bool flag2 = false;
			foreach (GearInstance gearInstance in this._gear)
			{
				SpiritInstance spiritInstance = gearInstance as SpiritInstance;
				if (spiritInstance != null && CharacterManager.Instance.CurrentCharacter.SpiritsRecord.MarkSpiritAsSeen(spiritInstance.Model))
				{
					flag = true;
				}
				else
				{
					ItemInstance itemInstance = gearInstance as ItemInstance;
					if (itemInstance != null && CharacterManager.Instance.CurrentCharacter.EquipmentRecord.MarkItemAsSeen(itemInstance.Model))
					{
						flag2 = true;
					}
				}
			}
			if (flag)
			{
				CharacterManager.Instance.CurrentCharacter.SpiritsRecord.Update(null, false);
			}
			if (flag2)
			{
				CharacterManager.Instance.CurrentCharacter.EquipmentRecord.Update(null, false);
			}
			this._gear = null;
		}
	}

	// Token: 0x060050A6 RID: 20646 RVA: 0x0019E964 File Offset: 0x0019CB64
	public void RevealGear(List<GearInstance> gear)
	{
		this._gear = gear;
		base.StartCoroutine(this.RevealGearCoroutine(gear));
	}

	// Token: 0x060050A7 RID: 20647 RVA: 0x0019E97C File Offset: 0x0019CB7C
	private IEnumerator RevealGearCoroutine(List<GearInstance> gear)
	{
		if (this.pullAgainButton != null)
		{
			this.pullAgainButton.gameObject.SetActive(this.PullAgainEvent != null);
			this.pullAgainButton.isEnabled = false;
			UIGrid grid = this.pullAgainButton.transform.parent.GetComponent<UIGrid>();
			if (grid != null)
			{
				UIGrid uigrid = grid;
				uigrid.onReposition = (UIGrid.OnReposition)Delegate.Combine(uigrid.onReposition, new UIGrid.OnReposition(delegate()
				{
					if (grid != null)
					{
						UIFusionWidgetContainer component = grid.GetComponent<UIFusionWidgetContainer>();
						if (component != null)
						{
							component.Center();
						}
					}
				}));
				grid.Reposition();
			}
		}
		if (this.currencyBar != null)
		{
			this.currencyBar.SetActive(false);
		}
		if (this.gachaWidget != null)
		{
			this.gachaWidget.Initialize(gear, true);
			this.gachaWidget.Animate(false);
		}
		else if (this.spiritsWidget != null)
		{
			List<SpiritInstance> spirits = new List<SpiritInstance>(gear.Count);
			foreach (GearInstance inst in gear)
			{
				spirits.Add(inst as SpiritInstance);
			}
			this.spiritsWidget.Initialize(spirits, new List<int>(CharacterManager.Instance.CurrentCharacter.SpiritsRecord.spiritIdsSeen));
			this.spiritsWidget.Animate(false);
		}
		if (this.pullAgainButton != null)
		{
			UIFusionWidgetContainer centerer = this.pullAgainButton.GetComponentInChildren<UIFusionWidgetContainer>();
			if (centerer != null)
			{
				centerer.Center();
			}
		}
		while ((this.spiritsWidget != null && !this.spiritsWidget.IsDone) || (this.gachaWidget != null && !this.gachaWidget.IsDone))
		{
			yield return null;
		}
		this.MarkGearSeen();
		if (this.currencyBar != null && this._currencyType == ProfileManager.eCurrencyType.Hard)
		{
			this.currencyBar.SetActive(true);
			new UITweenActivator(this.currencyBar, -1, true).PlayForward();
		}
		if (this.pullAgainButton != null)
		{
			this.pullAgainButton.isEnabled = true;
		}
		yield break;
	}

	// Token: 0x060050A8 RID: 20648 RVA: 0x0019E9A8 File Offset: 0x0019CBA8
	private void OnRevealStart()
	{
		this.Show(false, 0f);
	}

	// Token: 0x060050A9 RID: 20649 RVA: 0x0019E9B8 File Offset: 0x0019CBB8
	private void OnRevealEnd()
	{
		this.Show(true, 0f);
	}

	// Token: 0x060050AA RID: 20650 RVA: 0x0019E9C8 File Offset: 0x0019CBC8
	private void OnBackButton(UnhandledBackButtonEvent evt)
	{
		evt.Use();
		this.OnContinue();
	}

	// Token: 0x060050AB RID: 20651 RVA: 0x0019E9D8 File Offset: 0x0019CBD8
	public void ShowStore()
	{
		StoreUIController.ShowStore(eShopScreen.Moonstones);
	}

	// Token: 0x04005536 RID: 21814
	public UIButton pullAgainButton;

	// Token: 0x04005537 RID: 21815
	public Func<bool> PullAgainEvent;

	// Token: 0x04005538 RID: 21816
	public UISuccessDialogueSpiritsWidget spiritsWidget;

	// Token: 0x04005539 RID: 21817
	public UISuccessDialogueGachaWidget gachaWidget;

	// Token: 0x0400553A RID: 21818
	private List<GearInstance> _gear;

	// Token: 0x0400553B RID: 21819
	public UILabel pullAgainCost;

	// Token: 0x0400553C RID: 21820
	public UILabel pullAgainLabel;

	// Token: 0x0400553D RID: 21821
	public UISprite pullAgainCurrency;

	// Token: 0x0400553E RID: 21822
	public GameObject currencyBar;

	// Token: 0x0400553F RID: 21823
	private ProfileManager.eCurrencyType _currencyType = ProfileManager.eCurrencyType.Social;
}
