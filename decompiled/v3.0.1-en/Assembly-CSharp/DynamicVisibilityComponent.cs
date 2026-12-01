using System;
using UnityEngine;

// Token: 0x020002EF RID: 751
public class DynamicVisibilityComponent : MonoBehaviour
{
	// Token: 0x17000363 RID: 867
	// (get) Token: 0x060018B9 RID: 6329 RVA: 0x000AA688 File Offset: 0x000A8888
	public int FadeOutFrameCount
	{
		get
		{
			return this._fadeOutFrameCount;
		}
	}

	// Token: 0x060018BA RID: 6330 RVA: 0x000AA690 File Offset: 0x000A8890
	private void Awake()
	{
		if (base.GetComponent<Renderer>() == null)
		{
			return;
		}
		this._sharedMaterialsOriginal = base.GetComponent<Renderer>().sharedMaterials;
		if (this._sharedMaterialsOriginal.Length <= 0)
		{
			return;
		}
		this._transparentShader = Shader.Find("Fusion/Environment/Environment-Alpha");
		if (this._transparentShader == null)
		{
			DebugSystem.Log("Cannot find Fusion/Environment/Environment-Alpha shader", "DynamicVisibilityComponent", LogType.Error);
		}
		this._sharedMaterialsTransparent = new Material[this._sharedMaterialsOriginal.Length];
		for (int i = 0; i < this._sharedMaterialsOriginal.Length; i++)
		{
			if (!(this._sharedMaterialsOriginal[i] == null))
			{
				Material material = new Material(this._sharedMaterialsOriginal[i]);
				material.shader = this._transparentShader;
				material.SetInt("_IsDynamic", 1);
				this._sharedMaterialsTransparent[i] = material;
			}
		}
	}

	// Token: 0x060018BB RID: 6331 RVA: 0x000AA774 File Offset: 0x000A8974
	public void FadeOut()
	{
		this._fadeOutFrameCount = Time.frameCount;
		if (this._sharedMaterialsOriginal.Length <= 0)
		{
			return;
		}
		if (!this._isUsingTransparency)
		{
			this._isUsingTransparency = true;
			base.GetComponent<Renderer>().sharedMaterials = this._sharedMaterialsTransparent;
		}
		float currentFadeTime = this._currentFadeTime;
		this._currentFadeTime = Mathf.Max(0f, this._currentFadeTime - Time.deltaTime);
		if (currentFadeTime == this._currentFadeTime)
		{
			return;
		}
		float num = this._currentFadeTime / 0.3f;
		num = Mathf.Lerp(0.4f, 1f, num);
		for (int i = 0; i < this._sharedMaterialsTransparent.Length; i++)
		{
			if (this._sharedMaterialsOriginal[i] == null || this._sharedMaterialsTransparent[i] == null)
			{
				return;
			}
			this._sharedMaterialsTransparent[i].color = new Color(this._sharedMaterialsOriginal[i].color.r, this._sharedMaterialsOriginal[i].color.g, this._sharedMaterialsOriginal[i].color.b, this._sharedMaterialsOriginal[i].color.a * num);
		}
	}

	// Token: 0x060018BC RID: 6332 RVA: 0x000AA8B8 File Offset: 0x000A8AB8
	public bool FadeIn()
	{
		if (this._sharedMaterialsOriginal.Length <= 0)
		{
			return false;
		}
		float currentFadeTime = this._currentFadeTime;
		this._currentFadeTime = Mathf.Min(0.3f, this._currentFadeTime + Time.deltaTime);
		if (currentFadeTime == this._currentFadeTime)
		{
			return false;
		}
		if (this._currentFadeTime == 0.3f)
		{
			if (this._isUsingTransparency)
			{
				this._isUsingTransparency = false;
				base.GetComponent<Renderer>().sharedMaterials = this._sharedMaterialsOriginal;
			}
			return true;
		}
		float num = this._currentFadeTime / 0.3f;
		num = Mathf.Lerp(0.4f, 1f, num);
		for (int i = 0; i < this._sharedMaterialsTransparent.Length; i++)
		{
			this._sharedMaterialsTransparent[i].SetInt("_IsDynamic", 1);
			this._sharedMaterialsTransparent[i].color = new Color(this._sharedMaterialsOriginal[i].color.r, this._sharedMaterialsOriginal[i].color.g, this._sharedMaterialsOriginal[i].color.b, this._sharedMaterialsOriginal[i].color.a * num);
		}
		return false;
	}

	// Token: 0x040013F4 RID: 5108
	private const float _minAlpha = 0.4f;

	// Token: 0x040013F5 RID: 5109
	private const float _fadeTime = 0.3f;

	// Token: 0x040013F6 RID: 5110
	private float _currentFadeTime = 0.3f;

	// Token: 0x040013F7 RID: 5111
	private bool _isUsingTransparency;

	// Token: 0x040013F8 RID: 5112
	private int _fadeOutFrameCount;

	// Token: 0x040013F9 RID: 5113
	private Shader _transparentShader;

	// Token: 0x040013FA RID: 5114
	private Material[] _sharedMaterialsOriginal;

	// Token: 0x040013FB RID: 5115
	private Material[] _sharedMaterialsTransparent;
}
