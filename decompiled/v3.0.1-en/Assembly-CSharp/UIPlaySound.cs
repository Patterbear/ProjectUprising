using System;
using UnityEngine;

// Token: 0x02000114 RID: 276
[AddComponentMenu("NGUI/Interaction/Play Sound")]
public class UIPlaySound : MonoBehaviour
{
	// Token: 0x170000E2 RID: 226
	// (get) Token: 0x0600098A RID: 2442 RVA: 0x000555DC File Offset: 0x000537DC
	private bool canPlay
	{
		get
		{
			if (!base.enabled)
			{
				return false;
			}
			UIButton component = base.GetComponent<UIButton>();
			return component == null || component.isEnabled;
		}
	}

	// Token: 0x0600098B RID: 2443 RVA: 0x00055614 File Offset: 0x00053814
	private void OnHover(bool isOver)
	{
		if (this.trigger == UIPlaySound.Trigger.OnMouseOver)
		{
			if (this.mIsOver == isOver)
			{
				return;
			}
			this.mIsOver = isOver;
		}
		if (this.canPlay && ((isOver && this.trigger == UIPlaySound.Trigger.OnMouseOver) || (!isOver && this.trigger == UIPlaySound.Trigger.OnMouseOut)))
		{
			NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
		}
	}

	// Token: 0x0600098C RID: 2444 RVA: 0x00055688 File Offset: 0x00053888
	private void OnPress(bool isPressed)
	{
		if (this.trigger == UIPlaySound.Trigger.OnPress)
		{
			if (this.mIsOver == isPressed)
			{
				return;
			}
			this.mIsOver = isPressed;
		}
		if (this.canPlay && ((isPressed && this.trigger == UIPlaySound.Trigger.OnPress) || (!isPressed && this.trigger == UIPlaySound.Trigger.OnRelease)))
		{
			NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
		}
	}

	// Token: 0x0600098D RID: 2445 RVA: 0x000556FC File Offset: 0x000538FC
	private void OnClick()
	{
		if (this.canPlay && this.trigger == UIPlaySound.Trigger.OnClick)
		{
			NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
		}
	}

	// Token: 0x0600098E RID: 2446 RVA: 0x00055738 File Offset: 0x00053938
	private void OnSelect(bool isSelected)
	{
		if (this.canPlay && (!isSelected || UICamera.currentScheme == UICamera.ControlScheme.Controller))
		{
			this.OnHover(isSelected);
		}
	}

	// Token: 0x0600098F RID: 2447 RVA: 0x00055760 File Offset: 0x00053960
	public void Play()
	{
		NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
	}

	// Token: 0x040007A4 RID: 1956
	public AudioClip audioClip;

	// Token: 0x040007A5 RID: 1957
	public UIPlaySound.Trigger trigger;

	// Token: 0x040007A6 RID: 1958
	private bool mIsOver;

	// Token: 0x040007A7 RID: 1959
	[Range(0f, 1f)]
	public float volume = 1f;

	// Token: 0x040007A8 RID: 1960
	[Range(0f, 2f)]
	public float pitch = 1f;

	// Token: 0x02000115 RID: 277
	public enum Trigger
	{
		// Token: 0x040007AA RID: 1962
		OnClick,
		// Token: 0x040007AB RID: 1963
		OnMouseOver,
		// Token: 0x040007AC RID: 1964
		OnMouseOut,
		// Token: 0x040007AD RID: 1965
		OnPress,
		// Token: 0x040007AE RID: 1966
		OnRelease,
		// Token: 0x040007AF RID: 1967
		Custom
	}
}
