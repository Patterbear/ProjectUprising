using System;
using UnityEngine;

// Token: 0x020000F6 RID: 246
[AddComponentMenu("NGUI/Interaction/Button Keys (Legacy)")]
[ExecuteInEditMode]
public class UIButtonKeys : UIKeyNavigation
{
	// Token: 0x060008D5 RID: 2261 RVA: 0x000511C0 File Offset: 0x0004F3C0
	protected override void OnEnable()
	{
		this.Upgrade();
		base.OnEnable();
	}

	// Token: 0x060008D6 RID: 2262 RVA: 0x000511D0 File Offset: 0x0004F3D0
	public void Upgrade()
	{
		if (this.onClick == null && this.selectOnClick != null)
		{
			this.onClick = this.selectOnClick.gameObject;
			this.selectOnClick = null;
			NGUITools.SetDirty(this);
		}
		if (this.onLeft == null && this.selectOnLeft != null)
		{
			this.onLeft = this.selectOnLeft.gameObject;
			this.selectOnLeft = null;
			NGUITools.SetDirty(this);
		}
		if (this.onRight == null && this.selectOnRight != null)
		{
			this.onRight = this.selectOnRight.gameObject;
			this.selectOnRight = null;
			NGUITools.SetDirty(this);
		}
		if (this.onUp == null && this.selectOnUp != null)
		{
			this.onUp = this.selectOnUp.gameObject;
			this.selectOnUp = null;
			NGUITools.SetDirty(this);
		}
		if (this.onDown == null && this.selectOnDown != null)
		{
			this.onDown = this.selectOnDown.gameObject;
			this.selectOnDown = null;
			NGUITools.SetDirty(this);
		}
	}

	// Token: 0x040006CE RID: 1742
	public UIButtonKeys selectOnClick;

	// Token: 0x040006CF RID: 1743
	public UIButtonKeys selectOnUp;

	// Token: 0x040006D0 RID: 1744
	public UIButtonKeys selectOnDown;

	// Token: 0x040006D1 RID: 1745
	public UIButtonKeys selectOnLeft;

	// Token: 0x040006D2 RID: 1746
	public UIButtonKeys selectOnRight;
}
