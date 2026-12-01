using System;

// Token: 0x02000A63 RID: 2659
public class SpiritCarouselPanel : CarouselPanel
{
	// Token: 0x06005171 RID: 20849 RVA: 0x001A2730 File Offset: 0x001A0930
	public void Awake()
	{
		UIHierarchyHelper.Instance.EnableUIInteraction(false);
	}

	// Token: 0x06005172 RID: 20850 RVA: 0x001A2740 File Offset: 0x001A0940
	public override void SetData()
	{
		SpiritCarouselPanelModel spiritCarouselPanelModel = base.Model as SpiritCarouselPanelModel;
		this._model = spiritCarouselPanelModel.model;
		this.spiritName.LiteralText = string.Format(StringUtils.GetLocalized("ID_UIPREFAB_ELEMENTAL_TYPE_FORMAT"), this._model.element.GetLocalizedStringForElement());
		this.spiritName.color = this._model.element.GetColor();
		this.spiritElement.spriteName = this._model.element.GetSpriteName();
		this.spiritArt.LoadMainTexture(this._model.TexturePath);
		this._texturesToLoad++;
		AbilityModel ability = this._model.GetAbility(CharacterManager.Instance.CurrentCharacter.GeneralRecord.Class, eSlotNumber.Charge);
		this.abilityType.LiteralText = string.Format(StringUtils.GetLocalized("ID_UIPREFAB_SLOT_FORMAT"), ability.slotNumber.GetLocalizedStringForSlot());
		this.abilityName.text = ability.displayName;
		this.abilityName.color = this._model.element.GetColor();
		this.abilityArt.LoadMainTexture(ability.BackgroundIconPath);
		this._texturesToLoad++;
		this.insert.LoadFromPrefab(string.Format(this.fxPrefabFormat, this._model.element));
	}

	// Token: 0x06005173 RID: 20851 RVA: 0x001A28A4 File Offset: 0x001A0AA4
	public void OnTextureLoaded()
	{
		this._texturesToLoad--;
		if (this._texturesToLoad <= 0)
		{
			UIHierarchyHelper.Instance.EnableUIInteraction(true);
		}
	}

	// Token: 0x06005174 RID: 20852 RVA: 0x001A28CC File Offset: 0x001A0ACC
	public void OnPanelPress()
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralDialogue;
		uimodalModel.textTitle = "ID_CONFIRM_SPIRIT_TITLE";
		uimodalModel.PreLocalizedTextBody = string.Format(StringUtils.GetLocalized("ID_CONFIRM_SPIRIT_BODY"), this._model.element.GetLocalizedStringForElement());
		uimodalModel.action = delegate(eModalButtons button)
		{
			if (button == eModalButtons.Accept)
			{
				base.GetComponentInParent<SpiritSelectorUI>().ChooseSpirit(this._model);
			}
		};
		uimodalModel.buttons[eModalButtons.Decline].text = "ID_UI_CANCEL";
		uimodalModel.CreateAndShow();
	}

	// Token: 0x040055F5 RID: 22005
	public UILabel spiritName;

	// Token: 0x040055F6 RID: 22006
	public UISprite spiritElement;

	// Token: 0x040055F7 RID: 22007
	public UITextureAsync spiritArt;

	// Token: 0x040055F8 RID: 22008
	public UILabel abilityType;

	// Token: 0x040055F9 RID: 22009
	public UILabel abilityName;

	// Token: 0x040055FA RID: 22010
	public UITextureAsync abilityArt;

	// Token: 0x040055FB RID: 22011
	public string fxPrefabFormat = "Bundles/VFX/FX_Enchants/FX_UI_DungeonPanel_{0}_2";

	// Token: 0x040055FC RID: 22012
	public UIInsert insert;

	// Token: 0x040055FD RID: 22013
	private SpiritModel _model;

	// Token: 0x040055FE RID: 22014
	private int _texturesToLoad;
}
