using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AAB RID: 2731
public class UISuccessDialogueGachaWidget : UISuccessDialogueWidget
{
	// Token: 0x140000EA RID: 234
	// (add) Token: 0x060053D4 RID: 21460 RVA: 0x001B06A8 File Offset: 0x001AE8A8
	// (remove) Token: 0x060053D5 RID: 21461 RVA: 0x001B06C4 File Offset: 0x001AE8C4
	public event Action GearRevealStartEvent;

	// Token: 0x140000EB RID: 235
	// (add) Token: 0x060053D6 RID: 21462 RVA: 0x001B06E0 File Offset: 0x001AE8E0
	// (remove) Token: 0x060053D7 RID: 21463 RVA: 0x001B06FC File Offset: 0x001AE8FC
	public event Action GearRevealEndEvent;

	// Token: 0x060053D8 RID: 21464 RVA: 0x001B0718 File Offset: 0x001AE918
	public override void Initialize(UIModalModel baseModel)
	{
		UIModalDungeonSuccessModel uimodalDungeonSuccessModel = (UIModalDungeonSuccessModel)baseModel;
		List<GearInstance> list = new List<GearInstance>();
		foreach (SpiritInstance item in uimodalDungeonSuccessModel.spirits)
		{
			list.Add(item);
		}
		foreach (ItemInstance item2 in uimodalDungeonSuccessModel.items)
		{
			list.Add(item2);
		}
		this.Initialize(list, true);
	}

	// Token: 0x060053D9 RID: 21465 RVA: 0x001B07EC File Offset: 0x001AE9EC
	public void Initialize(List<GearInstance> newGear, bool showReveals = true)
	{
		this._showReveals = showReveals;
		this._newGear = newGear;
		if (this.ShouldDisplay())
		{
			this._icons = new List<GearIconUI>(this._newGear.Count);
			int i = 0;
			int count = this._newGear.Count;
			while (i < count)
			{
				if (this._newGear[i] is SpiritInstance)
				{
					SpiritIconUI component = NGUITools.AddChild(this.grid.gameObject, this.spiritIconPrefab.Value as GameObject).GetComponent<SpiritIconUI>();
					component.DisplayMode = eGearDisplayMode.GachaReveal;
					component.SetSpirit(this._newGear[i] as SpiritInstance, "Bundles/UI/UI_Containers/Icon_Crate_Crew_0{0}.png");
					this._icons.Add(component);
				}
				else if (this._newGear[i] is ItemInstance)
				{
					ItemIconUI component2 = NGUITools.AddChild(this.grid.gameObject, this.itemIconPrefab.Value as GameObject).GetComponent<ItemIconUI>();
					component2.DisplayMode = eGearDisplayMode.GachaReveal;
					component2.SetItem(this._newGear[i] as ItemInstance, showReveals, 1);
					this._icons.Add(component2);
				}
				i++;
			}
			if (this.placeHolder != null)
			{
				this.placeHolder.transform.parent = this.grid.transform;
			}
			else
			{
				Debug.LogError("Placeholder should not be null, this will cause display issues!");
			}
			this.GetInventoryComponents();
			UIFusionWidgetContainer center = base.GetComponentInChildren<UIFusionWidgetContainer>();
			this.grid.Reposition();
			UIGrid uigrid = this.grid;
			uigrid.onReposition = (UIGrid.OnReposition)Delegate.Combine(uigrid.onReposition, new UIGrid.OnReposition(delegate()
			{
				for (int j = 0; j < this._icons.Count; j++)
				{
					this._icons[j].InitTweener(this.timeBetweenGear * (float)j);
				}
				if (this.placeHolder != null && center != null)
				{
					this.placeHolder.SetActive(false);
					center.Center();
					this.placeHolder.SetActive(true);
				}
			}));
		}
	}

	// Token: 0x060053DA RID: 21466 RVA: 0x001B09B0 File Offset: 0x001AEBB0
	public override bool ShouldDisplay()
	{
		return this._newGear != null && this._newGear.Count > 0;
	}

	// Token: 0x060053DB RID: 21467 RVA: 0x001B09D0 File Offset: 0x001AEBD0
	private void GetInventoryComponents()
	{
		GameObject gameObject = null;
		if (this._spiritInventory == null)
		{
			gameObject = PlayerManager.LocalPlayerGameObject();
			this._spiritInventory = gameObject.GetComponent<SpiritInventoryComponent>();
		}
		if (this._itemInventory == null)
		{
			if (gameObject == null)
			{
				gameObject = PlayerManager.LocalPlayerGameObject();
			}
			this._itemInventory = gameObject.GetComponent<ItemInventoryComponent>();
		}
	}

	// Token: 0x060053DC RID: 21468 RVA: 0x001B0A34 File Offset: 0x001AEC34
	protected override void OnBeginTweenFinished()
	{
		base.OnBeginTweenFinished();
		if (this._icons != null && this._icons.Count > 0)
		{
			this._tweenGroupsRunning = new HashSet<int>();
			for (int i = 0; i < this._icons.Count; i++)
			{
				GearIconUI gearIconUI = this._icons[i];
				if (!(gearIconUI == null))
				{
					int tweenGroup = gearIconUI.TweenerGroup;
					if (this._tweenGroupsRunning.Add(tweenGroup))
					{
						UITweenActivator uitweenActivator = new UITweenActivator(base.gameObject, tweenGroup, true);
						if (this._interrupt)
						{
							uitweenActivator.ForceToEnd();
						}
						else
						{
							uitweenActivator.onFinished += delegate()
							{
								if (this._tweenGroupsRunning != null)
								{
									this._tweenGroupsRunning.Remove(tweenGroup);
								}
							};
							uitweenActivator.PlayForward();
						}
					}
					if (!this._interrupt)
					{
						gearIconUI.StartCoroutine(gearIconUI.PlaySlideSound());
					}
				}
			}
			if (this._interrupt)
			{
				this._tweenGroupsRunning.Clear();
			}
			base.StartCoroutine(this.RevealGearCoroutine());
		}
		else
		{
			this.PlayEndTween();
		}
	}

	// Token: 0x060053DD RID: 21469 RVA: 0x001B0B60 File Offset: 0x001AED60
	private IEnumerator RevealGearCoroutine()
	{
		while (this._tweenGroupsRunning != null && this._tweenGroupsRunning.Count > 0)
		{
			yield return 0;
		}
		WaitForSeconds wait = new WaitForSeconds(this.timeBetweenReveals);
		int i = 0;
		int imax = this._icons.Count;
		while (i < imax)
		{
			if (!(this._icons[i] == null) && this._newGear[i] != null)
			{
				if (!this._interrupt && this._showReveals)
				{
					yield return wait;
				}
				bool isNew = false;
				if (this._newGear[i] is SpiritInstance)
				{
					isNew = (this._showReveals && !this._spiritInventory.HasSeenSpirit(this._newGear[i].GearModel as SpiritModel));
				}
				else if (this._newGear[i] is ItemInstance)
				{
					isNew = (this._showReveals && !this._itemInventory.HasSeenItem(this._newGear[i].GearModel as ItemModel));
				}
				bool showReveal = isNew || this._newGear[i].RarityValue > 3;
				if (!this._interrupt && this._showReveals)
				{
					if (showReveal && this.GearRevealStartEvent != null)
					{
						this.GearRevealStartEvent();
					}
					this._icons[i].Reveal(showReveal);
				}
				else
				{
					this._icons[i].ForceReveal();
				}
				while (!this._icons[i].IsRevealFinished)
				{
					yield return null;
				}
				if (showReveal && this.GearRevealEndEvent != null)
				{
					this.GearRevealEndEvent();
				}
				if (isNew)
				{
					if (this._newGear[i] is SpiritInstance)
					{
						this._spiritInventory.MarkSpiritAsSeen(this._newGear[i].GearModel as SpiritModel);
					}
					else if (this._newGear[i] is ItemInstance)
					{
						this._itemInventory.MarkItemAsSeen(this._newGear[i].GearModel as ItemModel);
					}
				}
			}
			i++;
		}
		this.PlayEndTween();
		yield break;
	}

	// Token: 0x04005870 RID: 22640
	public UIGrid grid;

	// Token: 0x04005871 RID: 22641
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference spiritIconPrefab;

	// Token: 0x04005872 RID: 22642
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference itemIconPrefab;

	// Token: 0x04005873 RID: 22643
	public float timeBetweenReveals = 0.1f;

	// Token: 0x04005874 RID: 22644
	public GameObject placeHolder;

	// Token: 0x04005875 RID: 22645
	private float timeBetweenGear = 0.2f;

	// Token: 0x04005876 RID: 22646
	private List<GearInstance> _newGear;

	// Token: 0x04005877 RID: 22647
	private List<GearIconUI> _icons;

	// Token: 0x04005878 RID: 22648
	private SpiritInventoryComponent _spiritInventory;

	// Token: 0x04005879 RID: 22649
	private ItemInventoryComponent _itemInventory;

	// Token: 0x0400587A RID: 22650
	private bool _showReveals = true;

	// Token: 0x0400587B RID: 22651
	private HashSet<int> _tweenGroupsRunning;
}
