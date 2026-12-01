using System;
using System.Collections;
using EB;
using EB.Sparx;
using GooglePlayGames;
using UnityEngine;

// Token: 0x02000562 RID: 1378
[GameState(eGameState.Login)]
public class GameStateLogin : GameState
{
	// Token: 0x14000069 RID: 105
	// (add) Token: 0x06002BFC RID: 11260 RVA: 0x00100508 File Offset: 0x000FE708
	// (remove) Token: 0x06002BFD RID: 11261 RVA: 0x00100520 File Offset: 0x000FE720
	public static event System.Action LoginCompletedEvent;

	// Token: 0x17000610 RID: 1552
	// (get) Token: 0x06002BFE RID: 11262 RVA: 0x00100538 File Offset: 0x000FE738
	// (set) Token: 0x06002BFF RID: 11263 RVA: 0x00100540 File Offset: 0x000FE740
	public string Auth { get; set; }

	// Token: 0x06002C00 RID: 11264 RVA: 0x0010054C File Offset: 0x000FE74C
	public override IEnumerator Start(eGameState oldStateEnum, System.Action onReady)
	{
		Hashtable eventData = new Hashtable();
		eventData["start_event"] = FusionTelemetry.eStartEvent.LoginStarted;
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.START_FLOW, 1, eventData, false);
		UIUtils.ShowPlatformSpinner();
		yield return GameStateLogin.BlockForNetworkWithDialog();
		if (UserData.IsLoggedOut)
		{
			UIModalWindow window = this.ShowLoggedOut();
			if (window == null)
			{
				EB.Debug.LogError("[GameStateLogin] Logged out window is null", new object[0]);
			}
			else
			{
				while (window.IsOpen())
				{
					yield return null;
				}
			}
			UserData.IsLoggedOut = false;
		}
		GameEngine.Instance.LoginListener.LoginEvent += this.OnLogin;
		GameEngine.Instance.LoginListener.LoginFailedEvent += this.OnLoginFailed;
		GameEngine.Instance.LoginListener.ResolveMultipleAccountsEvent += this.ResolveMultipleAccounts;
		GameEngine.Instance.LoginListener.EnumerateEvent += this.OnEnumerate;
		GameEngine.Instance.OTAListener.m_onOTAStarted += this.OnOTAStarted;
		GameEngine.Instance.OTAListener.m_onOTAProgress += this.OnOTAProgress;
		GameEngine.Instance.OTAListener.m_onOTAError += this.OnOTAError;
		GameEngine.Instance.OTAListener.m_onOTAMountAvailable += this.OTAMountAvailable;
		GameEngine.Instance.OTAListener.m_onOTAMounted += this.OTAMounted;
		GameStateManager.ToCharacterSelectEvent += this.GoToCharacterSelect;
		GameStateManager.ToOverworldEvent += this.GoToOverworld;
		GameStateManager.ToDungeonEvent += this.GoToDungeon;
		PlayGamesPlatform.DebugLogEnabled = true;
		if (Hub.Instance.GooglePlayGamesManager != null)
		{
			GooglePlayGamesManager googlePlayGamesManager = Hub.Instance.GooglePlayGamesManager;
			googlePlayGamesManager.willAuthenticate = (System.Action<System.Action<bool>>)Delegate.Combine(googlePlayGamesManager.willAuthenticate, new System.Action<System.Action<bool>>(this.WillGooglePlayGamesAuthenticate));
		}
		if (!string.IsNullOrEmpty(this.Auth))
		{
			UserData.PreferredAuthenticator = this.Auth;
			Hub.Instance.LoginManager.Login(this.Auth);
		}
		else
		{
			this.Enumerate();
		}
		onReady();
		UserData.SerializePrefs();
		yield break;
	}

	// Token: 0x06002C01 RID: 11265 RVA: 0x00100578 File Offset: 0x000FE778
	private UIModalWindow ShowLoggedOut()
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.LoggedOutConfirm;
		uimodalModel.ShowOverLoadingScreen();
		uimodalModel.canAutoBackstack = false;
		return GameState.ShowInSceneOrModalModel(uimodalModel, "UI_LoggedOut_Modal");
	}

	// Token: 0x06002C02 RID: 11266 RVA: 0x001005AC File Offset: 0x000FE7AC
	private void WillGooglePlayGamesAuthenticate(System.Action<bool> cb)
	{
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(GameState.ShowAndroidQuitDialog), true);
		this.ShowGooglePlayGamesAuthenticate(delegate(eModalButtons result)
		{
			cb(result == eModalButtons.Accept);
			EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(GameState.ShowAndroidQuitDialog));
		});
	}

	// Token: 0x06002C03 RID: 11267 RVA: 0x001005F0 File Offset: 0x000FE7F0
	private void ShowGooglePlayGamesAuthenticate(UIModalModel.OnButtonClick action)
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.action = action;
		uimodalModel.visualStyle = eModalVisualStyle.GooglePlayLoginConfirm;
		uimodalModel.ShowOverLoadingScreen();
		uimodalModel.canAutoBackstack = false;
		GameState.ShowInSceneOrModalModel(uimodalModel, "UI_GoogleLoginConfirm");
	}

	// Token: 0x06002C04 RID: 11268 RVA: 0x0010062C File Offset: 0x000FE82C
	public override void End(GameState newState, System.Action onComplete)
	{
		base.End(newState, onComplete);
		this._checkingCarrierData = false;
		if (Hub.Instance.LoginManager.LocalUser != null)
		{
			UserData.PlayerName = Hub.Instance.LoginManager.LocalUser.Name;
		}
		GameEngine.Instance.LoginListener.LoginEvent -= this.OnLogin;
		GameEngine.Instance.LoginListener.LoginFailedEvent -= this.OnLoginFailed;
		GameEngine.Instance.LoginListener.ResolveMultipleAccountsEvent -= this.ResolveMultipleAccounts;
		GameEngine.Instance.LoginListener.EnumerateEvent -= this.OnEnumerate;
		GameStateManager.ToCharacterSelectEvent -= this.GoToCharacterSelect;
		GameStateManager.ToOverworldEvent -= this.GoToOverworld;
		GameStateManager.ToDungeonEvent -= this.GoToDungeon;
		GameEngine.Instance.OTAListener.m_onOTAStarted -= this.OnOTAStarted;
		GameEngine.Instance.OTAListener.m_onOTAProgress -= this.OnOTAProgress;
		GameEngine.Instance.OTAListener.m_onOTAError -= this.OnOTAError;
		GameEngine.Instance.OTAListener.m_onOTAMountAvailable -= this.OTAMountAvailable;
		GameEngine.Instance.OTAListener.m_onOTAMounted -= this.OTAMounted;
		if (Hub.Instance.GooglePlayGamesManager != null)
		{
			GooglePlayGamesManager googlePlayGamesManager = Hub.Instance.GooglePlayGamesManager;
			googlePlayGamesManager.willAuthenticate = (System.Action<System.Action<bool>>)Delegate.Remove(googlePlayGamesManager.willAuthenticate, new System.Action<System.Action<bool>>(this.WillGooglePlayGamesAuthenticate));
		}
		Assets.UnloadDynamicBundles();
		onComplete();
	}

	// Token: 0x06002C05 RID: 11269 RVA: 0x001007E0 File Offset: 0x000FE9E0
	private void Enumerate()
	{
		Hub.Instance.LoginManager.Enumerate();
	}

	// Token: 0x06002C06 RID: 11270 RVA: 0x001007F4 File Offset: 0x000FE9F4
	private void OnLogin()
	{
		if (this._waitingForRetryModal || this._blockedByOTA)
		{
			return;
		}
		Hashtable loginData = Hub.Instance.LoginManager.LoginData;
		if (loginData != null)
		{
			ProfileManager.Instance.SocialCurrency = Dot.Integer("res.sc.v", loginData, 0);
			ProfileManager.Instance.HardCurrency = Dot.Integer("res.hc.v", loginData, 0);
		}
		FusionTuning.Instance.LoadTuningData();
		GameEngine.Instance.CheckForSavedLastSession();
		Hub.Instance.GetManager<NotificationsManager>().RegisterForNotifications();
		this.CreateUI();
		Coroutines.Run(this.ContinueToNextState());
	}

	// Token: 0x06002C07 RID: 11271 RVA: 0x00100890 File Offset: 0x000FEA90
	private void CreateUI()
	{
		if (!GameStateLogin.s_createdUI)
		{
			GameStateLogin.s_createdUI = true;
			UnityEngine.Object.Instantiate(FusionLoader.Load("UIPrefabs/General/MainHudUI", eFileExtension.PREFAB)).name = "MainHudUI";
			GameEngine.Instance.gameObject.AddComponent<FTETutorialManager>();
		}
	}

	// Token: 0x06002C08 RID: 11272 RVA: 0x001008D8 File Offset: 0x000FEAD8
	private void OnOTAStarted(string name, long size, int index, int howmany)
	{
		if (!this._checkingCarrierData)
		{
			this._checkingCarrierData = true;
			GameEngine.Instance.StartCoroutine(this.CarrierDataWarning());
		}
		string connectingText = string.Format(GlobalStringData.GetLocalizedString("ID_SPARX_OTA_FILE_COUNT", true), index, howmany);
		Initializer.SetConnectingText(connectingText);
		this._currentOTASize = size;
	}

	// Token: 0x06002C09 RID: 11273 RVA: 0x00100934 File Offset: 0x000FEB34
	private void OnOTAProgress(string name, float progress)
	{
		long num = (long)((float)this._currentOTASize / 1000f);
		string overrideText = string.Format("{0}K/{1}K", (int)(progress * (float)num), num);
		Initializer.SetLoadingProgress(progress, overrideText);
		Initializer.ShowLoadingProgress();
	}

	// Token: 0x06002C0A RID: 11274 RVA: 0x00100978 File Offset: 0x000FEB78
	private void OnOTAError(OTAError error)
	{
		switch (error.ErrorType)
		{
		case OTAError.eErrorType.OutOfDiskSpace:
			if (!this._blockedByOTA)
			{
				this._blockedByOTA = true;
				GameStateLogin.ShowNoOTASpace(error);
			}
			break;
		case OTAError.eErrorType.CacheDisabled:
			if (!this._blockedByOTA)
			{
				this._blockedByOTA = true;
				GameStateLogin.ShowCacheDisabledError(error);
			}
			break;
		case OTAError.eErrorType.NoNetwork:
			Hub.Instance.FatalError(GlobalStringData.GetLocalizedString("ID_SPARX_ERROR_NOT_CONNECTED", true));
			break;
		}
	}

	// Token: 0x06002C0B RID: 11275 RVA: 0x001009FC File Offset: 0x000FEBFC
	private void OnOTAUpdateRequiresRestart()
	{
		EB.Debug.Log("[reboot] ota update requires restart.  this isn't supported right now.", new object[0]);
	}

	// Token: 0x06002C0C RID: 11276 RVA: 0x00100A10 File Offset: 0x000FEC10
	private void OTAMountAvailable()
	{
		OTAManager manager = Hub.Instance.GetManager<OTAManager>();
		EB.Debug.LogError("[GameStateLogin] Mount after signal", new object[0]);
		manager.MountFiles();
	}

	// Token: 0x06002C0D RID: 11277 RVA: 0x00100A40 File Offset: 0x000FEC40
	private void OTAMounted(string name)
	{
		if (name.Contains("ota_ui."))
		{
			GameEngine.HasHDAssets = true;
		}
		else if (name.Contains("ota_ui_sd"))
		{
			GameEngine.HasSDAssets = true;
		}
	}

	// Token: 0x06002C0E RID: 11278 RVA: 0x00100A74 File Offset: 0x000FEC74
	public static IEnumerator ResolutionCheckShowLoadingScreen(System.Action onReady)
	{
		if (!LightingUtils.WillAdjustResolution())
		{
			UIUtils.ShowLoadingScreen(onReady, null, null);
			yield break;
		}
		UIHierarchyHelper.Instance.Reload(true, true, true);
		yield return Assets.LoadLevel("Empty", null);
		WaitForEndOfFrame wait = new WaitForEndOfFrame();
		yield return wait;
		yield return wait;
		LightingUtils.ResolutionAdjust();
		yield return wait;
		UIUtils.ShowLoadingScreen(onReady, null, null);
		yield break;
	}

	// Token: 0x06002C0F RID: 11279 RVA: 0x00100A98 File Offset: 0x000FEC98
	private IEnumerator ContinueToNextState()
	{
		if (GameStateLogin.LoginCompletedEvent != null)
		{
			GameStateLogin.LoginCompletedEvent();
		}
		while (!Assets.IsInitialized())
		{
			yield return null;
		}
		GameEngine.Instance.AreBundlesAvailable = true;
		if (Hub.Instance.LoginManager != null && Hub.Instance.LoginManager.LocalUser != null && Hub.Instance.LoginManager.LocalUser.HasName && CharacterManager.Instance.LatestCharacterId != -1)
		{
			bool loadingScreenLoaded = false;
			Coroutines.Run(GameStateLogin.ResolutionCheckShowLoadingScreen(delegate
			{
				loadingScreenLoaded = true;
			}));
			while (!loadingScreenLoaded)
			{
				yield return null;
			}
			base.OpenCharacterAndStartGame(CharacterManager.Instance.LatestCharacterId, delegate
			{
			});
		}
		else
		{
			GameState.Mgr.SetGameState<GameStateNameSelector>(null);
		}
		yield break;
	}

	// Token: 0x06002C10 RID: 11280 RVA: 0x00100AB4 File Offset: 0x000FECB4
	private void OnEnumerate(Account[] accounts)
	{
		Initializer.SetConnectingText("ID_UI_LOGGING_IN");
		Initializer.ShowConnectingText();
		Hashtable hashtable = new Hashtable();
		hashtable["start_event"] = FusionTelemetry.eStartEvent.LoginLoaded;
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.START_FLOW, 1, hashtable, false);
		foreach (Account account in accounts)
		{
			foreach (AuthData authData in account.Authenticators)
			{
				if (authData.Authenticator.IsLoggedIn && authData.Authenticator.Quailty > AuthenticatorQuailty.Low)
				{
					Hashtable hashtable2 = authData.Data as Hashtable;
					if (hashtable2 != null && hashtable2.ContainsKey("alias"))
					{
						NewUserName.DefaultUserName = (hashtable2["alias"] as string);
						DebugSystem.Log("Setting default username to " + NewUserName.DefaultUserName, LogType.Log);
						return;
					}
				}
			}
		}
	}

	// Token: 0x06002C11 RID: 11281 RVA: 0x00100BA8 File Offset: 0x000FEDA8
	private void ResolveMultipleAccounts(Account[] accounts)
	{
		Authenticator highestQualityAuthenticator = Hub.Instance.LoginManager.GetAuthenticator("device");
		AuthenticatorQuailty authenticatorQuailty = AuthenticatorQuailty.Low;
		bool flag = false;
		foreach (Account account in accounts)
		{
			foreach (AuthData authData in account.Authenticators)
			{
				if (authData.Authenticator.IsLoggedIn)
				{
					if (authData.Authenticator.Quailty >= authenticatorQuailty)
					{
						authenticatorQuailty = authData.Authenticator.Quailty;
						highestQualityAuthenticator = authData.Authenticator;
					}
					if (authData.Authenticator.Name == UserData.PreferredAuthenticator)
					{
						flag = true;
					}
				}
			}
		}
		System.Action logInWithDeviceAuthenticator = delegate()
		{
			Authenticator authenticator = Hub.Instance.LoginManager.GetAuthenticator("device");
			DebugSystem.Log("Logging in with " + authenticator.Name + " authenticator", "Accounts", LogType.Log);
			Hub.Instance.LoginManager.Login(authenticator);
		};
		if (flag)
		{
			Hub.Instance.LoginManager.Login(UserData.PreferredAuthenticator);
			return;
		}
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(GameState.ShowAndroidQuitDialog), true);
		this.ShowResolveMultipleAccounts(delegate(eModalButtons button)
		{
			if (button == eModalButtons.Accept && highestQualityAuthenticator != null)
			{
				DebugSystem.Log("Logging in with preferred " + highestQualityAuthenticator.Name + " authenticator", LogType.Log);
				UserData.PreferredAuthenticator = highestQualityAuthenticator.Name;
				UserData.SerializePrefs();
				Hub.Instance.LoginManager.Login(highestQualityAuthenticator);
			}
			else
			{
				UserData.PreferredAuthenticator = DeviceAuthenticator.AuthName;
				UserData.SerializePrefs();
				logInWithDeviceAuthenticator();
			}
			EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(GameState.ShowAndroidQuitDialog));
		});
	}

	// Token: 0x06002C12 RID: 11282 RVA: 0x00100CE8 File Offset: 0x000FEEE8
	private void ShowResolveMultipleAccounts(UIModalModel.OnButtonClick action)
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.AccountSelection;
		uimodalModel.textTitle = "ID_UI_ACCOUNTMISMATCH_TITLE";
		uimodalModel.textBody = "ID_UI_ACCOUNTMISMATCH_BODY";
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_ACCOUNTMISMATCH_USESERVER";
		uimodalModel.buttons[eModalButtons.Decline].text = "ID_UI_ACCOUNTMISMATCH_USELOCAL";
		uimodalModel.ShowOverLoadingScreen();
		uimodalModel.canAutoBackstack = false;
		uimodalModel.action = action;
		GameState.ShowInSceneOrModalModel(uimodalModel, "UI_AccountSelectionDialogue");
	}

	// Token: 0x06002C13 RID: 11283 RVA: 0x00100D68 File Offset: 0x000FEF68
	private void GoToOverworld(bool dungeonCompleted, OverworldRegionModel requiredRegion, int spawnAtWaypoint, POILocator? travelTarget, FusionStarSystem mapStarSystem)
	{
		GameState.Mgr.SetGameState<GameStateOverworld>(delegate(GameStateOverworld newState)
		{
			newState.WasPreviousDungeonCompleted = dungeonCompleted;
			newState.SpawnAtWaypoint = spawnAtWaypoint;
			newState.Region = requiredRegion;
			newState.TravelTarget = travelTarget;
			newState.MapStarSystem = mapStarSystem;
		});
	}

	// Token: 0x06002C14 RID: 11284 RVA: 0x00100DB8 File Offset: 0x000FEFB8
	private void GoToDungeon(DungeonModel dungeon, bool isStoryManagerDungeon)
	{
		DungeonSetupManager.Instance.SelectDungeon(dungeon);
		DungeonSetupManager.Instance.StartDungeon(delegate
		{
		}, isStoryManagerDungeon);
	}

	// Token: 0x06002C15 RID: 11285 RVA: 0x00100DF0 File Offset: 0x000FEFF0
	private void GoToCharacterSelect()
	{
		GameState.Mgr.SetGameState<GameStateLoadCharacterPreviews>(null);
	}

	// Token: 0x06002C16 RID: 11286 RVA: 0x00100E00 File Offset: 0x000FF000
	private void OnLoginFailed(string error, Response response)
	{
		if (this._waitingForRetryModal)
		{
			return;
		}
		this._waitingForRetryModal = true;
		UIUtils.HideLoadingScreen(null);
		string body = Localizer.FormatWithArgLocalization("ID_UI_ERROR_LOGIN_FAILED_RETRY", new object[]
		{
			(error == null) ? string.Empty : error
		});
		UIPanel uiPanel = null;
		GameObject dialog = GameState.SetInSceneDialog("ID_UI_OKAY", "ID_UI_ERROR_LOGIN_FAILED", body, delegate(eModalButtons button)
		{
			this.RetryLogin(button);
			if (uiPanel != null)
			{
				GameState.HideDialog(uiPanel);
			}
		}, false, true, false);
		uiPanel = GameState.ShowDialog(dialog);
		if (uiPanel == null)
		{
			UIModalModel.ShowDialog("ID_UI_OKAY", body, new UIModalModel.OnButtonClick(this.RetryLogin), false, true, true);
		}
	}

	// Token: 0x06002C17 RID: 11287 RVA: 0x00100EB8 File Offset: 0x000FF0B8
	private void RetryLogin(eModalButtons button)
	{
		this._waitingForRetryModal = false;
		this._blockedByOTA = false;
		this.ShowLoadingScreen(delegate
		{
			this.Enumerate();
		});
	}

	// Token: 0x06002C18 RID: 11288 RVA: 0x00100EE8 File Offset: 0x000FF0E8
	private static Coroutine BlockForNetworkWithDialog()
	{
		return GameEngine.Instance.StartCoroutine(GameStateLogin.WaitForNetwork());
	}

	// Token: 0x06002C19 RID: 11289 RVA: 0x00100EFC File Offset: 0x000FF0FC
	private static IEnumerator WaitForNetwork()
	{
		while (Application.internetReachability == NetworkReachability.NotReachable)
		{
			bool proceed = false;
			string body = GlobalStringData.GetLocalizedString("ID_UI_ERROR_CONNECT_TO_NETWORK", true);
			UIModalModel.OnButtonClick action = delegate(eModalButtons button)
			{
				proceed = true;
			};
			GameObject dialog = GameState.SetInSceneDialog("ID_UI_OKAY", "ID_UI_ERROR", body, action, false, true, true);
			UIPanel uiPanel = GameState.ShowDialog(dialog);
			if (uiPanel != null)
			{
				while (uiPanel != null && !proceed)
				{
					yield return null;
				}
				GameState.HideDialog(uiPanel);
			}
			else
			{
				UIModalModel model = new UIModalModel();
				model.textTitle = "ID_UI_ERROR";
				model.textBody = body;
				model.hasTextBodyBeenPreLocalized = true;
				model.visualStyle = eModalVisualStyle.GeneralConfirmation;
				model.action = action;
				model.ShowOverLoadingScreen();
				UIModalWindow window = model.CreateAndShow();
				while (window != null && !proceed)
				{
					yield return null;
				}
			}
			yield return WaitFor.Get(3f);
		}
		yield break;
	}

	// Token: 0x06002C1A RID: 11290 RVA: 0x00100F10 File Offset: 0x000FF110
	private IEnumerator CarrierDataWarning()
	{
		while (this._checkingCarrierData && !this._carrierDataAccepted)
		{
			if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
			{
				bool proceed = false;
				string body = GlobalStringData.GetLocalizedString("ID_UI_CARRIER_DATA_BODY", true);
				UIModalModel.OnButtonClick action = delegate(eModalButtons button)
				{
					proceed = true;
					this._carrierDataAccepted = (button == eModalButtons.Accept);
				};
				GameObject dialog = GameState.SetInSceneDialog("ID_UI_OKAY", "ID_UI_WARNING", body, action, false, true, false);
				UIPanel uiPanel = GameState.ShowDialog(dialog);
				if (uiPanel != null)
				{
					while (uiPanel != null && !proceed && this._checkingCarrierData)
					{
						yield return null;
					}
					GameState.HideDialog(uiPanel);
				}
				else
				{
					UIModalModel model = new UIModalModel();
					model.textTitle = "ID_UI_OKAY";
					model.textBody = body;
					model.hasTextBodyBeenPreLocalized = true;
					model.visualStyle = eModalVisualStyle.GeneralConfirmation;
					model.action = action;
					model.ShowOverLoadingScreen();
					UIModalWindow window = model.CreateAndShow();
					while (window != null && !proceed && this._checkingCarrierData)
					{
						yield return null;
					}
				}
			}
			if (!this._checkingCarrierData || this._carrierDataAccepted)
			{
				yield break;
			}
			yield return WaitFor.Get(10f);
		}
		yield break;
	}

	// Token: 0x06002C1B RID: 11291 RVA: 0x00100F2C File Offset: 0x000FF12C
	private static void ShowNoOTASpace(OTAError error)
	{
		Hub.Instance.LoginManager.Disconnect(false);
		GameEngine.Instance.LoginListener.OnLoginFailed(GlobalStringData.GetLocalizedString("ID_UI_NO_OTA_SPACE_BODY", true));
	}

	// Token: 0x06002C1C RID: 11292 RVA: 0x00100F64 File Offset: 0x000FF164
	private static void ShowCacheDisabledError(OTAError error)
	{
		Hub.Instance.LoginManager.Disconnect(false);
		GameEngine.Instance.LoginListener.OnLoginFailed(GlobalStringData.GetLocalizedString("ID_UI_OTA_CACHE_DISABLED_BODY", true));
	}

	// Token: 0x04003538 RID: 13624
	private const float kCarrierDataCheckInterval = 5f;

	// Token: 0x04003539 RID: 13625
	private static bool s_createdUI;

	// Token: 0x0400353A RID: 13626
	private bool _waitingForRetryModal;

	// Token: 0x0400353B RID: 13627
	private bool _blockedByOTA;

	// Token: 0x0400353C RID: 13628
	private long _currentOTASize;

	// Token: 0x0400353D RID: 13629
	private bool _checkingCarrierData;

	// Token: 0x0400353E RID: 13630
	private bool _carrierDataAccepted;
}
