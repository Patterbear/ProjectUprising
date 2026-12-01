using System;
using UnityEngine;

// Token: 0x020009B6 RID: 2486
public abstract class ListedGuildPaginatedElement : MonoBehaviour
{
	// Token: 0x06004B6E RID: 19310 RVA: 0x00184D10 File Offset: 0x00182F10
	public virtual void AnchorToScrollView(UIScrollView scrollView)
	{
		this.anchorWidget.leftAnchor.target = scrollView.transform;
		this.anchorWidget.leftAnchor.absolute = 5;
		this.anchorWidget.rightAnchor.target = scrollView.transform;
		this.anchorWidget.rightAnchor.absolute = -5;
	}

	// Token: 0x06004B6F RID: 19311
	public abstract void SetData(object data);

	// Token: 0x0400504E RID: 20558
	public const int SideMargin = 5;

	// Token: 0x0400504F RID: 20559
	public UIWidget anchorWidget;

	// Token: 0x04005050 RID: 20560
	public GuildPaginatedUI paginator;
}
