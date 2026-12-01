using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000AB7 RID: 2743
public class ListedTitleUIController : MonoBehaviour
{
	// Token: 0x0600543B RID: 21563 RVA: 0x001B2C58 File Offset: 0x001B0E58
	private void Awake()
	{
		this._characterName.LiteralText = CharacterManager.Instance.CurrentCharacter.GeneralRecord.name;
		this._titleContainer = null;
		this._selectTextColor = "6C9CEE";
		this._deselectTextColor = "FF0000";
	}

	// Token: 0x0600543C RID: 21564 RVA: 0x001B2CA4 File Offset: 0x001B0EA4
	private void OnDestroy()
	{
		Assets.Unload(this._titleConfirmationPrefab);
	}

	// Token: 0x0600543D RID: 21565 RVA: 0x001B2CB4 File Offset: 0x001B0EB4
	public void Initialize(TitleData titleData, GameObject titleContainer)
	{
		this._titleData = titleData;
		string name = CharacterManager.Instance.CurrentCharacter.GeneralRecord.name;
		string formattedTitle = UIUtils.GetFormattedTitle(titleData, name, UIUtils.titleColor, Color.white, false);
		this._characterName.LiteralText = formattedTitle;
		this._titleContainer = titleContainer;
		this.UpdateSelectButton();
	}

	// Token: 0x0600543E RID: 21566 RVA: 0x001B2D0C File Offset: 0x001B0F0C
	public void OnInfoButtonClick()
	{
		if (this._titleConfirmationPrefab == null)
		{
			this._titleConfirmationPrefab = Assets.Load<GameObject>("UIPrefabs/Titles/UI_TitleConfirmation_Container");
		}
		GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace(this._titleConfirmationPrefab, UIHierarchyHelper.eUIType.NewPanel, new UIAnchor.Side?(UIAnchor.Side.Center));
		TitleConfirmationUIController component = gameObject.GetComponent<TitleConfirmationUIController>();
		string name = (!string.IsNullOrEmpty(this._titleData.Prefix)) ? this._titleData.Prefix : this._titleData.Suffix;
		component.Init(name, this._titleData.Description);
	}

	// Token: 0x0600543F RID: 21567 RVA: 0x001B2D9C File Offset: 0x001B0F9C
	public void OnSelectButtonClick()
	{
		SparxAPI.ShowLoadingSpinner();
		if (this._isSelected)
		{
			CharacterManager.Instance.ClearTitle(delegate(eResponseCode response)
			{
				SparxAPI.HideLoadingSpinner();
				if (response == eResponseCode.Success && this._titleContainer != null)
				{
					this._titleContainer.GetComponent<UITitles>().UpdateSelectButtons();
					return;
				}
			});
		}
		else
		{
			CharacterManager.Instance.ChangeTitle(this._titleData.Id, delegate(eResponseCode response)
			{
				SparxAPI.HideLoadingSpinner();
				if (response == eResponseCode.Success && this._titleContainer != null)
				{
					this._titleContainer.GetComponent<UITitles>().UpdateSelectButtons();
					return;
				}
			});
		}
	}

	// Token: 0x06005440 RID: 21568 RVA: 0x001B2DF8 File Offset: 0x001B0FF8
	public void UpdateSelectButton()
	{
		string format = "[{0}]{1}[-]";
		if (this._titleData == null)
		{
			this._isSelected = false;
			this._selectLabel.LiteralText = string.Format(format, this._selectTextColor, StringUtils.GetLocalized("ID_UI_SELECT"));
			return;
		}
		if (CharacterManager.Instance.CurrentCharacter.GeneralRecord.currentTitleId == this._titleData.Id)
		{
			this._isSelected = true;
			this._selectLabel.LiteralText = string.Format(format, this._deselectTextColor, StringUtils.GetLocalized("ID_UI_DESELECT"));
		}
		else
		{
			this._isSelected = false;
			this._selectLabel.LiteralText = string.Format(format, this._selectTextColor, StringUtils.GetLocalized("ID_UI_SELECT"));
		}
	}

	// Token: 0x040058E3 RID: 22755
	[SerializeField]
	private UILabel _characterName;

	// Token: 0x040058E4 RID: 22756
	[SerializeField]
	private UIButton _selectButton;

	// Token: 0x040058E5 RID: 22757
	[SerializeField]
	private UIButton _infoButton;

	// Token: 0x040058E6 RID: 22758
	[SerializeField]
	private UILabel _selectLabel;

	// Token: 0x040058E7 RID: 22759
	private GameObject _titleContainer;

	// Token: 0x040058E8 RID: 22760
	private GameObject _titleConfirmationPrefab;

	// Token: 0x040058E9 RID: 22761
	private bool _isSelected;

	// Token: 0x040058EA RID: 22762
	private TitleData _titleData;

	// Token: 0x040058EB RID: 22763
	private string _selectTextColor;

	// Token: 0x040058EC RID: 22764
	private string _deselectTextColor;
}
