using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200092C RID: 2348
public class UIArmorySetCompletionModalWindow : UIModalWindow, ITooltippable<BlueprintModel>, ITooltippable
{
	// Token: 0x17000BC9 RID: 3017
	// (get) Token: 0x060046CA RID: 18122 RVA: 0x0016D778 File Offset: 0x0016B978
	public BlueprintModel TooltipData
	{
		get
		{
			return GlobalArmoryData.Instance.GetBlueprintForModel(this._setModel);
		}
	}

	// Token: 0x060046CB RID: 18123 RVA: 0x0016D78C File Offset: 0x0016B98C
	public void SetAsCustomAppearance()
	{
		this.title.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_ArmoryRewards_AppearanceEquipped", true), GlobalStringData.GetLocalizedString(this._setModel.displayName, true));
		this._hasSetAppearance = true;
		GameUtils.GetCurrentRecord().CustomizationRecord.SetVanitySet(this._setModel);
		NGUITools.SetActive(this.firstPageButtons, false);
		NGUITools.SetActive(this.secondPageButtons, true);
		this._scene.ResetRotation();
		TweenAlpha.Begin(this.firstPage, 0.5f, 0f);
		TweenHeight.Begin(this.mannequinTarget, 1f, Mathf.RoundToInt((float)this.mannequinTarget.height * 1.2f));
		GameObject gameObject = Assets.Load<GameObject>(GlobalPrefabData.Instance.armorySetAppearanceVFX.PathWithoutExtension);
		NGUITools.SetLayer(NGUITools.AddChild(this.vfxTarget, gameObject), LayerMask.NameToLayer("Front"));
		Assets.Unload(gameObject);
	}

	// Token: 0x060046CC RID: 18124 RVA: 0x0016D87C File Offset: 0x0016BA7C
	public override void SetModel(UIModalModel model)
	{
		this._setModel = (model as UIArmoryRewardsModalModel).setModel;
		model.PreLocalizedTextBody = string.Format(GlobalStringData.GetLocalizedString("ID_UI_ArmoryRewards_SetCompleted_Body", true), GlobalStringData.GetLocalizedString(this._setModel.DisplayName, true));
		ItemModel itemModel = this._setModel.GetMainItem() as ItemModel;
		if (itemModel != null)
		{
			UIRarityStars.SetupRarityForItem(itemModel, this.stars, this.rarityLabel, false);
		}
		else
		{
			this.stars.SetStars(this._setModel.Rarity, this._setModel.MetaSet.GetMaxRarity());
		}
		BaseItemIcon[] array = null;
		ArmoryUtils.PopulateGridWithInstances(this._setModel, this.setItemsGrid, ref array, 5, true);
		new GameObject("DummyWeapon")
		{
			transform = 
			{
				parent = this.setItemsGrid.transform
			}
		}.transform.SetSiblingIndex(2);
		this.blueprintContainer.SetActive(this.TooltipData != null);
		base.SetModel(model);
	}

	// Token: 0x060046CD RID: 18125 RVA: 0x0016D980 File Offset: 0x0016BB80
	public override IEnumerator OnOpened()
	{
		yield return base.StartCoroutine(base.OnOpened());
		this._scene = UIScene.LoadScene(true);
		this._scene.SetLocator(this.mannequinTarget);
		UIScene scene = this._scene;
		List<ItemModel> items;
		if (this._setModel.appearance != null && this._setModel.appearance.Count > 0)
		{
			items = this._setModel.appearance;
		}
		else
		{
			items = this._setModel.Items.ConvertAll<ItemModel>((ICompletableGear m) => (m != null) ? (m.CompletableModel as ItemModel) : null);
		}
		scene.InitializeItemDisplay(items);
		this._scene.PlaceInFrontOfNewUI();
		LightingUtils.ToggleUILighting(true, null, null, false, null);
		this.mannequinTarget.GetComponent<RotateCharacter>().scene = this._scene;
		yield break;
	}

	// Token: 0x060046CE RID: 18126 RVA: 0x0016D99C File Offset: 0x0016BB9C
	public override IEnumerator OnClosed()
	{
		if (this._hasSetAppearance)
		{
			CharacterManager.Instance.UpdateCharacter(GameUtils.GetCurrentRecord(), false, null, true, false);
		}
		LightingUtils.RestoreLastLightingSetup();
		if (this._scene != null)
		{
			this._scene.Destroy();
		}
		yield return base.StartCoroutine(base.OnClosed());
		yield break;
	}

	// Token: 0x060046CF RID: 18127 RVA: 0x0016D9B8 File Offset: 0x0016BBB8
	public override bool TakeBackButtonAction()
	{
		this.OnConfirm();
		return true;
	}

	// Token: 0x060046D0 RID: 18128 RVA: 0x0016D9C4 File Offset: 0x0016BBC4
	public void OnTooltipped(ITooltipController tooltip)
	{
	}

	// Token: 0x04004C53 RID: 19539
	public UIWidget mannequinTarget;

	// Token: 0x04004C54 RID: 19540
	public UIRarityStars stars;

	// Token: 0x04004C55 RID: 19541
	public UIRarityLabel rarityLabel;

	// Token: 0x04004C56 RID: 19542
	public UIGrid setItemsGrid;

	// Token: 0x04004C57 RID: 19543
	public GameObject firstPage;

	// Token: 0x04004C58 RID: 19544
	public GameObject firstPageButtons;

	// Token: 0x04004C59 RID: 19545
	public GameObject secondPageButtons;

	// Token: 0x04004C5A RID: 19546
	public GameObject vfxTarget;

	// Token: 0x04004C5B RID: 19547
	public GameObject blueprintContainer;

	// Token: 0x04004C5C RID: 19548
	private UIScene _scene;

	// Token: 0x04004C5D RID: 19549
	private ArmorySetModel _setModel;

	// Token: 0x04004C5E RID: 19550
	private bool _hasSetAppearance;
}
