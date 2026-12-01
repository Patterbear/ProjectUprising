using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002F0 RID: 752
public class EIOFXHelper : MonoBehaviour
{
	// Token: 0x17000364 RID: 868
	// (get) Token: 0x060018BE RID: 6334 RVA: 0x000AA9FC File Offset: 0x000A8BFC
	// (set) Token: 0x060018BF RID: 6335 RVA: 0x000AAA04 File Offset: 0x000A8C04
	public bool CanPulse
	{
		get
		{
			return this._canPulse;
		}
		set
		{
			this._canPulse = value;
			if (this._enabled && !this._canPulse)
			{
				this.DisableFX();
			}
		}
	}

	// Token: 0x060018C0 RID: 6336 RVA: 0x000AAA2C File Offset: 0x000A8C2C
	private void Awake()
	{
		this._eioFXMaterial = (Resources.Load("Materials/BrightenTargetPulse") as Material);
		if (this._eioFXMaterial == null)
		{
			DebugSystem.LogError("EIOFXHelper: Could not load material!");
			return;
		}
	}

	// Token: 0x060018C1 RID: 6337 RVA: 0x000AAA60 File Offset: 0x000A8C60
	private Renderer GetRenderer()
	{
		Renderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<Renderer>(true);
		return (componentsInChildren == null || componentsInChildren.Length <= 0) ? null : componentsInChildren[0];
	}

	// Token: 0x060018C2 RID: 6338 RVA: 0x000AAA94 File Offset: 0x000A8C94
	private void EnableFX()
	{
		if (!this._canPulse)
		{
			return;
		}
		if (this._enabled)
		{
			return;
		}
		Renderer renderer = this.GetRenderer();
		if (null == renderer)
		{
			return;
		}
		Material[] sharedMaterials = renderer.sharedMaterials;
		List<Material> list = new List<Material>();
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			if (sharedMaterials[i] != null)
			{
				list.Add(sharedMaterials[i]);
			}
		}
		if (this._eioFXMaterial != null)
		{
			list.Add(this._eioFXMaterial);
		}
		renderer.sharedMaterials = list.ToArray();
		this._enabled = true;
	}

	// Token: 0x060018C3 RID: 6339 RVA: 0x000AAB38 File Offset: 0x000A8D38
	private void DisableFX()
	{
		if (!this._enabled)
		{
			return;
		}
		Renderer renderer = this.GetRenderer();
		if (null == renderer)
		{
			return;
		}
		Material[] sharedMaterials = renderer.sharedMaterials;
		bool flag = false;
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			if (sharedMaterials[i] != null || sharedMaterials[i] == this._eioFXMaterial)
			{
				flag = true;
			}
		}
		if (sharedMaterials.Length < 1 || !flag)
		{
			this._enabled = false;
			return;
		}
		List<Material> list = new List<Material>();
		for (int j = 0; j < sharedMaterials.Length; j++)
		{
			if (sharedMaterials[j] != this._eioFXMaterial && sharedMaterials[j] != null)
			{
				list.Add(sharedMaterials[j]);
			}
		}
		renderer.sharedMaterials = list.ToArray();
		this._enabled = false;
	}

	// Token: 0x060018C4 RID: 6340 RVA: 0x000AAC20 File Offset: 0x000A8E20
	private void Update()
	{
		if (this._enabled && GameEngine.Instance != null && GameEngine.Instance.outlineTarget != null && GameEngine.Instance.outlineTarget == base.gameObject)
		{
			this.DisableFX();
		}
		else if (!this._enabled && this._canPulse && GameEngine.Instance != null && GameEngine.Instance.outlineTarget == null && GameEngine.Instance.outlineTarget != base.gameObject)
		{
			this.EnableFX();
		}
	}

	// Token: 0x040013FC RID: 5116
	private Material _eioFXMaterial;

	// Token: 0x040013FD RID: 5117
	private bool _enabled;

	// Token: 0x040013FE RID: 5118
	private bool _canPulse;
}
