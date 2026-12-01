using System;
using UnityEngine;

// Token: 0x0200077F RID: 1919
public class MerchantTabController : MonoBehaviour
{
	// Token: 0x17000789 RID: 1929
	// (get) Token: 0x06003828 RID: 14376 RVA: 0x0013D030 File Offset: 0x0013B230
	// (set) Token: 0x06003829 RID: 14377 RVA: 0x0013D038 File Offset: 0x0013B238
	public bool isSelected
	{
		get
		{
			return this._isSelected;
		}
		set
		{
			this._isSelected = value;
			this.selectedContainer.SetActive(this._isSelected);
		}
	}

	// Token: 0x0600382A RID: 14378 RVA: 0x0013D054 File Offset: 0x0013B254
	public void Setup(MerchantTabModel tabModel, Action<MerchantTabController> onSelection = null)
	{
		this.onSelection = onSelection;
		this.tabName.LiteralText = StringUtils.GetLocalized(tabModel.displayName);
		if (tabModel.icon != null)
		{
			this.tabSelectSprite.spriteName = tabModel.icon.NameWithoutPathAndExtension;
			this.tabUnslectSprite.spriteName = tabModel.icon.NameWithoutPathAndExtension;
		}
		else
		{
			DebugSystem.LogWarning("Merchant Tab " + tabModel.id + " is missing icon");
		}
		this.isSelected = false;
	}

	// Token: 0x0600382B RID: 14379 RVA: 0x0013D0E0 File Offset: 0x0013B2E0
	public void OnSelected()
	{
		if (this.onSelection != null)
		{
			this.onSelection(this);
		}
	}

	// Token: 0x0600382C RID: 14380 RVA: 0x0013D0FC File Offset: 0x0013B2FC
	public void OnDestroy()
	{
		this.onSelection = null;
	}

	// Token: 0x04004121 RID: 16673
	public UILabel tabName;

	// Token: 0x04004122 RID: 16674
	public UISprite tabSelectSprite;

	// Token: 0x04004123 RID: 16675
	public UISprite tabUnslectSprite;

	// Token: 0x04004124 RID: 16676
	public GameObject selectedContainer;

	// Token: 0x04004125 RID: 16677
	private Action<MerchantTabController> onSelection;

	// Token: 0x04004126 RID: 16678
	private bool _isSelected;
}
