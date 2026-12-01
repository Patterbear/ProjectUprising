using System;
using UnityEngine;

// Token: 0x02000AE0 RID: 2784
public class TutorialTooltipController : TooltipController, ITooltipController<TutorialEntry>, ITooltipController
{
	// Token: 0x06005543 RID: 21827 RVA: 0x001B74EC File Offset: 0x001B56EC
	public override void SetTooltipPosition(GameObject go)
	{
		Bounds bounds = NGUIMath.CalculateAbsoluteWidgetBounds(go.transform);
		Bounds bounds2 = NGUIMath.CalculateAbsoluteWidgetBounds(base.transform);
		if (bounds.size.x < bounds.size.y * 1.66f)
		{
			this._panelOffsetX = bounds2.size.x * 0.5f + 0.15f;
			if (go.transform.position.x > 0f)
			{
				this._offsetX = -this._panelOffsetX - bounds.size.x * 0.5f;
				this.rightArrow.SetActive(true);
			}
			else
			{
				this._offsetX = this._panelOffsetX + bounds.size.x * 0.5f;
				this.leftArrow.SetActive(true);
			}
		}
		else
		{
			this._panleOffsetY = bounds2.size.y * 0.5f + 0.15f;
			if (go.transform.position.y > 0f)
			{
				this._offsetY = -this._panleOffsetY - bounds.size.y * 0.5f;
				this.upArrow.SetActive(true);
			}
			else
			{
				this._offsetY = this._panleOffsetY + bounds.size.y * 0.5f;
				this.downArrow.SetActive(true);
			}
		}
		base.transform.position = go.transform.position + new Vector3(this._offsetX, 0f, 0f) + new Vector3(0f, this._offsetY, 0f);
		base.ForceOnScreen();
	}

	// Token: 0x06005544 RID: 21828 RVA: 0x001B76D8 File Offset: 0x001B58D8
	public void SetTooltipData(TutorialEntry value)
	{
		this.textLabel.LiteralText = GlobalStringData.GetLocalizedString(value.text, true);
		this.titleLabel.LiteralText = GlobalStringData.GetLocalizedString(value.title, true);
	}

	// Token: 0x06005545 RID: 21829 RVA: 0x001B7718 File Offset: 0x001B5918
	public override void FlipArrow()
	{
	}

	// Token: 0x04005A2C RID: 23084
	public UILabel titleLabel;

	// Token: 0x04005A2D RID: 23085
	public UILabel textLabel;

	// Token: 0x04005A2E RID: 23086
	public GameObject rightArrow;

	// Token: 0x04005A2F RID: 23087
	public GameObject upArrow;

	// Token: 0x04005A30 RID: 23088
	public GameObject downArrow;
}
