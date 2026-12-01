using System;
using EB;
using UnityEngine;

// Token: 0x02000340 RID: 832
public class SceneFader : MonoBehaviour
{
	// Token: 0x14000040 RID: 64
	// (add) Token: 0x06001CBF RID: 7359 RVA: 0x000C0EEC File Offset: 0x000BF0EC
	// (remove) Token: 0x06001CC0 RID: 7360 RVA: 0x000C0F08 File Offset: 0x000BF108
	private event System.Action action;

	// Token: 0x06001CC1 RID: 7361 RVA: 0x000C0F24 File Offset: 0x000BF124
	private void Awake()
	{
		base.GetComponent<GUITexture>().pixelInset = new Rect(0f, 0f, (float)Screen.width, (float)Screen.height);
		base.GetComponent<GUITexture>().color = Color.clear;
		base.GetComponent<GUITexture>().enabled = false;
	}

	// Token: 0x06001CC2 RID: 7362 RVA: 0x000C0F74 File Offset: 0x000BF174
	private void Update()
	{
		if (this.sceneStarting)
		{
			this.action();
		}
	}

	// Token: 0x06001CC3 RID: 7363 RVA: 0x000C0F8C File Offset: 0x000BF18C
	private void FadeToClear()
	{
		base.GetComponent<GUITexture>().color = Color.Lerp(base.GetComponent<GUITexture>().color, Color.clear, this.fadeSpeed * UnityEngine.Time.deltaTime);
		if (base.GetComponent<GUITexture>().color.a <= 0.05f)
		{
			base.GetComponent<GUITexture>().color = Color.clear;
			base.GetComponent<GUITexture>().enabled = false;
			this.sceneStarting = false;
			if (this.callback != null)
			{
				this.callback();
				this.callback = null;
			}
		}
	}

	// Token: 0x06001CC4 RID: 7364 RVA: 0x000C1024 File Offset: 0x000BF224
	private void FadeToBlack()
	{
		base.GetComponent<GUITexture>().color = Color.Lerp(base.GetComponent<GUITexture>().color, Color.black, this.fadeSpeed * UnityEngine.Time.deltaTime);
		if (base.GetComponent<GUITexture>().color.a >= 0.95f)
		{
			base.GetComponent<GUITexture>().color = Color.black;
			base.GetComponent<GUITexture>().enabled = false;
			this.sceneStarting = false;
			if (this.callback != null)
			{
				this.callback();
				this.callback = null;
			}
		}
	}

	// Token: 0x06001CC5 RID: 7365 RVA: 0x000C10BC File Offset: 0x000BF2BC
	public void FadeIn(EB.Action endFunc)
	{
		this.sceneStarting = true;
		base.GetComponent<GUITexture>().color = Color.black;
		base.GetComponent<GUITexture>().enabled = true;
		this.action = new System.Action(this.FadeToClear);
		this.callback = endFunc;
	}

	// Token: 0x06001CC6 RID: 7366 RVA: 0x000C1108 File Offset: 0x000BF308
	public void FadeOut(EB.Action endFunc)
	{
		this.sceneStarting = true;
		base.GetComponent<GUITexture>().color = Color.clear;
		base.GetComponent<GUITexture>().enabled = true;
		this.action = new System.Action(this.FadeToBlack);
		this.callback = endFunc;
	}

	// Token: 0x04001687 RID: 5767
	public float fadeSpeed = 0.01f;

	// Token: 0x04001688 RID: 5768
	public EB.Action callback;

	// Token: 0x04001689 RID: 5769
	private bool sceneStarting;
}
