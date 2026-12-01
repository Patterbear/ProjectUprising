using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000679 RID: 1657
	public class EBRenderSettingsManager
	{
		// Token: 0x06002DE3 RID: 11747 RVA: 0x000C1FE4 File Offset: 0x000C01E4
		public EBRenderSettingsManager()
		{
			this.sceneRenderSettings = new Dictionary<EBWorldPainterData.eRENDER_SETTING, EBRenderSettingsBase>();
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06002DE5 RID: 11749 RVA: 0x000C1FFC File Offset: 0x000C01FC
		public static EBRenderSettingsManager Instance
		{
			get
			{
				if (EBRenderSettingsManager._Instance == null)
				{
					EBRenderSettingsManager._Instance = new EBRenderSettingsManager();
				}
				return EBRenderSettingsManager._Instance;
			}
		}

		// Token: 0x06002DE6 RID: 11750 RVA: 0x000C2018 File Offset: 0x000C0218
		public void CameraDidCut()
		{
			this._cameraDidCutCount = 2;
			if (this._currentRenderSettings != null)
			{
				this._currentRenderSettings.ApplyAtSceneLoad();
			}
		}

		// Token: 0x06002DE7 RID: 11751 RVA: 0x000C2040 File Offset: 0x000C0240
		public EBRenderSettingsBase GetCurrentRenderSettings()
		{
			return this._currentRenderSettings;
		}

		// Token: 0x06002DE8 RID: 11752 RVA: 0x000C2048 File Offset: 0x000C0248
		public void Register(EBRenderSettingsBase renderSettings)
		{
			if (this.sceneRenderSettings.Count > 0)
			{
				renderSettings.enabled = false;
			}
			else
			{
				this._currentRenderSettings = renderSettings;
				renderSettings.enabled = true;
				renderSettings.ApplyAtSceneLoad();
			}
			this.sceneRenderSettings[renderSettings.RenderSetting] = renderSettings;
		}

		// Token: 0x06002DE9 RID: 11753 RVA: 0x000C2098 File Offset: 0x000C0298
		public void SetActiveRenderSettings(EBWorldPainterData.eRENDER_SETTING activeID)
		{
			if (!this.sceneRenderSettings.ContainsKey(activeID) || this.sceneRenderSettings[activeID] == null)
			{
				return;
			}
			if (this.sceneRenderSettings[activeID].enabled)
			{
				return;
			}
			foreach (KeyValuePair<EBWorldPainterData.eRENDER_SETTING, EBRenderSettingsBase> keyValuePair in this.sceneRenderSettings)
			{
				if (keyValuePair.Value.enabled)
				{
					keyValuePair.Value.enabled = false;
				}
			}
			this.sceneRenderSettings[activeID].enabled = true;
			this._blendTime = 0f;
			this._lastRenderSettings = this._currentRenderSettings;
			this._currentRenderSettings = this.sceneRenderSettings[activeID];
			if (this._cameraDidCutCount > 0 || this._lastRenderSettings == null || this._currentRenderSettings.BlendInTime <= 0f)
			{
				this._lastRenderSettings = null;
				this._currentRenderSettings.ApplyAtSceneLoad();
			}
		}

		// Token: 0x06002DEA RID: 11754 RVA: 0x000C21D4 File Offset: 0x000C03D4
		public void Update()
		{
			this._cameraDidCutCount = Mathf.Max(this._cameraDidCutCount - 1, 0);
			if (this._lastRenderSettings == null || this._currentRenderSettings == null || this._currentRenderSettings.BlendInTime <= 0f || this._blendTime > this._currentRenderSettings.BlendInTime)
			{
				if (this._currentRenderSettings != null)
				{
					if (this._lastRenderSettings != null)
					{
						this._lastRenderSettings = null;
						this._currentRenderSettings.ApplyAtSceneLoad();
					}
					this._currentRenderSettings.ApplyEveryFrame();
				}
				return;
			}
			this._blendTime += Time.deltaTime;
			float destFactor = Mathf.Clamp01(this._blendTime / this._currentRenderSettings.BlendInTime);
			this._lastRenderSettings.ApplyBlend(this._currentRenderSettings, destFactor);
		}

		// Token: 0x06002DEB RID: 11755 RVA: 0x000C22C0 File Offset: 0x000C04C0
		public void CurrentSceneDidLoad()
		{
			foreach (KeyValuePair<EBWorldPainterData.eRENDER_SETTING, EBRenderSettingsBase> keyValuePair in this.sceneRenderSettings)
			{
				keyValuePair.Value.DidLoad();
			}
		}

		// Token: 0x06002DEC RID: 11756 RVA: 0x000C232C File Offset: 0x000C052C
		public void CurrentSceneWillUnload()
		{
			foreach (KeyValuePair<EBWorldPainterData.eRENDER_SETTING, EBRenderSettingsBase> keyValuePair in this.sceneRenderSettings)
			{
				keyValuePair.Value.WillUnload();
			}
			this.sceneRenderSettings.Clear();
			this._lastRenderSettings = null;
			this._currentRenderSettings = null;
			this._blendTime = 0f;
		}

		// Token: 0x04001D6E RID: 7534
		private static EBRenderSettingsManager _Instance;

		// Token: 0x04001D6F RID: 7535
		private Dictionary<EBWorldPainterData.eRENDER_SETTING, EBRenderSettingsBase> sceneRenderSettings;

		// Token: 0x04001D70 RID: 7536
		private EBRenderSettingsBase _lastRenderSettings;

		// Token: 0x04001D71 RID: 7537
		private EBRenderSettingsBase _currentRenderSettings;

		// Token: 0x04001D72 RID: 7538
		private float _blendTime;

		// Token: 0x04001D73 RID: 7539
		private int _cameraDidCutCount;
	}
}
