using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000ABA RID: 2746
public class UITitles : FusionScreenUI
{
	// Token: 0x0600544E RID: 21582 RVA: 0x001B3114 File Offset: 0x001B1314
	private void Awake()
	{
		this._titleObjList = new List<GameObject>();
		this._listedTitlePrefab = Assets.Load<GameObject>("UIPrefabs/Titles/UI_ListedTitle_Container");
	}

	// Token: 0x0600544F RID: 21583 RVA: 0x001B3134 File Offset: 0x001B1334
	private void Start()
	{
		this.UpdateCurrentTitle();
		HashSet<string> hashSet = new HashSet<string>(CharacterManager.Instance.CurrentCharacter.GeneralRecord.availableTitleIds);
		foreach (string id in hashSet)
		{
			GameObject gameObject = NGUITools.AddChild(this._titleListGrid.gameObject, this._listedTitlePrefab);
			TitleManager manager = Hub.Instance.GetManager<TitleManager>();
			TitleData titleData = manager.FindTitle(id);
			gameObject.GetComponent<ListedTitleUIController>().Initialize(titleData, base.gameObject);
			this._titleObjList.Add(gameObject);
		}
	}

	// Token: 0x06005450 RID: 21584 RVA: 0x001B31FC File Offset: 0x001B13FC
	private void Update()
	{
		this.UpdateCurrentTitle();
	}

	// Token: 0x06005451 RID: 21585 RVA: 0x001B3204 File Offset: 0x001B1404
	protected override void OnDestroy()
	{
		base.OnDestroy();
		this.ClearTitleList();
		Assets.Unload(this._listedTitlePrefab);
	}

	// Token: 0x06005452 RID: 21586 RVA: 0x001B3220 File Offset: 0x001B1420
	private void UpdateCurrentTitle()
	{
		string name = CharacterManager.Instance.CurrentCharacter.GeneralRecord.name;
		TitleManager manager = Hub.Instance.GetManager<TitleManager>();
		TitleData titleData = manager.FindTitle(CharacterManager.Instance.CurrentCharacter.GeneralRecord.currentTitleId);
		string formattedTitle = UIUtils.GetFormattedTitle(titleData, name, UIUtils.titleColor, Color.white, false);
		this._characterName.LiteralText = formattedTitle;
	}

	// Token: 0x06005453 RID: 21587 RVA: 0x001B3288 File Offset: 0x001B1488
	private void ClearTitleList()
	{
		for (int i = 0; i < this._titleObjList.Count; i++)
		{
			UnityEngine.Object.Destroy(this._titleObjList[i]);
		}
		this._titleObjList.Clear();
	}

	// Token: 0x06005454 RID: 21588 RVA: 0x001B32D0 File Offset: 0x001B14D0
	public void OnClearClick()
	{
		CharacterManager.Instance.ClearTitle(delegate(eResponseCode response)
		{
			if (response == eResponseCode.Success)
			{
				this.UpdateSelectButtons();
				return;
			}
		});
		this._characterName.LiteralText = CharacterManager.Instance.CurrentCharacter.GeneralRecord.name;
	}

	// Token: 0x06005455 RID: 21589 RVA: 0x001B3314 File Offset: 0x001B1514
	public void UpdateSelectButtons()
	{
		for (int i = 0; i < this._titleObjList.Count; i++)
		{
			this._titleObjList[i].GetComponent<ListedTitleUIController>().UpdateSelectButton();
		}
	}

	// Token: 0x040058F5 RID: 22773
	[SerializeField]
	private UIGrid _titleListGrid;

	// Token: 0x040058F6 RID: 22774
	[SerializeField]
	private UILabel _characterName;

	// Token: 0x040058F7 RID: 22775
	private List<GameObject> _titleObjList;

	// Token: 0x040058F8 RID: 22776
	private GameObject _listedTitlePrefab;
}
