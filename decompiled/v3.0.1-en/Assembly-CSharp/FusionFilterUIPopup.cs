using System;
using UnityEngine;

// Token: 0x020009CA RID: 2506
public class FusionFilterUIPopup : MonoBehaviour
{
	// Token: 0x140000CF RID: 207
	// (add) Token: 0x06004C35 RID: 19509 RVA: 0x00188BA0 File Offset: 0x00186DA0
	// (remove) Token: 0x06004C36 RID: 19510 RVA: 0x00188BBC File Offset: 0x00186DBC
	public event Action<string> OnOptionChanged;

	// Token: 0x17000C74 RID: 3188
	// (get) Token: 0x06004C37 RID: 19511 RVA: 0x00188BD8 File Offset: 0x00186DD8
	// (set) Token: 0x06004C38 RID: 19512 RVA: 0x00188BE0 File Offset: 0x00186DE0
	public bool isEnabled
	{
		get
		{
			return this._isEnabled;
		}
		set
		{
			this._isEnabled = value;
			base.GetComponent<UIButton>().isEnabled = value;
		}
	}

	// Token: 0x06004C39 RID: 19513 RVA: 0x00188BF8 File Offset: 0x00186DF8
	public void SelectOption(UIButton clickedButton)
	{
		this.TogglePopup();
		int num = Array.IndexOf<UIButton>(this.buttons, clickedButton);
		if (num < 0 || num >= this.filters.Length)
		{
			Debug.LogWarning("FusionFilterUIPopup must contain arrays of all possible buttons and filter selections");
			return;
		}
		this.inventory.SetFilterType(this.filters[num], false);
	}

	// Token: 0x06004C3A RID: 19514 RVA: 0x00188C54 File Offset: 0x00186E54
	public void TogglePopup()
	{
		if (this.menuContainer.activeSelf)
		{
			this.menuContainer.SetActive(false);
		}
		else
		{
			this.menuContainer.SetActive(true);
		}
	}

	// Token: 0x06004C3B RID: 19515 RVA: 0x00188C84 File Offset: 0x00186E84
	public void OnFilterChanged()
	{
		int num = Array.IndexOf(this.filters, this.inventory.FilterType);
		if (num >= 0 && num < this.buttons.Length)
		{
			this.selectionMarker.transform.localPosition = this.buttons[num].transform.localPosition;
			this.buttonSprite.spriteName = ((EquipAbilitiesController.eFilterType)this.inventory.FilterType).GetIcon();
		}
	}

	// Token: 0x06004C3C RID: 19516 RVA: 0x00188D00 File Offset: 0x00186F00
	public void Awake()
	{
		this.inventory.FilterChangedEvent += this.OnFilterChanged;
	}

	// Token: 0x06004C3D RID: 19517 RVA: 0x00188D1C File Offset: 0x00186F1C
	public void OnDestroy()
	{
		this.inventory.FilterChangedEvent -= this.OnFilterChanged;
	}

	// Token: 0x040050FB RID: 20731
	public FusionDragDropInventory inventory;

	// Token: 0x040050FC RID: 20732
	public UISprite buttonSprite;

	// Token: 0x040050FD RID: 20733
	public EquipAbilitiesController.eFilterType[] filters;

	// Token: 0x040050FE RID: 20734
	public UIButton[] buttons;

	// Token: 0x040050FF RID: 20735
	public GameObject selectionMarker;

	// Token: 0x04005100 RID: 20736
	public GameObject menuContainer;

	// Token: 0x04005101 RID: 20737
	private bool _isEnabled;
}
