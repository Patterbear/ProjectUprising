using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009A6 RID: 2470
public class GuildEmblemPickerUIController : FusionScreenUI
{
	// Token: 0x140000C9 RID: 201
	// (add) Token: 0x06004ACB RID: 19147 RVA: 0x0018192C File Offset: 0x0017FB2C
	// (remove) Token: 0x06004ACC RID: 19148 RVA: 0x00181948 File Offset: 0x0017FB48
	public event GuildEmblemPickerUIController.SelectionFinishedEventHandler onSelectionFinished;

	// Token: 0x17000C4D RID: 3149
	// (get) Token: 0x06004ACD RID: 19149 RVA: 0x00181964 File Offset: 0x0017FB64
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000C4E RID: 3150
	// (get) Token: 0x06004ACE RID: 19150 RVA: 0x00181968 File Offset: 0x0017FB68
	public override bool HasUIBlocker
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06004ACF RID: 19151 RVA: 0x0018196C File Offset: 0x0017FB6C
	public void ShowOptions(List<GuildEmblemElementModel> allEmblems, bool isColor, GuildEmblemElementModel.eElementType elementType, GuildEmblem currentEmblem)
	{
		this._elementType = elementType;
		this._currentEmblem = currentEmblem;
		if (isColor)
		{
			this.ShowColors(allEmblems);
		}
		else
		{
			this.ShowEmblems(allEmblems);
		}
	}

	// Token: 0x06004AD0 RID: 19152 RVA: 0x001819A4 File Offset: 0x0017FBA4
	public void AcceptClicked()
	{
		if (this.onSelectionFinished != null)
		{
			this.onSelectionFinished(this._currentEmblem);
		}
		base.Close();
	}

	// Token: 0x06004AD1 RID: 19153 RVA: 0x001819D4 File Offset: 0x0017FBD4
	public void CancelClicked()
	{
		base.Close();
	}

	// Token: 0x06004AD2 RID: 19154 RVA: 0x001819DC File Offset: 0x0017FBDC
	private void ShowColors(List<GuildEmblemElementModel> allEmblems)
	{
		this.colorPicker.SetActive(true);
		this.emblemPicker.SetActive(false);
		allEmblems.Sort((GuildEmblemElementModel a, GuildEmblemElementModel b) => a.sortIndex.CompareTo(b.sortIndex));
		foreach (GuildEmblemElementModel guildEmblemElementModel in allEmblems)
		{
			if (guildEmblemElementModel.elementType == GuildEmblemElementModel.eElementType.Color)
			{
				GameObject swatch = NGUITools.AddChild(this.colorSwatchGrid.gameObject, (GameObject)this.colorSwatchPrefab.Value);
				GuildEmblemElementModel currentElement = guildEmblemElementModel;
				UIEventTrigger component = swatch.GetComponent<UIEventTrigger>();
				EventDelegate.Add(component.onClick, delegate()
				{
					this.OnSwatchPicked(swatch, currentElement);
				});
				Transform transform = swatch.transform.Find("ColorSwatch");
				if (transform != null)
				{
					UISprite component2 = transform.GetComponent<UISprite>();
					if (component2 != null)
					{
						component2.color = guildEmblemElementModel.color;
					}
				}
				if (this._elementType == GuildEmblemElementModel.eElementType.Icon)
				{
					if (guildEmblemElementModel == this._currentEmblem.iconColor)
					{
						this.OnSwatchPicked(swatch, guildEmblemElementModel);
					}
				}
				else if (guildEmblemElementModel == this._currentEmblem.shieldColor)
				{
					this.OnSwatchPicked(swatch, guildEmblemElementModel);
				}
			}
		}
		this.colorSwatchGrid.Reposition();
		if (this._elementType == GuildEmblemElementModel.eElementType.Icon)
		{
			this.titleLabel.text = "ID_UI_Guild_Select_Symbol_Color";
		}
		else
		{
			this.titleLabel.text = "ID_UI_Guild_Select_Shield_Color";
		}
	}

	// Token: 0x06004AD3 RID: 19155 RVA: 0x00181BC0 File Offset: 0x0017FDC0
	private void ShowEmblems(List<GuildEmblemElementModel> allEmblems)
	{
		this.emblemPicker.SetActive(true);
		this.colorPicker.SetActive(false);
		this._iconList = new List<GuildEmblemUIController>();
		foreach (GuildEmblemElementModel guildEmblemElementModel in allEmblems)
		{
			GuildEmblemUIController guildEmblemUIController = null;
			if (guildEmblemElementModel.elementType == GuildEmblemElementModel.eElementType.Shield)
			{
				GameObject shield = NGUITools.AddChild(this.shieldGrid.gameObject, (GameObject)this.emblemPrefab.Value);
				GuildEmblemElementModel currentElement = guildEmblemElementModel;
				guildEmblemUIController = shield.GetComponent<GuildEmblemUIController>();
				guildEmblemUIController.IconVisible = false;
				guildEmblemUIController.Shield = guildEmblemElementModel;
				UIEventTrigger component = shield.GetComponent<UIEventTrigger>();
				EventDelegate.Add(component.onClick, delegate()
				{
					this.OnShieldPicked(shield, currentElement);
				});
				if (guildEmblemElementModel == this._currentEmblem.shield)
				{
					this.OnShieldPicked(shield, guildEmblemElementModel);
				}
			}
			if (guildEmblemElementModel.elementType == GuildEmblemElementModel.eElementType.Icon)
			{
				GameObject icon = NGUITools.AddChild(this.iconGrid.gameObject, (GameObject)this.emblemPrefab.Value);
				GuildEmblemElementModel currentElement = guildEmblemElementModel;
				guildEmblemUIController = icon.GetComponent<GuildEmblemUIController>();
				guildEmblemUIController.Shield = this._currentEmblem.shield;
				guildEmblemUIController.Icon = guildEmblemElementModel;
				UIEventTrigger component2 = icon.GetComponent<UIEventTrigger>();
				EventDelegate.Add(component2.onClick, delegate()
				{
					this.OnIconPicked(icon, currentElement);
				});
				this._iconList.Add(guildEmblemUIController);
				if (guildEmblemElementModel == this._currentEmblem.icon)
				{
					this.OnIconPicked(icon, guildEmblemElementModel);
				}
			}
			if (guildEmblemUIController != null)
			{
				guildEmblemUIController.ShieldColor = this._currentEmblem.shieldColor;
				guildEmblemUIController.IconColor = this._currentEmblem.iconColor;
			}
		}
		this.shieldGrid.Reposition();
		this.iconGrid.Reposition();
		this.titleLabel.text = "ID_UI_Guild_Crest_Design";
	}

	// Token: 0x06004AD4 RID: 19156 RVA: 0x00181E08 File Offset: 0x00180008
	private void OnSwatchPicked(GameObject swatch, GuildEmblemElementModel colorModel)
	{
		if (this._elementType == GuildEmblemElementModel.eElementType.Icon)
		{
			this._currentEmblem.iconColor = colorModel;
		}
		else
		{
			this._currentEmblem.shieldColor = colorModel;
		}
		this.colorSelectionHighlighter.SetActive(true);
		this.colorSelectionHighlighter.transform.position = swatch.transform.position;
		this.colorSelectionHighlighter.transform.parent = swatch.transform;
	}

	// Token: 0x06004AD5 RID: 19157 RVA: 0x00181E7C File Offset: 0x0018007C
	private void OnShieldPicked(GameObject shield, GuildEmblemElementModel shieldModel)
	{
		this._currentEmblem.shield = shieldModel;
		this.shieldSelectionHighlighter.SetActive(true);
		this.shieldSelectionHighlighter.transform.position = shield.transform.position;
		this.shieldSelectionHighlighter.transform.parent = shield.transform;
		foreach (GuildEmblemUIController guildEmblemUIController in this._iconList)
		{
			guildEmblemUIController.Shield = this._currentEmblem.shield;
		}
	}

	// Token: 0x06004AD6 RID: 19158 RVA: 0x00181F38 File Offset: 0x00180138
	private void OnIconPicked(GameObject icon, GuildEmblemElementModel iconModel)
	{
		this._currentEmblem.icon = iconModel;
		this.iconSelectionHighlighter.SetActive(true);
		this.iconSelectionHighlighter.transform.position = icon.transform.position;
		this.iconSelectionHighlighter.transform.parent = icon.transform;
	}

	// Token: 0x04004FC8 RID: 20424
	public GameObject colorPicker;

	// Token: 0x04004FC9 RID: 20425
	public UIGrid colorSwatchGrid;

	// Token: 0x04004FCA RID: 20426
	public GameObject colorSelectionHighlighter;

	// Token: 0x04004FCB RID: 20427
	public UILabel titleLabel;

	// Token: 0x04004FCC RID: 20428
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference colorSwatchPrefab;

	// Token: 0x04004FCD RID: 20429
	public GameObject emblemPicker;

	// Token: 0x04004FCE RID: 20430
	public UIGrid shieldGrid;

	// Token: 0x04004FCF RID: 20431
	public GameObject shieldSelectionHighlighter;

	// Token: 0x04004FD0 RID: 20432
	public UIGrid iconGrid;

	// Token: 0x04004FD1 RID: 20433
	public GameObject iconSelectionHighlighter;

	// Token: 0x04004FD2 RID: 20434
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference emblemPrefab;

	// Token: 0x04004FD3 RID: 20435
	private GuildEmblemElementModel.eElementType _elementType;

	// Token: 0x04004FD4 RID: 20436
	private List<GuildEmblemUIController> _iconList;

	// Token: 0x04004FD5 RID: 20437
	private GuildEmblem _currentEmblem;

	// Token: 0x02000BA7 RID: 2983
	// (Invoke) Token: 0x060059D8 RID: 23000
	public delegate void SelectionFinishedEventHandler(GuildEmblem emblem);
}
