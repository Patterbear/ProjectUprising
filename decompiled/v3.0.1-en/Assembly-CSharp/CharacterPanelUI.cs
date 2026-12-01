using System;
using EB;
using UnityEngine;

// Token: 0x02000611 RID: 1553
public class CharacterPanelUI : CarouselPanel
{
	// Token: 0x1700072C RID: 1836
	// (get) Token: 0x06003230 RID: 12848 RVA: 0x0011D4B4 File Offset: 0x0011B6B4
	public CharacterRecord CharacterRecord
	{
		get
		{
			return this._characterRecord;
		}
	}

	// Token: 0x1700072D RID: 1837
	// (get) Token: 0x06003231 RID: 12849 RVA: 0x0011D4BC File Offset: 0x0011B6BC
	public int CharID
	{
		get
		{
			return (this._characterRecord != null) ? this._characterRecord.Id : 0;
		}
	}

	// Token: 0x06003232 RID: 12850 RVA: 0x0011D4DC File Offset: 0x0011B6DC
	protected override void OnDestroy()
	{
		base.OnDestroy();
		Assets.Unload(this._inventoryCharacter);
	}

	// Token: 0x06003233 RID: 12851 RVA: 0x0011D4F0 File Offset: 0x0011B6F0
	public override void SetData()
	{
		this._characterRecord = (base.Model as CharacterPanelUI.CharacterPanelModel).characterRecord;
		if (this._characterRecord != null)
		{
			if (this._inventoryCharacter == null)
			{
				this._inventoryCharacter = Assets.Load<GameObject>("InventoryPlayerUI");
			}
			NGUITools.AddChild(this._modelHolder, this._inventoryCharacter);
			this._playerController = base.GetComponentInChildren<InventoryPlayerUIController>();
			this._playerController.RemoveShadow();
			if (this.levelContainer != null)
			{
				this.levelContainer.SetActive(true);
			}
		}
		else
		{
			this._newHeroTexture.enabled = true;
			this.moonstoneLabel.SetLiteralText(ProfileManager.Instance.CharacterSlotCost.ToString());
			if (this.levelContainer != null)
			{
				this.levelContainer.SetActive(false);
			}
		}
		this.UpdateDisplay();
	}

	// Token: 0x06003234 RID: 12852 RVA: 0x0011D5D8 File Offset: 0x0011B7D8
	public void UpdateDisplay()
	{
		string literalText = GlobalStringData.GetLocalizedString("ID_UI_CREATE_HERO", true);
		string literalText2 = string.Empty;
		if (this._characterRecord == null)
		{
			this.moonstoneContainer.SetActive(CharacterManager.Instance.GetCharacterIdList().Count == ProfileManager.Instance.NumCharacterSlots && ProfileManager.Instance.NumCharacterSlots < ProfileManager.Instance.MaxCharacterSlots);
		}
		else
		{
			literalText = this._characterRecord.GeneralRecord.name;
			literalText2 = this._characterRecord.GeneralRecord.level.ToString();
			this._playerController.SetPlayerUI(this._characterRecord, false, null, null, null, InventoryPlayerUIController.eAnimatorControllerType.Selection);
			this._playerController.RemoveShadow();
			GameUtils.SetLayerRecursive(this._modelHolder, LayerMask.NameToLayer("InSceneUI"), new int[]
			{
				LayerMask.NameToLayer("Lightsaber")
			});
		}
		this._nameLabel.SetLiteralText(literalText);
		this._levelLabel.SetLiteralText(literalText2);
	}

	// Token: 0x06003235 RID: 12853 RVA: 0x0011D6E4 File Offset: 0x0011B8E4
	public void CharacterSelected()
	{
		if (this._playerController != null)
		{
			this._playerController.OnSelected();
		}
		if (this.highlight != null)
		{
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_CharacterSelect_Highlight, true);
			this.highlight.SetActive(true);
		}
	}

	// Token: 0x06003236 RID: 12854 RVA: 0x0011D738 File Offset: 0x0011B938
	public void CharacterUnselected()
	{
		if (this._playerController != null)
		{
			this._playerController.Stop();
		}
		if (this.highlight != null)
		{
			this.highlight.SetActive(false);
		}
	}

	// Token: 0x06003237 RID: 12855 RVA: 0x0011D774 File Offset: 0x0011B974
	public void OnPanelClick()
	{
		CharacterSelectorUI.instance.OnSelectClick(this);
	}

	// Token: 0x06003238 RID: 12856 RVA: 0x0011D784 File Offset: 0x0011B984
	private void OnDragStart()
	{
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_CharacterSelect_Drag, true);
	}

	// Token: 0x06003239 RID: 12857 RVA: 0x0011D794 File Offset: 0x0011B994
	private void OnDragEnd()
	{
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_CharacterSelect_Drag, false);
	}

	// Token: 0x040039D5 RID: 14805
	public UILabel _nameLabel;

	// Token: 0x040039D6 RID: 14806
	public UILabel _levelLabel;

	// Token: 0x040039D7 RID: 14807
	public GameObject _modelHolder;

	// Token: 0x040039D8 RID: 14808
	public UITextureAsync _newHeroTexture;

	// Token: 0x040039D9 RID: 14809
	public GameObject highlight;

	// Token: 0x040039DA RID: 14810
	public GameObject levelContainer;

	// Token: 0x040039DB RID: 14811
	public GameObject moonstoneContainer;

	// Token: 0x040039DC RID: 14812
	public UILabel moonstoneLabel;

	// Token: 0x040039DD RID: 14813
	private CharacterRecord _characterRecord;

	// Token: 0x040039DE RID: 14814
	private InventoryPlayerUIController _playerController;

	// Token: 0x040039DF RID: 14815
	private GameObject _inventoryCharacter;

	// Token: 0x02000612 RID: 1554
	public class CharacterPanelModel : CarouselPanelModel
	{
		// Token: 0x0600323B RID: 12859 RVA: 0x0011D7AC File Offset: 0x0011B9AC
		public override string GetPrefabPath()
		{
			return "UIPrefabs/General/UI_CharacterPanel_Container";
		}

		// Token: 0x040039E0 RID: 14816
		public CharacterRecord characterRecord;
	}
}
