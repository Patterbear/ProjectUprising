using System;
using UnityEngine;

// Token: 0x02000775 RID: 1909
public class UISlidingHeroStats : MonoBehaviour
{
	// Token: 0x1700077F RID: 1919
	// (get) Token: 0x060037EF RID: 14319 RVA: 0x0013C0C4 File Offset: 0x0013A2C4
	public bool AreStatsExpanded
	{
		get
		{
			return this._areStatsExpanded;
		}
	}

	// Token: 0x060037F0 RID: 14320 RVA: 0x0013C0CC File Offset: 0x0013A2CC
	public void SlideOutStats()
	{
		UITweenActivator uitweenActivator = new UITweenActivator(base.gameObject, (!this._areStatsExpanded) ? 0 : 1, false);
		uitweenActivator.PlayForward();
		this._areStatsExpanded = !this._areStatsExpanded;
		if (this.backdrop != null)
		{
			this.backdrop.SetActive(this._areStatsExpanded);
		}
		if (this.iconExpanded != null && this.iconCollapsed != null)
		{
			this.iconExpanded.gameObject.SetActive(this._areStatsExpanded);
			this.iconCollapsed.gameObject.SetActive(!this._areStatsExpanded);
		}
	}

	// Token: 0x040040D9 RID: 16601
	public TweenTransform tweenExpand;

	// Token: 0x040040DA RID: 16602
	public TweenTransform tweenCollapsed;

	// Token: 0x040040DB RID: 16603
	public GameObject backdrop;

	// Token: 0x040040DC RID: 16604
	public UISprite iconExpanded;

	// Token: 0x040040DD RID: 16605
	public UISprite iconCollapsed;

	// Token: 0x040040DE RID: 16606
	private bool _areStatsExpanded;
}
