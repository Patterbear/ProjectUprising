using System;
using UnityEngine;

// Token: 0x02000B04 RID: 2820
public class UITooltipButton : MonoBehaviour
{
	// Token: 0x140000F4 RID: 244
	// (add) Token: 0x06005676 RID: 22134 RVA: 0x001BDB94 File Offset: 0x001BBD94
	// (remove) Token: 0x06005677 RID: 22135 RVA: 0x001BDBB0 File Offset: 0x001BBDB0
	public event Action<UITooltipButton> LongPressStartEvent;

	// Token: 0x140000F5 RID: 245
	// (add) Token: 0x06005678 RID: 22136 RVA: 0x001BDBCC File Offset: 0x001BBDCC
	// (remove) Token: 0x06005679 RID: 22137 RVA: 0x001BDBE8 File Offset: 0x001BBDE8
	public event Action<UITooltipButton> LongPressEndEvent;

	// Token: 0x140000F6 RID: 246
	// (add) Token: 0x0600567A RID: 22138 RVA: 0x001BDC04 File Offset: 0x001BBE04
	// (remove) Token: 0x0600567B RID: 22139 RVA: 0x001BDC20 File Offset: 0x001BBE20
	public event Action<UITooltipButton> TapEvent;

	// Token: 0x0600567C RID: 22140 RVA: 0x001BDC3C File Offset: 0x001BBE3C
	public virtual void OnPress(bool pressed)
	{
		if (pressed)
		{
			this._pressed = true;
			this._pressStartTime = Time.time;
			this._isLongPress = false;
		}
		else
		{
			this._pressed = false;
			if (this._isLongPress && this.LongPressEndEvent != null)
			{
				this.LongPressEndEvent(this);
			}
			if (Time.time < this._pressStartTime + 0.5f && this.TapEvent != null)
			{
				this.TapEvent(this);
			}
		}
	}

	// Token: 0x0600567D RID: 22141 RVA: 0x001BDCC4 File Offset: 0x001BBEC4
	public virtual void Update()
	{
		if (this._pressed && !this._isLongPress && Time.time > this._pressStartTime + 0.15f)
		{
			this._isLongPress = true;
			if (this.LongPressStartEvent != null)
			{
				this.LongPressStartEvent(this);
			}
		}
	}

	// Token: 0x0600567E RID: 22142 RVA: 0x001BDD1C File Offset: 0x001BBF1C
	public void CancelTooltip()
	{
		if (this.LongPressEndEvent != null)
		{
			this.LongPressEndEvent(this);
		}
	}

	// Token: 0x04005B2D RID: 23341
	private const float LONG_PRESS_THRESHOLD = 0.15f;

	// Token: 0x04005B2E RID: 23342
	private const float MAXIMUM_TAP_LENGTH = 0.5f;

	// Token: 0x04005B2F RID: 23343
	private bool _pressed;

	// Token: 0x04005B30 RID: 23344
	private bool _isLongPress;

	// Token: 0x04005B31 RID: 23345
	private float _pressStartTime;
}
