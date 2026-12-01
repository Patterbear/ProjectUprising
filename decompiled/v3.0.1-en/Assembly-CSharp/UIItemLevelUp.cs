using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000770 RID: 1904
[Tutorial("Item Level Up", null, null, false, -1, null)]
public class UIItemLevelUp : UIInventoryLeftPanel
{
	// Token: 0x060037C7 RID: 14279 RVA: 0x0013A8F4 File Offset: 0x00138AF4
	protected override void Awake()
	{
		base.Awake();
		PlayerController playerController = PlayerManager.LocalPlayerController();
		if (playerController != null)
		{
			this._itemInventoryComponent = playerController.gameObject.GetComponent<ItemInventoryComponent>();
			this._miscInventoryComponent = playerController.gameObject.GetComponent<MiscInventoryComponent>();
		}
		this.powerUpSlots.onSacrificeChanged += this.UpdateCost;
	}

	// Token: 0x060037C8 RID: 14280 RVA: 0x0013A954 File Offset: 0x00138B54
	private void Start()
	{
		this.UpdateCost();
	}

	// Token: 0x060037C9 RID: 14281 RVA: 0x0013A95C File Offset: 0x00138B5C
	protected override void OnDestroy()
	{
		base.OnDestroy();
		this.powerUpSlots.selectedItem = null;
		this.powerUpSlots.onSacrificeChanged -= this.UpdateCost;
	}

	// Token: 0x060037CA RID: 14282 RVA: 0x0013A988 File Offset: 0x00138B88
	protected override void OnDisable()
	{
		base.OnDisable();
		if (this._scene != null)
		{
			this._scene.Hide();
		}
	}

	// Token: 0x060037CB RID: 14283 RVA: 0x0013A9B8 File Offset: 0x00138BB8
	public override void RefreshItemDisplay()
	{
		base.RefreshItemDisplay();
		this.powerUpSlots.selectedItem = this._selectedItem;
		if (this.powerUpSlots.selectedItem.ElementType != eElement.None)
		{
			NGUITools.SetActive(this.elementBonusTitleContrainer, true);
			this.elementTypeIcon.spriteName = this.powerUpSlots.selectedItem.ElementType.GetSpriteName();
			this.elementTypeIcon.color = this.powerUpSlots.selectedItem.ElementType.GetColor();
			ElementInfoController component = this.elementTypeIcon.gameObject.GetComponent<ElementInfoController>();
			component.TooltipData = new ElementTooltipData
			{
				ElementType = this.powerUpSlots.selectedItem.ElementType
			};
		}
		else
		{
			NGUITools.SetActive(this.elementBonusTitleContrainer, false);
		}
		if (this._scene == null)
		{
			this._scene = UIScene.LoadScene(false);
		}
		else
		{
			this._scene.Show();
		}
		this._scene.PlaceBehindNewUI();
		this._scene.InitializeItemDisplay(new List<ItemModel>
		{
			this._selectedItem.Model
		});
		this._scene.SetLocator(this.locatorWidget);
		this.rotater.enabled = true;
		NGUITools.SetActive(this.rotater.gameObject, true);
		this.rotater.scene = this._scene;
	}

	// Token: 0x060037CC RID: 14284 RVA: 0x0013AB1C File Offset: 0x00138D1C
	protected override void OnItemPowerUpOrEvo(ItemInstance item)
	{
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_Interact_Spirit_PowerUp, true);
		base.StartCoroutine(this.PowerUpVFX(item));
		foreach (ItemInstance item2 in this.powerUpSlots.GetItemsForSacrifice())
		{
			this._itemInventoryComponent.RemoveItemFromInventory(item2);
		}
	}

	// Token: 0x060037CD RID: 14285 RVA: 0x0013ABA8 File Offset: 0x00138DA8
	public void OnPowerUpButtonClick()
	{
		if (!base.gameObject.activeSelf)
		{
			return;
		}
		this.powerUpSlots.locked = true;
		this.powerUpButton.isEnabled = false;
		List<ItemInstance> itemsForSacrifice = this.powerUpSlots.GetItemsForSacrifice();
		if (itemsForSacrifice.Count > 0)
		{
			this.oldItem = new ItemInstance(this._selectedItem);
			EventManager.instance.Raise(new FuseOrPowerUpStartEvent());
			EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.PowerUpButtonPressed));
			this._itemInventoryComponent.PowerUpItem(this._selectedItem, itemsForSacrifice);
		}
	}

	// Token: 0x060037CE RID: 14286 RVA: 0x0013AC38 File Offset: 0x00138E38
	private void UpdateCost()
	{
		List<ItemInstance> itemsForSacrifice = this.powerUpSlots.GetItemsForSacrifice();
		int num = (this._selectedItem == null) ? 0 : this._selectedItem.CostToPowerUp(itemsForSacrifice);
		this.costLabel.LiteralText = num.ToString();
		if (this.powerUpButtonCenterer != null)
		{
			this.powerUpButtonCenterer.center = true;
		}
		if (itemsForSacrifice.Count > 0 && (long)num <= this._miscInventoryComponent.Gold)
		{
			this.powerUpButton.isEnabled = true;
		}
		else
		{
			this.powerUpButton.isEnabled = false;
		}
		long num2 = 0L;
		for (int i = 0; i < itemsForSacrifice.Count; i++)
		{
			num2 += itemsForSacrifice[i].GetSacrificeXPValue(this._selectedItem);
		}
		if (this._selectedItem != null)
		{
			this.xpBar.SetPowerUpXP(num2);
		}
	}

	// Token: 0x060037CF RID: 14287 RVA: 0x0013AD20 File Offset: 0x00138F20
	private void ClearPowerUpSlots()
	{
		this.powerUpSlots.ClearItems();
	}

	// Token: 0x060037D0 RID: 14288 RVA: 0x0013AD30 File Offset: 0x00138F30
	private IEnumerator PowerUpVFX(ItemInstance newItem)
	{
		float initialWait = 0f;
		float zoomTime = 0f;
		float powerUpVFXTime = 0f;
		this.inputBlocker.SetActive(true);
		List<GameObject> powerUpSlotVfx = new List<GameObject>();
		for (int i = 0; i < this.powerUpSlots.slots.Length; i++)
		{
			GameObject vfx = GlobalPrefabData.Instance.powerUpSlotVFX.LoadAsChild(this.powerUpSlots.slots[i].gameObject);
			powerUpSlotVfx.Add(vfx);
			UISpiritFuseVFX fuseVFX = vfx.GetComponent<UISpiritFuseVFX>();
			vfx.SetActive(false);
			initialWait = fuseVFX.initialWait;
			zoomTime = fuseVFX.zoomTime;
			powerUpVFXTime = fuseVFX.powerUpVFXTime;
		}
		yield return new WaitForSeconds(initialWait);
		UITweenActivator alphaTweener = new UITweenActivator(this.powerUpSlots.gameObject, 0, true);
		alphaTweener.PlayForward();
		for (int j = 0; j < powerUpSlotVfx.Count; j++)
		{
			powerUpSlotVfx[j].SetActive(true);
			powerUpSlotVfx[j].GetComponent<UISpiritFuseVFX>().MoveParent(this.zoomLocator.position);
		}
		yield return new WaitForSeconds(zoomTime);
		GameObject powerUpVfx = GlobalPrefabData.Instance.powerUpVFX.LoadAsChild(this.powerUpVFXTarget.gameObject);
		GameUtils.ChangeChildrenLayers(powerUpVfx, "ParticleFX");
		yield return new WaitForSeconds(powerUpVFXTime);
		UnityEngine.Object.Destroy(powerUpVfx);
		for (int k = 0; k < powerUpSlotVfx.Count; k++)
		{
			UnityEngine.Object.Destroy(powerUpSlotVfx[k]);
		}
		alphaTweener.PlayReverse();
		bool doneWithResultsScreen = false;
		GameObject resultScreen = UIHierarchyHelper.Instance.LoadAndPlace((GameObject)this.resultPrefab.Value, UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center));
		resultScreen.GetComponent<ItemLevelUpResultController>().StartAnimation(newItem, this.oldItem, delegate
		{
			doneWithResultsScreen = true;
		});
		this.resultPrefab.UnloadAsset();
		this.ClearPowerUpSlots();
		this.inputBlocker.SetActive(false);
		while (!doneWithResultsScreen)
		{
			yield return null;
		}
		this.powerUpSlots.locked = false;
		this.oldItem = null;
		if (newItem.PowerUpLevel >= newItem.Model.maxPowerUpLevel)
		{
			this._invUIController.OnBackButton();
		}
		this._invUIController.RefreshItemDisplay();
		yield break;
	}

	// Token: 0x04004090 RID: 16528
	public ItemPowerUpSlotGroupController powerUpSlots;

	// Token: 0x04004091 RID: 16529
	public GameObject inputBlocker;

	// Token: 0x04004092 RID: 16530
	public Transform zoomLocator;

	// Token: 0x04004093 RID: 16531
	public GameObject powerUpVFXTarget;

	// Token: 0x04004094 RID: 16532
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference resultPrefab;

	// Token: 0x04004095 RID: 16533
	public UILabel costLabel;

	// Token: 0x04004096 RID: 16534
	[Tutorial("Level Up Button", null, null, true, -1, null)]
	public UIButton powerUpButton;

	// Token: 0x04004097 RID: 16535
	public UIFusionWidgetContainer powerUpButtonCenterer;

	// Token: 0x04004098 RID: 16536
	public UIItemXPBar xpBar;

	// Token: 0x04004099 RID: 16537
	public UIWidget locatorWidget;

	// Token: 0x0400409A RID: 16538
	public RotateCharacter rotater;

	// Token: 0x0400409B RID: 16539
	private ItemInventoryComponent _itemInventoryComponent;

	// Token: 0x0400409C RID: 16540
	private MiscInventoryComponent _miscInventoryComponent;

	// Token: 0x0400409D RID: 16541
	private UIScene _scene;

	// Token: 0x0400409E RID: 16542
	private ItemInstance oldItem;

	// Token: 0x0400409F RID: 16543
	public GameObject elementBonusTitleContrainer;

	// Token: 0x040040A0 RID: 16544
	public UISprite elementTypeIcon;
}
