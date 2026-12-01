using System;
using UnityEngine;

// Token: 0x020000F9 RID: 249
[AddComponentMenu("NGUI/Interaction/Button Offset")]
public class UIButtonOffset : MonoBehaviour
{
	// Token: 0x060008E1 RID: 2273 RVA: 0x00051504 File Offset: 0x0004F704
	private void Start()
	{
		if (!this.mStarted)
		{
			this.mStarted = true;
			if (this.tweenTarget == null)
			{
				this.tweenTarget = base.transform;
			}
			this.mPos = this.tweenTarget.localPosition;
		}
	}

	// Token: 0x060008E2 RID: 2274 RVA: 0x00051554 File Offset: 0x0004F754
	private void OnEnable()
	{
		if (this.mStarted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x060008E3 RID: 2275 RVA: 0x00051574 File Offset: 0x0004F774
	private void OnDisable()
	{
		if (this.mStarted && this.tweenTarget != null)
		{
			TweenPosition component = this.tweenTarget.GetComponent<TweenPosition>();
			if (component != null)
			{
				component.value = this.mPos;
				component.enabled = false;
			}
		}
	}

	// Token: 0x060008E4 RID: 2276 RVA: 0x000515C8 File Offset: 0x0004F7C8
	private void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			if (!this.mStarted)
			{
				this.Start();
			}
			TweenPosition.Begin(this.tweenTarget.gameObject, this.duration, (!isPressed) ? ((!UICamera.IsHighlighted(base.gameObject)) ? this.mPos : (this.mPos + this.hover)) : (this.mPos + this.pressed)).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x060008E5 RID: 2277 RVA: 0x00051658 File Offset: 0x0004F858
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			if (!this.mStarted)
			{
				this.Start();
			}
			TweenPosition.Begin(this.tweenTarget.gameObject, this.duration, (!isOver) ? this.mPos : (this.mPos + this.hover)).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x060008E6 RID: 2278 RVA: 0x000516C0 File Offset: 0x0004F8C0
	private void OnSelect(bool isSelected)
	{
		if (base.enabled && (!isSelected || UICamera.currentScheme == UICamera.ControlScheme.Controller))
		{
			this.OnHover(isSelected);
		}
	}

	// Token: 0x040006DF RID: 1759
	public Transform tweenTarget;

	// Token: 0x040006E0 RID: 1760
	public Vector3 hover = Vector3.zero;

	// Token: 0x040006E1 RID: 1761
	public Vector3 pressed = new Vector3(2f, -2f);

	// Token: 0x040006E2 RID: 1762
	public float duration = 0.2f;

	// Token: 0x040006E3 RID: 1763
	private Vector3 mPos;

	// Token: 0x040006E4 RID: 1764
	private bool mStarted;
}
