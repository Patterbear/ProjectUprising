using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000AAE RID: 2734
public class UISuccessDialogueRedeemerWidget : UISuccessDialogueWidget
{
	// Token: 0x140000EC RID: 236
	// (add) Token: 0x060053E9 RID: 21481 RVA: 0x001B0E28 File Offset: 0x001AF028
	// (remove) Token: 0x060053EA RID: 21482 RVA: 0x001B0E44 File Offset: 0x001AF044
	public event System.Action RevealStartEvent;

	// Token: 0x140000ED RID: 237
	// (add) Token: 0x060053EB RID: 21483 RVA: 0x001B0E60 File Offset: 0x001AF060
	// (remove) Token: 0x060053EC RID: 21484 RVA: 0x001B0E7C File Offset: 0x001AF07C
	public event System.Action RevealEndEvent;

	// Token: 0x17000D6E RID: 3438
	// (get) Token: 0x060053ED RID: 21485 RVA: 0x001B0E98 File Offset: 0x001AF098
	private CharacterRecord _characterRecord
	{
		get
		{
			return CharacterManager.Instance.CurrentCharacter;
		}
	}

	// Token: 0x060053EE RID: 21486 RVA: 0x001B0EA4 File Offset: 0x001AF0A4
	public override void Initialize(UIModalModel baseModel)
	{
		UIModalSpiritMissionResultsModel uimodalSpiritMissionResultsModel = (UIModalSpiritMissionResultsModel)baseModel;
		this.SetRedeemerItems(uimodalSpiritMissionResultsModel.rewards, false);
	}

	// Token: 0x060053EF RID: 21487 RVA: 0x001B0EC8 File Offset: 0x001AF0C8
	public void SetRedeemerItems(List<RedeemerItem> rewards, bool useContainer = false)
	{
		this._rewards = new List<RedeemerItem>();
		int num = 0;
		RedeemerItem redeemerItem = null;
		foreach (RedeemerItem redeemerItem2 in rewards)
		{
			if (!(redeemerItem2 == null))
			{
				PrizeData.PrizeType prizeType = PrizeData.TypeFromString(redeemerItem2.Type, redeemerItem2.Data);
				if (prizeType == PrizeData.PrizeType.CharacterGold || prizeType == PrizeData.PrizeType.CharacterGold)
				{
					num += redeemerItem2.Quantity;
					redeemerItem = redeemerItem2;
				}
				else
				{
					this._rewards.Add(redeemerItem2);
				}
			}
		}
		if (num > 0)
		{
			this._rewards.Add(new RedeemerItem(redeemerItem.Type, redeemerItem.Data, num, null));
		}
		if (this.ShouldDisplay())
		{
			this._rewardContainers = new List<GameObject>(this._rewards.Count);
			for (int i = 0; i < this._rewards.Count; i++)
			{
				RedeemerItem redeemerItem3 = this._rewards[i];
				GameObject item = null;
				GearModel prizeGear = redeemerItem3.GetPrizeGear();
				if (useContainer)
				{
					if (prizeGear != null && prizeGear is ItemModel)
					{
						ItemInstance item2 = new ItemInstance(prizeGear as ItemModel, 1);
						GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_ResultsScreenIcon_Container");
						GameObject gameObject2 = (!(gameObject != null)) ? null : NGUITools.AddChild(this.grid.gameObject, gameObject);
						ItemIconUI itemIconUI = (!(gameObject2 != null)) ? null : gameObject2.GetComponent<ItemIconUI>();
						if (itemIconUI != null)
						{
							itemIconUI.DisplayMode = eGearDisplayMode.GachaReveal;
							itemIconUI.SetItem(item2, true, redeemerItem3.Quantity);
							item = itemIconUI.gameObject;
						}
					}
					else if (prizeGear != null && prizeGear is SpiritModel)
					{
						SpiritInstance spirit = new SpiritInstance(prizeGear as SpiritModel);
						GameObject gameObject3 = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_ResultsScreenSpiritIcon_Container");
						GameObject gameObject4 = (!(gameObject3 != null)) ? null : NGUITools.AddChild(this.grid.gameObject, gameObject3);
						SpiritIconUI spiritIconUI = (!(gameObject4 != null)) ? null : gameObject4.GetComponent<SpiritIconUI>();
						if (spiritIconUI != null)
						{
							spiritIconUI.DisplayMode = eGearDisplayMode.GachaReveal;
							spiritIconUI.SetSpirit(spirit, "Bundles/UI/UI_Containers/Icon_Crate_Crew_0{0}.png");
							item = spiritIconUI.gameObject;
						}
					}
					else
					{
						item = RewardIcon.Create(this.grid.gameObject, redeemerItem3, true, true).gameObject;
					}
				}
				else
				{
					GearInstance prizeGearInstance = redeemerItem3.GetPrizeGearInstance();
					if (prizeGearInstance is SpiritInstance)
					{
						GameObject gameObject5 = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_ResultsScreenSpiritIcon_Container");
						GameObject gameObject6 = (!(gameObject5 != null)) ? null : NGUITools.AddChild(this.grid.gameObject, gameObject5);
						SpiritIconUI spiritIconUI2 = (!(gameObject6 != null)) ? null : gameObject6.GetComponent<SpiritIconUI>();
						if (spiritIconUI2 != null)
						{
							spiritIconUI2.DisplayMode = eGearDisplayMode.GachaReveal;
							spiritIconUI2.SetSpirit(prizeGearInstance as SpiritInstance, "Bundles/UI/UI_Containers/Icon_Crate_Crew_0{0}.png");
							item = spiritIconUI2.gameObject;
						}
					}
					else if (prizeGearInstance is ItemInstance)
					{
						GameObject gameObject7 = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_ResultsScreenIcon_Container");
						GameObject gameObject8 = (!(gameObject7 != null)) ? null : NGUITools.AddChild(this.grid.gameObject, gameObject7);
						ItemIconUI itemIconUI2 = (!(gameObject8 != null)) ? null : gameObject8.GetComponent<ItemIconUI>();
						if (itemIconUI2 != null)
						{
							itemIconUI2.DisplayMode = eGearDisplayMode.GachaReveal;
							itemIconUI2.SetItem(prizeGearInstance as ItemInstance, true, 1);
							item = itemIconUI2.gameObject;
						}
					}
					else
					{
						item = RewardIcon.Create(this.grid.gameObject, redeemerItem3, true, true).gameObject;
					}
				}
				this._rewardContainers.Add(item);
			}
			this._isGridRepositioning = true;
			this.grid.repositionNow = true;
			UIGrid uigrid = this.grid;
			uigrid.onReposition = (UIGrid.OnReposition)Delegate.Combine(uigrid.onReposition, new UIGrid.OnReposition(delegate()
			{
				if (this == null)
				{
					return;
				}
				this._isGridRepositioning = false;
				if (base.transform.parent != null)
				{
					this.tweeners.Clear();
					int j = 0;
					int count = this._rewards.Count;
					while (j < count)
					{
						this.tweeners.Add(this.SetupTweener(this._rewardContainers[j]));
						j++;
					}
					UITable component = base.transform.parent.GetComponent<UITable>();
					if (component != null)
					{
						component.Reposition();
					}
				}
			}));
			this.background.height = (int)this.grid.cellHeight * (1 + this._rewardContainers.Count / this.grid.maxPerLine) + (int)this.grid.cellHeight / 4;
		}
	}

	// Token: 0x060053F0 RID: 21488 RVA: 0x001B1348 File Offset: 0x001AF548
	public override bool ShouldDisplay()
	{
		return this._rewards != null && this._rewards.Count > 0 && this.grid != null;
	}

	// Token: 0x060053F1 RID: 21489 RVA: 0x001B1378 File Offset: 0x001AF578
	protected override void OnBeginTweenFinished()
	{
		base.OnBeginTweenFinished();
		if (this._revealCoroutine == null)
		{
			this._revealCoroutine = this.RevealCoroutine();
			base.StartCoroutine(this._revealCoroutine);
		}
	}

	// Token: 0x060053F2 RID: 21490 RVA: 0x001B13B0 File Offset: 0x001AF5B0
	private UITweenActivator SetupTweener(GameObject reward)
	{
		TweenPosition component = reward.GetComponent<TweenPosition>();
		component.from = reward.transform.localPosition + new Vector3(300f, 0f, 0f);
		component.to = reward.transform.localPosition;
		UITweenActivator uitweenActivator = new UITweenActivator(reward, component.tweenGroup, false);
		uitweenActivator.SetGameObjectsInvisible();
		return uitweenActivator;
	}

	// Token: 0x060053F3 RID: 21491 RVA: 0x001B1414 File Offset: 0x001AF614
	private IEnumerator RevealCoroutine()
	{
		if (this._isGridRepositioning)
		{
			while (this._isGridRepositioning)
			{
				yield return 0;
			}
		}
		else
		{
			yield return 0;
		}
		List<GearIconUI> icons = new List<GearIconUI>();
		WaitForSeconds wait = new WaitForSeconds(this.timeBetweenItems);
		int i = 0;
		int imax = this._rewards.Count;
		while (i < imax)
		{
			if (!(this._rewardContainers[i] == null))
			{
				GearIconUI icon = this._rewardContainers[i].GetComponent<GearIconUI>();
				if (icon != null)
				{
					icons.Add(icon);
				}
				RedeemerItem redeemer = this._rewards[i];
				bool shouldReveal = icon == null && !this._interrupt && RelicRevealUI.ShouldRevealReward(redeemer);
				if (shouldReveal)
				{
					GearInstance instance = redeemer.GetPrizeGearInstance();
					if (instance == null)
					{
						GearModel model = redeemer.GetPrizeGear();
						if (model is SpiritModel)
						{
							instance = new SpiritInstance(model as SpiritModel);
						}
						else if (model is ItemModel)
						{
							instance = new ItemInstance(model as ItemModel);
						}
					}
					if (this.RevealStartEvent != null)
					{
						this.RevealStartEvent();
					}
					this.Reveal(instance);
					while (this._isRevealing)
					{
						yield return null;
					}
					if (this.RevealEndEvent != null)
					{
						this.RevealEndEvent();
					}
					if (this._characterRecord == null)
					{
						yield break;
					}
					if (instance is SpiritInstance)
					{
						this._characterRecord.SpiritsRecord.MarkSpiritAsSeen(instance.GearModel as SpiritModel);
					}
					else if (instance is ItemInstance)
					{
						this._characterRecord.EquipmentRecord.MarkItemAsSeen(instance.GearModel as ItemModel);
					}
				}
				UITweenActivator tweener = this.tweeners[i];
				if (this._interrupt)
				{
					tweener.ForceToEnd();
				}
				else
				{
					tweener.PlayForward();
					yield return wait;
				}
			}
			i++;
		}
		int j = 0;
		int imax2 = icons.Count;
		while (j < imax2)
		{
			if (this._characterRecord == null)
			{
				yield break;
			}
			bool showReveal = RelicRevealUI.ShouldRevealReward(icons[j].Gear.GearModel);
			showReveal = (showReveal && !this._interrupt);
			if (showReveal)
			{
				if (this.RevealStartEvent != null)
				{
					this.RevealStartEvent();
				}
				icons[j].Reveal(true);
			}
			else
			{
				icons[j].ForceReveal();
			}
			while (!icons[j].IsRevealFinished)
			{
				yield return null;
			}
			if (showReveal && this.RevealEndEvent != null)
			{
				this.RevealEndEvent();
			}
			if (!this._interrupt)
			{
				yield return wait;
			}
			j++;
		}
		EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.AllRevealsFinished));
		this.PlayEndTween();
		yield break;
	}

	// Token: 0x060053F4 RID: 21492 RVA: 0x001B1430 File Offset: 0x001AF630
	private void Reveal(GearInstance instance)
	{
		RelicRevealUI.ShowReveal(instance, delegate
		{
			this._isRevealing = true;
		}, delegate
		{
			this._isRevealing = false;
		});
	}

	// Token: 0x04005886 RID: 22662
	public UIGrid grid;

	// Token: 0x04005887 RID: 22663
	public UISprite background;

	// Token: 0x04005888 RID: 22664
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference rewardContainerPrefab;

	// Token: 0x04005889 RID: 22665
	private float timeBetweenItems = 0.2f;

	// Token: 0x0400588A RID: 22666
	private List<RedeemerItem> _rewards;

	// Token: 0x0400588B RID: 22667
	private List<GameObject> _rewardContainers;

	// Token: 0x0400588C RID: 22668
	private List<UITweenActivator> tweeners = new List<UITweenActivator>();

	// Token: 0x0400588D RID: 22669
	private IEnumerator _revealCoroutine;

	// Token: 0x0400588E RID: 22670
	private bool _isGridRepositioning;

	// Token: 0x0400588F RID: 22671
	private bool _isRevealing;
}
