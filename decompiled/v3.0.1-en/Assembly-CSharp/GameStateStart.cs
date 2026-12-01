using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.FileSystem;
using EB.Net;
using EB.Replication;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000568 RID: 1384
[GameState(eGameState.Start)]
public class GameStateStart : GameState
{
	// Token: 0x06002C8C RID: 11404 RVA: 0x00102104 File Offset: 0x00100304
	public override IEnumerator Start(eGameState oldStateEnum, System.Action onReady)
	{
		string[] requiredPermissions = new string[]
		{
			"get_accounts",
			"write_external_storage",
			"read_phone_state"
		};
		KeyValuePair<string, Permissions.RequestResult>[] permissionsResult = null;
		permissionsResult = Permissions.DisallowedPermissionsWithInfo(requiredPermissions);
		while (permissionsResult != null && permissionsResult.Length > 0)
		{
			yield return Coroutines.Run(this.ShowPermissionsDialog(delegate(eModalButtons result)
			{
				Permissions.RequestPermissions(requiredPermissions, delegate(bool granted, int control)
				{
					this._waitingForUser = false;
					this._uiPanel.alpha = 0f;
				}, 0);
			}));
			permissionsResult = Permissions.DisallowedPermissionsWithInfo(requiredPermissions);
			yield return null;
		}
		Hashtable eventData = new Hashtable();
		eventData["start_event"] = FusionTelemetry.eStartEvent.Started;
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.START_FLOW, 1, eventData, false);
		UserData.DeserializePrefs();
		this.LoadLevelAdditive("BootstrapAudio");
		Initializer.SetConnectingText("ID_UIPREFAB_Connecting...");
		onReady();
		this.LoadCertificates();
		yield return GameEngine.Instance.StartCoroutine(this.FetchServerList());
		GameObject tuningObject = new GameObject("FusionTuning");
		UnityEngine.Object.DontDestroyOnLoad(tuningObject);
		tuningObject.AddComponent<FusionTuning>();
		if (!this._appNeedsUpdate)
		{
			this.InitializeSparx(Localizer.GetLocalizationLanguage(), this._apiEndPoint);
			UIUtils.ShowPlatformSpinner();
			Initializer.SetConnectingText("ID_UIPREFAB_Starting...");
			if (UserData.VersionString != EB.Version.GetVersion())
			{
				Initializer.SetConnectingText("ID_UIPREFAB_FIRST_INSTALL");
				Initializer.ShowConnectingText();
				Zip.CleanZipCacheDirectory();
				Zip.CleanLegacyZipCacheDirectory();
				yield return this.WaitForMinSpace();
			}
			bool assetInitializationSuccess = true;
			Assets.Options options = default(Assets.Options);
			options.PublicKey = "InvalidKey_Replace";
			if (UserData.VersionString != EB.Version.GetVersion())
			{
				options.NeedUpdate = true;
			}
			options.OnError = (EB.Action<Error>)Delegate.Combine(options.OnError, new EB.Action<Error>(delegate(Error error)
			{
				DebugSystem.LogError("Error initializing CoreAssets: {0}", new object[]
				{
					error
				});
				assetInitializationSuccess = false;
				string body = string.Format(GlobalStringData.GetLocalizedString("ID_COREASSETSERROR_BODY", true), GlobalStringData.GetLocalizedString(this.GetLocalizedErrorID(error), true));
				GameObject x = GameObject.Find("UI_GeneralConfirmation");
				if (x != null)
				{
					Coroutines.Run(this.ShowDialog("ID_UIPREFAB_Support", "ID_UI_ERROR", body, delegate(eModalButtons button)
					{
						this._waitingForUser = false;
						GameUtils.OpenForumsInWebBrowser();
					}, false));
				}
			}));
			yield return Assets.Initialize(options);
			if (!assetInitializationSuccess)
			{
				yield break;
			}
			UserData.VersionString = EB.Version.GetVersion();
			Initializer.HideConnectingText();
			this.InitializeFusion();
			while (Assets.IsLoadingScene || !UILogoParade._isParadeComplete)
			{
				yield return null;
			}
			this.InitializeReplication();
		}
		if (this._appNeedsUpdate)
		{
			yield return Coroutines.Run(this.ShowDialog("ID_UI_MODAL_UPDATEREQUIRED_BUTTON", "ID_UI_MODAL_UPDATEREQUIRED_TITLE", GlobalStringData.GetLocalizedString("ID_SPARX_ERROR_UPDATE_REQUIRED", true), delegate(eModalButtons button)
			{
				Application.OpenURL(this._storeUrl);
			}, false));
		}
		else
		{
			GameState.Mgr.SetGameState<GameStateLogin>(null);
		}
		yield break;
	}

	// Token: 0x06002C8D RID: 11405 RVA: 0x00102130 File Offset: 0x00100330
	public override void End(GameState newState, System.Action onComplete)
	{
		base.End(newState, onComplete);
		Hashtable hashtable = new Hashtable();
		hashtable["start_event"] = FusionTelemetry.eStartEvent.StartLoaded;
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.START_FLOW, 1, hashtable, false);
		Assets.UnloadDynamicBundles();
		onComplete();
	}

	// Token: 0x06002C8E RID: 11406 RVA: 0x00102174 File Offset: 0x00100374
	private IEnumerator FetchServerList()
	{
		this._serverList = new List<ServerDefinition>();
		this._serverList.Add(new ServerDefinition("Default (Shared)", ServerController.ServerURL));
		ServerDefinition sd = this._serverList.Find((ServerDefinition def) => def.name == UserData.RemoteServer);
		if (sd == null)
		{
			UnityEngine.Debug.LogError("Server definition not found: " + UserData.RemoteServer);
			this._apiEndPoint = string.Empty;
		}
		this._apiEndPoint = sd.address;
		bool requestCompleted = false;
		bool requestSuccessful = false;
		this._appNeedsUpdate = false;
		do
		{
			requestCompleted = false;
			string error = null;
			GameEngine.Instance.CheckApiRequest(delegate(Response response)
			{
				requestCompleted = true;
				requestSuccessful = response.sucessful;
				if (response.sucessful)
				{
					this._apiEndPoint = Dot.String("api.url", response.hashtable, this._apiEndPoint);
					PlayerPrefs.SetString("_lastServerConnectedTo", this._apiEndPoint);
					if (string.IsNullOrEmpty(this._apiEndPoint))
					{
						this._appNeedsUpdate = true;
						this._storeUrl = Dot.String("api.storeUrl", response.hashtable, string.Empty);
					}
				}
				else if (response.error != null)
				{
					error = response.error.ToString();
				}
			}, this._apiEndPoint);
			while (!requestCompleted)
			{
				yield return null;
			}
			if (!requestSuccessful)
			{
				if (string.IsNullOrEmpty(error))
				{
					error = GlobalStringData.GetLocalizedString("ID_UI_ERROR_CONNECT_TO_NETWORK", true);
				}
				else if (Localizer.HasString(error))
				{
					error = GlobalStringData.GetLocalizedString(error, true);
				}
				if (error.StartsWith("^"))
				{
					error = error.Substring(1);
				}
				yield return GameEngine.Instance.StartCoroutine(this.ShowNetworkRetryDialog(error));
			}
		}
		while (!requestSuccessful);
		yield break;
	}

	// Token: 0x06002C8F RID: 11407 RVA: 0x00102190 File Offset: 0x00100390
	private string GetApiEndPoint()
	{
		ServerDefinition serverDefinition = this._serverList.Find((ServerDefinition def) => def.name == UserData.RemoteServer);
		if (serverDefinition == null)
		{
			UnityEngine.Debug.LogError("Server definition not found: " + UserData.RemoteServer);
			return string.Empty;
		}
		return serverDefinition.address;
	}

	// Token: 0x06002C90 RID: 11408 RVA: 0x001021EC File Offset: 0x001003EC
	private void InitializeSparx(Language language, string apiEndPoint)
	{
		Config config = new Config();
		config.ApiKeepAlive = 0;
		config.ApiEndpoint = apiEndPoint;
		config.ApiKey = new Key("fWE$+rVB>KIq7xz[8-&|Kcw?4`}N`@*#&pn>FS-Z-(E9i8Y+J*3y+/G{r6x1H< O");
		config.ChatConfig.Listener = GameEngine.Instance.ChatListener;
		config.ChatConfig.ChatListPrune = 10;
		config.ChatConfig.ChatListRecent = 10;
		config.Locale = language;
		config.LoadLocalizer = false;
		config.LoginConfig.Listener = GameEngine.Instance.LoginListener;
		config.PaymentsConfig.IAPPublicKey = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAidFNKcEB0gkZrLMFdf3elH4M2uV6huqnKMsZ6iRRUsROJ27OPMHWM3ngLogcdOBIyXh4cDCLMDNQ9syAYCi//tMNGyXXulatBc0gb0WpoUkplitelMwgKP3tjnzMq/J7RwwsnD+1b1exq2svvx1hkCl8SQ6zHu9jjihZ2aX8W4/lfXVoOY7JuSQwRMv49YO7yD2X+cgNUEWpEAwusqI9FMvHDAURnaZBz4dIgKHovTzJZQPbRfXYg7I9mvBfC9dBCFfjQy7kas4JY5FkYnMkJHlKudz8F7mpay0pFLBPLwrz+MfPNOb+Z0hfIhCWA4i+gfiCx1JJZrsmy840ecHgEQIDAQAB";
		config.PaymentsConfig.Listener = GameEngine.Instance.PaymentsListener;
		config.GameManagerConfig.Listener = GameEngine.Instance.GameListener;
		config.InventoryConfig.Enabled = true;
		config.InventoryConfig.Listener = GameEngine.Instance.InventoryListener;
		config.PushManagerConfig.Protocol = "io.sparx.push-fusion";
		config.PushManagerConfig.ManagersIdMap.Add(1, "CharacterNotificationManager");
		config.PushManagerConfig.ManagersIdMap.Add(2, "FusionChatManager");
		config.PushManagerConfig.ManagersIdMap.Add(3, "FriendsManager");
		config.PushManagerConfig.ManagersIdMap.Add(4, "FusionMessageManager");
		config.PushManagerConfig.ManagersIdMap.Add(6, "PartyManager");
		config.PushManagerConfig.ManagersIdMap.Add(7, "PlayerStatusManager");
		config.PushManagerConfig.ManagersIdMap.Add(8, "GuildManager");
		config.PushManagerConfig.ManagersIdMap.Add(9, "ProxyPlayerManager");
		config.PushManagerConfig.ManagersIdMap.Add(10, "FusionSectorBattleManager");
		config.PushManagerConfig.ManagersIdMap.Add(11, "FusionCooldownsManager");
		config.PushManagerConfig.ManagersIdMap.Add(1000, "InventoryManager");
		config.NotificationConfig.SenderID = "596084732746";
		config.GameComponents = new List<Type>();
		config.GameComponents.Add(typeof(FusionLeaderboardManager));
		config.GameComponents.Add(typeof(EB.Sparx.PlayerManager));
		config.GameComponents.Add(typeof(PlayerStatusManager));
		config.GameComponents.Add(typeof(PartyManager));
		config.GameComponents.Add(typeof(ProxyPlayerManager));
		config.GameComponents.Add(typeof(FriendsManager));
		config.GameComponents.Add(typeof(FusionChatManager));
		config.GameComponents.Add(typeof(LevelManager));
		config.GameComponents.Add(typeof(DynamicEventManager));
		config.GameComponents.Add(typeof(SocialManager));
		config.GameComponents.Add(typeof(FusionMessageManager));
		config.GameComponents.Add(typeof(PrizeManager));
		config.GameComponents.Add(typeof(CharacterNotificationManager));
		config.GameComponents.Add(typeof(GuildManager));
		config.GameComponents.Add(typeof(SparxFusionLoginRewardsManager));
		config.GameComponents.Add(typeof(EB.Sparx.QuestManager));
		config.GameComponents.Add(typeof(QuestLocalizationManager));
		config.GameComponents.Add(typeof(SpiritRealmManager));
		config.GameComponents.Add(typeof(MerchantManager));
		config.GameComponents.Add(typeof(FusionUserManager));
		config.GameComponents.Add(typeof(FusionMissionsManager));
		config.GameComponents.Add(typeof(FusionOpportunityManager));
		config.GameComponents.Add(typeof(FusionGlobalSettingsManager));
		config.GameComponents.Add(typeof(FusionSectorBattleManager));
		config.GameComponents.Add(typeof(FusionCooldownsManager));
		config.GameComponents.Add(typeof(FusionGameStatsManager));
		config.GameComponents.Add(typeof(SparxFusionArmoryManager));
		config.GameComponents.Add(typeof(TitleManager));
		config.GameComponents.Add(typeof(FusionFactionRepManager));
		config.GameComponents.Add(typeof(FusionCatalogManager));
		config.GameComponents.Add(typeof(FusionFactionRankRewardsManager));
		config.GameComponents.Add(typeof(FusionLootPacksManager));
		config.OTAConfig.Enabled = true;
		config.OTAConfig.Listener = GameEngine.Instance.OTAListener;
		PerformanceConfig performanceConfig = config.PerformanceConfig;
		performanceConfig.DataLoadedHandler = (PerformanceConfig.DataLoaded)Delegate.Combine(performanceConfig.DataLoadedHandler, new PerformanceConfig.DataLoaded(global::PerformanceManager.Instance.DataLoaded));
		PerformanceConfig performanceConfig2 = config.PerformanceConfig;
		performanceConfig2.GetPlatformHandler = (PerformanceConfig.GetPlatform)Delegate.Combine(performanceConfig2.GetPlatformHandler, new PerformanceConfig.GetPlatform(global::PerformanceManager.Instance.GetPlatform));
		NetworkFactory.Register("udp", typeof(NetworkENet));
		Hub.Create(config);
		BasicInfoHandler.Create();
		StoryManager.Create();
		bool flag = false;
		if (flag)
		{
			DebugSystem.Log("excluding stats", LogType.Log);
			Hub.Instance.ApiEndPoint.AddData(string.Empty, "nostats", "1");
		}
	}

	// Token: 0x06002C91 RID: 11409 RVA: 0x0010275C File Offset: 0x0010095C
	private void InitializeFusion()
	{
		global::QuestManager.Instance();
		ProfileManager.Initialize();
		GameObject gameObject = new GameObject("TouchController");
		gameObject.AddComponent<TouchController>();
		LeanTween.init();
		CharacterManager.Instance.Start();
	}

	// Token: 0x06002C92 RID: 11410 RVA: 0x00102798 File Offset: 0x00100998
	private void InitializeReplication()
	{
		EB.Replication.Manager.RegisterRPC("OnReplicatedEventRPC", new System.Action<ReplicatedEvent>(EventManager.OnReplicatedEventRPC));
		EB.Replication.Manager.InstantiateMethod = new EB.Replication.Manager.InstantiateMethodDelegate(GameUtils.InstantiateThroughObjectManager);
		EB.Replication.Manager.RegisterResource("Player");
		EB.Replication.Manager.RegisterResource("EnemyCharacter");
		EB.Replication.Manager.RegisterResource("EnemyCharacterSimple");
		EB.Replication.Manager.RegisterSerializable(typeof(RPCDictionary));
		EB.Replication.Manager.RegisterSerializable(typeof(DamageComputation));
		EB.Replication.Manager.RegisterSerializable(typeof(RPCList<ViewId>));
		EB.Replication.Manager.RegisterSerializable(typeof(SpawnCombination));
		EB.Replication.Manager.RegisterSerializable(typeof(SlotAttributionList));
		EB.Replication.Manager.RegisterSerializable(typeof(ItemInstance));
		EB.Replication.Manager.RegisterSerializable(typeof(OnDamageEvent));
		EB.Replication.Manager.RegisterSerializable(typeof(OnDeathEvent));
		EB.Replication.Manager.RegisterSerializable(typeof(LevelStartEvent));
		EB.Replication.Manager.RegisterSerializable(typeof(LevelEndEvent));
		EB.Replication.Manager.RegisterSerializable(typeof(AllSpawnerEnemiesKilledEvent));
		EB.Replication.Manager.RegisterSerializable(typeof(CollisionTriggerEvent));
		EB.Replication.Manager.RegisterSerializable(typeof(OnGoldGainedEvent));
		EB.Replication.Manager.RegisterSerializable(typeof(OnSpawnEvent));
		EB.Replication.Manager.RegisterSerializable(typeof(SpawnerFinishedSpawningEvent));
		EB.Replication.Manager.RegisterSerializable(typeof(SpawnerEnemiesAggroEvent));
		EB.Replication.Manager.RegisterSerializable(typeof(OnXPGainedEvent));
		EB.Replication.Manager.RegisterSerializable(typeof(SpiritInstance));
		EB.Replication.Manager.RegisterSerializable(typeof(SocketDataSet));
		EB.Replication.Manager.RegisterSerializable(typeof(SocketData));
		EB.Replication.Manager.RegisterSerializable(typeof(SocketData.SpawnerData));
		EB.Replication.Manager.RegisterSerializable(typeof(SocketData.LootableData));
		EB.Replication.Manager.RegisterSerializable(typeof(SocketData.CharacterData));
		EB.Replication.Manager.RegisterSerializable(typeof(SocketData.DropGroupData));
		EB.Replication.Manager.RegisterSerializable(typeof(SocketData.DropData));
		EB.Replication.Manager.RegisterSerializable(typeof(CharacterTuningData));
	}

	// Token: 0x06002C93 RID: 11411 RVA: 0x00102970 File Offset: 0x00100B70
	private void LoadCertificates()
	{
		Config config = new Config();
		TcpClientFactory.LoadCertStore(config.CertStore);
	}

	// Token: 0x06002C94 RID: 11412 RVA: 0x00102990 File Offset: 0x00100B90
	private IEnumerator ShowNetworkRetryDialog(string localizedBodyText)
	{
		return this.ShowDialog("ID_UI_OKAY", "ID_UI_ERROR", localizedBodyText, delegate(eModalButtons button)
		{
			this._uiPanel.alpha = 0f;
			this._waitingForUser = false;
		}, true);
	}

	// Token: 0x06002C95 RID: 11413 RVA: 0x001029B0 File Offset: 0x00100BB0
	private string GetLocalizedErrorID(Error error)
	{
		string result = string.Empty;
		switch (error)
		{
		case Error.NotInitialized:
			result = "ID_FILESYSTEM_NOTINITIALIZED";
			break;
		case Error.PathFailed:
			result = "ID_FILESYSTEM_PATHFAILED";
			break;
		case Error.NoSpace:
			result = "ID_FILESYSTEM_NOSPACE";
			break;
		case Error.DataDownloadFailed:
			result = "ID_FILESYSTEM_DATADOWNLOADFAILED";
			break;
		case Error.Missing:
			result = "ID_FILESYSTEM_MISSING";
			break;
		case Error.StorageMissing:
			result = "ID_FILESYSTEM_STORAGEMISSING";
			break;
		}
		return result;
	}

	// Token: 0x06002C96 RID: 11414 RVA: 0x00102A34 File Offset: 0x00100C34
	private IEnumerator WaitForAndroidQuitButton()
	{
		for (;;)
		{
			yield return null;
			if (Input.GetKeyDown(KeyCode.Escape))
			{
				GameEngine.Instance.ApplicationQuit();
			}
		}
		yield break;
	}

	// Token: 0x06002C97 RID: 11415 RVA: 0x00102A48 File Offset: 0x00100C48
	private IEnumerator SetupStartupDialog(string gameObjectName, Func<GameObject, UIModalModel, bool> dialogSetupFunction, System.Action<eModalButtons> action)
	{
		yield return new WaitForSeconds(1f);
		GameObject dialog = GameObject.Find(gameObjectName);
		UIModalWindow window = dialog.GetComponent<UIModalWindow>();
		UIModalModel model = new UIModalModel();
		this._uiPanel = dialog.GetComponent<UIPanel>();
		model.visualStyle = eModalVisualStyle.GeneralConfirmation;
		model.action = delegate(eModalButtons button)
		{
			window.Reset();
			action(button);
		};
		bool handleBackButton = dialogSetupFunction(dialog, model);
		window.SetModel(model);
		if (handleBackButton)
		{
			if (UIWindowingSystem.Instance == null)
			{
				Coroutines.Run(this.WaitForAndroidQuitButton());
			}
			else
			{
				EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(GameState.ShowAndroidQuitDialog), true);
				window.onDestroyed += delegate()
				{
					EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(GameState.ShowAndroidQuitDialog));
				};
			}
		}
		this._waitingForUser = true;
		this._uiPanel.alpha = 1f;
		this._uiPanel.Invalidate(true);
		while (this._waitingForUser)
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x06002C98 RID: 11416 RVA: 0x00102A90 File Offset: 0x00100C90
	private bool SetupPermissionsDialog(GameObject dialog, UIModalModel model)
	{
		dialog.GetComponent<SaveLocalizationIDs>().Retranslate();
		return true;
	}

	// Token: 0x06002C99 RID: 11417 RVA: 0x00102AA0 File Offset: 0x00100CA0
	private Func<GameObject, UIModalModel, bool> GetSetupGeneralDialogDelegate(string buttonText, string title, string body, bool cancelButtonEnabled)
	{
		return delegate(GameObject dialog, UIModalModel model)
		{
			UILabel component = GameObject.Find("Initializer_UIRoot/UI_GeneralConfirmation/Button_Confirm/Label_OK").GetComponent<UILabel>();
			component.text = buttonText;
			model.textTitle = title;
			model.PreLocalizedTextBody = body;
			return !cancelButtonEnabled;
		};
	}

	// Token: 0x06002C9A RID: 11418 RVA: 0x00102ADC File Offset: 0x00100CDC
	private IEnumerator ShowDialog(string buttonText, string title, string body, System.Action<eModalButtons> action, bool cancelButtonEnabled = true)
	{
		return this.SetupStartupDialog("UI_GeneralConfirmation", this.GetSetupGeneralDialogDelegate(buttonText, title, body, cancelButtonEnabled), action);
	}

	// Token: 0x06002C9B RID: 11419 RVA: 0x00102AF8 File Offset: 0x00100CF8
	private IEnumerator ShowPermissionsDialog(System.Action<eModalButtons> action)
	{
		return this.SetupStartupDialog("UI_GooglePermissions_Container", new Func<GameObject, UIModalModel, bool>(this.SetupPermissionsDialog), action);
	}

	// Token: 0x06002C9C RID: 11420 RVA: 0x00102B14 File Offset: 0x00100D14
	private IEnumerator WaitForMinSpace()
	{
		string zipDir = Zip.GetOutDir();
		while (DriveInfo.GetAvailableSpaceInBytes(zipDir) < 178257920m)
		{
			yield return Coroutines.Run(this.ShowDialog("ID_UI_OKAY", "ID_UI_ERROR", GlobalStringData.GetLocalizedString("ID_UI_NO_OTA_SPACE_BODY", true), delegate(eModalButtons result)
			{
				this._waitingForUser = false;
				this._uiPanel.alpha = 0f;
				this._uiPanel = null;
			}, true));
		}
		yield break;
	}

	// Token: 0x0400356B RID: 13675
	private const int kMinRequiredMemory = 178257920;

	// Token: 0x0400356C RID: 13676
	private List<ServerDefinition> _serverList;

	// Token: 0x0400356D RID: 13677
	private string _apiEndPoint;

	// Token: 0x0400356E RID: 13678
	private bool _appNeedsUpdate;

	// Token: 0x0400356F RID: 13679
	private string _storeUrl;

	// Token: 0x04003570 RID: 13680
	private UIPanel _uiPanel;

	// Token: 0x04003571 RID: 13681
	private bool _waitingForUser;
}
