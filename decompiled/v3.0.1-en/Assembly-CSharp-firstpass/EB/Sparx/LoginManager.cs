using System;
using System.Collections;
using System.Collections.Generic;
using ChartboostSDK;
using com.adjust.sdk;
using MATSDK;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000556 RID: 1366
	public class LoginManager : SubSystem
	{
		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06002445 RID: 9285 RVA: 0x00095B90 File Offset: 0x00093D90
		public User LocalUser
		{
			get
			{
				return this._user;
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06002446 RID: 9286 RVA: 0x00095B98 File Offset: 0x00093D98
		public Id LocalUserId
		{
			get
			{
				if (this.LocalUser != null)
				{
					return this.LocalUser.Id;
				}
				return Id.Null;
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06002447 RID: 9287 RVA: 0x00095BB8 File Offset: 0x00093DB8
		// (set) Token: 0x06002448 RID: 9288 RVA: 0x00095BC0 File Offset: 0x00093DC0
		public LoginState LoginState { get; private set; }

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06002449 RID: 9289 RVA: 0x00095BCC File Offset: 0x00093DCC
		public Hashtable LoginData
		{
			get
			{
				return this._loginData;
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x0600244A RID: 9290 RVA: 0x00095BD4 File Offset: 0x00093DD4
		public Authenticator[] Authenticators
		{
			get
			{
				return this._authenticators.ToArray();
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x0600244B RID: 9291 RVA: 0x00095BE4 File Offset: 0x00093DE4
		public string AuthenticatorName
		{
			get
			{
				return this._lastAuthenticator;
			}
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x0600244C RID: 9292 RVA: 0x00095BEC File Offset: 0x00093DEC
		public AuthData AuthData
		{
			get
			{
				return this._authData;
			}
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x0600244D RID: 9293 RVA: 0x00095BF4 File Offset: 0x00093DF4
		public string ServerTag
		{
			get
			{
				return this._serverTag;
			}
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x0600244E RID: 9294 RVA: 0x00095BFC File Offset: 0x00093DFC
		public bool AssignUnique
		{
			get
			{
				return this._assignUnique;
			}
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x0600244F RID: 9295 RVA: 0x00095C04 File Offset: 0x00093E04
		public string SeperatorToken
		{
			get
			{
				return this._seperatorToken;
			}
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06002450 RID: 9296 RVA: 0x00095C0C File Offset: 0x00093E0C
		public object AdjustEvent
		{
			get
			{
				return this._adjustEvent;
			}
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06002451 RID: 9297 RVA: 0x00095C14 File Offset: 0x00093E14
		public bool MATEnabled
		{
			get
			{
				return this._matEnabled;
			}
		}

		// Token: 0x06002452 RID: 9298 RVA: 0x00095C1C File Offset: 0x00093E1C
		public string GetShortName(string name)
		{
			if (!this.AssignUnique || !(this.SeperatorToken != string.Empty))
			{
				return name;
			}
			string[] array = name.Split(new char[]
			{
				this.SeperatorToken.ToCharArray()[0]
			});
			if (array.Length == 1)
			{
				return name;
			}
			string text = string.Empty;
			for (int i = 0; i < array.Length - 1; i++)
			{
				text += array[i];
				if (array.Length > 1 && i < array.Length - 2)
				{
					text += this.SeperatorToken;
				}
			}
			return text;
		}

		// Token: 0x06002453 RID: 9299 RVA: 0x00095CBC File Offset: 0x00093EBC
		public string GetNamePostfix(string name, bool includeSeperator = true)
		{
			if (this.AssignUnique && this.SeperatorToken != string.Empty)
			{
				string[] array = name.Split(new char[]
				{
					this.SeperatorToken.ToCharArray()[0]
				});
				if (array.Length > 0)
				{
					if (includeSeperator)
					{
						return this.SeperatorToken + array[array.Length - 1];
					}
					return array[array.Length - 1];
				}
			}
			return string.Empty;
		}

		// Token: 0x06002454 RID: 9300 RVA: 0x00095D38 File Offset: 0x00093F38
		public override void Initialize(Config config)
		{
			this._config = config.LoginConfig;
			this.LoginState = LoginState.Disconnected;
			if (this._config.Listener == null)
			{
				throw new ApplicationException("Missing Login Listener");
			}
			this._api = new LoginAPI(base.Hub.ApiEndPoint);
			this._loginData = new Hashtable();
		}

		// Token: 0x06002455 RID: 9301 RVA: 0x00095D94 File Offset: 0x00093F94
		public Authenticator GetAuthenticator(string name)
		{
			foreach (Authenticator authenticator in this._authenticators)
			{
				if (authenticator.Name == name)
				{
					return authenticator;
				}
			}
			return null;
		}

		// Token: 0x06002456 RID: 9302 RVA: 0x00095E10 File Offset: 0x00094010
		public void Enumerate()
		{
			this.Init(delegate
			{
				Coroutines.Run(this._Authorize(true, delegate(string err, object authData)
				{
					if (!string.IsNullOrEmpty(err))
					{
						this._LoginFailed(err);
						return;
					}
					this._api.Enumerate(authData, delegate(string enumErr, ArrayList list)
					{
						if (!string.IsNullOrEmpty(enumErr))
						{
							this._LoginFailed(enumErr);
							return;
						}
						List<Account> list2 = new List<Account>();
						if (list != null)
						{
							foreach (object obj in list)
							{
								Account item = new Account(obj);
								list2.Add(item);
							}
						}
						this._config.Listener.OnEnumerate(list2.ToArray());
					});
				}));
			});
		}

		// Token: 0x06002457 RID: 9303 RVA: 0x00095E24 File Offset: 0x00094024
		public void GetLinkedAccounts(Action<string, AuthData[]> callback)
		{
			if (this.LoginState != LoginState.LoggedIn)
			{
				callback("ID_SPARX_ERROR_NO_LOGGED_IN", null);
				return;
			}
			this._api.GetLinkedAccounts(delegate(string err, ArrayList result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					Debug.Log("GetLinkedAccounts: Error: " + err, new object[0]);
					callback(err, null);
					return;
				}
				List<AuthData> list = new List<AuthData>();
				if (result != null)
				{
					foreach (object obj in result)
					{
						string name = Dot.String("authenticator", obj, null);
						Authenticator authenticator = this.GetAuthenticator(name);
						if (authenticator != null)
						{
							AuthData authData = authenticator.GetAuthData(Dot.Object("auth_data", obj, null));
							list.Add(authData);
						}
					}
				}
				callback(null, list.ToArray());
			});
		}

		// Token: 0x06002458 RID: 9304 RVA: 0x00095E7C File Offset: 0x0009407C
		public void Unlink(AuthData data, Action<string> callback)
		{
			if (this.LoginState != LoginState.LoggedIn)
			{
				callback("ID_SPARX_ERROR_NO_LOGGED_IN");
				return;
			}
			this._api.Unlink(data.Authenticator.Name, data.Id, delegate(string err)
			{
				callback(err);
			});
		}

		// Token: 0x06002459 RID: 9305 RVA: 0x00095EDC File Offset: 0x000940DC
		public void CheckName(string name, Action<string> callback)
		{
			if (this._user == null)
			{
				Debug.LogError("Must be logged in before setting name!", new object[0]);
				callback("ID_SPARX_ERROR_UNKNOWN");
				return;
			}
			this._api.CheckName(name, callback);
		}

		// Token: 0x0600245A RID: 9306 RVA: 0x00095F20 File Offset: 0x00094120
		public void SetName(string name, bool assignUnique, Action<string, string> callback)
		{
			if (this._user == null)
			{
				Debug.LogError("Must be logged in before setting name!", new object[0]);
				callback(Localizer.GetString("ID_SPARX_ERROR_UNKNOWN"), "ID_SPARX_ERROR_UNKNOWN");
				return;
			}
			this._api.SetName(name, assignUnique, delegate(string localizedError, string err, object result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					callback(localizedError, err);
					return;
				}
				Hashtable hashtable = Dot.Object("user", result, null);
				if (hashtable == null)
				{
					Debug.LogError("Missing user object on set name!!!", new object[0]);
					callback(Localizer.GetString("ID_SPARX_ERROR_UNKNOWN"), "ID_SPARX_ERROR_UNKNOWN");
					return;
				}
				if (this._user == null)
				{
					Debug.LogError("User logged out while trying to set name!", new object[0]);
					callback(Localizer.GetString("ID_SPARX_ERROR_UNKNOWN"), "ID_SPARX_ERROR_UNKNOWN");
					return;
				}
				this._user.Update(hashtable);
				callback(null, null);
			});
		}

		// Token: 0x0600245B RID: 9307 RVA: 0x00095F90 File Offset: 0x00094190
		public void ChangeName(string name, bool assignUnique, Action<string, string, object> callback)
		{
			if (this._user == null)
			{
				Debug.LogError("Must be logged in before setting name!", new object[0]);
				callback(Localizer.GetString("ID_SPARX_ERROR_UNKNOWN"), "ID_SPARX_ERROR_UNKNOWN", null);
				return;
			}
			this._api.ChangeName(name, assignUnique, delegate(string localizedError, string err, object result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					callback(localizedError, err, result);
					return;
				}
				Hashtable hashtable = Dot.Object("user", result, null);
				if (hashtable == null)
				{
					Debug.LogError("Missing user object on set name!!!", new object[0]);
					callback(Localizer.GetString("ID_SPARX_ERROR_UNKNOWN"), "ID_SPARX_ERROR_UNKNOWN", result);
					return;
				}
				if (this._user == null)
				{
					Debug.LogError("User logged out while trying to set name!", new object[0]);
					callback(Localizer.GetString("ID_SPARX_ERROR_UNKNOWN"), "ID_SPARX_ERROR_UNKNOWN", result);
					return;
				}
				this._user.Update(hashtable);
				callback(null, null, result);
			});
		}

		// Token: 0x0600245C RID: 9308 RVA: 0x00096004 File Offset: 0x00094204
		public void GetNameChangeCost(Action<string, int, int, object> callback)
		{
			if (this._user == null)
			{
				Debug.LogError("Must be logged in before requesting name change cost", new object[0]);
				callback("ID_SPARX_ERROR_UNKNOWN", 0, 0, null);
				return;
			}
			this._api.GetNameChangeCost(delegate(string err, object result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					callback(err, 0, 0, result);
					return;
				}
				int obj = Dot.Integer("nameChangeTimes", result, 0);
				int obj2 = Dot.Integer("cost", result, 0);
				callback(null, obj, obj2, result);
			});
		}

		// Token: 0x0600245D RID: 9309 RVA: 0x00096064 File Offset: 0x00094264
		public void Login(Authenticator authenticator)
		{
			if (authenticator == null)
			{
				this._LoginFailed("ID_SPARX_ERROR_UNKNOWN");
				return;
			}
			this.Login(authenticator.Name);
		}

		// Token: 0x0600245E RID: 9310 RVA: 0x00096084 File Offset: 0x00094284
		public void Login(string authenticatorName)
		{
			this.Init(delegate
			{
				Authenticator authenticator = this.GetAuthenticator(authenticatorName);
				if (authenticator == null)
				{
					this._LoginFailed("ID_SPARX_ERROR_UNKNOWN");
					return;
				}
				if (this.LoginState == LoginState.Authenticating)
				{
					Debug.LogError("Error: Login called twice! skipping second call", new object[0]);
					return;
				}
				this.SetState(LoginState.Authenticating);
				authenticator.Authenticate(false, this._WrapAuthCallback(delegate(string err, object data)
				{
					if (!string.IsNullOrEmpty(err))
					{
						this._LoginFailed(err);
						return;
					}
					if (data == null)
					{
						this._LoginFailed(null);
						return;
					}
					this.SetState(LoginState.LoggingIn);
					this._Login(authenticator, data);
				}));
			});
		}

		// Token: 0x0600245F RID: 9311 RVA: 0x000960B8 File Offset: 0x000942B8
		public void Link(string authenticatorName)
		{
			if (this.LoginState == LoginState.LoggedIn)
			{
				Authenticator authenticator = this.GetAuthenticator(authenticatorName);
				if (authenticator == null)
				{
					this._LinkFailed(authenticatorName, "ID_SPARX_ERROR_UNKNOWN");
					return;
				}
				authenticator.Authenticate(false, this._WrapAuthCallback(delegate(string err, object data)
				{
					if (!string.IsNullOrEmpty(err))
					{
						this._LinkFailed(authenticatorName, err);
						return;
					}
					if (data == null)
					{
						this._LinkFailed(authenticatorName, null);
						return;
					}
					this._Link(authenticator, data);
				}));
			}
			else
			{
				this._LinkFailed(authenticatorName, "ID_SPARX_ERROR_LINK_NOT_SIGNED_IN");
			}
		}

		// Token: 0x06002460 RID: 9312 RVA: 0x0009615C File Offset: 0x0009435C
		public void Login()
		{
			base.Hub.ApiEndPoint.Clear();
			if (!string.IsNullOrEmpty(this._lastAuthenticator))
			{
				Authenticator authenticator = this.GetAuthenticator(this._lastAuthenticator);
				if (authenticator.IsLoggedIn)
				{
					this.Login(authenticator);
				}
				else
				{
					this.Enumerate();
				}
			}
			else
			{
				this.Enumerate();
			}
		}

		// Token: 0x06002461 RID: 9313 RVA: 0x000961C0 File Offset: 0x000943C0
		public void GetSupportUrl(Action<string, string> cb)
		{
			this._api.GetSupportUrl(delegate(string err, object result)
			{
				cb(err, Dot.String("url", result, string.Empty));
			});
		}

		// Token: 0x06002462 RID: 9314 RVA: 0x000961F4 File Offset: 0x000943F4
		private void Init(Action callback)
		{
			if (this._initialized)
			{
				this.SetStateIf(LoginState.Initialized);
				callback();
				return;
			}
			this.SetStateIf(LoginState.Initializing);
			this._api.Init(delegate(string err, object data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					this._LoginFailed(err);
					return;
				}
				Coroutines.Run(this._PostInit(data, callback));
			});
		}

		// Token: 0x06002463 RID: 9315 RVA: 0x00096254 File Offset: 0x00094454
		private void _Login(Authenticator auth, object credentials)
		{
			this._PreLogin(delegate(Hashtable secData, Hashtable preloginData)
			{
				Hashtable hashtable = Protect.BuildLoginData(preloginData);
				if (hashtable != null)
				{
					secData["protect"] = hashtable;
				}
				ArrayList arrayList = this.Hub.DeepLinkingManager.ConsumePendingReferrers();
				if (arrayList != null && arrayList.Count > 0)
				{
					secData["referrers"] = arrayList;
				}
				this._api.Login(auth.Name, credentials, secData, delegate(string err, object obj)
				{
					if (string.IsNullOrEmpty(err))
					{
						this._lastAuthenticator = auth.Name;
						Hashtable data = Dot.Object("user", obj, null);
						this._user = this.Hub.UserManager.GetUser(data);
						this._authData = auth.GetAuthData(Dot.Object("auth_data", obj, null));
						this._serverTag = Dot.String("server_tag", obj, string.Empty);
						BugReport.AddData("uid", this._user.Id.ToString());
						bool flag = Dot.Bool("install", obj, false);
						if (flag)
						{
							Nanigans.Install(this._user.Id.ToString());
						}
						else
						{
							Nanigans.Visit(this._user.Id.ToString());
						}
						this.StartCoroutine(this.HandlePreLoginData(obj as Hashtable));
						return;
					}
					bool flag2 = Dot.Bool("support", obj, false);
					string text = Dot.String("url", obj, null);
					if (!string.IsNullOrEmpty(text))
					{
						if (flag2)
						{
							this._LoginSupportUrl(err, text);
						}
						else
						{
							this._UpdateRequired(text);
						}
						return;
					}
					this._LoginFailed(err);
				});
			});
		}

		// Token: 0x06002464 RID: 9316 RVA: 0x00096290 File Offset: 0x00094490
		private IEnumerator HandlePreLoginData(Hashtable data)
		{
			Hashtable preLoginData = Dot.Object("prelogin_data", data, null);
			foreach (Manager manager in Hub.Instance.Managers)
			{
				manager.PreLoginData(preLoginData);
				while (!manager.IsPreLoginDataComplete())
				{
					yield return null;
				}
			}
			this._PostLogin();
			yield break;
		}

		// Token: 0x06002465 RID: 9317 RVA: 0x000962BC File Offset: 0x000944BC
		private void _Link(Authenticator auth, object authData)
		{
			this._api.Link(auth.Name, authData, delegate(string err, object obj)
			{
				if (!string.IsNullOrEmpty(err))
				{
					bool flag = Dot.Bool("already_linked", obj, false);
					if (flag)
					{
						this._config.Listener.OnLinkAlreadyLinked(auth.Name);
					}
					else
					{
						this._LinkFailed(auth.Name, err);
					}
					return;
				}
				Hashtable data = Dot.Object("user", obj, null);
				this._user = this.Hub.UserManager.GetUser(data);
				this._authData = auth.GetAuthData(Dot.Object("auth_data", obj, null));
				this._serverTag = Dot.String("server_tag", obj, string.Empty);
				this._lastAuthenticator = auth.Name;
				this._config.Listener.OnLinkSuccess(auth.Name);
			});
		}

		// Token: 0x06002466 RID: 9318 RVA: 0x00096300 File Offset: 0x00094500
		private void _PreLogin(Action<Hashtable, Hashtable> callback)
		{
			Coroutines.Run(Protect.CalculateSha1(delegate(string sha1)
			{
				this._api.PreLogin(sha1, delegate(string err, object data)
				{
					if (string.IsNullOrEmpty(err))
					{
						Hashtable preloginData = data as Hashtable;
						string salt = Dot.String("salt", data, string.Empty);
						Coroutines.Run(Protect.CalculateHmac(salt, delegate(string challenge)
						{
							Hashtable hashtable = new Hashtable();
							hashtable["sha1"] = sha1;
							hashtable["salt"] = salt;
							hashtable["chal"] = challenge;
							callback(hashtable, preloginData);
						}));
						return;
					}
					bool flag = Dot.Bool("support", data, false);
					string text = Dot.String("url", data, null);
					if (!string.IsNullOrEmpty(text))
					{
						if (flag)
						{
							this._LoginSupportUrl(err, text);
						}
						else
						{
							this._UpdateRequired(text);
						}
						return;
					}
					this._LoginFailed(err);
				});
			}));
		}

		// Token: 0x06002467 RID: 9319 RVA: 0x00096338 File Offset: 0x00094538
		private void _PostLogin()
		{
			this._api.LoginData(delegate(string err, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					this._LoginFailed(err);
					return;
				}
				this._loginData = (data ?? this._loginData);
				this.SetState(LoginState.LoggedIn);
			});
		}

		// Token: 0x06002468 RID: 9320 RVA: 0x00096354 File Offset: 0x00094554
		private Action<string, object> _WrapAuthCallback(Action<string, object> callback)
		{
			LoginState state = this.LoginState;
			return delegate(string err, object result)
			{
				if (state == this.LoginState)
				{
					callback(err, result);
				}
				else
				{
					Debug.LogError("LoginState Changed skipping auth callback {0}!={1}", new object[]
					{
						state,
						this.LoginState
					});
				}
			};
		}

		// Token: 0x06002469 RID: 9321 RVA: 0x00096390 File Offset: 0x00094590
		private IEnumerator _Authorize(bool silent, Action<string, object> callback)
		{
			LoginState state = this.LoginState;
			Hashtable result = new Hashtable();
			foreach (Authenticator authenticator in this._authenticators)
			{
				bool done = false;
				string err = string.Empty;
				object data = null;
				this._config.Listener.OnAuthenticatorAttempt(authenticator.Name);
				authenticator.Authenticate(silent, this._WrapAuthCallback(delegate(string authErr, object authData)
				{
					err = authErr;
					data = authData;
					done = true;
				}));
				while (!done)
				{
					if (this.LoginState != state)
					{
						yield break;
					}
					yield return 1;
				}
				if (!string.IsNullOrEmpty(err))
				{
					this._LoginFailed(err);
					yield break;
				}
				if (data != null)
				{
					result[authenticator.Name] = data;
				}
			}
			callback(null, result);
			yield break;
		}

		// Token: 0x0600246A RID: 9322 RVA: 0x000963C8 File Offset: 0x000945C8
		private void _LoginFailed(string error)
		{
			Debug.LogError("LoginManager: Login Failed!: {0}", new object[]
			{
				error
			});
			this._user = null;
			this._config.Listener.OnLoginFailed(error);
			this.SetState(LoginState.Disconnected);
		}

		// Token: 0x0600246B RID: 9323 RVA: 0x00096400 File Offset: 0x00094600
		private void _LinkFailed(string authenticatorName, string error)
		{
			this._config.Listener.OnLinkFailed(authenticatorName, error);
		}

		// Token: 0x0600246C RID: 9324 RVA: 0x00096414 File Offset: 0x00094614
		private void _UpdateRequired(string url)
		{
			this._user = null;
			this._config.Listener.OnUpdateRequired(url);
			this.SetState(LoginState.Disconnected);
		}

		// Token: 0x0600246D RID: 9325 RVA: 0x00096438 File Offset: 0x00094638
		private void _LoginSupportUrl(string err, string url)
		{
			this._user = null;
			this._config.Listener.OnLoginSupportUrl(err, url);
			this.SetState(LoginState.Disconnected);
		}

		// Token: 0x0600246E RID: 9326 RVA: 0x00096468 File Offset: 0x00094668
		private IEnumerator _PostInit(object data, Action callback)
		{
			Debug.Log("Post init", new object[0]);
			Hashtable adjust = Dot.Object("adjust", data, null);
			if (adjust != null)
			{
				AdjustEnvironment adjustEnvironment = AdjustEnvironment.Production;
				if (Dot.Bool("sandbox", adjust, false))
				{
					adjustEnvironment = AdjustEnvironment.Sandbox;
				}
				this._adjustEvent = Dot.Object("events", adjust, null);
				string key = Dot.String("key", adjust, string.Empty);
				Debug.Log(string.Concat(new object[]
				{
					"Initializaing Adjust  with ",
					key,
					" ",
					Dot.String("revenue", this.AdjustEvent, string.Empty),
					" ",
					adjustEnvironment
				}), new object[0]);
				AdjustConfig config = new AdjustConfig(key, adjustEnvironment);
				Adjust.start(config);
			}
			Hashtable mat = Dot.Object("mat", data, null);
			if (mat != null)
			{
				this._matEnabled = true;
				string adid = Dot.String("adId", mat, string.Empty);
				string adkey = Dot.String("adKey", mat, string.Empty);
				Debug.Log("Initializing MAT: {0}, {1}", new object[]
				{
					adid,
					adkey
				});
				MATBinding.Init(adid, adkey);
				Debug.Log("MeasureSession", new object[0]);
				MATBinding.MeasureSession();
			}
			Hashtable chartboost = Dot.Object("chartboost", data, null);
			if (chartboost != null)
			{
				CBSettings settings = CBSettings.Instance;
				settings.androidAppId = Dot.String("androidAppId", chartboost, string.Empty);
				settings.androidAppSecret = Dot.String("androidAppSecret", chartboost, string.Empty);
				Debug.Log("Chartboost appId {0}, secret {1}", new object[]
				{
					settings.androidAppId,
					settings.androidAppSecret
				});
				GameObject instance = new GameObject("Chartboost_SDK", new Type[]
				{
					typeof(Chartboost)
				});
				UnityEngine.Object.DontDestroyOnLoad(instance);
			}
			Hashtable deeplinking = Dot.Object("deeplinking", data, null);
			bool deeplinkingDone = false;
			base.Hub.DeepLinkingManager.Setup(deeplinking, delegate(string err)
			{
				if (!string.IsNullOrEmpty(err))
				{
					Debug.LogError("DeepLinking Error {0}", new object[]
					{
						err
					});
				}
				deeplinkingDone = true;
			});
			while (!deeplinkingDone)
			{
				yield return 1;
			}
			List<Authenticator> list = new List<Authenticator>();
			Hashtable empty = new Hashtable();
			foreach (Type type in this._config.Authenticators)
			{
				if (!Debug.isDebugBuild || !type.Equals(typeof(FacebookAuthenticator)))
				{
					Authenticator authenticator = (Authenticator)Activator.CreateInstance(type);
					bool done = false;
					string err2 = string.Empty;
					bool valid = false;
					authenticator.Init(Dot.Object(authenticator.Name, data, empty), delegate(string errAuth, bool validAuth)
					{
						err2 = errAuth;
						valid = validAuth;
						done = true;
					});
					while (!done)
					{
						yield return 1;
					}
					if (!string.IsNullOrEmpty(err2))
					{
						this._LoginFailed(err2);
						yield break;
					}
					if (!Dot.Bool("auth." + authenticator.Name, data, true))
					{
						Debug.Log("LoginManager:  server disabled authenticator " + authenticator.Name, new object[0]);
						valid = false;
					}
					if (valid)
					{
						Debug.Log("LoginManager: adding authenticator: " + authenticator.Name, new object[0]);
						list.Add(authenticator);
					}
				}
			}
			if (list.Count == 0)
			{
				Debug.LogError("LoginManager: no valid authenticators found!", new object[0]);
				this._LoginFailed("ID_SPARX_ERROR_UNKNOWN");
				yield break;
			}
			this._authenticators = list;
			this._initialized = true;
			this.SetState(LoginState.Initialized);
			yield return 1;
			callback();
			yield break;
		}

		// Token: 0x0600246F RID: 9327 RVA: 0x000964A0 File Offset: 0x000946A0
		protected void SetStateIf(LoginState state)
		{
			if (this.LoginState < state)
			{
				this.SetState(state);
			}
		}

		// Token: 0x06002470 RID: 9328 RVA: 0x000964B8 File Offset: 0x000946B8
		protected void SetState(LoginState state)
		{
			this.LoginState = state;
			base.Hub.SendMessage("OnLoginStateChanged", state);
			this._config.Listener.OnLoginStateChanged(state);
		}

		// Token: 0x06002471 RID: 9329 RVA: 0x000964F4 File Offset: 0x000946F4
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (LoginManager.<>f__switch$map16 == null)
				{
					LoginManager.<>f__switch$map16 = new Dictionary<string, int>(1)
					{
						{
							"logout",
							0
						}
					};
				}
				int num;
				if (LoginManager.<>f__switch$map16.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						Debug.LogError("Got forced logout from the server {0}", new object[]
						{
							payload
						});
						string id = "ID_SPARX_ERROR_UNKNOWN";
						if (payload != null)
						{
							string text2 = payload.ToString();
							if (Localizer.HasString(text2))
							{
								id = text2;
							}
						}
						base.FatalError(Localizer.GetString(id));
					}
				}
			}
		}

		// Token: 0x06002472 RID: 9330 RVA: 0x00096594 File Offset: 0x00094794
		public void ExternalLogout(string error)
		{
			Authenticator authenticator = this.GetAuthenticator(this.AuthenticatorName);
			if (authenticator != null)
			{
				authenticator.Logout();
			}
			this._lastAuthenticator = string.Empty;
			base.FatalError(error);
		}

		// Token: 0x06002473 RID: 9331 RVA: 0x000965CC File Offset: 0x000947CC
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("usernames", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this._assignUnique = Dot.Bool("assign_unique", hashtable, false);
				this._seperatorToken = Dot.String("seperator_token", hashtable, string.Empty);
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06002474 RID: 9332 RVA: 0x0009662C File Offset: 0x0009482C
		public override void OnLoggedIn()
		{
			base.OnLoggedIn();
			this.LoginData.Clear();
			GC.Collect();
		}

		// Token: 0x06002475 RID: 9333 RVA: 0x00096644 File Offset: 0x00094844
		public override void Disconnect(bool isLogout)
		{
			this._user = null;
			this._authData = null;
			if (isLogout)
			{
				foreach (Authenticator authenticator in this._authenticators)
				{
					authenticator.Logout();
				}
			}
			this.LoginState = LoginState.Disconnected;
		}

		// Token: 0x040016C2 RID: 5826
		protected LoginConfig _config;

		// Token: 0x040016C3 RID: 5827
		protected LoginAPI _api;

		// Token: 0x040016C4 RID: 5828
		protected User _user;

		// Token: 0x040016C5 RID: 5829
		protected Hashtable _loginData;

		// Token: 0x040016C6 RID: 5830
		protected bool _initialized;

		// Token: 0x040016C7 RID: 5831
		protected string _lastAuthenticator = string.Empty;

		// Token: 0x040016C8 RID: 5832
		protected AuthData _authData;

		// Token: 0x040016C9 RID: 5833
		protected string _serverTag = string.Empty;

		// Token: 0x040016CA RID: 5834
		protected List<Authenticator> _authenticators = new List<Authenticator>();

		// Token: 0x040016CB RID: 5835
		protected bool _assignUnique;

		// Token: 0x040016CC RID: 5836
		protected string _seperatorToken;

		// Token: 0x040016CD RID: 5837
		protected object _adjustEvent;

		// Token: 0x040016CE RID: 5838
		protected bool _matEnabled;
	}
}
