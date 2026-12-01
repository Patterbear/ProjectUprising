using System;
using UnityEngine;

// Token: 0x02000707 RID: 1799
[ExecuteInEditMode]
public class DynamicPointLightInstance : MonoBehaviour
{
	// Token: 0x0600353B RID: 13627 RVA: 0x0012AC20 File Offset: 0x00128E20
	public DynamicPointLightInstance()
	{
		this.Intensity = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
		this.Gradient = new Gradient();
	}

	// Token: 0x0600353C RID: 13628 RVA: 0x0012AC98 File Offset: 0x00128E98
	private void Start()
	{
		if (!Application.isPlaying)
		{
			this.ReloadModel();
			this.OnEnable();
		}
	}

	// Token: 0x0600353D RID: 13629 RVA: 0x0012ACB0 File Offset: 0x00128EB0
	public void ApplyModel()
	{
		if (this._model == null)
		{
			this.ReloadModel();
			if (this._model == null && Application.isPlaying)
			{
				Debug.LogError("[DynamicPointLightInstance] Light Model is null for object " + base.gameObject.name + ", expected model: " + this.dynamicLightModelName);
				return;
			}
		}
		this.ResetModel();
	}

	// Token: 0x0600353E RID: 13630 RVA: 0x0012AD1C File Offset: 0x00128F1C
	private void OnEnable()
	{
		if (this.AutoPlay)
		{
			this.ApplyModel();
			this.IsPlaying = false;
			this.Reset();
			this.Play();
		}
	}

	// Token: 0x0600353F RID: 13631 RVA: 0x0012AD50 File Offset: 0x00128F50
	public void ReloadModel()
	{
		this._model = DynamicPointLightCatalog.Instance.GetModel(this.dynamicLightModelName);
		this.ResetModel();
		this.Reset();
	}

	// Token: 0x06003540 RID: 13632 RVA: 0x0012AD80 File Offset: 0x00128F80
	public void Play()
	{
		if (this.IsPlaying)
		{
			return;
		}
		this.Reset();
		DynamicPointLightManager.Instance.Register(this);
		this.IsPlaying = true;
	}

	// Token: 0x06003541 RID: 13633 RVA: 0x0012ADB4 File Offset: 0x00128FB4
	public void Stop()
	{
		this.Reset();
		this.Lifetime = 0f;
		DynamicPointLightManager.Instance.DeRegister(this);
		this.IsPlaying = false;
	}

	// Token: 0x06003542 RID: 13634 RVA: 0x0012ADDC File Offset: 0x00128FDC
	public void Reset()
	{
		this.Lifetime = 0f;
	}

	// Token: 0x06003543 RID: 13635 RVA: 0x0012ADEC File Offset: 0x00128FEC
	private void OnDisable()
	{
		if (this.IsPlaying)
		{
			this.Stop();
		}
	}

	// Token: 0x06003544 RID: 13636 RVA: 0x0012AE00 File Offset: 0x00129000
	private void OnDestroy()
	{
		if (this.IsPlaying)
		{
			this.Stop();
		}
	}

	// Token: 0x06003545 RID: 13637 RVA: 0x0012AE14 File Offset: 0x00129014
	private void Update()
	{
		if (this.IsPlaying)
		{
			if (!Application.isPlaying && this.DisableWhileEditing)
			{
				this.ResetAll(false);
			}
			else
			{
				this.Sim(Time.deltaTime);
			}
		}
	}

	// Token: 0x06003546 RID: 13638 RVA: 0x0012AE50 File Offset: 0x00129050
	public void Sim(float deltaTime)
	{
		if (!this.IsPlaying)
		{
			return;
		}
		if (!Application.isPlaying && this.DisableWhileEditing)
		{
			this.ResetAll(false);
			return;
		}
		this.Lifetime += deltaTime;
		if (this.IsPlaying && this.OneShot && this.Lifetime > this.CycleTime)
		{
			this.Stop();
		}
	}

	// Token: 0x06003547 RID: 13639 RVA: 0x0012AEC4 File Offset: 0x001290C4
	public void ResetAll(bool play = false)
	{
		this.Stop();
		if (play)
		{
			this.IsPlaying = false;
			this.Play();
		}
	}

	// Token: 0x06003548 RID: 13640 RVA: 0x0012AEE0 File Offset: 0x001290E0
	public void ResetModel()
	{
		if (this._model == null)
		{
			Debug.LogWarning("No Light Model on Dynamic Point Light: " + base.gameObject.name);
			return;
		}
		this.Gradient = this._model.gradient;
		this.CycleTime = this._model.CycleTime;
		this.AutoPlay = this._model.AutoPlay;
		this.OneShot = this._model.OneShot;
		this.Intensity = this._model.intensity;
		this.IntensityFallOffDistance = this._model.IntensityFallOffDistance;
		this.IntensityMultiplier = this._model.intensityMultiplier;
		this.lightPool = this._model.pool;
		this.isLowPriority = this._model.isLowPriority;
	}

	// Token: 0x04003D47 RID: 15687
	public string dynamicLightModelName = string.Empty;

	// Token: 0x04003D48 RID: 15688
	private DynamicPointLightModel _model;

	// Token: 0x04003D49 RID: 15689
	public DynamicPointLightInstance.LightPool lightPool;

	// Token: 0x04003D4A RID: 15690
	public AnimationCurve Intensity;

	// Token: 0x04003D4B RID: 15691
	public float IntensityMultiplier = 1f;

	// Token: 0x04003D4C RID: 15692
	public bool isLowPriority;

	// Token: 0x04003D4D RID: 15693
	public float IntensityFallOffDistance = 1f;

	// Token: 0x04003D4E RID: 15694
	public Gradient Gradient;

	// Token: 0x04003D4F RID: 15695
	public float CycleTime = 1f;

	// Token: 0x04003D50 RID: 15696
	public float Lifetime;

	// Token: 0x04003D51 RID: 15697
	public bool AutoPlay = true;

	// Token: 0x04003D52 RID: 15698
	public bool OneShot = true;

	// Token: 0x04003D53 RID: 15699
	public bool DisableWhileEditing;

	// Token: 0x04003D54 RID: 15700
	[HideInInspector]
	public bool IsPlaying;

	// Token: 0x02000708 RID: 1800
	public enum LightPool
	{
		// Token: 0x04003D56 RID: 15702
		VFX,
		// Token: 0x04003D57 RID: 15703
		Pickup,
		// Token: 0x04003D58 RID: 15704
		Environment
	}
}
