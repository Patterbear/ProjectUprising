using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Rendering;
using EB.Replication;
using EB.Sparx;
using Fabric;
using UnityEngine;

// Token: 0x02000432 RID: 1074
public class GameEngine : MonoBehaviour
{
	// Token: 0x06002259 RID: 8793 RVA: 0x000D29D4 File Offset: 0x000D0BD4
	private GameEngine()
	{
	}

	// Token: 0x170004D3 RID: 1235
	// (get) Token: 0x0600225B RID: 8795 RVA: 0x000D2A14 File Offset: 0x000D0C14
	public Material outlineTargetMaterial
	{
		get
		{
			if (this._outlineTargetMaterialInstance == null)
			{
				this._outlineTargetMaterialInstance = new Material(this.outlineTargetMaterialRef.Value as Material);
			}
			return this._outlineTargetMaterialInstance;
		}
	}

	// Token: 0x170004D4 RID: 1236
	// (get) Token: 0x0600225C RID: 8796 RVA: 0x000D2A54 File Offset: 0x000D0C54
	public Material outlineNonNormalTargetMaterial
	{
		get
		{
			if (this._outlineNonNormalTargetMaterialInstance == null)
			{
				this._outlineNonNormalTargetMaterialInstance = new Material(this.outlineNonNormalTargetMaterialRef.Value as Material);
			}
			return this._outlineNonNormalTargetMaterialInstance;
		}
	}

	// Token: 0x170004D5 RID: 1237
	// (get) Token: 0x0600225D RID: 8797 RVA: 0x000D2A94 File Offset: 0x000D0C94
	public SelfSelectReticleComponent reticleTargetInstance
	{
		get
		{
			if (this._reticleTargetInstance == null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(this.reticleTargetRef.Value, Vector3.zero, Quaternion.identity) as GameObject;
				this._reticleTargetInstance = gameObject.GetComponent<SelfSelectReticleComponent>();
			}
			return this._reticleTargetInstance;
		}
	}

	// Token: 0x170004D6 RID: 1238
	// (get) Token: 0x0600225E RID: 8798 RVA: 0x000D2AE4 File Offset: 0x000D0CE4
	// (set) Token: 0x0600225F RID: 8799 RVA: 0x000D2AEC File Offset: 0x000D0CEC
	public bool ApiUpdateEnabled
	{
		get
		{
			return this._apiUpdateEnabled;
		}
		set
		{
			this._apiUpdateEnabled = value;
		}
	}

	// Token: 0x170004D7 RID: 1239
	// (get) Token: 0x06002260 RID: 8800 RVA: 0x000D2AF8 File Offset: 0x000D0CF8
	public static int InteractiveLayer
	{
		get
		{
			if (GameEngine._interactiveLayer == -1)
			{
				GameEngine._interactiveLayer = LayerMask.NameToLayer("Interactive");
			}
			return GameEngine._interactiveLayer;
		}
	}

	// Token: 0x170004D8 RID: 1240
	// (get) Token: 0x06002261 RID: 8801 RVA: 0x000D2B1C File Offset: 0x000D0D1C
	public int defaultLayer
	{
		get
		{
			return this._defaultLayer;
		}
	}

	// Token: 0x170004D9 RID: 1241
	// (get) Token: 0x06002262 RID: 8802 RVA: 0x000D2B24 File Offset: 0x000D0D24
	public static int TransparentFXLayer
	{
		get
		{
			if (GameEngine._transparentFXLayer == -1)
			{
				GameEngine._transparentFXLayer = LayerMask.NameToLayer("TransparentFX");
			}
			return GameEngine._transparentFXLayer;
		}
	}

	// Token: 0x170004DA RID: 1242
	// (get) Token: 0x06002263 RID: 8803 RVA: 0x000D2B48 File Offset: 0x000D0D48
	public int groundLayer
	{
		get
		{
			return this._groundLayer;
		}
	}

	// Token: 0x170004DB RID: 1243
	// (get) Token: 0x06002264 RID: 8804 RVA: 0x000D2B50 File Offset: 0x000D0D50
	public int obstacleLayer
	{
		get
		{
			return this._obstacleLayer;
		}
	}

	// Token: 0x170004DC RID: 1244
	// (get) Token: 0x06002265 RID: 8805 RVA: 0x000D2B58 File Offset: 0x000D0D58
	public int playerLayer
	{
		get
		{
			return this._playerLayer;
		}
	}

	// Token: 0x170004DD RID: 1245
	// (get) Token: 0x06002266 RID: 8806 RVA: 0x000D2B60 File Offset: 0x000D0D60
	public int enemyLayer
	{
		get
		{
			return this._enemyLayer;
		}
	}

	// Token: 0x170004DE RID: 1246
	// (get) Token: 0x06002267 RID: 8807 RVA: 0x000D2B68 File Offset: 0x000D0D68
	public int projectileLayer
	{
		get
		{
			return this._projectileLayer;
		}
	}

	// Token: 0x170004DF RID: 1247
	// (get) Token: 0x06002268 RID: 8808 RVA: 0x000D2B70 File Offset: 0x000D0D70
	public int enemyProjectileLayer
	{
		get
		{
			return this._enemyProjectileLayer;
		}
	}

	// Token: 0x170004E0 RID: 1248
	// (get) Token: 0x06002269 RID: 8809 RVA: 0x000D2B78 File Offset: 0x000D0D78
	public int inSceneUILayer
	{
		get
		{
			return this._inSceneUILayer;
		}
	}

	// Token: 0x170004E1 RID: 1249
	// (get) Token: 0x0600226A RID: 8810 RVA: 0x000D2B80 File Offset: 0x000D0D80
	public int interactableLayer
	{
		get
		{
			return this._interactableLayer;
		}
	}

	// Token: 0x170004E2 RID: 1250
	// (get) Token: 0x0600226B RID: 8811 RVA: 0x000D2B88 File Offset: 0x000D0D88
	public int nonInteractableLayer
	{
		get
		{
			return this._nonInteractableLayer;
		}
	}

	// Token: 0x170004E3 RID: 1251
	// (get) Token: 0x0600226C RID: 8812 RVA: 0x000D2B90 File Offset: 0x000D0D90
	public ChatListenerFusion ChatListener
	{
		get
		{
			if (this._chatListener == null)
			{
				this._chatListener = new ChatListenerFusion();
			}
			return this._chatListener;
		}
	}

	// Token: 0x170004E4 RID: 1252
	// (get) Token: 0x0600226D RID: 8813 RVA: 0x000D2BB0 File Offset: 0x000D0DB0
	public LoginListenerFusion LoginListener
	{
		get
		{
			if (this._loginListener == null)
			{
				this._loginListener = new LoginListenerFusion();
			}
			return this._loginListener;
		}
	}

	// Token: 0x170004E5 RID: 1253
	// (get) Token: 0x0600226E RID: 8814 RVA: 0x000D2BD0 File Offset: 0x000D0DD0
	public GameListenerFusion GameListener
	{
		get
		{
			if (this._gameListener == null)
			{
				this._gameListener = new GameListenerFusion();
			}
			return this._gameListener;
		}
	}

	// Token: 0x170004E6 RID: 1254
	// (get) Token: 0x0600226F RID: 8815 RVA: 0x000D2BF0 File Offset: 0x000D0DF0
	public PaymentsListenerFusion PaymentsListener
	{
		get
		{
			if (this._paymentsListener == null)
			{
				this._paymentsListener = new PaymentsListenerFusion();
			}
			return this._paymentsListener;
		}
	}

	// Token: 0x170004E7 RID: 1255
	// (get) Token: 0x06002270 RID: 8816 RVA: 0x000D2C10 File Offset: 0x000D0E10
	public InventoryListenerFusion InventoryListener
	{
		get
		{
			if (this._inventoryListener == null)
			{
				this._inventoryListener = new InventoryListenerFusion();
			}
			return this._inventoryListener;
		}
	}

	// Token: 0x170004E8 RID: 1256
	// (get) Token: 0x06002271 RID: 8817 RVA: 0x000D2C30 File Offset: 0x000D0E30
	public OTAListenerFusion OTAListener
	{
		get
		{
			if (this._otaListener == null)
			{
				this._otaListener = new OTAListenerFusion();
			}
			return this._otaListener;
		}
	}

	// Token: 0x170004E9 RID: 1257
	// (get) Token: 0x06002272 RID: 8818 RVA: 0x000D2C50 File Offset: 0x000D0E50
	public GameObject outlineTarget
	{
		get
		{
			return this._outlineTarget;
		}
	}

	// Token: 0x170004EA RID: 1258
	// (get) Token: 0x06002273 RID: 8819 RVA: 0x000D2C58 File Offset: 0x000D0E58
	public GameObject reticleTarget
	{
		get
		{
			return this._reticleTarget;
		}
	}

	// Token: 0x170004EB RID: 1259
	// (get) Token: 0x06002274 RID: 8820 RVA: 0x000D2C60 File Offset: 0x000D0E60
	public GameEngine.eOutlineColor OutlineColor
	{
		get
		{
			return this._outlineColor;
		}
	}

	// Token: 0x170004EC RID: 1260
	// (get) Token: 0x06002275 RID: 8821 RVA: 0x000D2C68 File Offset: 0x000D0E68
	// (set) Token: 0x06002276 RID: 8822 RVA: 0x000D2C70 File Offset: 0x000D0E70
	public bool AreBundlesAvailable { get; set; }

	// Token: 0x170004ED RID: 1261
	// (get) Token: 0x06002277 RID: 8823 RVA: 0x000D2C7C File Offset: 0x000D0E7C
	public static GameEngine Instance
	{
		get
		{
			if (GameEngine.instance == null)
			{
				DebugSystem.Log("GameEngine haven't been created yet. It needs to be the first GameObject create. It is at Initializer scene", "GameEngine", LogType.Error);
			}
			return GameEngine.instance;
		}
	}

	// Token: 0x170004EE RID: 1262
	// (get) Token: 0x06002278 RID: 8824 RVA: 0x000D2CA4 File Offset: 0x000D0EA4
	public static bool IsAvailable
	{
		get
		{
			return GameEngine.instance != null;
		}
	}

	// Token: 0x170004EF RID: 1263
	// (get) Token: 0x06002279 RID: 8825 RVA: 0x000D2CB4 File Offset: 0x000D0EB4
	public static bool IsShuttingDown
	{
		get
		{
			return GameEngine.shuttingDown;
		}
	}

	// Token: 0x170004F0 RID: 1264
	// (get) Token: 0x0600227A RID: 8826 RVA: 0x000D2CBC File Offset: 0x000D0EBC
	public IList<string> Levels
	{
		get
		{
			return Assets.Scenes;
		}
	}

	// Token: 0x170004F1 RID: 1265
	// (get) Token: 0x0600227B RID: 8827 RVA: 0x000D2CC4 File Offset: 0x000D0EC4
	// (set) Token: 0x0600227C RID: 8828 RVA: 0x000D2CCC File Offset: 0x000D0ECC
	public static bool HasHDAssets { get; set; }

	// Token: 0x170004F2 RID: 1266
	// (get) Token: 0x0600227D RID: 8829 RVA: 0x000D2CD4 File Offset: 0x000D0ED4
	// (set) Token: 0x0600227E RID: 8830 RVA: 0x000D2CDC File Offset: 0x000D0EDC
	public static bool HasSDAssets { get; set; }

	// Token: 0x0600227F RID: 8831 RVA: 0x000D2CE4 File Offset: 0x000D0EE4
	private static bool CalcUseHDAsset()
	{
		if (Assets.RequiresUnloadAssets())
		{
			return false;
		}
		if (Screen.dpi > 0f)
		{
			return Screen.dpi > (float)GameEngine.HDMinimumDPI;
		}
		int num = Mathf.Max(Screen.width, Screen.height);
		return num >= GameEngine.HDMinimumResolution;
	}

	// Token: 0x170004F3 RID: 1267
	// (get) Token: 0x06002280 RID: 8832 RVA: 0x000D2D38 File Offset: 0x000D0F38
	public static bool UseHDAssets
	{
		get
		{
			if (GameEngine.HasHDAssets != GameEngine.HasSDAssets)
			{
				return GameEngine.HasHDAssets;
			}
			return GameEngine.CalcUseHDAsset();
		}
	}

	// Token: 0x06002281 RID: 8833 RVA: 0x000D2D54 File Offset: 0x000D0F54
	private void Awake()
	{
		if (GameEngine.instance != null)
		{
			UnityEngine.Debug.LogError("There should be only one GameEngine object");
			UnityEngine.Object.Destroy(this);
			return;
		}
		if (Assets.RequiresUnloadAssets())
		{
			QualitySettings.masterTextureLimit = 1;
		}
		this._defaultLayer = LayerMask.NameToLayer("Default");
		this._groundLayer = LayerMask.NameToLayer("Ground");
		this._obstacleLayer = LayerMask.NameToLayer("Obstacle");
		this._playerLayer = LayerMask.NameToLayer("Player");
		this._enemyLayer = LayerMask.NameToLayer("Enemy");
		this._projectileLayer = LayerMask.NameToLayer("Projectile");
		this._enemyProjectileLayer = LayerMask.NameToLayer("EnemyProjectile");
		this._interactableLayer = LayerMask.NameToLayer("Interactable");
		this._nonInteractableLayer = LayerMask.NameToLayer("NonInteractive");
		this._inSceneUILayer = LayerMask.NameToLayer("InSceneUI");
		GameEngine.instance = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		this.InitializeSubSystems();
		DebugSystem.Log("Device reports DPI of " + Screen.dpi, "GameEngine", LogType.Log);
		DebugSystem.Log(string.Concat(new object[]
		{
			"Device reports resolution of ",
			Screen.width,
			"x",
			Screen.height
		}), "GameEngine", LogType.Log);
		DebugSystem.Log("Device is using " + ((!GameEngine.UseHDAssets) ? "SD" : "HD") + " assets!", "GameEngine", LogType.Log);
		global::EventManager.instance.AddListener<GameStateChangedEvent>(new global::EventManager.EventDelegate<GameStateChangedEvent>(this.OnGameStateChanged), 0);
		this._nextApiUpdate = UnityEngine.Time.time + 600f;
		this._sessionStart = EB.Time.Now;
		float num = (float)Screen.width / Screen.dpi;
		float num2 = (float)Screen.height / Screen.dpi;
		float num3 = Mathf.Sqrt(num * num + num2 * num2);
		int num4 = 0;
		while (num4 < this.OutlineSettings.Count && num4 < this.TabletOutlineSettings.Count)
		{
			if (num3 < 6f)
			{
				this.OutlineSettings[num4] = this.PhoneOutlineSettings[num4];
			}
			else if (num3 > 6f && num3 < 12f)
			{
				this.OutlineSettings[num4] = this.TabletOutlineSettings[num4];
				float num5 = Mathf.Abs(this.PhoneOutlineSettings[num4].OutlineWidth - this.TabletOutlineSettings[num4].OutlineWidth);
				this.OutlineSettings[num4].OutlineWidth = this.TabletOutlineSettings[num4].OutlineWidth + num5 * (12f - num3) / 6f;
			}
			num4++;
		}
	}

	// Token: 0x06002282 RID: 8834 RVA: 0x000D3018 File Offset: 0x000D1218
	private void InitializeSubSystems()
	{
		TexturePoolManager.kDestroyTextureOnEviction = true;
		base.gameObject.AddComponent<TexturePoolManager>();
		GameStateManager.Initialize();
		this.LoginListener.LoginEvent += this.OnLogIn;
		this.LoginListener.LogoffEvent += this.OnLogOff;
	}

	// Token: 0x06002283 RID: 8835 RVA: 0x000D306C File Offset: 0x000D126C
	private void OnLogIn()
	{
		if (null != Hub.Instance && Hub.Instance.LoginManager != null && Id.Null != Hub.Instance.LoginManager.LocalUserId)
		{
			this.SetCrittercismUsername();
		}
	}

	// Token: 0x06002284 RID: 8836 RVA: 0x000D30BC File Offset: 0x000D12BC
	private void OnLogOff(string error, Response response)
	{
		DebugSystem.Log("Receieved LogOff Event: " + error, "GameEngine", LogType.Log);
		UIUtils.ShowLoadingScreen(delegate
		{
			this.StartCoroutine(this.ReturnToLogin(null, error, response));
		}, null, null);
	}

	// Token: 0x06002285 RID: 8837 RVA: 0x000D3114 File Offset: 0x000D1314
	public void StartReturnToLoginCoroutine(string auth = null)
	{
		UIUtils.ShowLoadingScreen(delegate
		{
			this.StartCoroutine(this.ReturnToLogin(auth, null, null));
		}, null, null);
	}

	// Token: 0x06002286 RID: 8838 RVA: 0x000D3148 File Offset: 0x000D1348
	public IEnumerator ReturnToLogin(string auth = null, string customError = null, Response response = null)
	{
		UIWindowingSystem.Instance.CloseAllWindows(true);
		Assets.LoadLevel("Empty", null);
		if (this.OnReturnToLogin != null)
		{
			this.OnReturnToLogin();
		}
		while (Assets.IsLoadingScene)
		{
			yield return null;
		}
		bool showModal = !UserData.IsLoggedOut && auth == null;
		if (response != null && response.fatal && response.sessionError)
		{
			showModal = false;
		}
		if (showModal)
		{
			yield return base.StartCoroutine(this.WaitForUserToInitiateReLogin(customError));
		}
		GameStateManager.Instance.SetGameState<GameStateLogin>(delegate(GameStateLogin gameState)
		{
			gameState.Auth = auth;
		});
		yield break;
	}

	// Token: 0x06002287 RID: 8839 RVA: 0x000D3190 File Offset: 0x000D1390
	private IEnumerator WaitForUserToInitiateReLogin(string customError = null)
	{
		bool hasReloginBeenUserInitiated = false;
		UIModalModel modal = new UIModalModel();
		modal.visualStyle = eModalVisualStyle.GeneralConfirmation;
		modal.ShowOverLoadingScreen();
		if (string.IsNullOrEmpty(customError))
		{
			modal.PreLocalizedTextBody = GlobalStringData.GetLocalizedString("ID_UI_WOULD_YOU_LIKE_TO_LOG_BACK_IN", false);
		}
		else
		{
			modal.PreLocalizedTextBody = customError;
		}
		modal.textTitle = "ID_UI_LOG_BACK_IN";
		modal.action = delegate(eModalButtons button)
		{
			hasReloginBeenUserInitiated = true;
		};
		UIModalWindow window = modal.CreateAndShow();
		if (window != null)
		{
			window.onDestroyed += delegate()
			{
				hasReloginBeenUserInitiated = true;
			};
		}
		while (!hasReloginBeenUserInitiated)
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x06002288 RID: 8840 RVA: 0x000D31B4 File Offset: 0x000D13B4
	private void OnApplicationQuit()
	{
		GameEngine.shuttingDown = true;
		this.LogSessionEnd();
	}

	// Token: 0x06002289 RID: 8841 RVA: 0x000D31C4 File Offset: 0x000D13C4
	private void OnApplicationPause(bool paused)
	{
		this.ClearLocalNotifications();
		if (paused)
		{
			this.LogSessionEnd();
			this.ScheduleLocalNotifications();
			UIUtils._wasSpinnerShown = UIUtils._isSpinnerShowing;
			UIUtils.HidePlatformSpinner();
		}
		else
		{
			if (Hub.Instance != null && Hub.Instance.State == HubState.Connected)
			{
				this.CheckForSavedLastSession();
			}
			if (UIUtils._wasSpinnerShown)
			{
				UIUtils.ShowPlatformSpinner();
			}
			this._sessionStart = EB.Time.Now;
		}
		if (FabricManager.IsInitialised() && !GameVars.paused)
		{
			FabricManager fabricManager = FabricManager.Instance;
			if (fabricManager != null)
			{
				fabricManager.Pause(paused);
			}
		}
		this._localPlayerPausedStateChanged = true;
		this._localPlayerPauseState = paused;
	}

	// Token: 0x0600228A RID: 8842 RVA: 0x000D3278 File Offset: 0x000D1478
	public void CheckForSavedLastSession()
	{
		if (UserData.ShouldSaveSessionEvent)
		{
			Hashtable hashtable = new Hashtable();
			hashtable["login_time"] = UserData.LastSessionStart;
			hashtable["logout_time"] = UserData.LastSessionEnd;
			FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.SESSION, 1, hashtable, true);
			UserData.ShouldSaveSessionEvent = false;
			UserData.SerializePrefs();
		}
	}

	// Token: 0x0600228B RID: 8843 RVA: 0x000D32D4 File Offset: 0x000D14D4
	private void LogSessionEnd()
	{
		UserData.LastSessionStart = this._sessionStart;
		UserData.LastSessionEnd = EB.Time.Now;
		UserData.ShouldSaveSessionEvent = true;
		UserData.SerializePrefs();
	}

	// Token: 0x0600228C RID: 8844 RVA: 0x000D3304 File Offset: 0x000D1504
	private void ScheduleLocalNotifications()
	{
		DebugSystem.Log("Local Notifications", "Scheduling notifications", LogType.Log);
		NotificationsManager notificationsManager = (!(Hub.Instance != null)) ? null : Hub.Instance.GetManager<NotificationsManager>();
		if (notificationsManager == null || notificationsManager.State != SubSystemState.Connected || !GlobalUIData.WasLoaded)
		{
			return;
		}
		FusionMissionsManager manager = Hub.Instance.GetManager<FusionMissionsManager>();
		if (manager != null && manager.Missions != null && GlobalUIData.Instance.isSpiritMissionsAvailable.EvaluateCondition())
		{
			FusionMission fusionMission = null;
			foreach (FusionMission fusionMission2 in manager.Missions)
			{
				if (fusionMission2.Status == eMissionStatus.Started && fusionMission2.CompletedAt > EB.Time.Now)
				{
					notificationsManager.ScheduleClientLocalNotification("mission_complete", "mission_complete", GlobalStringData.GetLocalizedString("ID_UI_SPIRITMISSIONS_NOTIFICATION_COMPLETE", true), fusionMission2.CompletedAt, string.Empty, string.Empty, 1);
				}
				if (fusionMission2.Status == eMissionStatus.Added && fusionMission2.ExpiredAt > EB.Time.Now && (fusionMission == null || fusionMission2.ExpiredAt < fusionMission.ExpiredAt))
				{
					fusionMission = fusionMission2;
				}
			}
			if (fusionMission != null)
			{
				notificationsManager.ScheduleClientLocalNotification("mission_expired", "mission_expired", GlobalStringData.GetLocalizedString("ID_UI_SPIRITMISSIONS_NOTIFICATION_EXPIRED", true), fusionMission.ExpiredAt, string.Empty, string.Empty, 1);
			}
		}
		LocalNotificationManager.ScheduleGameNotifications();
		notificationsManager.ForceScheduleAllLocalNotifications();
	}

	// Token: 0x0600228D RID: 8845 RVA: 0x000D34B0 File Offset: 0x000D16B0
	private void ClearLocalNotifications()
	{
		if (Hub.Instance != null)
		{
			NotificationsManager manager = Hub.Instance.GetManager<NotificationsManager>();
			if (manager != null)
			{
				manager.RemoveAllClientLocalNotifications();
			}
		}
	}

	// Token: 0x0600228E RID: 8846 RVA: 0x000D34E4 File Offset: 0x000D16E4
	private void Update()
	{
		EB.Replication.Manager.Update();
		if (this.ApiUpdateEnabled && UnityEngine.Time.time > this._nextApiUpdate)
		{
			this._nextApiUpdate = UnityEngine.Time.time + 600f;
			this.CheckApi();
		}
		global::PerformanceManager.Instance.Update();
		PerFrameShaderCalculations.UpdateShaders();
		if (global::PerformanceManager.PlanarReflectionsEnabled)
		{
			EBPlanarReflectionManager.Instance.Render(Camera.main);
			if (Camera.main)
			{
				Shader.SetGlobalMatrix("_Camera2World", Camera.main.cameraToWorldMatrix);
			}
		}
		if (this._doMemoryWarning)
		{
			this.DoMemoryWarning();
		}
		if (this._localPlayerPausedStateChanged)
		{
			this._localPlayerPausedStateChanged = false;
			PlayerController playerController = global::PlayerManager.LocalPlayerController();
			if (playerController != null)
			{
				playerController.PausedStateChanged(this._localPlayerPauseState);
			}
			if (this._localPlayerPauseState)
			{
				this.DoMemoryWarning();
			}
		}
	}

	// Token: 0x0600228F RID: 8847 RVA: 0x000D35C8 File Offset: 0x000D17C8
	public void SetReticleTarget(GameObject inTarget)
	{
		if (this._reticleTarget == inTarget)
		{
			return;
		}
		if (inTarget == null)
		{
			if (null != this._reticleTargetInstance)
			{
				this.reticleTargetInstance.Hide();
			}
		}
		else
		{
			if (this._outlineTarget != null)
			{
				this.SetOutlineTarget(null, GameEngine.eOutlineColor.None);
			}
			this.reticleTargetInstance.transform.position = new Vector3(inTarget.transform.position.x, inTarget.transform.position.y, inTarget.transform.position.z);
			this.reticleTargetInstance.Show();
		}
		this._reticleTarget = inTarget;
	}

	// Token: 0x06002290 RID: 8848 RVA: 0x000D3690 File Offset: 0x000D1890
	public void SetOutlineTarget(GameObject inTarget, GameEngine.eOutlineColor color)
	{
		if (this._outlineTarget == inTarget)
		{
			return;
		}
		if (this._outlineTarget != null)
		{
			foreach (Renderer renderer in this._outlineTarget.GetComponentsInChildren<Renderer>())
			{
				if (!(renderer == null) && renderer.gameObject.layer != GameEngine.TransparentFXLayer)
				{
					Material[] sharedMaterials = renderer.sharedMaterials;
					bool flag = false;
					for (int j = 0; j < renderer.sharedMaterials.Length; j++)
					{
						if (renderer.sharedMaterials[j] != null && (renderer.sharedMaterials[j] == this.outlineTargetMaterial || renderer.sharedMaterials[j] == this.outlineNonNormalTargetMaterial))
						{
							flag = true;
						}
					}
					if (sharedMaterials.Length >= 1 && flag)
					{
						List<Material> list = new List<Material>();
						for (int k = 0; k < sharedMaterials.Length; k++)
						{
							if (sharedMaterials[k] != this.outlineTargetMaterial && sharedMaterials[k] != this.outlineNonNormalTargetMaterial)
							{
								list.Add(sharedMaterials[k]);
							}
						}
						renderer.sharedMaterials = list.ToArray();
					}
				}
			}
		}
		this._outlineTarget = inTarget;
		if (this._outlineTarget != null)
		{
			if (this._reticleTarget != null)
			{
				this.SetReticleTarget(null);
			}
			foreach (Renderer renderer2 in this._outlineTarget.GetComponentsInChildren<Renderer>())
			{
				if (!(renderer2 == null) && renderer2.gameObject.layer != GameEngine.TransparentFXLayer && !(renderer2.gameObject.GetComponent<ParticleSystem>() != null))
				{
					Material[] sharedMaterials2 = renderer2.sharedMaterials;
					bool flag2 = false;
					for (int m = 0; m < renderer2.sharedMaterials.Length; m++)
					{
						if (renderer2.sharedMaterials[m] != null && (renderer2.sharedMaterials[m] == this.outlineTargetMaterial || renderer2.sharedMaterials[m] == this.outlineNonNormalTargetMaterial))
						{
							flag2 = true;
						}
					}
					if (sharedMaterials2.Length <= 0 || !flag2)
					{
						List<Material> list2 = new List<Material>();
						for (int n = 0; n < sharedMaterials2.Length; n++)
						{
							list2.Add(sharedMaterials2[n]);
						}
						if (renderer2.gameObject.GetComponent<DestructibleComponent>() != null)
						{
							list2.Add(this.outlineNonNormalTargetMaterial);
						}
						else if (color == GameEngine.eOutlineColor.Friendly && this._outlineTarget.layer != LayerMask.NameToLayer("Player"))
						{
							if (this._outlineTarget.GetComponent<NPCStatsComponent>() == null)
							{
								list2.Add(this.outlineNonNormalTargetMaterial);
							}
							else
							{
								list2.Add(this.outlineTargetMaterial);
							}
						}
						else
						{
							list2.Add(this.outlineTargetMaterial);
						}
						renderer2.sharedMaterials = list2.ToArray();
						this.SetOutlineColor(color);
					}
				}
			}
		}
	}

	// Token: 0x06002291 RID: 8849 RVA: 0x000D39E8 File Offset: 0x000D1BE8
	public void SetOutlineColor(GameEngine.eOutlineColor color)
	{
		if (this._outlineColor == color)
		{
			return;
		}
		GameEngine.OutlineShaderSettings outlineShaderSettings = this.OutlineSettings[0];
		for (int i = 0; i < this.OutlineSettings.Count; i++)
		{
			if (this.OutlineSettings[i].OutlineType == color)
			{
				outlineShaderSettings = this.OutlineSettings[i];
				break;
			}
		}
		this.outlineTargetMaterial.SetColor("_OutlineColor", outlineShaderSettings.OutlineColor);
		this.outlineTargetMaterial.SetFloat("_Outline", outlineShaderSettings.OutlineWidth);
		this._outlineColor = color;
	}

	// Token: 0x06002292 RID: 8850 RVA: 0x000D3A88 File Offset: 0x000D1C88
	private void OnGameStateChanged(GameStateChangedEvent evt)
	{
		GameUtils.SetShaderDefaults();
	}

	// Token: 0x06002293 RID: 8851 RVA: 0x000D3A90 File Offset: 0x000D1C90
	public void ShowRequiredUpdateModal(string storeUrl)
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
		uimodalModel.ShowOverLoadingScreen();
		uimodalModel.textTitle = "ID_UI_MODAL_UPDATEREQUIRED_TITLE";
		uimodalModel.textBody = "ID_SPARX_ERROR_UPDATE_REQUIRED";
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_MODAL_UPDATEREQUIRED_BUTTON";
		uimodalModel.closeWindowOnAnswer = false;
		if (string.IsNullOrEmpty(storeUrl))
		{
			UIModalWindow uimodalWindow = uimodalModel.CreateAndShow();
			uimodalWindow.SetButtonsEnabled(eModalButtons.Accept | eModalButtons.Decline | eModalButtons.Cancel, false);
		}
		else
		{
			uimodalModel.action = delegate(eModalButtons button)
			{
				Application.OpenURL(storeUrl);
			};
			uimodalModel.CreateAndShow();
		}
	}

	// Token: 0x06002294 RID: 8852 RVA: 0x000D3B30 File Offset: 0x000D1D30
	public void CheckApiRequest(EB.Action<Response> callback, string requestFrom = null)
	{
		EndPoint endPoint;
		if (requestFrom != null)
		{
			endPoint = EndPointFactory.Create(requestFrom, default(EndPointOptions));
		}
		else
		{
			if (!(Hub.Instance != null))
			{
				return;
			}
			endPoint = Hub.Instance.ApiEndPoint;
		}
		Request request = endPoint.Get(string.Format("/public/api/{0}/{1}", GameEngine.GetApiPlatform(), EB.Version.GetVersion()));
		request.numRetries = 2;
		endPoint.Service(request, callback);
	}

	// Token: 0x06002295 RID: 8853 RVA: 0x000D3BA4 File Offset: 0x000D1DA4
	private void CheckApi()
	{
		this.CheckApiRequest(delegate(Response response)
		{
			if (response.sucessful)
			{
				string value = Dot.String("api.url", response.hashtable, string.Empty);
				if (string.IsNullOrEmpty(value))
				{
					this.ShowRequiredUpdateModal(Dot.String("api.storeUrl", response.hashtable, string.Empty));
				}
			}
		}, null);
	}

	// Token: 0x06002296 RID: 8854 RVA: 0x000D3BBC File Offset: 0x000D1DBC
	private static string GetApiPlatform()
	{
		return "android";
	}

	// Token: 0x06002297 RID: 8855 RVA: 0x000D3BC4 File Offset: 0x000D1DC4
	private void SetCrittercismUsername()
	{
		string str = Hub.Instance.LoginManager.LocalUserId.ToString();
		DebugSystem.Log("Setting Crittercism username to " + str, "GameEngine", LogType.Log);
	}

	// Token: 0x06002298 RID: 8856 RVA: 0x000D3BFC File Offset: 0x000D1DFC
	public void ReceivedMemoryWarning(string message)
	{
		this._doMemoryWarning = true;
	}

	// Token: 0x06002299 RID: 8857 RVA: 0x000D3C08 File Offset: 0x000D1E08
	public void DoMemoryWarning()
	{
		this._doMemoryWarning = false;
		if (this._lastMemoryWarning == 0f || UnityEngine.Time.time - this._lastMemoryWarning >= 60f)
		{
			DebugSystem.LogWarning("MemoryWarningThreshold exceeded: Flushing unused resources and forcing garbage collect mem=" + FusionMemory.Memory());
			this._lastMemoryWarning = UnityEngine.Time.time;
			ObjectManager.instance.FreeMemory();
			UIDrawCall.ReleaseInactive();
			if (TexturePoolManager.Instance != null)
			{
				TexturePoolManager.Instance.ForceEvict();
			}
			Assets.UnloadUnusedAssets();
			Assets.UnloadDynamicBundles();
			GC.Collect();
		}
	}

	// Token: 0x0600229A RID: 8858 RVA: 0x000D3CA0 File Offset: 0x000D1EA0
	public void ApplicationQuit()
	{
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
		{
			using (AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity"))
			{
				@static.Call("finish", new object[0]);
			}
		}
	}

	// Token: 0x0600229B RID: 8859 RVA: 0x000D3D30 File Offset: 0x000D1F30
	public void Preload()
	{
		this.outlineTargetMaterialRef.Preload();
		this.outlineNonNormalTargetMaterialRef.Preload();
	}

	// Token: 0x04002EC9 RID: 11977
	private const float ApiUpdateInterval = 600f;

	// Token: 0x04002ECA RID: 11978
	private const float MemoryWarningThreshold = 60f;

	// Token: 0x04002ECB RID: 11979
	private const int LayerNotSet = -1;

	// Token: 0x04002ECC RID: 11980
	[ResourcesReference(typeof(Material), false)]
	public ResourcesReference outlineTargetMaterialRef;

	// Token: 0x04002ECD RID: 11981
	private Material _outlineTargetMaterialInstance;

	// Token: 0x04002ECE RID: 11982
	[ResourcesReference(typeof(Material), false)]
	public ResourcesReference outlineNonNormalTargetMaterialRef;

	// Token: 0x04002ECF RID: 11983
	private Material _outlineNonNormalTargetMaterialInstance;

	// Token: 0x04002ED0 RID: 11984
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference reticleTargetRef;

	// Token: 0x04002ED1 RID: 11985
	private SelfSelectReticleComponent _reticleTargetInstance;

	// Token: 0x04002ED2 RID: 11986
	public List<GameEngine.OutlineShaderSettings> OutlineSettings;

	// Token: 0x04002ED3 RID: 11987
	public List<GameEngine.OutlineShaderSettings> PhoneOutlineSettings;

	// Token: 0x04002ED4 RID: 11988
	public List<GameEngine.OutlineShaderSettings> TabletOutlineSettings;

	// Token: 0x04002ED5 RID: 11989
	public static int HDMinimumDPI = 200;

	// Token: 0x04002ED6 RID: 11990
	public static int HDMinimumResolution = 960;

	// Token: 0x04002ED7 RID: 11991
	private float _nextApiUpdate;

	// Token: 0x04002ED8 RID: 11992
	private bool _apiUpdateEnabled = true;

	// Token: 0x04002ED9 RID: 11993
	private int _sessionStart;

	// Token: 0x04002EDA RID: 11994
	private float _lastMemoryWarning;

	// Token: 0x04002EDB RID: 11995
	private static GameEngine instance;

	// Token: 0x04002EDC RID: 11996
	private static bool shuttingDown;

	// Token: 0x04002EDD RID: 11997
	private bool _doMemoryWarning;

	// Token: 0x04002EDE RID: 11998
	private bool _localPlayerPausedStateChanged;

	// Token: 0x04002EDF RID: 11999
	private bool _localPlayerPauseState;

	// Token: 0x04002EE0 RID: 12000
	private static int _interactiveLayer = -1;

	// Token: 0x04002EE1 RID: 12001
	private int _defaultLayer;

	// Token: 0x04002EE2 RID: 12002
	private static int _transparentFXLayer = -1;

	// Token: 0x04002EE3 RID: 12003
	private int _groundLayer;

	// Token: 0x04002EE4 RID: 12004
	private int _obstacleLayer;

	// Token: 0x04002EE5 RID: 12005
	private int _playerLayer;

	// Token: 0x04002EE6 RID: 12006
	private int _enemyLayer;

	// Token: 0x04002EE7 RID: 12007
	private int _projectileLayer;

	// Token: 0x04002EE8 RID: 12008
	private int _enemyProjectileLayer;

	// Token: 0x04002EE9 RID: 12009
	private int _inSceneUILayer;

	// Token: 0x04002EEA RID: 12010
	private int _interactableLayer;

	// Token: 0x04002EEB RID: 12011
	private int _nonInteractableLayer;

	// Token: 0x04002EEC RID: 12012
	private ChatListenerFusion _chatListener;

	// Token: 0x04002EED RID: 12013
	private LoginListenerFusion _loginListener;

	// Token: 0x04002EEE RID: 12014
	private GameListenerFusion _gameListener;

	// Token: 0x04002EEF RID: 12015
	private PaymentsListenerFusion _paymentsListener;

	// Token: 0x04002EF0 RID: 12016
	private InventoryListenerFusion _inventoryListener;

	// Token: 0x04002EF1 RID: 12017
	private OTAListenerFusion _otaListener;

	// Token: 0x04002EF2 RID: 12018
	public GameObject _outlineTarget;

	// Token: 0x04002EF3 RID: 12019
	private GameObject _reticleTarget;

	// Token: 0x04002EF4 RID: 12020
	private GameEngine.eOutlineColor _outlineColor;

	// Token: 0x04002EF5 RID: 12021
	public System.Action OnReturnToLogin;

	// Token: 0x02000433 RID: 1075
	public enum eOutlineColor
	{
		// Token: 0x04002EFA RID: 12026
		None,
		// Token: 0x04002EFB RID: 12027
		EnemyInRange,
		// Token: 0x04002EFC RID: 12028
		EnemyOutOfRange,
		// Token: 0x04002EFD RID: 12029
		Friendly,
		// Token: 0x04002EFE RID: 12030
		LocalPlayer,
		// Token: 0x04002EFF RID: 12031
		OtherPlayer
	}

	// Token: 0x02000434 RID: 1076
	public enum ResolutionType
	{
		// Token: 0x04002F01 RID: 12033
		Default,
		// Token: 0x04002F02 RID: 12034
		SD,
		// Token: 0x04002F03 RID: 12035
		HD
	}

	// Token: 0x02000435 RID: 1077
	[System.Serializable]
	public class OutlineShaderSettings
	{
		// Token: 0x04002F04 RID: 12036
		public float OutlineWidth;

		// Token: 0x04002F05 RID: 12037
		public Color OutlineColor;

		// Token: 0x04002F06 RID: 12038
		public GameEngine.eOutlineColor OutlineType;
	}
}
