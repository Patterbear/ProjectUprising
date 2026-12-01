using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004F0 RID: 1264
public class EffectColorChange : Effect
{
	// Token: 0x060029B7 RID: 10679 RVA: 0x000F598C File Offset: 0x000F3B8C
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectColorChangeModel effectColorChangeModel = model as EffectColorChangeModel;
		this._color = effectColorChangeModel.color;
		this._transitionTime = effectColorChangeModel.transitionTime;
		this._transitionTimeOut = effectColorChangeModel.transitionTimeOut;
		if (this._affected == null)
		{
			this._affected = new List<Renderer>();
		}
	}

	// Token: 0x060029B8 RID: 10680 RVA: 0x000F59E4 File Offset: 0x000F3BE4
	protected override void Reset()
	{
		base.Reset();
		this._color = default(Color);
		if (this._affected != null)
		{
			this._affected.Clear();
		}
		this._totalTime = 0f;
		this._transitionTime = 0.125f;
		this._transitionTimeOut = 0.125f;
		this._blankColor = new Color(1f, 1f, 1f, 1f);
	}

	// Token: 0x060029B9 RID: 10681 RVA: 0x000F5A5C File Offset: 0x000F3C5C
	public override void Start()
	{
		if (base.Context.Target == null)
		{
			DebugSystem.LogError("EffectColorChange does not have a valid target");
			return;
		}
		Transform transform = base.Context.Target.transform;
		int childCount = transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (child.CompareTag("CharacterMesh"))
			{
				this.FindValidTransforms(child);
			}
		}
		if (base.Model.Duration == -1f)
		{
			this._transitionTimeOut = 0f;
		}
		else if (base.Model.Duration < this._transitionTime + this._transitionTimeOut)
		{
			this._transitionTime = Mathf.Min(this._transitionTime, base.Model.Duration / 2f);
			this._transitionTimeOut = Mathf.Min(this._transitionTimeOut, base.Model.Duration / 2f);
		}
		this.SetColor();
	}

	// Token: 0x060029BA RID: 10682 RVA: 0x000F5B60 File Offset: 0x000F3D60
	protected override void Stop()
	{
		int count = this._affected.Count;
		for (int i = 0; i < count; i++)
		{
			Renderer renderer = this._affected[i];
			if (renderer && renderer.sharedMaterial)
			{
				Color blankColor = this._blankColor;
				string key = renderer.sharedMaterial.name.Replace(" (Instance)", string.Empty);
				if (EffectColorChange.originalColor.TryGetValue(key, out blankColor))
				{
					renderer.material.SetColor("_Color", blankColor);
				}
			}
		}
	}

	// Token: 0x060029BB RID: 10683 RVA: 0x000F5BFC File Offset: 0x000F3DFC
	protected override void UpdateEffect()
	{
		this._totalTime += Time.deltaTime;
		this.SetColor();
	}

	// Token: 0x060029BC RID: 10684 RVA: 0x000F5C18 File Offset: 0x000F3E18
	private void SetColor()
	{
		if (this._totalTime <= this._transitionTime)
		{
			this.ApplyColorToMaterial(Color.Lerp(this._blankColor, this._color, (this._transitionTime > 0f) ? (this._totalTime / this._transitionTime) : 0f));
		}
		else if (base.Model.Duration != -1f && this._totalTime >= base.Model.Duration - this._transitionTimeOut)
		{
			this.ApplyColorToMaterial(Color.Lerp(this._color, this._blankColor, 1f - ((this._transitionTimeOut > 0f) ? ((base.Model.Duration - this._totalTime) / this._transitionTimeOut) : 0f)));
		}
		else
		{
			this.ApplyColorToMaterial(this._color);
		}
	}

	// Token: 0x060029BD RID: 10685 RVA: 0x000F5D0C File Offset: 0x000F3F0C
	private void ApplyColorToMaterial(Color color)
	{
		int count = this._affected.Count;
		for (int i = 0; i < count; i++)
		{
			Renderer renderer = this._affected[i];
			if (renderer && renderer.material)
			{
				renderer.material.SetColor("_Color", color);
			}
		}
	}

	// Token: 0x060029BE RID: 10686 RVA: 0x000F5D70 File Offset: 0x000F3F70
	private void FindValidTransforms(Transform t)
	{
		if (t.GetComponent<FXPoolable>() != null)
		{
			return;
		}
		if (t.GetComponent<Renderer>() != null && t.GetComponent<Renderer>().sharedMaterial != null && t.GetComponent<Renderer>().sharedMaterial.HasProperty("_Color"))
		{
			string key = t.GetComponent<Renderer>().sharedMaterial.name.Replace(" (Instance)", string.Empty);
			if (!EffectColorChange.originalColor.ContainsKey(key))
			{
				EffectColorChange.originalColor.Add(key, t.GetComponent<Renderer>().sharedMaterial.GetColor("_Color"));
			}
			this._affected.Add(t.GetComponent<Renderer>());
		}
		int childCount = t.childCount;
		for (int i = 0; i < childCount; i++)
		{
			this.FindValidTransforms(t.GetChild(i));
		}
	}

	// Token: 0x04003346 RID: 13126
	private static Dictionary<string, Color> originalColor = new Dictionary<string, Color>();

	// Token: 0x04003347 RID: 13127
	private Color _color;

	// Token: 0x04003348 RID: 13128
	private List<Renderer> _affected;

	// Token: 0x04003349 RID: 13129
	private float _totalTime;

	// Token: 0x0400334A RID: 13130
	private float _transitionTime = 0.125f;

	// Token: 0x0400334B RID: 13131
	private float _transitionTimeOut = 0.125f;

	// Token: 0x0400334C RID: 13132
	private Color _blankColor = new Color(1f, 1f, 1f, 1f);
}
