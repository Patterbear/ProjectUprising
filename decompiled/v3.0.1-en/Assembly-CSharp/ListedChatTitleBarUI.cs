using System;
using UnityEngine;

// Token: 0x02000944 RID: 2372
public class ListedChatTitleBarUI : MonoBehaviour
{
	// Token: 0x17000BE3 RID: 3043
	// (get) Token: 0x060047AC RID: 18348 RVA: 0x00171D54 File Offset: 0x0016FF54
	// (set) Token: 0x060047AD RID: 18349 RVA: 0x00171D5C File Offset: 0x0016FF5C
	public GameObject Anchor
	{
		get
		{
			return this._anchor;
		}
		set
		{
			this._anchor = value;
			this.UpdateAnchor();
		}
	}

	// Token: 0x060047AE RID: 18350 RVA: 0x00171D6C File Offset: 0x0016FF6C
	public void UpdateAnchor()
	{
		this.background.leftAnchor.target = this._anchor.transform;
		this.background.leftAnchor.absolute = 20;
		this.background.rightAnchor.target = this._anchor.transform;
		this.background.rightAnchor.absolute = -20;
		this.background.ResetAnchors();
	}

	// Token: 0x060047AF RID: 18351 RVA: 0x00171DE0 File Offset: 0x0016FFE0
	public void SetInfo(string title)
	{
		this.titleLabel.text = title;
	}

	// Token: 0x04004D02 RID: 19714
	public UILabel titleLabel;

	// Token: 0x04004D03 RID: 19715
	public UISprite background;

	// Token: 0x04004D04 RID: 19716
	private GameObject _anchor;
}
