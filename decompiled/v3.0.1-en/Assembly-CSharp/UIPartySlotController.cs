using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000AFE RID: 2814
public class UIPartySlotController : MonoBehaviour
{
	// Token: 0x17000DB6 RID: 3510
	// (get) Token: 0x0600561F RID: 22047 RVA: 0x001BB8BC File Offset: 0x001B9ABC
	public bool HasPartyMemberOrInvitee
	{
		get
		{
			return this._partyMemberData != null || this._inviteeData != null;
		}
	}

	// Token: 0x06005620 RID: 22048 RVA: 0x001BB8D8 File Offset: 0x001B9AD8
	private void Awake()
	{
		if (!this.isDungeonReadyUIScreen)
		{
			this._arrowObject.SetActive(false);
			this._statusLabel.gameObject.SetActive(false);
			this._healthBar.gameObject.SetActive(false);
			this.chatBubble.gameObject.SetActive(false);
			this._chatManager = Hub.Instance.GetManager<FusionChatManager>();
		}
		this._acceptObject.SetActive(false);
		this._playerPortraitObject.SetActive(false);
		this._outlineObject.SetActive(true);
		this._declineObject.SetActive(false);
		this._pendingObject.SetActive(false);
		this._partyLeaderObject.SetActive(false);
		this._blockedTemporaryObject.SetActive(false);
		this._blockedPermanentObject.SetActive(false);
		this._levelLabel.gameObject.SetActive(false);
		this._levelBadge.SetActive(false);
	}

	// Token: 0x06005621 RID: 22049 RVA: 0x001BB9BC File Offset: 0x001B9BBC
	public void OnEnable()
	{
		GameEngine.Instance.GameListener.PlayerJoinedEvent += this.OnPlayerJoined;
		GameEngine.Instance.GameListener.PlayerLeftEvent += this.OnPlayerLeft;
		MultiplayerSession.PlayerReadyStateUpdatedEvent += this.UpdateReadyState;
		if (this._chatManager != null)
		{
			FusionChatManager chatManager = this._chatManager;
			chatManager.OnPartyChat = (EB.Action<PartyChatData>)Delegate.Combine(chatManager.OnPartyChat, new EB.Action<PartyChatData>(this.OnPartyChat));
		}
	}

	// Token: 0x06005622 RID: 22050 RVA: 0x001BBA44 File Offset: 0x001B9C44
	public void OnDisable()
	{
		GameEngine.Instance.GameListener.PlayerJoinedEvent -= this.OnPlayerJoined;
		GameEngine.Instance.GameListener.PlayerLeftEvent -= this.OnPlayerLeft;
		MultiplayerSession.PlayerReadyStateUpdatedEvent -= this.UpdateReadyState;
		if (this._chatManager != null)
		{
			FusionChatManager chatManager = this._chatManager;
			chatManager.OnPartyChat = (EB.Action<PartyChatData>)Delegate.Remove(chatManager.OnPartyChat, new EB.Action<PartyChatData>(this.OnPartyChat));
		}
	}

	// Token: 0x06005623 RID: 22051 RVA: 0x001BBACC File Offset: 0x001B9CCC
	private void OnPlayerLeft(Game game, Player player)
	{
		if (this._partyMemberData != null && player.UserId == this._partyMemberData.UserId)
		{
			this._declineObject.SetActive(false);
			this._acceptObject.SetActive(false);
			this._pendingObject.SetActive(false);
			this._partyLeaderObject.SetActive(false);
			this._blockedTemporaryObject.SetActive(false);
			this._blockedPermanentObject.SetActive(false);
			if (GameStateManager.Instance.State == eGameState.Dungeon)
			{
				this._statusLabel.gameObject.SetActive(false);
				this._healthBar.gameObject.SetActive(false);
			}
			this._levelLabel.gameObject.SetActive(false);
			this._levelBadge.SetActive(false);
		}
	}

	// Token: 0x06005624 RID: 22052 RVA: 0x001BBB98 File Offset: 0x001B9D98
	private void OnPartyChat(PartyChatData data)
	{
		if (data == null || this._partyMemberData == null)
		{
			return;
		}
		if (data.FromUserid == this._partyMemberData.UserId)
		{
			this.chatBubble.ShowChat(data.Message);
		}
	}

	// Token: 0x06005625 RID: 22053 RVA: 0x001BBBE4 File Offset: 0x001B9DE4
	private void OnPlayerJoined(Game game, Player player)
	{
		if (this._partyMemberData != null && player.UserId == this._partyMemberData.UserId)
		{
			this.ShowLevelBadge(player);
			if (this.chatBubble != null)
			{
				this.chatBubble.PlayerId = player.UserId;
			}
		}
	}

	// Token: 0x06005626 RID: 22054 RVA: 0x001BBC40 File Offset: 0x001B9E40
	public void SetPartyMember(PartyMemberData memberData, bool isLeader)
	{
		if (!this.HasPartyMemberOrInvitee)
		{
			this._partyMemberData = memberData;
			this._outlineObject.SetActive(false);
			this._playerPortraitObject.SetActive(true);
			this._playerIcon.SetPlayerID(this._partyMemberData.UserId);
			this._isLeader = isLeader;
			if (GameStateManager.Instance.State == eGameState.Dungeon)
			{
				this._partyLeaderObject.SetActive(false);
				this._dungeonPartyLeaderObject.SetActive(isLeader);
			}
			else
			{
				this._dungeonPartyLeaderObject.SetActive(false);
				this._partyLeaderObject.SetActive(isLeader);
			}
			this._playerIcon.SetAlpha(1f);
			this.UpdateReadyState();
			if (Hub.Instance.GameManager.Game != null)
			{
				Player player = Hub.Instance.GameManager.Game.GetPlayer(this._partyMemberData.UserId);
				this.ShowLevelBadge(player);
			}
			base.gameObject.SetActive(true);
			base.StartCoroutine(this.StartHealthBarUpdates());
		}
	}

	// Token: 0x06005627 RID: 22055 RVA: 0x001BBD44 File Offset: 0x001B9F44
	public void SetInvitee(PartyInviteeData inviteeData)
	{
		if (!this.HasPartyMemberOrInvitee)
		{
			this._inviteeData = inviteeData;
			this._outlineObject.SetActive(false);
			this._playerPortraitObject.SetActive(true);
			this._playerIcon.SetPlayerID(this._inviteeData.InviteeUserId);
			this._isLeader = false;
			this._partyLeaderObject.SetActive(false);
			this._dungeonPartyLeaderObject.SetActive(false);
			this._playerIcon.SetAlpha(0.5f);
			this.UpdateReadyState();
		}
	}

	// Token: 0x06005628 RID: 22056 RVA: 0x001BBDC8 File Offset: 0x001B9FC8
	public void Clear()
	{
		if (this != null)
		{
			this._partyMemberData = null;
			this._inviteeData = null;
			this._outlineObject.SetActive(true);
			this._declineObject.SetActive(false);
			this._playerPortraitObject.SetActive(false);
			this._partyLeaderObject.SetActive(false);
			this._blockedTemporaryObject.SetActive(false);
			this._blockedPermanentObject.SetActive(false);
			this._levelLabel.gameObject.SetActive(false);
			this._levelBadge.SetActive(false);
			if (this._healthBar != null)
			{
				this._healthBar.gameObject.SetActive(false);
			}
			this.UpdateReadyState();
		}
	}

	// Token: 0x06005629 RID: 22057 RVA: 0x001BBE7C File Offset: 0x001BA07C
	public void UpdateReadyState()
	{
		if (this._isLeader || this._partyMemberData == null || GameStateManager.Instance.State == eGameState.Dungeon)
		{
			this._invitedIconObject.SetActive(this._inviteeData != null);
			this._pendingObject.SetActive(false);
			this._acceptObject.SetActive(false);
			this._declineObject.SetActive(false);
			this._blockedTemporaryObject.SetActive(false);
			this._blockedPermanentObject.SetActive(false);
		}
		else
		{
			this._invitedIconObject.SetActive(false);
			this._pendingObject.SetActive(false);
			this._acceptObject.SetActive(false);
			this._declineObject.SetActive(false);
			this._blockedTemporaryObject.SetActive(false);
			this._blockedPermanentObject.SetActive(false);
			switch (MultiplayerSession.GetPlayerReadyState(this._partyMemberData.UserId))
			{
			case MultiplayerSession.eReadyState.NotConnected:
				this._pendingObject.SetActive(true);
				break;
			case MultiplayerSession.eReadyState.Preparing:
				this._pendingObject.SetActive(true);
				break;
			case MultiplayerSession.eReadyState.Ready:
				this._acceptObject.SetActive(true);
				break;
			case MultiplayerSession.eReadyState.NotEnoughStamina:
			case MultiplayerSession.eReadyState.TooManySpirits:
			case MultiplayerSession.eReadyState.TooManyItems:
			case MultiplayerSession.eReadyState.NotEnoughMetaPower:
				this._blockedTemporaryObject.SetActive(true);
				break;
			case MultiplayerSession.eReadyState.NeverEnoughStamina:
				this._blockedPermanentObject.SetActive(true);
				break;
			}
		}
	}

	// Token: 0x0600562A RID: 22058 RVA: 0x001BBFE4 File Offset: 0x001BA1E4
	public void OnClick()
	{
		Id partyLeader = PartyHandler.PartyLeader;
		if (this.isDungeonReadyUIScreen && (Id.Null == partyLeader || Hub.Instance.LoginManager.LocalUserId == partyLeader))
		{
			DungeonReadyUI.Instance.OnInviteFriends();
		}
	}

	// Token: 0x0600562B RID: 22059 RVA: 0x001BC038 File Offset: 0x001BA238
	public void HideQuickChatBubble()
	{
		if (this.chatBubble != null)
		{
			this.chatBubble.Hide();
		}
	}

	// Token: 0x0600562C RID: 22060 RVA: 0x001BC058 File Offset: 0x001BA258
	public void Update()
	{
		if (this.isDungeonReadyUIScreen)
		{
			return;
		}
		GameObject gameObject = global::PlayerManager.LocalPlayerGameObject();
		if (this._arrowTrackedObject != null && Camera.main != null && gameObject != null)
		{
			Vector3 a = Camera.main.WorldToViewportPoint(this._arrowTrackedObject.transform.position);
			if (a.z < 0f)
			{
				a.x *= -1f;
				a.y *= -1f;
			}
			a.z = 0f;
			if (a.x >= 0f && a.y >= 0f && a.x <= 1f && a.y <= 1f)
			{
				if (this._arrowObject.activeSelf)
				{
					this._arrowObject.SetActive(false);
				}
			}
			else
			{
				if (!this._arrowObject.activeSelf)
				{
					this._arrowObject.SetActive(true);
				}
				Vector3 b = Camera.main.WorldToViewportPoint(gameObject.transform.position);
				b.z = 0f;
				Vector3 toDirection = a - b;
				toDirection.Normalize();
				this._arrowObject.transform.rotation = Quaternion.FromToRotation(Vector3.left, toDirection);
			}
		}
	}

	// Token: 0x0600562D RID: 22061 RVA: 0x001BC1D0 File Offset: 0x001BA3D0
	private IEnumerator StartHealthBarUpdates()
	{
		if (GameStateManager.Instance.State != eGameState.Dungeon)
		{
			yield break;
		}
		WaitForSeconds waitForOneSecond = new WaitForSeconds(1f);
		this._statusLabel.gameObject.SetActive(true);
		this._statusLabel.text = "ID_UI_LOADING";
		float _startSearchTime = UnityEngine.Time.time;
		StatsComponent stats = null;
		while (stats == null)
		{
			yield return waitForOneSecond;
			stats = this.FindStatsComponent();
			if (UnityEngine.Time.time > _startSearchTime + 10f)
			{
				this._statusLabel.gameObject.SetActive(false);
				this._healthBar.gameObject.SetActive(false);
				yield break;
			}
		}
		this._statusLabel.gameObject.SetActive(false);
		this._arrowTrackedObject = stats.gameObject;
		this._maxHitPoints = stats.MaxHitPoints.Value;
		this._healthBar.gameObject.SetActive(true);
		stats.onHitPointsChange += this.OnHitPointsChange;
		yield break;
	}

	// Token: 0x0600562E RID: 22062 RVA: 0x001BC1EC File Offset: 0x001BA3EC
	private void OnHitPointsChange(float newHitPoints, bool crit)
	{
		if (this.HasPartyMemberOrInvitee)
		{
			this._healthBar.value = ((this._maxHitPoints != 0f) ? (newHitPoints / this._maxHitPoints) : 0f);
			if (newHitPoints <= 0f)
			{
				this._statusLabel.gameObject.SetActive(true);
				this._statusLabel.text = "ID_UI_PLAYERSTATUS_DEAD";
				this._playerIcon.SetAlpha(0.5f);
			}
			else if (this._statusLabel.gameObject.activeSelf)
			{
				this._statusLabel.gameObject.SetActive(false);
				this._playerIcon.SetAlpha(1f);
			}
		}
	}

	// Token: 0x0600562F RID: 22063 RVA: 0x001BC2A8 File Offset: 0x001BA4A8
	private StatsComponent FindStatsComponent()
	{
		if (this._partyMemberData == null || Hub.Instance.GameManager.Game == null)
		{
			return null;
		}
		Player player = Hub.Instance.GameManager.Game.GetPlayer(this._partyMemberData.UserId);
		if (player == null)
		{
			return null;
		}
		PlayerController playerController = global::PlayerManager.GetPlayerController(player);
		if (playerController == null)
		{
			return null;
		}
		return playerController.Stats;
	}

	// Token: 0x06005630 RID: 22064 RVA: 0x001BC31C File Offset: 0x001BA51C
	private void ShowLevelBadge(Player player)
	{
		if (player != null)
		{
			int num = Dot.Integer("Level", player.Attributes, 0);
			if (num != 0)
			{
				this._levelBadge.SetActive(true);
				this._levelLabel.gameObject.SetActive(true);
				this._levelLabel.LiteralText = num.ToString();
			}
		}
	}

	// Token: 0x04005AE6 RID: 23270
	public GameObject _playerPortraitObject;

	// Token: 0x04005AE7 RID: 23271
	public PlayerIconLogic _playerIcon;

	// Token: 0x04005AE8 RID: 23272
	public GameObject _outlineObject;

	// Token: 0x04005AE9 RID: 23273
	public GameObject _arrowObject;

	// Token: 0x04005AEA RID: 23274
	public GameObject _acceptObject;

	// Token: 0x04005AEB RID: 23275
	public GameObject _declineObject;

	// Token: 0x04005AEC RID: 23276
	public GameObject _pendingObject;

	// Token: 0x04005AED RID: 23277
	public GameObject _partyLeaderObject;

	// Token: 0x04005AEE RID: 23278
	public GameObject _dungeonPartyLeaderObject;

	// Token: 0x04005AEF RID: 23279
	public GameObject _invitedIconObject;

	// Token: 0x04005AF0 RID: 23280
	public GameObject _blockedTemporaryObject;

	// Token: 0x04005AF1 RID: 23281
	public GameObject _blockedPermanentObject;

	// Token: 0x04005AF2 RID: 23282
	public QuickChatBubble chatBubble;

	// Token: 0x04005AF3 RID: 23283
	public bool isDungeonReadyUIScreen;

	// Token: 0x04005AF4 RID: 23284
	private GameObject _arrowTrackedObject;

	// Token: 0x04005AF5 RID: 23285
	private bool _isLeader;

	// Token: 0x04005AF6 RID: 23286
	public UISlider _healthBar;

	// Token: 0x04005AF7 RID: 23287
	public UILabel _statusLabel;

	// Token: 0x04005AF8 RID: 23288
	public UILabel _levelLabel;

	// Token: 0x04005AF9 RID: 23289
	public GameObject _levelBadge;

	// Token: 0x04005AFA RID: 23290
	private PartyMemberData _partyMemberData;

	// Token: 0x04005AFB RID: 23291
	private PartyInviteeData _inviteeData;

	// Token: 0x04005AFC RID: 23292
	private FusionChatManager _chatManager;

	// Token: 0x04005AFD RID: 23293
	private float _maxHitPoints;
}
