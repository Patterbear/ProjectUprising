using System;
using UnityEngine;

// Token: 0x02000ADC RID: 2780
public class TutorialButton : MonoBehaviour
{
	// Token: 0x17000D87 RID: 3463
	// (get) Token: 0x060054FB RID: 21755 RVA: 0x001B66A8 File Offset: 0x001B48A8
	// (set) Token: 0x060054FC RID: 21756 RVA: 0x001B66B0 File Offset: 0x001B48B0
	public bool CollidersEnabled
	{
		get
		{
			return this.m_collidersEnabled;
		}
		set
		{
			this.m_collidersEnabled = value;
			this.ButtonCollider.enabled = this.m_collidersEnabled;
		}
	}

	// Token: 0x17000D88 RID: 3464
	// (get) Token: 0x060054FD RID: 21757 RVA: 0x001B66CC File Offset: 0x001B48CC
	// (set) Token: 0x060054FE RID: 21758 RVA: 0x001B66D4 File Offset: 0x001B48D4
	public bool QuestionMarkVisible
	{
		get
		{
			return this.m_questionMarkVisible;
		}
		set
		{
			this.m_questionMarkVisible = value;
			this.HelpMarker.SetActive(this.m_questionMarkVisible);
		}
	}

	// Token: 0x17000D89 RID: 3465
	// (get) Token: 0x060054FF RID: 21759 RVA: 0x001B66F0 File Offset: 0x001B48F0
	// (set) Token: 0x06005500 RID: 21760 RVA: 0x001B66F8 File Offset: 0x001B48F8
	public bool OverlayVisible
	{
		get
		{
			return this.m_overlayVisible;
		}
		set
		{
			this.m_overlayVisible = value;
			this.Overlay.enabled = this.m_overlayVisible;
		}
	}

	// Token: 0x06005501 RID: 21761 RVA: 0x001B6714 File Offset: 0x001B4914
	public bool HasA(GameObject obj)
	{
		return obj == base.gameObject || obj == this.HelpMarker || obj == this.ButtonCollider.gameObject || obj == this.Overlay.gameObject;
	}

	// Token: 0x04005A0C RID: 23052
	public GameObject HelpMarker;

	// Token: 0x04005A0D RID: 23053
	public BoxCollider ButtonCollider;

	// Token: 0x04005A0E RID: 23054
	public UISprite Overlay;

	// Token: 0x04005A0F RID: 23055
	private bool m_collidersEnabled = true;

	// Token: 0x04005A10 RID: 23056
	private bool m_questionMarkVisible = true;

	// Token: 0x04005A11 RID: 23057
	private bool m_overlayVisible = true;
}
