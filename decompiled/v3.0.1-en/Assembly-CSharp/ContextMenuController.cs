using System;
using System.Collections;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200094F RID: 2383
public class ContextMenuController : FusionScreenUI
{
	// Token: 0x17000BE8 RID: 3048
	// (get) Token: 0x060047FD RID: 18429 RVA: 0x001730E8 File Offset: 0x001712E8
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000BE9 RID: 3049
	// (get) Token: 0x060047FE RID: 18430 RVA: 0x001730EC File Offset: 0x001712EC
	// (set) Token: 0x060047FF RID: 18431 RVA: 0x001730F4 File Offset: 0x001712F4
	public bool IsReady { get; private set; }

	// Token: 0x17000BEA RID: 3050
	// (get) Token: 0x06004800 RID: 18432 RVA: 0x00173100 File Offset: 0x00171300
	// (set) Token: 0x06004801 RID: 18433 RVA: 0x00173108 File Offset: 0x00171308
	public static ContextMenuController Current { get; private set; }

	// Token: 0x17000BEB RID: 3051
	// (get) Token: 0x06004802 RID: 18434 RVA: 0x00173110 File Offset: 0x00171310
	// (set) Token: 0x06004803 RID: 18435 RVA: 0x00173118 File Offset: 0x00171318
	public bool IsAtConfirmationStage { get; set; }

	// Token: 0x06004804 RID: 18436 RVA: 0x00173124 File Offset: 0x00171324
	public void OnBackgroundClick()
	{
		base.Close();
	}

	// Token: 0x17000BEC RID: 3052
	// (get) Token: 0x06004805 RID: 18437 RVA: 0x0017312C File Offset: 0x0017132C
	// (set) Token: 0x06004806 RID: 18438 RVA: 0x00173134 File Offset: 0x00171334
	public ContextMenuController.PlayerInfo Player { get; set; }

	// Token: 0x06004807 RID: 18439 RVA: 0x00173140 File Offset: 0x00171340
	protected void Awake()
	{
		ContextMenuController.Current = this;
	}

	// Token: 0x06004808 RID: 18440 RVA: 0x00173148 File Offset: 0x00171348
	protected override void OnDestroy()
	{
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
		if (ContextMenuController.Current == this)
		{
			ContextMenuController.Current = null;
		}
		base.OnDestroy();
		if (this.OnClose != null)
		{
			this.OnClose();
		}
	}

	// Token: 0x06004809 RID: 18441 RVA: 0x001731A0 File Offset: 0x001713A0
	public void SetMenu(ContextMenuController.eContextMenuMode mode, ContextMenuController.PlayerInfo playerInfo, Predicate<ContextMenuButton.eAction> actionPredicate = null)
	{
		this.IsAtConfirmationStage = false;
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
		this._panel = base.GetComponent<UIPanel>();
		this.Player = playerInfo;
		this._actionPredicate = actionPredicate;
		this._panel.alpha = 0f;
		switch (mode)
		{
		case ContextMenuController.eContextMenuMode.GlobalChatMenu:
		case ContextMenuController.eContextMenuMode.PartyChatMenu:
		case ContextMenuController.eContextMenuMode.FriendRequestListMenu:
			this.PopulateButtons(new ContextMenuButton.eAction[]
			{
				ContextMenuButton.eAction.PrivateChat,
				ContextMenuButton.eAction.AddFriend,
				ContextMenuButton.eAction.GuildInvite,
				ContextMenuButton.eAction.Inspect,
				ContextMenuButton.eAction.Mute,
				ContextMenuButton.eAction.Report
			});
			break;
		case ContextMenuController.eContextMenuMode.PrivateChatMenu:
			this.PopulateButtons(new ContextMenuButton.eAction[]
			{
				ContextMenuButton.eAction.AddFriend,
				ContextMenuButton.eAction.GuildInvite,
				ContextMenuButton.eAction.Inspect,
				ContextMenuButton.eAction.Mute,
				ContextMenuButton.eAction.Report
			});
			break;
		case ContextMenuController.eContextMenuMode.FriendsListMenu:
			this.PopulateButtons(new ContextMenuButton.eAction[]
			{
				ContextMenuButton.eAction.PrivateChat,
				ContextMenuButton.eAction.AddFriend,
				ContextMenuButton.eAction.GuildInvite,
				ContextMenuButton.eAction.Inspect,
				ContextMenuButton.eAction.Mute,
				ContextMenuButton.eAction.Report,
				ContextMenuButton.eAction.Remove
			});
			break;
		case ContextMenuController.eContextMenuMode.GuildOfficerMenu:
			this.PopulateButtons(new ContextMenuButton.eAction[]
			{
				ContextMenuButton.eAction.PrivateChat,
				ContextMenuButton.eAction.AddFriend,
				ContextMenuButton.eAction.Inspect,
				ContextMenuButton.eAction.Promote,
				ContextMenuButton.eAction.Demote,
				ContextMenuButton.eAction.Report,
				ContextMenuButton.eAction.Kick
			});
			break;
		case ContextMenuController.eContextMenuMode.LeaveGuildMenu:
			this.PopulateButtons(new ContextMenuButton.eAction[]
			{
				ContextMenuButton.eAction.LeaveGuild
			});
			break;
		case ContextMenuController.eContextMenuMode.GuildMemberMenu:
			this.PopulateButtons(new ContextMenuButton.eAction[]
			{
				ContextMenuButton.eAction.PrivateChat,
				ContextMenuButton.eAction.AddFriend,
				ContextMenuButton.eAction.Inspect,
				ContextMenuButton.eAction.Report
			});
			break;
		}
		base.StartCoroutine(this.WaitToActivateCoroutine());
	}

	// Token: 0x0600480A RID: 18442 RVA: 0x00173320 File Offset: 0x00171520
	public void PointAt(Vector3 pointPosition)
	{
		this.PointAtInternal(pointPosition, false);
	}

	// Token: 0x0600480B RID: 18443 RVA: 0x0017332C File Offset: 0x0017152C
	public void PointVerticalAt(Vector3 pointPosition)
	{
		this.PointAtInternal(pointPosition, true);
	}

	// Token: 0x0600480C RID: 18444 RVA: 0x00173338 File Offset: 0x00171538
	public void PopulateButtons(ContextMenuButton.eAction[] actions)
	{
		int num = -1;
		foreach (ContextMenuButton.eAction eAction in actions)
		{
			if (ContextMenuButton.CanDisplayAction(eAction, this.Player.playerId, this.Player.guildId) && (this._actionPredicate == null || this._actionPredicate(eAction)))
			{
				ContextMenuButton component = NGUITools.AddChild(this.grid.gameObject, this.baseButton).GetComponent<ContextMenuButton>();
				component.ButtonAction = eAction;
				component.transform.position = new Vector3(0f, (float)num, 0f);
				component.Controller = this;
				num--;
			}
		}
		this.bottomAnchor.position = new Vector3(0f, (float)num, 0f);
		this.baseButton.SetActive(false);
		base.StartCoroutine(this.WaitToActivateCoroutine());
	}

	// Token: 0x0600480D RID: 18445 RVA: 0x0017342C File Offset: 0x0017162C
	private void PointAtInternal(Vector3 pointPosition, bool isVertical)
	{
		this._isVertical = isVertical;
		this._pointPosition = pointPosition;
		this.FixPosition();
	}

	// Token: 0x0600480E RID: 18446 RVA: 0x00173444 File Offset: 0x00171644
	private IEnumerator WaitToActivateCoroutine()
	{
		yield return new WaitForEndOfFrame();
		this.grid.Reposition();
		yield return new WaitForEndOfFrame();
		this.FixPosition();
		this._panel.alpha = 1f;
		this.blocker.GetComponent<UIAnchor>().enabled = true;
		this.IsReady = true;
		yield break;
	}

	// Token: 0x0600480F RID: 18447 RVA: 0x00173460 File Offset: 0x00171660
	private void FixPosition()
	{
		Bounds bounds = NGUIMath.CalculateAbsoluteWidgetBounds(this.bg.transform);
		if (this._isVertical)
		{
			base.transform.position = this._pointPosition + new Vector3(0f, bounds.extents.y * 2f, 0f);
		}
		else
		{
			float num = (float)((!this._isLeft) ? -1 : 1);
			base.transform.position = this._pointPosition + new Vector3(num * (bounds.extents.x + 0.075f), bounds.extents.y, 0f);
		}
		this.FixBounds(false);
		this.FixBounds(true);
		if (this._isVertical)
		{
			this.downArrow.SetActive(true);
		}
		else
		{
			GameObject gameObject;
			if (UICamera.mainCamera.WorldToScreenPoint(this._pointPosition).x < (float)Screen.width / 2f)
			{
				gameObject = this.leftArrow;
				this._isLeft = true;
			}
			else
			{
				gameObject = this.rightArrow;
				this._isLeft = false;
			}
			gameObject.SetActive(true);
			gameObject.transform.position = new Vector3(gameObject.transform.position.x, this._pointPosition.y, gameObject.transform.position.z);
		}
	}

	// Token: 0x06004810 RID: 18448 RVA: 0x001735E8 File Offset: 0x001717E8
	private void FixBounds(bool min)
	{
		Camera mainCamera = UICamera.mainCamera;
		Bounds bounds = NGUIMath.CalculateAbsoluteWidgetBounds(this.bg.transform);
		Vector3 center = bounds.center;
		Vector3 a;
		if (min)
		{
			Vector3 position = mainCamera.WorldToScreenPoint(bounds.min);
			position.y = Mathf.Clamp(position.y, 0f, (float)mainCamera.pixelHeight);
			a = mainCamera.ScreenToWorldPoint(position) + bounds.extents;
		}
		else
		{
			Vector3 position2 = mainCamera.WorldToScreenPoint(bounds.max);
			position2.y = Mathf.Clamp(position2.y, 0f, (float)mainCamera.pixelHeight);
			a = mainCamera.ScreenToWorldPoint(position2) - bounds.extents;
		}
		float y = (a - center).y;
		base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + y, 0f);
	}

	// Token: 0x06004811 RID: 18449 RVA: 0x001736F8 File Offset: 0x001718F8
	private void OnBackButton(UnhandledBackButtonEvent evt)
	{
		evt.Use();
		base.Close();
	}

	// Token: 0x04004D3D RID: 19773
	public UIGrid grid;

	// Token: 0x04004D3E RID: 19774
	public GameObject baseButton;

	// Token: 0x04004D3F RID: 19775
	public Transform bottomAnchor;

	// Token: 0x04004D40 RID: 19776
	public GameObject rightArrow;

	// Token: 0x04004D41 RID: 19777
	public GameObject leftArrow;

	// Token: 0x04004D42 RID: 19778
	public GameObject downArrow;

	// Token: 0x04004D43 RID: 19779
	public GameObject blocker;

	// Token: 0x04004D44 RID: 19780
	public UIWidget bg;

	// Token: 0x04004D45 RID: 19781
	private Vector3 _pointPosition;

	// Token: 0x04004D46 RID: 19782
	private bool _isVertical;

	// Token: 0x04004D47 RID: 19783
	private bool _isLeft;

	// Token: 0x04004D48 RID: 19784
	private UIPanel _panel;

	// Token: 0x04004D49 RID: 19785
	private Predicate<ContextMenuButton.eAction> _actionPredicate;

	// Token: 0x04004D4A RID: 19786
	public Action OnClose;

	// Token: 0x02000950 RID: 2384
	public struct PlayerInfo
	{
		// Token: 0x06004812 RID: 18450 RVA: 0x00173708 File Offset: 0x00171908
		public PlayerInfo(Id playerId, string playerName)
		{
			this.playerId = playerId;
			this.playerName = playerName;
			this.guildId = null;
			this.guildRole = GuildMemberData.eRoleType.Unknown;
		}

		// Token: 0x06004813 RID: 18451 RVA: 0x00173728 File Offset: 0x00171928
		public PlayerInfo(Id playerId, string playerName, string guildId)
		{
			this.playerId = playerId;
			this.playerName = playerName;
			this.guildId = guildId;
			this.guildRole = GuildMemberData.eRoleType.Unknown;
		}

		// Token: 0x06004814 RID: 18452 RVA: 0x00173748 File Offset: 0x00171948
		public PlayerInfo(Id playerId, string playerName, string guildId, GuildMemberData.eRoleType guildRole)
		{
			this.playerId = playerId;
			this.playerName = playerName;
			this.guildId = guildId;
			this.guildRole = guildRole;
		}

		// Token: 0x04004D4F RID: 19791
		public Id playerId;

		// Token: 0x04004D50 RID: 19792
		public string playerName;

		// Token: 0x04004D51 RID: 19793
		public string guildId;

		// Token: 0x04004D52 RID: 19794
		public GuildMemberData.eRoleType guildRole;
	}

	// Token: 0x02000951 RID: 2385
	public enum eContextMenuMode
	{
		// Token: 0x04004D54 RID: 19796
		GlobalChatMenu,
		// Token: 0x04004D55 RID: 19797
		PartyChatMenu,
		// Token: 0x04004D56 RID: 19798
		PrivateChatMenu,
		// Token: 0x04004D57 RID: 19799
		FriendsListMenu,
		// Token: 0x04004D58 RID: 19800
		MultiplayerInviteMenu,
		// Token: 0x04004D59 RID: 19801
		GuildOfficerMenu,
		// Token: 0x04004D5A RID: 19802
		LeaveGuildMenu,
		// Token: 0x04004D5B RID: 19803
		GuildMemberMenu,
		// Token: 0x04004D5C RID: 19804
		FriendRequestListMenu
	}
}
