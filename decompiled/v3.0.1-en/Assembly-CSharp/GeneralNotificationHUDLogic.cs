using System;
using UnityEngine;

// Token: 0x02000994 RID: 2452
public class GeneralNotificationHUDLogic : MonoBehaviour
{
	// Token: 0x06004A3E RID: 19006 RVA: 0x0017F050 File Offset: 0x0017D250
	public static GeneralNotificationHUDLogic Instance()
	{
		return GeneralNotificationHUDLogic._instance;
	}

	// Token: 0x06004A3F RID: 19007 RVA: 0x0017F058 File Offset: 0x0017D258
	public static float GetStandardDisplayTime()
	{
		return GeneralNotificationHUDLogic.StandardDisplayTime;
	}

	// Token: 0x06004A40 RID: 19008 RVA: 0x0017F060 File Offset: 0x0017D260
	private void Start()
	{
		GeneralNotificationHUDLogic._instance = this;
		if (this.NotificationLabel)
		{
			this._notificationLabelComponent = this.NotificationLabel.GetComponent<UILabel>();
		}
	}

	// Token: 0x06004A41 RID: 19009 RVA: 0x0017F08C File Offset: 0x0017D28C
	private void OnDestroy()
	{
		GeneralNotificationHUDLogic._instance = null;
	}

	// Token: 0x06004A42 RID: 19010 RVA: 0x0017F094 File Offset: 0x0017D294
	public void Show(string notificationText, float displayTimeSeconds)
	{
		if (this.NotificationSprite && this.NotificationLabel && this._notificationLabelComponent)
		{
			this._displayTimeSeconds = displayTimeSeconds;
			NGUITools.SetActive(this.NotificationSprite, true);
			NGUITools.SetActive(this.NotificationLabel, true);
			this._notificationLabelComponent.text = notificationText;
			this._displayStartTime = Time.time;
		}
	}

	// Token: 0x06004A43 RID: 19011 RVA: 0x0017F108 File Offset: 0x0017D308
	private void Update()
	{
		if (this.IsCurrentlyOnScreen() && this.HasDisplayTimeConcluded())
		{
			NGUITools.SetActive(this.NotificationSprite, false);
			NGUITools.SetActive(this.NotificationLabel, false);
		}
	}

	// Token: 0x06004A44 RID: 19012 RVA: 0x0017F144 File Offset: 0x0017D344
	private bool IsCurrentlyOnScreen()
	{
		return this.NotificationSprite && this.NotificationSprite.activeSelf;
	}

	// Token: 0x06004A45 RID: 19013 RVA: 0x0017F164 File Offset: 0x0017D364
	private bool HasDisplayTimeConcluded()
	{
		return Time.time - this._displayStartTime > this._displayTimeSeconds;
	}

	// Token: 0x04004F5A RID: 20314
	public GameObject NotificationSprite;

	// Token: 0x04004F5B RID: 20315
	public GameObject NotificationLabel;

	// Token: 0x04004F5C RID: 20316
	private UILabel _notificationLabelComponent;

	// Token: 0x04004F5D RID: 20317
	private float _displayStartTime = -1f;

	// Token: 0x04004F5E RID: 20318
	private float _displayTimeSeconds = GeneralNotificationHUDLogic.StandardDisplayTime;

	// Token: 0x04004F5F RID: 20319
	private static GeneralNotificationHUDLogic _instance;

	// Token: 0x04004F60 RID: 20320
	private static float StandardDisplayTime = 4f;
}
