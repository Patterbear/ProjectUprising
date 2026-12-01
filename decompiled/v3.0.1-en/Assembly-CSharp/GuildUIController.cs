using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009B3 RID: 2483
public class GuildUIController : FusionScreenUI
{
	// Token: 0x140000CD RID: 205
	// (add) Token: 0x06004B3E RID: 19262 RVA: 0x00183C5C File Offset: 0x00181E5C
	// (remove) Token: 0x06004B3F RID: 19263 RVA: 0x00183C78 File Offset: 0x00181E78
	public event GuildUIController.ScreenSwitchedEventHandler OnScreenSwitched;

	// Token: 0x17000C5C RID: 3164
	// (get) Token: 0x06004B40 RID: 19264 RVA: 0x00183C94 File Offset: 0x00181E94
	public eGuildScreen ScreenState
	{
		get
		{
			return this._screenState;
		}
	}

	// Token: 0x17000C5D RID: 3165
	// (get) Token: 0x06004B41 RID: 19265 RVA: 0x00183C9C File Offset: 0x00181E9C
	public static GuildUIController Instance
	{
		get
		{
			return GuildUIController._instance;
		}
	}

	// Token: 0x17000C5E RID: 3166
	// (get) Token: 0x06004B42 RID: 19266 RVA: 0x00183CA4 File Offset: 0x00181EA4
	public static GuildManager GuildManager
	{
		get
		{
			return GuildUIController.Instance._guildManager;
		}
	}

	// Token: 0x17000C5F RID: 3167
	// (get) Token: 0x06004B43 RID: 19267 RVA: 0x00183CB0 File Offset: 0x00181EB0
	public static GuildConfigData GuildConfig
	{
		get
		{
			if (GuildUIController._guildConfig == null)
			{
				GuildUIController._guildConfig = new GuildConfigData(new Hashtable());
			}
			return GuildUIController._guildConfig;
		}
	}

	// Token: 0x06004B44 RID: 19268 RVA: 0x00183CD0 File Offset: 0x00181ED0
	public override bool TakeBackButtonAction()
	{
		if (base.AllowBackButtonAndClose)
		{
			this.OnBackButtonPressed();
			return true;
		}
		return false;
	}

	// Token: 0x06004B45 RID: 19269 RVA: 0x00183CE8 File Offset: 0x00181EE8
	public void OnBackButtonPressed()
	{
		if (!this._isBackArrow || !this._hasInfluenceButton)
		{
			base.Close();
		}
		else
		{
			this.CloseSubScreen();
			this.SetScreen(this._screenState, null);
		}
	}

	// Token: 0x06004B46 RID: 19270 RVA: 0x00183D2C File Offset: 0x00181F2C
	private void SetBackButtonSprite(bool isBackArrow)
	{
		if (this == null || this.backButton == null || this.influenceButton == null)
		{
			return;
		}
		this._isBackArrow = (!this._hasInfluenceButton || isBackArrow);
		this.backButton.SetActive(this._isBackArrow);
		this.influenceButton.SetActive(!this._isBackArrow);
	}

	// Token: 0x06004B47 RID: 19271 RVA: 0x00183DA8 File Offset: 0x00181FA8
	private void Awake()
	{
		GuildUIController._instance = this;
		this._guildManager = Hub.Instance.GetManager<GuildManager>();
		GuildManager guildManager = this._guildManager;
		guildManager.OnInvited = (EB.Action<GuildInvitationData>)Delegate.Combine(guildManager.OnInvited, new EB.Action<GuildInvitationData>(this.OnInvited));
		GuildManager guildManager2 = this._guildManager;
		guildManager2.OnLeft = (EB.Action)Delegate.Combine(guildManager2.OnLeft, new EB.Action(this.OnLeftGuild));
		GuildManager guildManager3 = this._guildManager;
		guildManager3.OnJoinApproved = (EB.Action)Delegate.Combine(guildManager3.OnJoinApproved, new EB.Action(this.OnJoinApproved));
		this.ConfigureButtons();
	}

	// Token: 0x06004B48 RID: 19272 RVA: 0x00183E48 File Offset: 0x00182048
	private void OnJoinApproved()
	{
		if (this._screenState == eGuildScreen.Create)
		{
			this.SetScreen(eGuildScreen.GuildDetails, null);
		}
	}

	// Token: 0x06004B49 RID: 19273 RVA: 0x00183E60 File Offset: 0x00182060
	private void Start()
	{
		Hub.Instance.GetManager<GuildManager>().GetConfig(delegate(eResponseCode err, GuildConfigData data)
		{
			if (err == eResponseCode.Success)
			{
				GuildUIController._guildConfig = data;
				if (this._currentScreen == null)
				{
					if (this._guildManager.CurrentGuild == null)
					{
						this.SetScreen(eGuildScreen.Find, null);
					}
					else
					{
						this.SetScreen(this.buttons[0].Screen, null);
					}
				}
			}
			else
			{
				DebugSystem.LogError("Fatal Guild Error, could not fetch config.");
				base.Close();
			}
		});
	}

	// Token: 0x06004B4A RID: 19274 RVA: 0x00183E80 File Offset: 0x00182080
	protected override void OnDestroy()
	{
		base.OnDestroy();
		GuildUIController._instance = null;
		if (this._guildManager != null)
		{
			GuildManager guildManager = this._guildManager;
			guildManager.OnInvited = (EB.Action<GuildInvitationData>)Delegate.Remove(guildManager.OnInvited, new EB.Action<GuildInvitationData>(this.OnInvited));
			GuildManager guildManager2 = this._guildManager;
			guildManager2.OnLeft = (EB.Action)Delegate.Remove(guildManager2.OnLeft, new EB.Action(this.OnLeftGuild));
			GuildManager guildManager3 = this._guildManager;
			guildManager3.OnJoinApproved = (EB.Action)Delegate.Remove(guildManager3.OnJoinApproved, new EB.Action(this.OnJoinApproved));
		}
	}

	// Token: 0x06004B4B RID: 19275 RVA: 0x00183F1C File Offset: 0x0018211C
	public void SetScreen(eGuildScreen screen, Hashtable parameters = null)
	{
		if (screen == eGuildScreen.Create && this._guildManager.CurrentGuild != null)
		{
			screen = eGuildScreen.GuildDetails;
		}
		if (this._subScreen != null)
		{
			this.CloseSubScreen();
		}
		if (this._currentScreen != null)
		{
			UnityEngine.Object.Destroy(this._currentScreen);
		}
		if (parameters == null)
		{
			parameters = new Hashtable();
		}
		this._screenState = screen;
		this._currentScreen = NGUITools.AddChild(this.currentScreenParent, this._screenState.GetPrefab());
		GuildTabContents component = this._currentScreen.GetComponent<GuildTabContents>();
		if (component != null)
		{
			component.guildUIController = this;
			component.AddScreenParameters(parameters);
		}
		this.SetTutorialPage(screen);
		this.UpdateExtraPanels();
		this.ConfigureButtons();
		if (this.OnScreenSwitched != null)
		{
			this.OnScreenSwitched(this._screenState);
		}
	}

	// Token: 0x06004B4C RID: 19276 RVA: 0x00183FFC File Offset: 0x001821FC
	public void SetTutorialPage(eGuildScreen screen)
	{
		this._tutorialComponent = base.GetComponent<TutorialComponent>();
		if (screen == eGuildScreen.Create)
		{
			this._tutorialComponent.SetPage(1);
		}
		if (screen == eGuildScreen.GuildDetails)
		{
			this._tutorialComponent.SetPage(0);
		}
		if (screen == eGuildScreen.Leaderboard)
		{
			this._tutorialComponent.SetPage(2);
		}
		if (screen == eGuildScreen.Find)
		{
			this._tutorialComponent.SetPage(3);
		}
	}

	// Token: 0x06004B4D RID: 19277 RVA: 0x00184060 File Offset: 0x00182260
	public void SetSubScreen(eGuildScreen screen, Hashtable parameters = null)
	{
		if (this._subScreen != null)
		{
			UnityEngine.Object.Destroy(this._subScreen);
		}
		if (parameters == null)
		{
			parameters = new Hashtable();
		}
		this._subScreenState = screen;
		if (screen == eGuildScreen.None)
		{
			this.SetBackButtonSprite(false);
			if (null != this._currentScreen)
			{
				this._currentScreen.SetActive(true);
				GuildTabContents component = this._currentScreen.GetComponent<GuildTabContents>();
				if (component != null)
				{
					component.OnScreenRestored();
				}
			}
		}
		else
		{
			this.SetBackButtonSprite(true);
			this._subScreen = NGUITools.AddChild(this.currentScreenParent, this._subScreenState.GetPrefab());
			GuildTabContents component2 = this._subScreen.GetComponent<GuildTabContents>();
			if (component2 != null)
			{
				component2.guildUIController = this;
				component2.isSubScreen = true;
				component2.AddScreenParameters(parameters);
			}
			if (null != this._currentScreen)
			{
				this._currentScreen.SetActive(false);
			}
		}
		this.UpdateExtraPanels();
		this.ConfigureButtons();
		this.SetTutorialPage(screen);
	}

	// Token: 0x06004B4E RID: 19278 RVA: 0x0018416C File Offset: 0x0018236C
	public void CloseSubScreen()
	{
		this.SetSubScreen(eGuildScreen.None, null);
	}

	// Token: 0x06004B4F RID: 19279 RVA: 0x00184178 File Offset: 0x00182378
	public void ConfigureButtons()
	{
		if (null != this.buttons[0])
		{
			if (this._guildManager.CurrentGuild == null)
			{
				this.buttons[0].Screen = eGuildScreen.Create;
			}
			else
			{
				this.buttons[0].Screen = eGuildScreen.GuildDetails;
			}
		}
		if (null != this.buttons[1])
		{
			this.buttons[1].Screen = eGuildScreen.Leaderboard;
		}
		if (null != this.buttons[2])
		{
			this.buttons[2].Screen = eGuildScreen.Find;
		}
		if (this.buttons.Length > 3 && this.buttons[3] != null)
		{
			this.buttons[3].Screen = eGuildScreen.Rewards;
			UIButton component = this.buttons[3].GetComponent<UIButton>();
			component.isEnabled = false;
		}
	}

	// Token: 0x06004B50 RID: 19280 RVA: 0x00184250 File Offset: 0x00182450
	public void GetActiveInvitations(System.Action<eResponseCode, List<GuildInvitationData>> callback)
	{
		if (this._activeInvitations != null)
		{
			callback(eResponseCode.Success, this._activeInvitations);
		}
		else
		{
			this._guildManager.GetInvitations(0, 20, delegate(eResponseCode err, int invitationCount, List<GuildInvitationData> invitations)
			{
				if (err.CheckAndShowModal(null))
				{
					this._activeInvitations = invitations;
				}
				callback(err, this._activeInvitations);
			});
		}
	}

	// Token: 0x06004B51 RID: 19281 RVA: 0x001842B0 File Offset: 0x001824B0
	public void OnInvited(GuildInvitationData invitation)
	{
		if (this._activeInvitations != null)
		{
			this._activeInvitations.Add(invitation);
		}
	}

	// Token: 0x06004B52 RID: 19282 RVA: 0x001842CC File Offset: 0x001824CC
	public void UpdateExtraPanels()
	{
		List<UIPanel> list = new List<UIPanel>();
		if (this._currentScreen != null)
		{
			list.AddRange(this._currentScreen.GetComponentsInChildren<UIPanel>());
		}
		if (this._subScreen != null)
		{
			list.AddRange(this._subScreen.GetComponentsInChildren<UIPanel>());
		}
		this.Window.SetExtraPanels(list, true);
	}

	// Token: 0x06004B53 RID: 19283 RVA: 0x00184330 File Offset: 0x00182530
	private void OnLeftGuild()
	{
		this.ConfigureButtons();
	}

	// Token: 0x06004B54 RID: 19284 RVA: 0x00184338 File Offset: 0x00182538
	public static void SubscribeToNotifications()
	{
		GuildManager manager = Hub.Instance.GetManager<GuildManager>();
		GuildManager guildManager = manager;
		guildManager.OnActivity = (EB.Action<GuildActivityData>)Delegate.Combine(guildManager.OnActivity, new EB.Action<GuildActivityData>(GuildUIController.OnGuildActivity));
	}

	// Token: 0x06004B55 RID: 19285 RVA: 0x00184374 File Offset: 0x00182574
	public static void UnsubscribeFromNotifications()
	{
		GuildManager manager = Hub.Instance.GetManager<GuildManager>();
		GuildManager guildManager = manager;
		guildManager.OnActivity = (EB.Action<GuildActivityData>)Delegate.Remove(guildManager.OnActivity, new EB.Action<GuildActivityData>(GuildUIController.OnGuildActivity));
	}

	// Token: 0x06004B56 RID: 19286 RVA: 0x001843B0 File Offset: 0x001825B0
	public static void OnGuildActivity(GuildActivityData activityData)
	{
		if (activityData.Action == GuildActivityData.eActivityType.Joined || activityData.Action == GuildActivityData.eActivityType.Promoted || activityData.Action == GuildActivityData.eActivityType.Kicked || activityData.Action == GuildActivityData.eActivityType.RankUp)
		{
			GeneralBarkLogic.CreateLevelBarkLocalized(activityData.ToLocalizedString(), 0f);
			if (activityData.Action == GuildActivityData.eActivityType.Joined && GuildUIController.Instance != null)
			{
				GuildUIController.Instance.ConfigureButtons();
			}
		}
	}

	// Token: 0x06004B57 RID: 19287 RVA: 0x00184424 File Offset: 0x00182624
	public static void ShowGuildDetails(string guildId, bool showInfluenceButton = true)
	{
		Hashtable hashtable = new Hashtable();
		hashtable["guildId"] = guildId;
		if (GuildUIController._instance == null)
		{
			UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/Guild/UI_Guild_Container", UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center), false);
			if (GuildUIController._instance != null)
			{
				GuildUIController._instance._hasInfluenceButton = showInfluenceButton;
				GuildUIController._instance.SetScreen(eGuildScreen.Leaderboard, null);
				GuildUIController._instance.SetSubScreen(eGuildScreen.GuildDetails, hashtable);
			}
		}
		else
		{
			GuildUIController._instance.SetSubScreen(eGuildScreen.GuildDetails, hashtable);
		}
	}

	// Token: 0x06004B58 RID: 19288 RVA: 0x001844B0 File Offset: 0x001826B0
	public static float GetGuildBuff(GuildRewardData.eBuffType buffType)
	{
		GuildManager manager = Hub.Instance.GetManager<GuildManager>();
		if (manager != null && manager.CurrentGuild != null)
		{
			GuildRankCurveData currentRank = manager.CurrentRank;
			switch (buffType)
			{
			case GuildRewardData.eBuffType.Sell:
				return (float)currentRank.SellBoost;
			case GuildRewardData.eBuffType.UltimateCharger:
				return (float)currentRank.UltimateChargerBoost;
			case GuildRewardData.eBuffType.GoldCollected:
				return (float)currentRank.GoldBoost;
			case GuildRewardData.eBuffType.SpiritXP:
				return (float)currentRank.SpiritXpBoost;
			case GuildRewardData.eBuffType.ItemMagicFind:
				return (float)currentRank.MagicFindBoost;
			}
		}
		return 0f;
	}

	// Token: 0x06004B59 RID: 19289 RVA: 0x00184530 File Offset: 0x00182730
	public static void GetXPSliderData(GuildData guild, out float sliderPercent, out string sliderString)
	{
		if (guild.Rank == Hub.Instance.GetManager<GuildManager>().Config.RankCurve.Count - 1)
		{
			sliderPercent = 1f;
			sliderString = GlobalStringData.GetLocalizedString("ID_UI_MAX", true);
		}
		else
		{
			int num = guild.XPForNextRank - guild.XPForCurrentRank;
			sliderPercent = (float)guild.XPSinceLastRank / (float)num;
			sliderString = string.Format(GlobalStringData.GetLocalizedString("ID_UI_AMT_OF_AMT", true), guild.XPSinceLastRank, num);
		}
	}

	// Token: 0x06004B5A RID: 19290 RVA: 0x001845BC File Offset: 0x001827BC
	public static string GetTimeAgoString(int time)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds((double)EB.Time.Since(EB.Time.FromPosixTime(time).ToLocalTime()));
		if ((float)timeSpan.Days >= 1f)
		{
			if ((float)timeSpan.Days == 1f)
			{
				return string.Format(GlobalStringData.GetLocalizedString("ID_UI_Guild_Time_Days_Singular", true), timeSpan.Days);
			}
			return string.Format(GlobalStringData.GetLocalizedString("ID_UI_Guild_Time_Days_Plural", true), timeSpan.Days);
		}
		else
		{
			if ((float)timeSpan.Hours >= 10f)
			{
				return string.Format(GlobalStringData.GetLocalizedString("ID_UI_Guild_Time_Hours", true), timeSpan.Hours);
			}
			if ((float)timeSpan.Hours <= 1f)
			{
				if (timeSpan.Minutes < 1)
				{
					return GlobalStringData.GetLocalizedString("ID_UI_Guild_Time_LessThanMinute", true);
				}
				return string.Format(GlobalStringData.GetLocalizedString("ID_UI_Guild_Time_Minutes", true), timeSpan.Minutes);
			}
			else
			{
				if ((float)timeSpan.Hours == 1f)
				{
					return string.Format(GlobalStringData.GetLocalizedString("ID_UI_Guild_Time_HoursMinutes_Singular", true), timeSpan.Hours, timeSpan.Minutes);
				}
				return string.Format(GlobalStringData.GetLocalizedString("ID_UI_Guild_Time_HoursMinutes_Plural", true), timeSpan.Hours, timeSpan.Minutes);
			}
		}
	}

	// Token: 0x04005025 RID: 20517
	public GameObject currentScreenParent;

	// Token: 0x04005026 RID: 20518
	public GuildTabButton[] buttons;

	// Token: 0x04005027 RID: 20519
	public GameObject influenceButton;

	// Token: 0x04005028 RID: 20520
	public GameObject backButton;

	// Token: 0x04005029 RID: 20521
	private bool _isBackArrow;

	// Token: 0x0400502A RID: 20522
	private bool _hasInfluenceButton = true;

	// Token: 0x0400502B RID: 20523
	private eGuildScreen _screenState;

	// Token: 0x0400502C RID: 20524
	private eGuildScreen _subScreenState = eGuildScreen.None;

	// Token: 0x0400502D RID: 20525
	private GameObject _currentScreen;

	// Token: 0x0400502E RID: 20526
	private GameObject _subScreen;

	// Token: 0x0400502F RID: 20527
	public bool tabBGValuesFromController;

	// Token: 0x04005030 RID: 20528
	public Color tabBGSelectedColor;

	// Token: 0x04005031 RID: 20529
	public Color tabBGSelectedDisabledColor;

	// Token: 0x04005032 RID: 20530
	public Color tabBGNormalColor;

	// Token: 0x04005033 RID: 20531
	public Color tabBGNormalDisabledColor;

	// Token: 0x04005034 RID: 20532
	public Color labelNormalColor = new Color(0.1764706f, 0.7176471f, 0.95686275f);

	// Token: 0x04005035 RID: 20533
	public Color labelSelectColor = Color.white;

	// Token: 0x04005036 RID: 20534
	private GuildManager _guildManager;

	// Token: 0x04005037 RID: 20535
	private TutorialComponent _tutorialComponent;

	// Token: 0x04005038 RID: 20536
	private List<GuildInvitationData> _activeInvitations;

	// Token: 0x04005039 RID: 20537
	private static GuildUIController _instance;

	// Token: 0x0400503A RID: 20538
	private static GuildConfigData _guildConfig;

	// Token: 0x02000BA9 RID: 2985
	// (Invoke) Token: 0x060059E0 RID: 23008
	public delegate void ScreenSwitchedEventHandler(eGuildScreen screen);
}
