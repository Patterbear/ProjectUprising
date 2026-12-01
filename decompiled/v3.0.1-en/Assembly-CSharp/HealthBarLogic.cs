using System;
using System.Collections;
using UnityEngine;

// Token: 0x020009BE RID: 2494
public class HealthBarLogic : MonoBehaviour
{
	// Token: 0x06004B95 RID: 19349 RVA: 0x00185C18 File Offset: 0x00183E18
	private void Awake()
	{
		if (this.mainUISlider == null || this.previousUISlider == null)
		{
			Debug.LogError("Invalid UISliders provided");
			return;
		}
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
	}

	// Token: 0x06004B96 RID: 19350 RVA: 0x00185C6C File Offset: 0x00183E6C
	private void OnDestroy()
	{
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
	}

	// Token: 0x06004B97 RID: 19351 RVA: 0x00185C84 File Offset: 0x00183E84
	private IEnumerator WaitLocalPlayer()
	{
		GameObject localPlayer;
		while ((localPlayer = PlayerManager.LocalPlayerGameObject()) == null)
		{
			yield return 0;
		}
		this.SetCharacter(localPlayer);
		UIProgressBar uiprogressBar = this.previousUISlider;
		float value = 1f;
		this.mainUISlider.value = value;
		uiprogressBar.value = value;
		this._vitalsComponent.HealthResource.SetLabelText(this._uiLabel);
		yield break;
	}

	// Token: 0x06004B98 RID: 19352 RVA: 0x00185CA0 File Offset: 0x00183EA0
	private void OnEnable()
	{
		if (this.isLocalPlayer && this._vitalsComponent == null)
		{
			base.StartCoroutine("WaitLocalPlayer");
		}
		if (!this.isLocalPlayer)
		{
			this.RegisterEvents(true);
		}
	}

	// Token: 0x06004B99 RID: 19353 RVA: 0x00185CE8 File Offset: 0x00183EE8
	private void OnLevelStart(LevelStartEvent evt)
	{
		this.OnEnable();
	}

	// Token: 0x06004B9A RID: 19354 RVA: 0x00185CF0 File Offset: 0x00183EF0
	private void OnDisable()
	{
		this.RegisterEvents(false);
	}

	// Token: 0x06004B9B RID: 19355 RVA: 0x00185CFC File Offset: 0x00183EFC
	public void SetCharacter(GameObject go)
	{
		if (go == null)
		{
			return;
		}
		if (this._vitalsComponent != null && go == this._vitalsComponent.gameObject && this._eventsRegistered)
		{
			return;
		}
		this.RegisterEvents(false);
		this._vitalsComponent = go.GetComponent<StatsComponent>();
		this.RegisterEvents(true);
		this.OnHitPointsChange(this._vitalsComponent.HealthResource.Value, false);
	}

	// Token: 0x06004B9C RID: 19356 RVA: 0x00185D7C File Offset: 0x00183F7C
	public void OnHitPointsChange(float hitPoints, bool crit)
	{
		this.mainUISlider.value = this._vitalsComponent.HealthResource.Normalized;
		if (hitPoints > 0f)
		{
			this._vitalsComponent.HealthResource.SetLabelText(this._uiLabel);
		}
		else
		{
			this._uiLabel.text = "ID_UI_RIP";
		}
	}

	// Token: 0x06004B9D RID: 19357 RVA: 0x00185DDC File Offset: 0x00183FDC
	private void Update()
	{
		if (this.mainUISlider != null && this.previousUISlider != null && this.mainUISlider.value != this.previousUISlider.value)
		{
			this.previousUISlider.value = ((this.mainUISlider.value != 1f) ? Mathf.Lerp(this.previousUISlider.value, this.mainUISlider.value, Time.deltaTime / 0.3f) : 1f);
		}
	}

	// Token: 0x06004B9E RID: 19358 RVA: 0x00185E78 File Offset: 0x00184078
	private void Flash()
	{
		if (this.barFlash != null)
		{
			this.barFlash.gameObject.SetActive(false);
			this.barFlash.gameObject.SetActive(true);
		}
	}

	// Token: 0x06004B9F RID: 19359 RVA: 0x00185EB8 File Offset: 0x001840B8
	private void RegisterEvents(bool register)
	{
		if (this._vitalsComponent == null)
		{
			this._eventsRegistered = false;
			return;
		}
		if (register && !this._eventsRegistered)
		{
			this._vitalsComponent.onHitPointsChange += this.OnHitPointsChange;
			this._vitalsComponent.onPickupHealthOrb += this.Flash;
		}
		else if (!register && this._eventsRegistered)
		{
			this._vitalsComponent.onHitPointsChange -= this.OnHitPointsChange;
			this._vitalsComponent.onPickupHealthOrb -= this.Flash;
		}
		this._eventsRegistered = register;
	}

	// Token: 0x04005084 RID: 20612
	private const float _previewSliderTime = 0.3f;

	// Token: 0x04005085 RID: 20613
	public UILabel _uiLabel;

	// Token: 0x04005086 RID: 20614
	public Animator barFlash;

	// Token: 0x04005087 RID: 20615
	public UISlider mainUISlider;

	// Token: 0x04005088 RID: 20616
	public UISlider previousUISlider;

	// Token: 0x04005089 RID: 20617
	public bool isLocalPlayer;

	// Token: 0x0400508A RID: 20618
	private StatsComponent _vitalsComponent;

	// Token: 0x0400508B RID: 20619
	private bool _eventsRegistered;
}
