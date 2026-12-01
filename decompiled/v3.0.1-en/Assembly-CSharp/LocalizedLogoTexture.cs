using System;
using EB;
using UnityEngine;

// Token: 0x02000A02 RID: 2562
public class LocalizedLogoTexture : MonoBehaviour
{
	// Token: 0x06004E2D RID: 20013 RVA: 0x00191BEC File Offset: 0x0018FDEC
	private void Awake()
	{
		Texture texture;
		if (string.IsNullOrEmpty(LocalizedLogoTexture._logoPathForLocale))
		{
			LocalizedLogoTexture._logoPathForLocale = string.Format("Logos/{0}/UprisingLogo_{1}_512x256", (!GameEngine.UseHDAssets) ? "UI_SD" : "UI", Localizer.GetSparxLanguageCode(Localizer.GetLocalizationLanguage()));
			texture = Resources.Load<Texture>(LocalizedLogoTexture._logoPathForLocale);
			if (texture == null)
			{
				LocalizedLogoTexture._logoPathForLocale = string.Format("Logos/{0}/UprisingLogo_{1}_512x256", (!GameEngine.UseHDAssets) ? "UI_SD" : "UI", Localizer.GetSparxLanguageCode(Language.English));
				texture = Resources.Load<Texture>(LocalizedLogoTexture._logoPathForLocale);
			}
		}
		else
		{
			texture = Resources.Load<Texture>(LocalizedLogoTexture._logoPathForLocale);
		}
		if (texture != null)
		{
			LocalizedLogoTexture._logoRefCount++;
			this.uiTexture.mainTexture = texture;
		}
	}

	// Token: 0x06004E2E RID: 20014 RVA: 0x00191CC0 File Offset: 0x0018FEC0
	private void OnDestroy()
	{
		if (this.uiTexture.mainTexture != null)
		{
			LocalizedLogoTexture._logoRefCount--;
			if (LocalizedLogoTexture._logoRefCount <= 0)
			{
				LocalizedLogoTexture._logoRefCount = 0;
				Resources.UnloadAsset(this.uiTexture.mainTexture);
			}
			this.uiTexture.mainTexture = null;
		}
	}

	// Token: 0x04005274 RID: 21108
	public UITexture uiTexture;

	// Token: 0x04005275 RID: 21109
	private static int _logoRefCount = 0;

	// Token: 0x04005276 RID: 21110
	private static string _logoPathForLocale = string.Empty;
}
