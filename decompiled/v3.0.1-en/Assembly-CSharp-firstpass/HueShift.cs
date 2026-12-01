using System;
using EB.Rendering;
using UnityEngine;

// Token: 0x020002D4 RID: 724
[ExecuteInEditMode]
public class HueShift : MonoBehaviour
{
	// Token: 0x060010FF RID: 4351 RVA: 0x00047498 File Offset: 0x00045698
	private void Awake()
	{
		if (base.gameObject.GetComponent<ParticleSystem>() != null)
		{
			this._Type = HueShift.HueShiftType.ParticleSystem;
		}
		else if (base.gameObject.GetComponent<GenericTrailRendererInstance>() != null)
		{
			this._Type = HueShift.HueShiftType.TrailRenderer;
		}
		else if (base.gameObject.GetComponent<Renderer>() != null)
		{
			this._Type = HueShift.HueShiftType.Renderer;
		}
		this.DoHueShift();
	}

	// Token: 0x06001100 RID: 4352 RVA: 0x0004750C File Offset: 0x0004570C
	public void SetMaterial(Material m)
	{
		this._Material = m;
	}

	// Token: 0x06001101 RID: 4353 RVA: 0x00047518 File Offset: 0x00045718
	public void DoHueShift()
	{
		switch (this._Type)
		{
		case HueShift.HueShiftType.ParticleSystem:
			this._Material = base.GetComponent<ParticleSystem>().GetComponent<Renderer>().sharedMaterial;
			break;
		case HueShift.HueShiftType.TrailRenderer:
			this._Material = base.gameObject.GetComponent<GenericTrailRendererInstance>().trailConfig.Material;
			break;
		case HueShift.HueShiftType.Renderer:
			this._Material = base.gameObject.GetComponent<Renderer>().sharedMaterial;
			break;
		case HueShift.HueShiftType.CustomMaterial:
			if (this._Material == null)
			{
				Debug.LogWarning("Assign custom material for hue shift to work!");
			}
			break;
		}
		if (this._Material == null)
		{
			if (base.gameObject.transform.parent != null)
			{
				Debug.LogWarning("No hueshift material assigned " + base.gameObject.name + " parent:" + base.gameObject.transform.parent.name);
			}
			else
			{
				Debug.LogWarning("No hueshift material assigned " + base.gameObject.name);
			}
			base.enabled = false;
			return;
		}
		if (!this._Material.HasProperty("_HueShift") || !this._Material.HasProperty("_Sat") || !this._Material.HasProperty("_Value"))
		{
			Debug.LogWarning("Material doesn't seem to support hue shifting " + this._Material.name);
			base.enabled = false;
			return;
		}
		float f = -this._Material.GetFloat("_HueShift") * 0.017453292f;
		float @float = this._Material.GetFloat("_Sat");
		float float2 = this._Material.GetFloat("_Value");
		float num = float2;
		float num2 = @float * float2 * Mathf.Cos(f);
		float num3 = @float * float2 * Mathf.Sin(f);
		Vector3 v = new Vector4(0.299f * num + 0.701f * num2 + 0.168f * num3, 0.587f * num - 0.587f * num2 + 0.33f * num3, 0.114f * num - 0.114f * num2 - 0.497f * num3, 0f);
		Vector3 v2 = new Vector4(0.299f * num - 0.299f * num2 - 0.328f * num3, 0.587f * num + 0.413f * num2 + 0.035f * num3, 0.114f * num - 0.114f * num2 + 0.292f * num3, 0f);
		Vector3 v3 = new Vector4(0.299f * num - 0.3f * num2 + 1.25f * num3, 0.587f * num - 0.588f * num2 - 1.05f * num3, 0.114f * num + 0.886f * num2 - 0.203f * num3, 0f);
		this._Material.SetVector("_HueShiftR", v);
		this._Material.SetVector("_HueShiftG", v2);
		this._Material.SetVector("_HueShiftB", v3);
	}

	// Token: 0x04000C06 RID: 3078
	private Material _Material;

	// Token: 0x04000C07 RID: 3079
	public HueShift.HueShiftType _Type = HueShift.HueShiftType.CustomMaterial;

	// Token: 0x020002D5 RID: 725
	public enum HueShiftType
	{
		// Token: 0x04000C09 RID: 3081
		ParticleSystem,
		// Token: 0x04000C0A RID: 3082
		TrailRenderer,
		// Token: 0x04000C0B RID: 3083
		Renderer,
		// Token: 0x04000C0C RID: 3084
		CustomMaterial
	}
}
