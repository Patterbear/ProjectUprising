using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200099F RID: 2463
public class GuildCreateUIController : GuildTabContents
{
	// Token: 0x06004A8C RID: 19084 RVA: 0x00180194 File Offset: 0x0017E394
	protected override void Start()
	{
		base.Start();
		if (this._guildManager.CurrentGuild == null)
		{
			this.LoadEmblemElements();
			List<GuildEmblemElementModel> list = new List<GuildEmblemElementModel>();
			List<GuildEmblemElementModel> list2 = new List<GuildEmblemElementModel>();
			List<GuildEmblemElementModel> list3 = new List<GuildEmblemElementModel>();
			foreach (GuildEmblemElementModel guildEmblemElementModel in this._allEmblemElements)
			{
				if (guildEmblemElementModel.elementType == GuildEmblemElementModel.eElementType.Shield)
				{
					list.Add(guildEmblemElementModel);
				}
				if (guildEmblemElementModel.elementType == GuildEmblemElementModel.eElementType.Icon)
				{
					list2.Add(guildEmblemElementModel);
				}
				if (guildEmblemElementModel.elementType == GuildEmblemElementModel.eElementType.Color)
				{
					list3.Add(guildEmblemElementModel);
				}
			}
			this._selectedEmblem = default(GuildEmblem);
			this._selectedEmblem.shield = GameUtils.GetRandomFromList<GuildEmblemElementModel>(list);
			this._selectedEmblem.icon = GameUtils.GetRandomFromList<GuildEmblemElementModel>(list2);
			this._selectedEmblem.shieldColor = GameUtils.GetRandomFromList<GuildEmblemElementModel>(list3);
			this._selectedEmblem.iconColor = GameUtils.GetRandomFromList<GuildEmblemElementModel>(list3);
			this.guildCostLabel.LiteralText = GuildUIController.GuildConfig.CreateCost.ToString();
			this.saveButtonContainer.SetActive(false);
			this.createButtonContainer.SetActive(true);
			this.UpdateCreateButton();
		}
		else
		{
			this._selectedEmblem = new GuildEmblem(this._guildManager.CurrentGuild.Emblem);
			this.nameInput.value = this._guildManager.CurrentGuild.Name;
			this.nameInput.enabled = false;
			this.nameBG.enabled = false;
			this.nameInput.GetComponent<Collider>().enabled = false;
			this.nameCheckbox.SetActive(false);
			this.descriptionInput.value = this._guildManager.CurrentGuild.Description;
			this._recruitmentType = this._guildManager.CurrentGuild.RecruitmentType;
			this.saveButtonContainer.SetActive(true);
			this.createButtonContainer.SetActive(false);
		}
		EventDelegate.Add(this.descriptionInput.onChange, new EventDelegate.Callback(this.OnDescriptionChange));
		this.UpdateEmblem(this._selectedEmblem);
		this.UpdateRecruitment((int)this._recruitmentType);
	}

	// Token: 0x06004A8D RID: 19085 RVA: 0x001803DC File Offset: 0x0017E5DC
	protected override void OnDestroy()
	{
		base.OnDestroy();
		EventDelegate.Remove(this.descriptionInput.onChange, new EventDelegate.Callback(this.OnDescriptionChange));
	}

	// Token: 0x06004A8E RID: 19086 RVA: 0x00180404 File Offset: 0x0017E604
	public void PickEmblemIcon()
	{
		this.LoadEmblemElements();
		GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace(this.emblemPickerPrefab.PathWithoutExtension, UIHierarchyHelper.eUIType.NewPanel, new UIAnchor.Side?(UIAnchor.Side.Center), false);
		GuildEmblemPickerUIController component = gameObject.GetComponent<GuildEmblemPickerUIController>();
		component.ShowOptions(this._allEmblemElements, false, GuildEmblemElementModel.eElementType.Shield, this._selectedEmblem);
		component.onSelectionFinished += this.UpdateEmblem;
	}

	// Token: 0x06004A8F RID: 19087 RVA: 0x00180464 File Offset: 0x0017E664
	public void PickEmblemShieldColor()
	{
		this.LoadEmblemElements();
		GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace(this.emblemPickerPrefab.PathWithoutExtension, UIHierarchyHelper.eUIType.NewPanel, new UIAnchor.Side?(UIAnchor.Side.Center), false);
		GuildEmblemPickerUIController component = gameObject.GetComponent<GuildEmblemPickerUIController>();
		component.ShowOptions(this._allEmblemElements, true, GuildEmblemElementModel.eElementType.Shield, this._selectedEmblem);
		component.onSelectionFinished += this.UpdateEmblem;
	}

	// Token: 0x06004A90 RID: 19088 RVA: 0x001804C4 File Offset: 0x0017E6C4
	public void PickEmblemIconColor()
	{
		this.LoadEmblemElements();
		GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace(this.emblemPickerPrefab.PathWithoutExtension, UIHierarchyHelper.eUIType.NewPanel, new UIAnchor.Side?(UIAnchor.Side.Center), false);
		GuildEmblemPickerUIController component = gameObject.GetComponent<GuildEmblemPickerUIController>();
		component.ShowOptions(this._allEmblemElements, true, GuildEmblemElementModel.eElementType.Icon, this._selectedEmblem);
		component.onSelectionFinished += this.UpdateEmblem;
	}

	// Token: 0x06004A91 RID: 19089 RVA: 0x00180524 File Offset: 0x0017E724
	public void ClickLeftRecruitmentArrow()
	{
		int recruitment = this._recruitmentType - GuildData.eRecruitmentType.Open;
		this.UpdateRecruitment(recruitment);
	}

	// Token: 0x06004A92 RID: 19090 RVA: 0x00180544 File Offset: 0x0017E744
	public void ClickRightRecruitmentArrow()
	{
		int recruitment = (int)(this._recruitmentType + 1);
		this.UpdateRecruitment(recruitment);
	}

	// Token: 0x06004A93 RID: 19091 RVA: 0x00180564 File Offset: 0x0017E764
	public void CreateGuild()
	{
		if (this._guildManager.CurrentGuild == null)
		{
			UIButton createButton = this.createButtonContainer.GetComponent<UIButton>();
			if (null != createButton)
			{
				createButton.isEnabled = false;
			}
			if (!this.IsNameLongEnough())
			{
				if (null != createButton)
				{
					createButton.isEnabled = true;
				}
				return;
			}
			SparxAPI.ShowLoadingSpinner();
			this._guildManager.Create(this.nameInput.value, this.descriptionInput.value, this._selectedEmblem.ToHashtable(), this._recruitmentType, delegate(eResponseCode error, GuildData guildData, long newGold)
			{
				SparxAPI.HideLoadingSpinner();
				if (error.CheckAndShowModal(null))
				{
					this.OnGuildSaved();
				}
				if (null != createButton)
				{
					createButton.isEnabled = true;
				}
			});
		}
	}

	// Token: 0x06004A94 RID: 19092 RVA: 0x00180628 File Offset: 0x0017E828
	public void SaveGuild()
	{
		if (this._guildManager.CurrentGuild == null)
		{
			this.CreateGuild();
		}
		else
		{
			SparxAPI.ShowLoadingSpinner();
			this._guildManager.UpdateSetting(this.descriptionInput.value, this._selectedEmblem.ToHashtable(), this._recruitmentType, delegate(eResponseCode error, GuildData guildData)
			{
				SparxAPI.HideLoadingSpinner();
				if (this == null)
				{
					return;
				}
				if (error.CheckAndShowModal(null))
				{
					this.OnGuildSaved();
				}
			});
		}
	}

	// Token: 0x06004A95 RID: 19093 RVA: 0x00180688 File Offset: 0x0017E888
	public void CancelEdit()
	{
		this.guildUIController.CloseSubScreen();
	}

	// Token: 0x06004A96 RID: 19094 RVA: 0x00180698 File Offset: 0x0017E898
	public void OnGuildSaved()
	{
		if (this.isSubScreen)
		{
			this.guildUIController.CloseSubScreen();
		}
		else
		{
			this.guildUIController.ConfigureButtons();
			this.guildUIController.SetScreen(eGuildScreen.GuildDetails, null);
		}
	}

	// Token: 0x06004A97 RID: 19095 RVA: 0x001806D0 File Offset: 0x0017E8D0
	public void OnSubmitName()
	{
		this.CheckName();
	}

	// Token: 0x06004A98 RID: 19096 RVA: 0x001806D8 File Offset: 0x0017E8D8
	public void OnNameInputChanged()
	{
		base.StopCoroutine("CheckNameCoroutine");
		base.StartCoroutine("CheckNameCoroutine");
	}

	// Token: 0x06004A99 RID: 19097 RVA: 0x001806F4 File Offset: 0x0017E8F4
	private void OnDescriptionChange()
	{
		this.descriptionInput.value = StringUtils.RemoveEmoji(this.descriptionInput.value);
	}

	// Token: 0x06004A9A RID: 19098 RVA: 0x00180714 File Offset: 0x0017E914
	private IEnumerator CheckNameCoroutine()
	{
		yield return new WaitForSeconds(2f);
		this.CheckName();
		yield break;
	}

	// Token: 0x06004A9B RID: 19099 RVA: 0x00180730 File Offset: 0x0017E930
	private void CheckName()
	{
		if (this._guildManager.CurrentGuild != null)
		{
			return;
		}
		base.StopCoroutine("CheckNameCoroutine");
		string value = this.nameInput.value;
		this._isNameLongEnough = this.IsNameLongEnough();
		if (!this._isNameLongEnough)
		{
			this.ShowNameError("ID_UI_Guild_NameTooShort");
			return;
		}
		this._guildManager.CheckNewGuildName(value, delegate(eResponseCode response)
		{
			if (this == null)
			{
				return;
			}
			if (response != eResponseCode.Success)
			{
				this._isNameAvailable = false;
				if (response == eResponseCode.GuildNameAlreadyTaken)
				{
					this.ShowNameError("ID_UI_Guild_NameTaken");
				}
				else if (response == eResponseCode.Profanity)
				{
					this.ShowNameError("ID_SPARX_ERROR_NAME_FILTER");
				}
				else
				{
					this.ShowNameError("ID_UI_Guild_NameInvalid");
				}
				return;
			}
			this._isNameAvailable = true;
			this.nameErrorLabel.enabled = false;
			this.nameCheckmark.spriteName = "Icon_CheckMark";
			this.nameCheckmark.enabled = true;
			this.UpdateCreateButton();
		});
	}

	// Token: 0x06004A9C RID: 19100 RVA: 0x001807A0 File Offset: 0x0017E9A0
	private bool IsNameLongEnough()
	{
		string value = this.nameInput.value;
		return value.Length >= GuildUIController.GuildConfig.NameMinCharacters;
	}

	// Token: 0x06004A9D RID: 19101 RVA: 0x001807D4 File Offset: 0x0017E9D4
	private void ShowNameError(string error)
	{
		this.nameErrorLabel.enabled = true;
		this.nameErrorLabel.text = error;
		this.nameCheckmark.spriteName = "Icon_Declined";
		this.nameCheckmark.enabled = true;
		this.UpdateCreateButton();
	}

	// Token: 0x06004A9E RID: 19102 RVA: 0x0018081C File Offset: 0x0017EA1C
	private void UpdateCreateButton()
	{
		bool flag = true;
		bool flag2 = true;
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		if (currentCharacter != null && currentCharacter.SparxCharacterData.Gold < (long)GuildUIController.GuildConfig.CreateCost)
		{
			flag = false;
		}
		if (currentCharacter.GeneralRecord.level < GuildUIController.GuildConfig.CreateMinCharacterLevel)
		{
			flag2 = false;
			this.levelErrorLabel.gameObject.SetActive(true);
			this.levelErrorLabel.SetFormattedText("ID_UI_Guild_TooLowLevel", new object[]
			{
				GuildUIController.GuildConfig.CreateMinCharacterLevel
			});
		}
		UIButton component = this.createButtonContainer.GetComponent<UIButton>();
		component.isEnabled = (flag && flag2 && this._isNameAvailable && this._isNameLongEnough);
	}

	// Token: 0x06004A9F RID: 19103 RVA: 0x001808E4 File Offset: 0x0017EAE4
	private void UpdateEmblem(GuildEmblem emblem)
	{
		this._selectedEmblem = emblem;
		if (this._selectedEmblem.shieldColor != null)
		{
			this.shieldColorSprite.color = this._selectedEmblem.shieldColor.color;
		}
		if (this._selectedEmblem.iconColor != null)
		{
			this.iconColorSprite.color = this._selectedEmblem.iconColor.color;
		}
		this.guildEmblem.SetEmblem(this._selectedEmblem);
	}

	// Token: 0x06004AA0 RID: 19104 RVA: 0x0018096C File Offset: 0x0017EB6C
	private void UpdateRecruitment(int recruitment)
	{
		if (recruitment < 1)
		{
			this._recruitmentType = GuildData.eRecruitmentType.Closed;
		}
		else if (recruitment > 3)
		{
			this._recruitmentType = GuildData.eRecruitmentType.Open;
		}
		else
		{
			this._recruitmentType = (GuildData.eRecruitmentType)recruitment;
		}
		this.guildRecruitementLabel.text = "ID_UI_Guild_Recruitment_" + this._recruitmentType;
		this.guildRecruitementDescriptionLabel.text = "ID_UI_Guild_RecruitmentDescription_" + this._recruitmentType;
	}

	// Token: 0x06004AA1 RID: 19105 RVA: 0x001809E8 File Offset: 0x0017EBE8
	private void LoadEmblemElements()
	{
		if (this._allEmblemElements == null)
		{
			this._allEmblemElements = ModelLoader.Instance.GetFilter<GuildEmblemElementModel>(ModelLoader.Instance.GuildEmblems);
		}
	}

	// Token: 0x04004F8B RID: 20363
	public UIInput nameInput;

	// Token: 0x04004F8C RID: 20364
	public UISprite nameBG;

	// Token: 0x04004F8D RID: 20365
	public GameObject nameCheckbox;

	// Token: 0x04004F8E RID: 20366
	public UISprite nameCheckmark;

	// Token: 0x04004F8F RID: 20367
	public UILabel nameErrorLabel;

	// Token: 0x04004F90 RID: 20368
	public UIInput descriptionInput;

	// Token: 0x04004F91 RID: 20369
	public UISprite shieldColorSprite;

	// Token: 0x04004F92 RID: 20370
	public UISprite iconColorSprite;

	// Token: 0x04004F93 RID: 20371
	public GuildEmblemUIController guildEmblem;

	// Token: 0x04004F94 RID: 20372
	public UILabel guildRecruitementLabel;

	// Token: 0x04004F95 RID: 20373
	public UILabel guildRecruitementDescriptionLabel;

	// Token: 0x04004F96 RID: 20374
	public UILabel guildCostLabel;

	// Token: 0x04004F97 RID: 20375
	public GameObject saveButtonContainer;

	// Token: 0x04004F98 RID: 20376
	public GameObject createButtonContainer;

	// Token: 0x04004F99 RID: 20377
	public UILabel levelErrorLabel;

	// Token: 0x04004F9A RID: 20378
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference emblemPickerPrefab;

	// Token: 0x04004F9B RID: 20379
	private List<GuildEmblemElementModel> _allEmblemElements;

	// Token: 0x04004F9C RID: 20380
	private GuildEmblem _selectedEmblem;

	// Token: 0x04004F9D RID: 20381
	private GuildData.eRecruitmentType _recruitmentType;

	// Token: 0x04004F9E RID: 20382
	private bool _isNameAvailable;

	// Token: 0x04004F9F RID: 20383
	private bool _isNameLongEnough;
}
