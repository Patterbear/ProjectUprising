using System;
using UnityEngine;

// Token: 0x020000FA RID: 250
[AddComponentMenu("NGUI/Interaction/Button Rotation")]
public class UIButtonRotation : MonoBehaviour
{
	// Token: 0x060008E8 RID: 2280 RVA: 0x00051714 File Offset: 0x0004F914
	private void Start()
	{
		if (!this.mStarted)
		{
			this.mStarted = true;
			if (this.tweenTarget == null)
			{
				this.tweenTarget = base.transform;
			}
			this.mRot = this.tweenTarget.localRotation;
		}
	}

	// Token: 0x060008E9 RID: 2281 RVA: 0x00051764 File Offset: 0x0004F964
	private void OnEnable()
	{
		if (this.mStarted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x060008EA RID: 2282 RVA: 0x00051784 File Offset: 0x0004F984
	private void OnDisable()
	{
		if (this.mStarted && this.tweenTarget != null)
		{
			TweenRotation component = this.tweenTarget.GetComponent<TweenRotation>();
			if (component != null)
			{
				component.value = this.mRot;
				component.enabled = false;
			}
		}
	}

	// Token: 0x060008EB RID: 2283 RVA: 0x000517D8 File Offset: 0x0004F9D8
	private void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			if (!this.mStarted)
			{
				this.Start();
			}
			TweenRotation.Begin(this.tweenTarget.gameObject, this.duration, (!isPressed) ? ((!UICamera.IsHighlighted(base.gameObject)) ? this.mRot : (this.mRot * Quaternion.Euler(this.hover))) : (this.mRot * Quaternion.Euler(this.pressed))).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x060008EC RID: 2284 RVA: 0x00051870 File Offset: 0x0004FA70
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			if (!this.mStarted)
			{
				this.Start();
			}
			TweenRotation.Begin(this.tweenTarget.gameObject, this.duration, (!isOver) ? this.mRot : (this.mRot * Quaternion.Euler(this.hover))).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x060008ED RID: 2285 RVA: 0x000518DC File Offset: 0x0004FADC
	private void OnSelect(bool isSelected)
	{
		if (base.enabled && (!isSelected || UICamera.currentScheme == UICamera.ControlScheme.Controller))
		{
			this.OnHover(isSelected);
		}
	}

	// Token: 0x040006E5 RID: 1765
	public Transform tweenTarget;

	// Token: 0x040006E6 RID: 1766
	public Vector3 hover = Vector3.zero;

	// Token: 0x040006E7 RID: 1767
	public Vector3 pressed = Vector3.zero;

	// Token: 0x040006E8 RID: 1768
	public float duration = 0.2f;

	// Token: 0x040006E9 RID: 1769
	private Quaternion mRot;

	// Token: 0x040006EA RID: 1770
	private bool mStarted;
}
