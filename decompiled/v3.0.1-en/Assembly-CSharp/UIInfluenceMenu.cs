using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000AF3 RID: 2803
[Tutorial("Influence Menu", null, null, false, -1, null)]
public class UIInfluenceMenu : FusionScreenUI
{
	// Token: 0x060055B1 RID: 21937 RVA: 0x001B9C3C File Offset: 0x001B7E3C
	private void Awake()
	{
		this._guildManager = Hub.Instance.GetManager<GuildManager>();
		if (UIWindowingSystem.Instance != null)
		{
			UIWindowingSystem.Instance.onWindowOpens += this.OnScreenAction;
			UIWindowingSystem.Instance.onWindowCloses += this.OnScreenAction;
		}
		this._tutorialComponent = base.GetComponent<TutorialComponent>();
		if (this._tutorialComponent != null)
		{
			bool flag = this._guildManager.CurrentGuild != null;
			this._tutorialComponent.SetPage((!flag) ? 2 : 1);
		}
		UIInfluenceMenu.isActive = true;
	}

	// Token: 0x060055B2 RID: 21938 RVA: 0x001B9CE4 File Offset: 0x001B7EE4
	protected override void OnDestroy()
	{
		UIInfluenceMenu.isActive = false;
		base.OnDestroy();
		if (CharacterManager.Instance.CurrentCharacter != null && CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord.IsDirty)
		{
			CharacterManager.Instance.UpdateCharacter(CharacterManager.Instance.CurrentCharacter, true, null, true, false);
		}
		if (UIWindowingSystem.Instance != null)
		{
			UIWindowingSystem.Instance.onWindowOpens -= this.OnScreenAction;
			UIWindowingSystem.Instance.onWindowCloses -= this.OnScreenAction;
		}
	}

	// Token: 0x060055B3 RID: 21939 RVA: 0x001B9D7C File Offset: 0x001B7F7C
	public override void Show(bool isShowing, float uiFadeTime)
	{
		base.Show(isShowing, uiFadeTime);
		this.majordomoUIController.gameObject.SetActive(isShowing);
	}

	// Token: 0x060055B4 RID: 21940 RVA: 0x001B9D98 File Offset: 0x001B7F98
	private void Start()
	{
		this.Render();
	}

	// Token: 0x060055B5 RID: 21941 RVA: 0x001B9DA0 File Offset: 0x001B7FA0
	private void Render()
	{
		bool flag = this._guildManager.CurrentGuild != null;
		this.inCartelContainer.SetActive(flag);
		this.notInCartelContainer.SetActive(!flag);
		this.opportunitiesButton.isEnabled = GlobalUIData.Instance.canShowOpportunities.EvaluateCondition();
		this.opportunitiesSprite.spriteName = ((!this.opportunitiesButton.isEnabled) ? "SWK_Icon_LockedLocation" : "SWK_Icon_Opportunity");
		if (this._tutorialComponent != null)
		{
			this._tutorialComponent.SetPage((!flag) ? 2 : 1);
		}
		if (flag)
		{
			this.guildDetails.SetData(this._guildManager.CurrentGuild);
			this.majordomoUIController.Initialize(this._guildManager);
			this.majordomoPageUIController.Initialize(this._guildManager);
		}
	}

	// Token: 0x060055B6 RID: 21942 RVA: 0x001B9E88 File Offset: 0x001B8088
	public void OnJoinCartelClick()
	{
		UIInfluenceMenu.OpenCartelAndGoToScreen(eGuildScreen.Leaderboard);
	}

	// Token: 0x060055B7 RID: 21943 RVA: 0x001B9E90 File Offset: 0x001B8090
	public void OnCreateCartelClick()
	{
		UIInfluenceMenu.OpenCartelAndGoToScreen(eGuildScreen.Create);
	}

	// Token: 0x060055B8 RID: 21944 RVA: 0x001B9E98 File Offset: 0x001B8098
	public static void OpenCartelAndGoToScreen(eGuildScreen screen)
	{
		GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/Guild/UI_Guild_Container", UIHierarchyHelper.eUIType.NewPanel, null, false);
		if (null != gameObject)
		{
			GuildUIController component = gameObject.GetComponent<GuildUIController>();
			if (null != component)
			{
				component.SetScreen(screen, null);
			}
		}
	}

	// Token: 0x060055B9 RID: 21945 RVA: 0x001B9EE8 File Offset: 0x001B80E8
	private void OnScreenAction(Window window)
	{
		if (UIWindowingSystem.Instance.Topmost != null && UIWindowingSystem.Instance.Topmost.windowable != null && !(UIWindowingSystem.Instance.Topmost.windowable is TutorialControlSet) && !(UIWindowingSystem.Instance.Topmost.windowable is TutorialComponent) && !(UIWindowingSystem.Instance.Topmost.windowable is GeneralBarkLogic) && !(UIWindowingSystem.Instance.Topmost.windowable is ToastDialogueController))
		{
			this.majordomoUIController.gameObject.SetActive(UIWindowingSystem.Instance.Topmost == this.Window);
		}
		if (UIWindowingSystem.Instance.Topmost == this.Window)
		{
			this.Render();
		}
	}

	// Token: 0x04005A9F RID: 23199
	public static bool isActive;

	// Token: 0x04005AA0 RID: 23200
	public GuildDetailBarUIController guildDetails;

	// Token: 0x04005AA1 RID: 23201
	public InfluenceMajordomoUIController majordomoUIController;

	// Token: 0x04005AA2 RID: 23202
	public MajordomoPageUIController majordomoPageUIController;

	// Token: 0x04005AA3 RID: 23203
	public GameObject inCartelContainer;

	// Token: 0x04005AA4 RID: 23204
	public GameObject notInCartelContainer;

	// Token: 0x04005AA5 RID: 23205
	[Tutorial("Crew Runs Button", null, null, true, -1, null)]
	public GameObject crewRunsButton;

	// Token: 0x04005AA6 RID: 23206
	public UIButton opportunitiesButton;

	// Token: 0x04005AA7 RID: 23207
	public UISprite opportunitiesSprite;

	// Token: 0x04005AA8 RID: 23208
	private GuildManager _guildManager;

	// Token: 0x04005AA9 RID: 23209
	private TutorialComponent _tutorialComponent;
}
