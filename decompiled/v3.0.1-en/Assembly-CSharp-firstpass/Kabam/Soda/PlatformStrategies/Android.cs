using System;
using UnityEngine;

namespace Kabam.Soda.PlatformStrategies
{
	// Token: 0x020006CF RID: 1743
	public class Android : IStrategy
	{
		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x06003097 RID: 12439 RVA: 0x000CD6E8 File Offset: 0x000CB8E8
		private AndroidJavaObject PlayerActivity
		{
			get
			{
				if (Android._playerActivity == null)
				{
					using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
					{
						Android._playerActivity = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
					}
				}
				return Android._playerActivity;
			}
		}

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x06003098 RID: 12440 RVA: 0x000CD754 File Offset: 0x000CB954
		private AndroidJavaClass ApiClass
		{
			get
			{
				if (Android._apiClass == null)
				{
					Android._apiClass = new AndroidJavaClass("com.kabam.soda.unity.UnityKabamSession");
				}
				return Android._apiClass;
			}
		}

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06003099 RID: 12441 RVA: 0x000CD788 File Offset: 0x000CB988
		public string Version
		{
			get
			{
				if (this.version == null)
				{
					this.version = "Android " + this.ApiClass.CallStatic<string>("getVersion", new object[0]);
				}
				return this.version;
			}
		}

		// Token: 0x0600309A RID: 12442 RVA: 0x000CD7C4 File Offset: 0x000CB9C4
		public void Init(string gameObjectName, string clientId, string mobileKey, string wskeUrl, string unityVersion, string kabamSodaUnityVersion = "", bool increaseLogging = false)
		{
			this.ApiClass.CallStatic("config", new object[]
			{
				clientId,
				mobileKey,
				wskeUrl,
				unityVersion,
				kabamSodaUnityVersion,
				increaseLogging
			});
			this.ApiClass.CallStatic("init", new object[2]);
			this.ApiClass.CallStatic("setReceiverObjectName", new object[]
			{
				gameObjectName
			});
		}

		// Token: 0x0600309B RID: 12443 RVA: 0x000CD838 File Offset: 0x000CBA38
		public void Login(string playerId, string playerCertificate, string languageCode, string countryCode)
		{
			if (string.IsNullOrEmpty(languageCode) || string.IsNullOrEmpty(countryCode))
			{
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("java.util.Locale"))
				{
					using (AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getDefault", new object[0]))
					{
						languageCode = androidJavaObject.Call<string>("getLanguage", new object[0]);
						countryCode = androidJavaObject.Call<string>("getCountry", new object[0]);
						Debug.Log("Got locale from Android: " + languageCode + "_" + countryCode);
					}
				}
			}
			if (this.ApiClass != null)
			{
				using (AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("java.util.Locale", new object[]
				{
					languageCode,
					countryCode
				}))
				{
					this.ApiClass.CallStatic("login", new object[]
					{
						playerId,
						playerCertificate,
						androidJavaObject2
					});
				}
			}
		}

		// Token: 0x0600309C RID: 12444 RVA: 0x000CD980 File Offset: 0x000CBB80
		public void ShowKabamAccountUI(KabamAccountView view)
		{
			Debug.Log("PlatformStrategies.Android.ShowKabamAccountUI(" + view + ")");
			if (view == KabamAccountView.KABAM_ACCOUNT_LOGIN)
			{
				this.ApiClass.CallStatic("showKabamAccountUI", new object[]
				{
					KabamAccountView.KABAM_ACCOUNT_LOGIN.ToString()
				});
			}
			else
			{
				this.ApiClass.CallStatic("showKabamAccountUI", new object[]
				{
					KabamAccountView.KABAM_ACCOUNT_REGISTER.ToString()
				});
			}
		}

		// Token: 0x0600309D RID: 12445 RVA: 0x000CD9FC File Offset: 0x000CBBFC
		public void SetKabamAccount(string authToken)
		{
			Debug.Log("PlatformStrategies.Android.SetKabamAccount(" + authToken + ")");
			this.ApiClass.CallStatic("setKabamAccount", new object[]
			{
				authToken
			});
		}

		// Token: 0x0600309E RID: 12446 RVA: 0x000CDA38 File Offset: 0x000CBC38
		public void Logout()
		{
			Debug.Log("PlatformStrategies.Android.Logout()");
			this.ApiClass.CallStatic("logout", new object[0]);
		}

		// Token: 0x0600309F RID: 12447 RVA: 0x000CDA68 File Offset: 0x000CBC68
		public void KabamAccountLogin(KabamAccountView view)
		{
			Debug.Log("PlatformStrategies.Android.KabamAccountLogin(" + view + ")");
			if (view == KabamAccountView.KABAM_ACCOUNT_LOGIN)
			{
				this.ApiClass.CallStatic("kabamAccountLogin", new object[]
				{
					KabamAccountView.KABAM_ACCOUNT_LOGIN.ToString()
				});
			}
			else
			{
				this.ApiClass.CallStatic("kabamAccountLogin", new object[]
				{
					KabamAccountView.KABAM_ACCOUNT_REGISTER.ToString()
				});
			}
		}

		// Token: 0x060030A0 RID: 12448 RVA: 0x000CDAE4 File Offset: 0x000CBCE4
		public void KabamAccountLogin()
		{
			Debug.Log("PlatformStrategies.Android.KabamAccountLogin()");
			this.ApiClass.CallStatic("kabamAccountLogin", new object[0]);
		}

		// Token: 0x04001EC5 RID: 7877
		private static volatile AndroidJavaObject _playerActivity;

		// Token: 0x04001EC6 RID: 7878
		private static volatile AndroidJavaClass _apiClass;

		// Token: 0x04001EC7 RID: 7879
		private string version;
	}
}
