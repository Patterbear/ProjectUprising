using System;
using UnityEngine;

// Token: 0x020009BD RID: 2493
public class HealthBar : MonoBehaviour
{
	// Token: 0x06004B8E RID: 19342 RVA: 0x001859E0 File Offset: 0x00183BE0
	private void Awake()
	{
		this._originalParent = base.transform.parent.gameObject;
		this._statsComponent = this._originalParent.GetComponent<StatsComponent>();
		this._statsComponent.onDeath += this.OnDeath;
		this._uiSlider = this.ui.GetComponent<UISlider>();
		this.CheckHealthBarValidity();
	}

	// Token: 0x06004B8F RID: 19343 RVA: 0x00185A44 File Offset: 0x00183C44
	private void Update()
	{
		if (this._statsComponent == null && this.ui != null)
		{
			this.ui.SetActive(false);
			this.DeattachFromUI();
			return;
		}
		if (this._uiSlider != null && this._statsComponent != null && this._statsComponent.HealthResource != null)
		{
			this._uiSlider.value = this._statsComponent.HealthResource.Normalized;
			this.CheckHealthBarValidity();
		}
	}

	// Token: 0x06004B90 RID: 19344 RVA: 0x00185ADC File Offset: 0x00183CDC
	private void CheckHealthBarValidity()
	{
		if ((this._uiSlider.value >= 1f && !this._statsComponent.ShowLocalHealthBar) || this._uiSlider.value <= 0f)
		{
			if (this.ui.activeSelf)
			{
				this.ui.SetActive(false);
				this.DeattachFromUI();
			}
		}
		else if (!this.ui.activeSelf)
		{
			this.ui.SetActive(true);
			this.AttachToUI();
		}
	}

	// Token: 0x06004B91 RID: 19345 RVA: 0x00185B6C File Offset: 0x00183D6C
	private void OnDeath(GameObject gameObject, GameObject killer, bool isForcedKill)
	{
		if (this.ui.activeSelf)
		{
			this.ui.SetActive(false);
			this.DeattachFromUI();
		}
	}

	// Token: 0x06004B92 RID: 19346 RVA: 0x00185B9C File Offset: 0x00183D9C
	private void AttachToUI()
	{
		Transform transform = this.ui.transform;
		transform.parent = HUDContainer.instance.transform;
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.localScale = Vector3.one * 10f;
	}

	// Token: 0x06004B93 RID: 19347 RVA: 0x00185BF0 File Offset: 0x00183DF0
	private void DeattachFromUI()
	{
		this.ui.transform.parent = this._originalParent.transform;
	}

	// Token: 0x04005080 RID: 20608
	public GameObject ui;

	// Token: 0x04005081 RID: 20609
	private GameObject _originalParent;

	// Token: 0x04005082 RID: 20610
	private StatsComponent _statsComponent;

	// Token: 0x04005083 RID: 20611
	private UISlider _uiSlider;
}
