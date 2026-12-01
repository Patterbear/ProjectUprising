using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AC7 RID: 2759
public abstract class TooltipHandlerBase : MonoBehaviour
{
	// Token: 0x140000F0 RID: 240
	// (add) Token: 0x0600547D RID: 21629 RVA: 0x001B3D90 File Offset: 0x001B1F90
	// (remove) Token: 0x0600547E RID: 21630 RVA: 0x001B3DAC File Offset: 0x001B1FAC
	public event Action OnTooltip;

	// Token: 0x17000D74 RID: 3444
	// (get) Token: 0x0600547F RID: 21631 RVA: 0x001B3DC8 File Offset: 0x001B1FC8
	public bool IsShowingTooltip
	{
		get
		{
			return this._isShowingTooltip;
		}
	}

	// Token: 0x06005480 RID: 21632 RVA: 0x001B3DD0 File Offset: 0x001B1FD0
	private void OnPress(bool pressed)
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
			this.LongPressEnd();
			if (!this._isLongPress)
			{
				EventDelegate.Execute(this.onShortClick);
			}
			this._totalDelta = Vector2.zero;
			this._isDrag = false;
		}
	}

	// Token: 0x06005481 RID: 21633 RVA: 0x001B3E38 File Offset: 0x001B2038
	private void OnDragStart()
	{
		this._isDrag = true;
		this.LongPressEnd();
	}

	// Token: 0x06005482 RID: 21634 RVA: 0x001B3E48 File Offset: 0x001B2048
	private void OnDrag(Vector2 delta)
	{
		this._totalDelta += new Vector2(Mathf.Abs(delta.x), Mathf.Abs(delta.y));
		if (this._totalDelta.sqrMagnitude > 225f)
		{
			this._isDrag = true;
			this.LongPressEnd();
		}
	}

	// Token: 0x06005483 RID: 21635 RVA: 0x001B3EA8 File Offset: 0x001B20A8
	private void Update()
	{
		if (this._pressed && !this._isDrag && !this._isLongPress && Time.time > this._pressStartTime + 0.15f && this._totalDelta.sqrMagnitude < 225f)
		{
			this._isLongPress = true;
			this.LongPressStart();
		}
	}

	// Token: 0x06005484 RID: 21636 RVA: 0x001B3F10 File Offset: 0x001B2110
	public void ShowTip()
	{
		if (this._isShowingTooltip)
		{
			return;
		}
		if (this.ShowTooltipInternal())
		{
			this._isShowingTooltip = true;
			if (this.OnTooltip != null)
			{
				this.OnTooltip();
			}
		}
	}

	// Token: 0x06005485 RID: 21637 RVA: 0x001B3F54 File Offset: 0x001B2154
	public void HideTip()
	{
		if (!this._isShowingTooltip)
		{
			return;
		}
		this._isShowingTooltip = false;
		this.HideTooltipInternal();
	}

	// Token: 0x06005486 RID: 21638 RVA: 0x001B3F70 File Offset: 0x001B2170
	private void LongPressStart()
	{
		if (this.tutorialPress)
		{
			return;
		}
		this.ShowTip();
	}

	// Token: 0x06005487 RID: 21639 RVA: 0x001B3F84 File Offset: 0x001B2184
	private void LongPressEnd()
	{
		if (this.tutorialPress)
		{
			return;
		}
		this.HideTip();
	}

	// Token: 0x06005488 RID: 21640
	protected abstract bool ShowTooltipInternal();

	// Token: 0x06005489 RID: 21641
	protected abstract void HideTooltipInternal();

	// Token: 0x04005924 RID: 22820
	private const float LONG_PRESS_THRESHOLD = 0.15f;

	// Token: 0x04005925 RID: 22821
	private const float MAXIMUM_TAP_LENGTH = 0.5f;

	// Token: 0x04005926 RID: 22822
	private const float TooltipThreshold = 15f;

	// Token: 0x04005927 RID: 22823
	private bool _isShowingTooltip;

	// Token: 0x04005928 RID: 22824
	private bool _pressed;

	// Token: 0x04005929 RID: 22825
	private bool _isDrag;

	// Token: 0x0400592A RID: 22826
	private bool _isLongPress;

	// Token: 0x0400592B RID: 22827
	private float _pressStartTime;

	// Token: 0x0400592C RID: 22828
	private Vector2 _totalDelta = Vector2.zero;

	// Token: 0x0400592D RID: 22829
	public List<EventDelegate> onShortClick = new List<EventDelegate>();

	// Token: 0x0400592E RID: 22830
	public bool tutorialPress;
}
