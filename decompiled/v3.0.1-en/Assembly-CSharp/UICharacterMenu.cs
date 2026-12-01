using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200076A RID: 1898
[Tutorial("Character Menu", null, null, false, -1, null)]
public class UICharacterMenu : FusionScreenUI
{
	// Token: 0x0600379E RID: 14238 RVA: 0x001397E8 File Offset: 0x001379E8
	private void Awake()
	{
		foreach (UIButton uibutton in this.disabledButtons)
		{
			uibutton.enabled = false;
		}
		if (this.armoryButton != null)
		{
			NGUITools.SetActive(this.armoryButton, UIArmory.IsUnlocked);
		}
	}

	// Token: 0x0600379F RID: 14239 RVA: 0x00139870 File Offset: 0x00137A70
	public IEnumerator Start()
	{
		yield return null;
		this.ShowCharacterModel(true, true);
		this.rotator.scene = InventoryCharacterContainer.Instance.Scene;
		yield break;
	}

	// Token: 0x060037A0 RID: 14240 RVA: 0x0013988C File Offset: 0x00137A8C
	protected override void OnDestroy()
	{
		if (!GameEngine.IsShuttingDown)
		{
			base.OnDestroy();
		}
		if (InventoryCharacterContainer.HasInstance)
		{
			InventoryCharacterContainer.Instance.Show(false, base.gameObject);
		}
	}

	// Token: 0x060037A1 RID: 14241 RVA: 0x001398C4 File Offset: 0x00137AC4
	public override void Show(bool isShowing, float uiFadeTime)
	{
		base.Show(isShowing, uiFadeTime);
		this.ShowCharacterModel(isShowing, true);
	}

	// Token: 0x060037A2 RID: 14242 RVA: 0x001398D8 File Offset: 0x00137AD8
	public void ShowCharacterModel(bool isShow, bool enablePostFX)
	{
		if (!isShow && !InventoryCharacterContainer.HasInstance)
		{
			return;
		}
		InventoryCharacterContainer.Instance.Show(isShow, base.gameObject);
		if (isShow)
		{
			InventoryCharacterContainer.Instance.SetLocator(this.modelLocator);
			InventoryCharacterContainer.Instance.Scene.PlaceBehindNewUI();
		}
	}

	// Token: 0x060037A3 RID: 14243 RVA: 0x0013992C File Offset: 0x00137B2C
	public void OnCustomizeClick()
	{
		UIUtils.ShowLoadingScreen(delegate
		{
			GameStateCharacterSelector.isFromGameToCustomization = true;
			GameStateCharacterSelector.isGoToCustomization = true;
			GameStateManager.ToCharacterSelect();
		}, null, null);
	}

	// Token: 0x0400405F RID: 16479
	[Tutorial("Inventory Button", null, null, true, -1, null)]
	public GameObject inventoryButton;

	// Token: 0x04004060 RID: 16480
	[Tutorial("Abilities Button", null, null, true, -1, null)]
	public GameObject abilitiesButton;

	// Token: 0x04004061 RID: 16481
	[Tutorial("Armory Button", null, null, true, -1, null)]
	public GameObject armoryButton;

	// Token: 0x04004062 RID: 16482
	public UIWidget modelLocator;

	// Token: 0x04004063 RID: 16483
	public List<UIButton> disabledButtons;

	// Token: 0x04004064 RID: 16484
	public RotateCharacter rotator;

	// Token: 0x04004065 RID: 16485
	private GameObject _characterContainerPrefab;
}
