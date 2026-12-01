using System;
using UnityEngine;

// Token: 0x020000FB RID: 251
[AddComponentMenu("NGUI/Interaction/Button Scale")]
public class UIButtonScale : MonoBehaviour
{
	// Token: 0x060008EF RID: 2287 RVA: 0x00051958 File Offset: 0x0004FB58
	private void Start()
	{
		if (!this.mStarted)
		{
			this.mStarted = true;
			if (this.tweenTarget == null)
			{
				this.tweenTarget = base.transform;
			}
			this.mScale = this.tweenTarget.localScale;
		}
	}

	// Token: 0x060008F0 RID: 2288 RVA: 0x000519A8 File Offset: 0x0004FBA8
	private void OnEnable()
	{
		if (this.mStarted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x060008F1 RID: 2289 RVA: 0x000519C8 File Offset: 0x0004FBC8
	private void OnDisable()
	{
		if (this.mStarted && this.tweenTarget != null)
		{
			TweenScale component = this.tweenTarget.GetComponent<TweenScale>();
			if (component != null)
			{
				component.value = this.mScale;
				component.enabled = false;
			}
		}
	}

	// Token: 0x060008F2 RID: 2290 RVA: 0x00051A1C File Offset: 0x0004FC1C
	private void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			if (!this.mStarted)
			{
				this.Start();
			}
			TweenScale.Begin(this.tweenTarget.gameObject, this.duration, (!isPressed) ? ((!UICamera.IsHighlighted(base.gameObject)) ? this.mScale : Vector3.Scale(this.mScale, this.hover)) : Vector3.Scale(this.mScale, this.pressed)).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x060008F3 RID: 2291 RVA: 0x00051AAC File Offset: 0x0004FCAC
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			if (!this.mStarted)
			{
				this.Start();
			}
			TweenScale.Begin(this.tweenTarget.gameObject, this.duration, (!isOver) ? this.mScale : Vector3.Scale(this.mScale, this.hover)).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x060008F4 RID: 2292 RVA: 0x00051B14 File Offset: 0x0004FD14
	private void OnSelect(bool isSelected)
	{
		if (base.enabled && (!isSelected || UICamera.currentScheme == UICamera.ControlScheme.Controller))
		{
			this.OnHover(isSelected);
		}
	}

	// Token: 0x040006EB RID: 1771
	public Transform tweenTarget;

	// Token: 0x040006EC RID: 1772
	public Vector3 hover = new Vector3(1.1f, 1.1f, 1.1f);

	// Token: 0x040006ED RID: 1773
	public Vector3 pressed = new Vector3(1.05f, 1.05f, 1.05f);

	// Token: 0x040006EE RID: 1774
	public float duration = 0.2f;

	// Token: 0x040006EF RID: 1775
	private Vector3 mScale;

	// Token: 0x040006F0 RID: 1776
	private bool mStarted;
}
