using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AAD RID: 2733
public class UISuccessDialogueInventoryWidget : UISuccessDialogueWidget
{
	// Token: 0x060053E2 RID: 21474 RVA: 0x001B0C18 File Offset: 0x001AEE18
	public override void Initialize(UIModalModel baseModel)
	{
		UIModalDungeonSuccessModel uimodalDungeonSuccessModel = (UIModalDungeonSuccessModel)baseModel;
		this._newItems = uimodalDungeonSuccessModel.items;
		this._itemsSeen = new List<int>(CharacterManager.Instance.CurrentCharacter.EquipmentRecord.itemIdsSeen);
		if (this.ShouldDisplay())
		{
			this._inventoryIcons = new List<ItemIconUI>(this._newItems.Count);
			for (int i = 0; i < this._newItems.Count; i++)
			{
				ItemIconUI component = NGUITools.AddChild(this.grid.gameObject, this.itemIconPrefab.Value as GameObject).GetComponent<ItemIconUI>();
				component.SetItem(this._newItems[i], true, 1);
				this._inventoryIcons.Add(component);
			}
			this.placeHolder.transform.parent = this.grid.transform;
			this.grid.Reposition();
			UIGrid uigrid = this.grid;
			uigrid.onReposition = (UIGrid.OnReposition)Delegate.Combine(uigrid.onReposition, new UIGrid.OnReposition(delegate()
			{
				for (int j = 0; j < this._inventoryIcons.Count; j++)
				{
					this._inventoryIcons[j].InitTweener(this.timeBetweenItems * (float)j);
				}
				base.transform.parent.GetComponent<UITable>().Reposition();
			}));
		}
	}

	// Token: 0x060053E3 RID: 21475 RVA: 0x001B0D28 File Offset: 0x001AEF28
	public override bool ShouldDisplay()
	{
		return this._newItems != null && this._newItems.Count > 0;
	}

	// Token: 0x060053E4 RID: 21476 RVA: 0x001B0D48 File Offset: 0x001AEF48
	protected override void OnBeginTweenFinished()
	{
		base.OnBeginTweenFinished();
		UITweenActivator uitweenActivator = new UITweenActivator(base.gameObject, 11, true);
		uitweenActivator.PlayForward();
		uitweenActivator.onFinished += delegate()
		{
			base.StartCoroutine(this.InventoryPopGreen());
		};
	}

	// Token: 0x060053E5 RID: 21477 RVA: 0x001B0D84 File Offset: 0x001AEF84
	private IEnumerator InventoryPopGreen()
	{
		WaitForSeconds wait = new WaitForSeconds(this.timeBetweenPops);
		for (int i = 0; i < this._inventoryIcons.Count; i++)
		{
			if (!this._interrupt)
			{
				yield return wait;
			}
			bool isNew = !this._itemsSeen.Contains(this._newItems[i].Model.id);
			bool shouldReveal = isNew || this._newItems[i].Model.rarity >= (eItemRarity)GlobalUIData.Instance.minRarityToAlwaysReveal;
			this._inventoryIcons[i].Reveal(shouldReveal);
			while (!this._inventoryIcons[i].IsRevealFinished)
			{
				yield return null;
			}
			if (isNew)
			{
				this._itemsSeen.Add(this._newItems[i].Model.id);
			}
			this._inventoryIcons[i].PlayGreenPop();
		}
		this.PlayEndTween();
		yield break;
	}

	// Token: 0x0400587E RID: 22654
	public UIGrid grid;

	// Token: 0x0400587F RID: 22655
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference itemIconPrefab;

	// Token: 0x04005880 RID: 22656
	public GameObject placeHolder;

	// Token: 0x04005881 RID: 22657
	private float timeBetweenPops = 0.2f;

	// Token: 0x04005882 RID: 22658
	private float timeBetweenItems = 0.2f;

	// Token: 0x04005883 RID: 22659
	private List<ItemInstance> _newItems;

	// Token: 0x04005884 RID: 22660
	private List<ItemIconUI> _inventoryIcons;

	// Token: 0x04005885 RID: 22661
	private List<int> _itemsSeen;
}
