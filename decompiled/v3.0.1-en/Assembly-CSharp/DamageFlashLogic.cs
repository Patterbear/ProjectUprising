using System;
using UnityEngine;

// Token: 0x02000968 RID: 2408
public class DamageFlashLogic : MonoBehaviour
{
	// Token: 0x0600487F RID: 18559 RVA: 0x0017577C File Offset: 0x0017397C
	private void Init()
	{
		PlayerController playerController = PlayerManager.LocalPlayerController();
		if (playerController != null)
		{
			this._statsComponent = playerController.Stats;
			if (this._statsComponent)
			{
				this._statsComponent.onHitPointsChange += this.OnHitPointsChange;
				this._lastHitPoints = this._statsComponent.HealthResource.Value;
			}
		}
	}

	// Token: 0x06004880 RID: 18560 RVA: 0x001757E4 File Offset: 0x001739E4
	private void Start()
	{
		this._minIntensity = 0f;
		this._intensity = 0f;
		this._flashing = 0;
		this._uiTextures = base.gameObject.GetComponentsInChildren<UITexture>();
		for (int i = 0; i < this._uiTextures.Length; i++)
		{
			this._uiTextures[i].alpha = this._minIntensity;
		}
	}

	// Token: 0x06004881 RID: 18561 RVA: 0x0017584C File Offset: 0x00173A4C
	private void OnEnable()
	{
		if (this._statsComponent != null)
		{
			this._statsComponent.onHitPointsChange += this.OnHitPointsChange;
			this.Start();
		}
	}

	// Token: 0x06004882 RID: 18562 RVA: 0x00175888 File Offset: 0x00173A88
	private void OnDisable()
	{
		if (this._statsComponent != null)
		{
			this._statsComponent.onHitPointsChange -= this.OnHitPointsChange;
		}
	}

	// Token: 0x06004883 RID: 18563 RVA: 0x001758C0 File Offset: 0x00173AC0
	private void Update()
	{
		if (!this._statsComponent)
		{
			this.Init();
		}
		float num = this._minIntensity;
		if (this._flashing != 0)
		{
			this._progress += Time.deltaTime * (float)this._flashing;
			if (this._progress >= this.flashDuration)
			{
				this._progress = this.flashDuration;
				this._flashing = -1;
			}
			if (this._progress < 0f)
			{
				this._progress = 0f;
				this._flashing = 0;
				this._intensity = 0f;
			}
			num += this._progress / this.flashDuration * this._intensity;
			num = Mathf.Min(num, 1f);
		}
		for (int i = 0; i < this._uiTextures.Length; i++)
		{
			if (this._uiTextures[i])
			{
				this._uiTextures[i].alpha = num;
			}
		}
	}

	// Token: 0x06004884 RID: 18564 RVA: 0x001759C4 File Offset: 0x00173BC4
	public void OnHitPointsChange(float hitPoints, bool crit)
	{
		this._minIntensity = (1f - hitPoints / this._statsComponent.HealthResource.MaxValue.Value) * 0.5f;
		float num;
		if (crit)
		{
			num = 1f;
			this._lastHitPoints = hitPoints;
		}
		else
		{
			float num2 = hitPoints - this._lastHitPoints;
			this._lastHitPoints = hitPoints;
			if (num2 >= 0f)
			{
				return;
			}
			num = num2 / this._statsComponent.HealthResource.MaxValue.Value * 6f + this.baseIntensity;
			num = Mathf.Min(num, 1f);
		}
		this._flashing = 1;
		this._intensity = Mathf.Max(this._intensity, num);
	}

	// Token: 0x04004DC5 RID: 19909
	public float flashDuration = 0.15f;

	// Token: 0x04004DC6 RID: 19910
	public float baseIntensity = 0.4f;

	// Token: 0x04004DC7 RID: 19911
	private StatsComponent _statsComponent;

	// Token: 0x04004DC8 RID: 19912
	private UITexture[] _uiTextures;

	// Token: 0x04004DC9 RID: 19913
	private int _flashing;

	// Token: 0x04004DCA RID: 19914
	private float _progress;

	// Token: 0x04004DCB RID: 19915
	private float _intensity;

	// Token: 0x04004DCC RID: 19916
	private float _minIntensity;

	// Token: 0x04004DCD RID: 19917
	private float _lastHitPoints;
}
