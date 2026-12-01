using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AB1 RID: 2737
public class UISuccessDialogueSpiritsWidget : UISuccessDialogueWidget
{
	// Token: 0x140000EE RID: 238
	// (add) Token: 0x0600540A RID: 21514 RVA: 0x001B1F40 File Offset: 0x001B0140
	// (remove) Token: 0x0600540B RID: 21515 RVA: 0x001B1F5C File Offset: 0x001B015C
	public event Action SpiritRevealStartEvent;

	// Token: 0x140000EF RID: 239
	// (add) Token: 0x0600540C RID: 21516 RVA: 0x001B1F78 File Offset: 0x001B0178
	// (remove) Token: 0x0600540D RID: 21517 RVA: 0x001B1F94 File Offset: 0x001B0194
	public event Action SpiritRevealEndEvent;

	// Token: 0x0600540E RID: 21518 RVA: 0x001B1FB0 File Offset: 0x001B01B0
	public override void Initialize(UIModalModel baseModel)
	{
		UIModalDungeonSuccessModel uimodalDungeonSuccessModel = (UIModalDungeonSuccessModel)baseModel;
		this.Initialize(uimodalDungeonSuccessModel.spirits, uimodalDungeonSuccessModel.spiritsSeen);
	}

	// Token: 0x0600540F RID: 21519 RVA: 0x001B1FD8 File Offset: 0x001B01D8
	public void Initialize(List<SpiritInstance> newSpirits, List<int> spiritsSeen)
	{
		this._newSpirits = newSpirits;
		if (this.ShouldDisplay())
		{
			this._spiritIcons = new List<SpiritIconUI>(this._newSpirits.Count);
			int i = 0;
			int count = this._newSpirits.Count;
			while (i < count)
			{
				SpiritIconUI component = NGUITools.AddChild(this.grid.gameObject, this.spiritIconPrefab.Value as GameObject).GetComponent<SpiritIconUI>();
				component.DisplayMode = eGearDisplayMode.VictoryScreen;
				component.SetSpirit(this._newSpirits[i], "Bundles/UI/UI_Containers/Icon_Crate_Crew_0{0}.png");
				this._spiritIcons.Add(component);
				i++;
			}
			this._spiritsSeen = spiritsSeen;
			if (this.placeHolder != null)
			{
				this.placeHolder.transform.parent = this.grid.transform;
			}
			else
			{
				Debug.LogError("Placeholder should not be null, this will cause display issues!");
			}
			this.GetInventoryComponent();
			this.grid.Reposition();
			UIGrid uigrid = this.grid;
			uigrid.onReposition = (UIGrid.OnReposition)Delegate.Combine(uigrid.onReposition, new UIGrid.OnReposition(delegate()
			{
				for (int j = 0; j < this._spiritIcons.Count; j++)
				{
					this._spiritIcons[j].InitTweener(this.timeBetweenSpirits * (float)j);
				}
			}));
		}
	}

	// Token: 0x06005410 RID: 21520 RVA: 0x001B20F8 File Offset: 0x001B02F8
	public override bool ShouldDisplay()
	{
		return this._newSpirits != null && this._newSpirits.Count > 0;
	}

	// Token: 0x06005411 RID: 21521 RVA: 0x001B2118 File Offset: 0x001B0318
	private void GetInventoryComponent()
	{
		if (this._spiritInventory == null)
		{
			this._spiritInventory = PlayerManager.LocalPlayerGameObject().GetComponent<SpiritInventoryComponent>();
		}
	}

	// Token: 0x06005412 RID: 21522 RVA: 0x001B213C File Offset: 0x001B033C
	protected override void OnBeginTweenFinished()
	{
		base.OnBeginTweenFinished();
		UITweenActivator uitweenActivator = new UITweenActivator(base.gameObject, 12, true);
		uitweenActivator.PlayForward();
		uitweenActivator.onFinished += delegate()
		{
			base.StartCoroutine(this.RevealSpiritsCoroutine());
		};
	}

	// Token: 0x06005413 RID: 21523 RVA: 0x001B2178 File Offset: 0x001B0378
	private IEnumerator RevealSpiritsCoroutine()
	{
		WaitForSeconds wait = new WaitForSeconds(this.timeBetweenReveals);
		int i = 0;
		int imax = this._spiritIcons.Count;
		while (i < imax)
		{
			if (!this._interrupt)
			{
				yield return wait;
			}
			bool isNew = !this._spiritsSeen.Contains(this._newSpirits[i].SpiritId);
			bool showReveal = isNew || this._newSpirits[i].Model.rarity >= GlobalUIData.Instance.minRarityToAlwaysReveal;
			if (!this._interrupt)
			{
				if (showReveal && this.SpiritRevealStartEvent != null)
				{
					this.SpiritRevealStartEvent();
				}
				this._spiritIcons[i].Reveal(showReveal);
			}
			else
			{
				this._spiritIcons[i].ForceReveal();
			}
			if (isNew)
			{
				this._spiritsSeen.Add(this._newSpirits[i].SpiritId);
			}
			while (!this._spiritIcons[i].IsRevealFinished)
			{
				yield return null;
			}
			if (showReveal && this.SpiritRevealEndEvent != null)
			{
				this.SpiritRevealEndEvent();
			}
			if (isNew)
			{
				this._spiritInventory.MarkSpiritAsSeen(this._newSpirits[i].Model);
			}
			i++;
		}
		this.PlayEndTween();
		yield break;
	}

	// Token: 0x040058B2 RID: 22706
	public UIGrid grid;

	// Token: 0x040058B3 RID: 22707
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference spiritIconPrefab;

	// Token: 0x040058B4 RID: 22708
	public float timeBetweenReveals = 0.1f;

	// Token: 0x040058B5 RID: 22709
	public GameObject placeHolder;

	// Token: 0x040058B6 RID: 22710
	private float timeBetweenSpirits = 0.2f;

	// Token: 0x040058B7 RID: 22711
	private List<SpiritInstance> _newSpirits;

	// Token: 0x040058B8 RID: 22712
	private List<SpiritIconUI> _spiritIcons;

	// Token: 0x040058B9 RID: 22713
	private List<int> _spiritsSeen;

	// Token: 0x040058BA RID: 22714
	private SpiritInventoryComponent _spiritInventory;
}
