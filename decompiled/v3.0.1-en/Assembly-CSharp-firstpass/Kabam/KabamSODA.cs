using System;
using Kabam.SimpleJSON;
using Kabam.Soda.PlatformStrategies;
using UnityEngine;

namespace Kabam
{
	// Token: 0x020006C7 RID: 1735
	public class KabamSODA : MonoBehaviour
	{
		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06003010 RID: 12304 RVA: 0x000CBB20 File Offset: 0x000C9D20
		private IStrategy Strategy
		{
			get
			{
				if (this._strategy == null)
				{
					this._strategy = new Android();
				}
				return this._strategy;
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06003011 RID: 12305 RVA: 0x000CBB40 File Offset: 0x000C9D40
		public string Version
		{
			get
			{
				return this.Strategy.Version ?? "Unknown";
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06003012 RID: 12306 RVA: 0x000CBB5C File Offset: 0x000C9D5C
		public static KabamSODA Instance
		{
			get
			{
				if (KabamSODA._instance == null)
				{
					GameObject gameObject = new GameObject("KabamSoda");
					KabamSODA._instance = gameObject.AddComponent<KabamSODA>();
					UnityEngine.Object.DontDestroyOnLoad(gameObject);
				}
				return KabamSODA._instance;
			}
		}

		// Token: 0x06003013 RID: 12307 RVA: 0x000CBB9C File Offset: 0x000C9D9C
		private void Awake()
		{
			Debug.Log("Soda Awake");
			if (KabamSODA._instance == null)
			{
				KabamSODA._instance = this;
			}
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}

		// Token: 0x06003014 RID: 12308 RVA: 0x000CBBCC File Offset: 0x000C9DCC
		public void SODAInit(string clientId, string mobileKey, string wskeUrl, bool increaseLogging = false)
		{
			Debug.Log("Initializing Kabam SODA");
			string unityVersion = Application.unityVersion;
			this.Strategy.Init(base.gameObject.name, clientId, mobileKey, wskeUrl, unityVersion, this.kabamSodaUnityVersion, increaseLogging);
		}

		// Token: 0x06003015 RID: 12309 RVA: 0x000CBC0C File Offset: 0x000C9E0C
		public void SODALogin(string playerId, string playerCertificate, string languageCode, string countryCode)
		{
			Debug.Log(string.Concat(new string[]
			{
				"Logging Player In To Kabam SODA.  Player Id: ",
				playerId,
				", Player Certificate: ",
				playerCertificate,
				", Locale: ",
				languageCode,
				"_",
				countryCode
			}));
			this.Strategy.Login(playerId, playerCertificate, languageCode, countryCode);
		}

		// Token: 0x06003016 RID: 12310 RVA: 0x000CBC6C File Offset: 0x000C9E6C
		public void SODACallbackRouter(string message)
		{
			try
			{
				JSONClass asObject = JSON.Parse(message).AsObject;
				string value = asObject["callback"].Value;
				if (value == null)
				{
					Debug.LogError("Missing SODA Callback Name: " + message);
				}
				else
				{
					try
					{
						switch ((int)Enum.Parse(typeof(CallbackType), value))
						{
						case 0:
						{
							string value2 = asObject["playerId"].Value;
							this.OnCertificateExpired(value2);
							break;
						}
						case 1:
						{
							string value3 = asObject["authToken"].Value;
							this.OnKabamAccountLogin(value3);
							break;
						}
						case 2:
							try
							{
								AccountError error = (AccountError)((int)Enum.Parse(typeof(AccountError), asObject["error"].Value));
								this.OnKabamAccountLoginFailure(error);
							}
							catch (ArgumentException)
							{
								Debug.LogError("Invalid Kabam Account Error Name: " + value);
							}
							catch (OverflowException)
							{
								Debug.LogError("Invalid Kabam Account Numeric ID: " + value);
							}
							break;
						default:
							Debug.LogWarning("SODA Callback Not Supported: " + value);
							break;
						}
					}
					catch (ArgumentException)
					{
						Debug.LogError("Invalid SODA Callback Name: " + value);
					}
					catch (OverflowException)
					{
						Debug.LogError("Invalid SODA Callback Numeric ID: " + value);
					}
				}
			}
			catch (Exception)
			{
				Debug.LogError("Invalid SODA Callback Message: " + message);
			}
		}

		// Token: 0x06003017 RID: 12311 RVA: 0x000CBE70 File Offset: 0x000CA070
		public void ShowKabamAccountUI(KabamAccountView view)
		{
			Debug.Log("KabamSODA.showKabamAccountUI(" + view + ")");
			this.Strategy.ShowKabamAccountUI(view);
		}

		// Token: 0x06003018 RID: 12312 RVA: 0x000CBEA4 File Offset: 0x000CA0A4
		public void SetKabamAccount(string authToken)
		{
			Debug.Log("KabamSODA.SetKabamAccount(" + authToken + ")");
			this.Strategy.SetKabamAccount(authToken);
		}

		// Token: 0x06003019 RID: 12313 RVA: 0x000CBEC8 File Offset: 0x000CA0C8
		public void Logout()
		{
			Debug.Log("KabamSODA.Logout()");
			this.Strategy.Logout();
		}

		// Token: 0x0600301A RID: 12314 RVA: 0x000CBEE0 File Offset: 0x000CA0E0
		public void KabamAccountLogin(KabamAccountView view)
		{
			Debug.Log("KabamSODA.KabamAccountLogin(" + view + ")");
			this.Strategy.KabamAccountLogin(view);
		}

		// Token: 0x0600301B RID: 12315 RVA: 0x000CBF14 File Offset: 0x000CA114
		public void KabamAccountLogin()
		{
			Debug.Log("KabamSODA.KabamAccountLogin()");
			this.Strategy.KabamAccountLogin();
		}

		// Token: 0x04001EAE RID: 7854
		private IStrategy _strategy;

		// Token: 0x04001EAF RID: 7855
		private string kabamSodaUnityVersion = "3.0.0";

		// Token: 0x04001EB0 RID: 7856
		public KabamSODA.OnCertificateExpiredCallback OnCertificateExpired = delegate(string A_0)
		{
		};

		// Token: 0x04001EB1 RID: 7857
		public KabamSODA.OnKabamAccountLoginFailureCallback OnKabamAccountLoginFailure = delegate(AccountError A_0)
		{
		};

		// Token: 0x04001EB2 RID: 7858
		public KabamSODA.OnKabamAccountLoginCallback OnKabamAccountLogin = delegate(string A_0)
		{
		};

		// Token: 0x04001EB3 RID: 7859
		private static KabamSODA _instance;

		// Token: 0x02000933 RID: 2355
		// (Invoke) Token: 0x06003C9D RID: 15517
		public delegate void OnCertificateExpiredCallback(string playerId);

		// Token: 0x02000934 RID: 2356
		// (Invoke) Token: 0x06003CA1 RID: 15521
		public delegate void OnKabamAccountLoginFailureCallback(AccountError error);

		// Token: 0x02000935 RID: 2357
		// (Invoke) Token: 0x06003CA5 RID: 15525
		public delegate void OnKabamAccountLoginCallback(string authToken);
	}
}
