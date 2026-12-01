using System;
using UnityEngine;

// Token: 0x020007DA RID: 2010
public class UIDescriptionExpander : MonoBehaviour
{
	// Token: 0x06003A21 RID: 14881 RVA: 0x00146ADC File Offset: 0x00144CDC
	public void ToggleExpanded()
	{
		this.tween.SetStartToCurrentValue();
		this.tween.ResetToBeginning();
		if (this._isExpanded)
		{
			this.tween.to = this.collapsedHeightWidget.height;
			this.arrow.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		}
		else
		{
			this.tween.to = this.expandedHeightWidget.height;
			this.arrow.transform.localRotation = Quaternion.Euler(0f, 0f, 180f);
		}
		this.tween.PlayForward();
		this._isExpanded = !this._isExpanded;
	}

	// Token: 0x040043A5 RID: 17317
	public TweenHeight tween;

	// Token: 0x040043A6 RID: 17318
	public UIWidget expandedHeightWidget;

	// Token: 0x040043A7 RID: 17319
	public UIWidget collapsedHeightWidget;

	// Token: 0x040043A8 RID: 17320
	public UISprite arrow;

	// Token: 0x040043A9 RID: 17321
	private bool _isExpanded;
}
