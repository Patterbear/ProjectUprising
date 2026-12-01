using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000928 RID: 2344
public class UIArmoryDetailsPanel : MonoBehaviour, ITooltippable<BlueprintModel>, ITooltippable
{
	// Token: 0x17000BC7 RID: 3015
	// (get) Token: 0x060046B3 RID: 18099 RVA: 0x0016C888 File Offset: 0x0016AA88
	public BlueprintModel TooltipData
	{
		get
		{
			return GlobalArmoryData.Instance.GetBlueprintForModel(this._model);
		}
	}

	// Token: 0x060046B4 RID: 18100 RVA: 0x0016C89C File Offset: 0x0016AA9C
	private void OnDestroy()
	{
		if (this.characterScene != null)
		{
			UnityEngine.Object.Destroy(this.characterScene.gameObject);
		}
	}

	// Token: 0x060046B5 RID: 18101 RVA: 0x0016C8C0 File Offset: 0x0016AAC0
	private void Awake()
	{
		this._cellWidth = this.rarityStarsGrid.cellWidth;
	}

	// Token: 0x060046B6 RID: 18102 RVA: 0x0016C8D4 File Offset: 0x0016AAD4
	private void OnEnable()
	{
		if (CharacterManager.Instance.CurrentCharacter != null)
		{
			CharacterManager.Instance.CurrentCharacter.CustomizationRecord.VanitySetChanged += this.UpdateAppearance;
		}
	}

	// Token: 0x060046B7 RID: 18103 RVA: 0x0016C910 File Offset: 0x0016AB10
	private void OnDisable()
	{
		if (this.characterScene != null)
		{
			this.characterScene.Hide();
		}
		if (CharacterManager.Instance.CurrentCharacter != null)
		{
			CharacterManager.Instance.CurrentCharacter.CustomizationRecord.VanitySetChanged -= this.UpdateAppearance;
		}
	}

	// Token: 0x060046B8 RID: 18104 RVA: 0x0016C968 File Offset: 0x0016AB68
	public void SetArmorySet(ArmorySetModel model, ArmoryMetaSetModel metaSet)
	{
		this._model = model;
		this.setNameLabel.text = model.DisplayName;
		bool completed = model.Completed;
		bool flag = completed && this._model.Type == ArmorySetModel.eArmorySetType.Armor;
		BlueprintModel tooltipData = this.TooltipData;
		bool flag2 = tooltipData != null && (model.Type == ArmorySetModel.eArmorySetType.Armor || model.Type == ArmorySetModel.eArmorySetType.Weapon);
		bool flag3 = model.Completed || (flag2 && tooltipData.Completed);
		NGUITools.SetActive(this.blueprint.transform.parent.gameObject, flag2);
		if (flag2)
		{
			this.blueprint.LoadMainTexture((model.type != ArmorySetModel.eArmorySetType.Armor) ? ((!flag3) ? "Bundles/UI/UI_Crew_Portraits/Icon_BluprintWeapon_Off.png" : "Bundles/UI/UI_Crew_Portraits/Icon_BluprintWeapon_On.png") : ((!flag3) ? "Bundles/UI/UI_Crew_Portraits/Icon_BluprintGear_Off.png" : "Bundles/UI/UI_Crew_Portraits/Icon_BluprintGear_On.png"));
		}
		NGUITools.SetActive(this.flipArrow.gameObject, completed);
		NGUITools.SetActive(this.lowerBar, flag2 || (completed && this._model.type == ArmorySetModel.eArmorySetType.Armor));
		NGUITools.SetActive(this.lowerBarCompleted, flag);
		NGUITools.SetActive(this.lowerBarIncomplete, flag2 && !flag);
		this.UpdateAppearance();
		List<int> rarities = model.Rarities;
		NGUITools.SetActive(this.rarityStarSeparator.gameObject, rarities.Count > 1);
		int num = (rarities.Count <= 1) ? -1 : rarities[1];
		ItemModel itemModel = model.GetMainItemForRarity(rarities[0]) as ItemModel;
		if (itemModel != null)
		{
			UIRarityStars.SetupRarityForItem(itemModel, this.rarityStars, this.rarityLabel, false);
		}
		else
		{
			this.rarityStars.SetStars(rarities[0], rarities[0]);
		}
		this.rarityStars2.SetStars(num, num);
		int num2 = rarities[0] + 1 + ((num < 0) ? 0 : (num + 2));
		if (num2 > this.maxAllowedInRarityGrid)
		{
			this.rarityStarsGrid.cellWidth = this._cellWidth * ((float)(this.maxAllowedInRarityGrid - 1) / (float)(num2 - 1));
		}
		this.rarityStarsGrid.Reposition();
		ArmoryUtils.PopulateGridWithInstances(model, this.itemsGrid, ref this._icons, 6, true);
		if (model.type == ArmorySetModel.eArmorySetType.Armor)
		{
			if (this._dummyObject == null)
			{
				this._dummyObject = new GameObject("DummyWeapon");
				this._dummyObject.transform.parent = this.itemsGrid.transform;
				this._dummyObject.transform.SetSiblingIndex(2);
			}
			this._dummyObject.SetActive(true);
		}
		else if (this._dummyObject != null)
		{
			this._dummyObject.SetActive(false);
		}
		this.itemsGrid.Reposition();
		if (this.characterScene == null)
		{
			this.characterScene = UIScene.LoadScene(false);
			this.characterScene.additionalRTCameras = new Camera[]
			{
				GameObject.Find("OrthoCam").GetComponent<Camera>()
			};
			this.modelHolder.GetComponent<RotateCharacter>().scene = this.characterScene;
			this.characterScene.modelCamera.depth = 4.5f;
			this.characterScene.modelCamera.clearFlags = CameraClearFlags.Nothing;
		}
		this._sceneInitialized = false;
		this.characterScene.SetLocator(this.modelHolder);
		this.ShowCompletePanel(completed);
	}

	// Token: 0x060046B9 RID: 18105 RVA: 0x0016CD04 File Offset: 0x0016AF04
	public void OnTooltipped(ITooltipController tooltip)
	{
	}

	// Token: 0x060046BA RID: 18106 RVA: 0x0016CD08 File Offset: 0x0016AF08
	public void TogglePanelMode()
	{
		base.StartCoroutine(this.SuperFancyFlipAnimation(!this._showingCompletePanel));
	}

	// Token: 0x060046BB RID: 18107 RVA: 0x0016CD20 File Offset: 0x0016AF20
	public void ToggleAppearance()
	{
		if (this._model.Completed)
		{
			CharacterManager.Instance.CurrentCharacter.CustomizationRecord.SetVanitySet(this._model);
			CharacterManager.Instance.UpdateCharacter(CharacterManager.Instance.CurrentCharacter, false, null, true, false);
		}
	}

	// Token: 0x060046BC RID: 18108 RVA: 0x0016CD70 File Offset: 0x0016AF70
	private void UpdateAppearance()
	{
		this.appearanceCheckbox.Check(CharacterManager.Instance.CurrentCharacter.CustomizationRecord.vanitySet == this._model);
	}

	// Token: 0x060046BD RID: 18109 RVA: 0x0016CDA8 File Offset: 0x0016AFA8
	private void ShowCompletePanel(bool show)
	{
		this._showingCompletePanel = show;
		NGUITools.SetActive(this.completePanel, this._showingCompletePanel);
		NGUITools.SetActive(this.incompletePanel, !this._showingCompletePanel);
		this.modelHolder.GetComponent<RotateCharacter>().enabled = this._showingCompletePanel;
		if (show && !this._sceneInitialized)
		{
			this.InitializeScene();
		}
		if (this.characterScene != null)
		{
			this.characterScene.Show(show);
		}
	}

	// Token: 0x060046BE RID: 18110 RVA: 0x0016CE2C File Offset: 0x0016B02C
	private void InitializeScene()
	{
		List<ICompletableGear> items = this._model.Items;
		if (this._model.MetaSet.Type == ArmorySetModel.eArmorySetType.Weapon)
		{
			this.characterScene.InitializeItemDisplay(new List<ItemModel>
			{
				items[0].CompletableModel as ItemModel
			});
		}
		else if (this._model.MetaSet.Type == ArmorySetModel.eArmorySetType.Armor)
		{
			List<ItemModel> list;
			if (this._model.appearance != null && this._model.appearance.Count > 0)
			{
				list = this._model.appearance;
			}
			else
			{
				list = this._model.Items.ConvertAll<ItemModel>((ICompletableGear m) => (m != null) ? (m.CompletableModel as ItemModel) : null);
			}
			List<ItemModel> items2 = list;
			this.characterScene.InitializeItemDisplay(items2);
		}
		else if (this._model.MetaSet.Type == ArmorySetModel.eArmorySetType.Crew)
		{
			this.characterScene.InitializeFullSpiritPortrait(items[0].CompletableModel as SpiritModel, true);
		}
		this._sceneInitialized = true;
	}

	// Token: 0x060046BF RID: 18111 RVA: 0x0016CF50 File Offset: 0x0016B150
	private IEnumerator SuperFancyFlipAnimation(bool showmodel)
	{
		this.flipArrow.isEnabled = false;
		TweenScale ts = TweenScale.Begin(this.completePanel.transform.parent.gameObject, 0.2f, new Vector3(0f, 0f, 0f));
		while (ts.tweenFactor < 1f)
		{
			yield return null;
		}
		this.ShowCompletePanel(showmodel);
		ts.PlayReverse();
		while (ts.tweenFactor > 0f)
		{
			yield return null;
		}
		this.flipArrow.isEnabled = true;
		yield break;
	}

	// Token: 0x04004C27 RID: 19495
	public UILabel setNameLabel;

	// Token: 0x04004C28 RID: 19496
	public UIRarityStars rarityStars;

	// Token: 0x04004C29 RID: 19497
	public UILabel rarityStarSeparator;

	// Token: 0x04004C2A RID: 19498
	public UIRarityStars rarityStars2;

	// Token: 0x04004C2B RID: 19499
	public UIRarityLabel rarityLabel;

	// Token: 0x04004C2C RID: 19500
	public UIGrid rarityStarsGrid;

	// Token: 0x04004C2D RID: 19501
	public int maxAllowedInRarityGrid = 7;

	// Token: 0x04004C2E RID: 19502
	public UIGrid itemsGrid;

	// Token: 0x04004C2F RID: 19503
	public UITextureAsync blueprint;

	// Token: 0x04004C30 RID: 19504
	public GameObject completePanel;

	// Token: 0x04004C31 RID: 19505
	public GameObject incompletePanel;

	// Token: 0x04004C32 RID: 19506
	public GameObject lowerBar;

	// Token: 0x04004C33 RID: 19507
	public GameObject lowerBarCompleted;

	// Token: 0x04004C34 RID: 19508
	public GameObject lowerBarIncomplete;

	// Token: 0x04004C35 RID: 19509
	public UICheckbox appearanceCheckbox;

	// Token: 0x04004C36 RID: 19510
	public UIButton flipArrow;

	// Token: 0x04004C37 RID: 19511
	public UIWidget modelHolder;

	// Token: 0x04004C38 RID: 19512
	private UIScene characterScene;

	// Token: 0x04004C39 RID: 19513
	private bool _showingCompletePanel;

	// Token: 0x04004C3A RID: 19514
	private bool _sceneInitialized;

	// Token: 0x04004C3B RID: 19515
	private BaseItemIcon[] _icons;

	// Token: 0x04004C3C RID: 19516
	private GameObject _dummyObject;

	// Token: 0x04004C3D RID: 19517
	private ArmorySetModel _model;

	// Token: 0x04004C3E RID: 19518
	private float _cellWidth;
}
