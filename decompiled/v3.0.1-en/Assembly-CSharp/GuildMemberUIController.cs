using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009AA RID: 2474
public class GuildMemberUIController : ListedGuildPaginatedElement
{
	// Token: 0x140000CA RID: 202
	// (add) Token: 0x06004AF5 RID: 19189 RVA: 0x001826AC File Offset: 0x001808AC
	// (remove) Token: 0x06004AF6 RID: 19190 RVA: 0x001826C8 File Offset: 0x001808C8
	public event GuildMemberUIController.RequestHandledEventHandler onRequestAccepted;

	// Token: 0x140000CB RID: 203
	// (add) Token: 0x06004AF7 RID: 19191 RVA: 0x001826E4 File Offset: 0x001808E4
	// (remove) Token: 0x06004AF8 RID: 19192 RVA: 0x00182700 File Offset: 0x00180900
	public event GuildMemberUIController.RequestHandledEventHandler onRequestRejected;

	// Token: 0x17000C54 RID: 3156
	// (get) Token: 0x06004AF9 RID: 19193 RVA: 0x0018271C File Offset: 0x0018091C
	public Id CharacterUid
	{
		get
		{
			return this._characterUid;
		}
	}

	// Token: 0x06004AFA RID: 19194 RVA: 0x00182724 File Offset: 0x00180924
	public void Awake()
	{
		this._menuHandler = base.GetComponent<ContextMenuHandler>();
		if (Application.isPlaying)
		{
			GuildManager manager = Hub.Instance.GetManager<GuildManager>();
			manager.OnGuildInfoUpdate = (EB.Action<GuildData>)Delegate.Combine(manager.OnGuildInfoUpdate, new EB.Action<GuildData>(this.Refresh));
		}
	}

	// Token: 0x06004AFB RID: 19195 RVA: 0x00182774 File Offset: 0x00180974
	public void OnDestroy()
	{
		if (Application.isPlaying)
		{
			GuildManager manager = Hub.Instance.GetManager<GuildManager>();
			manager.OnGuildInfoUpdate = (EB.Action<GuildData>)Delegate.Remove(manager.OnGuildInfoUpdate, new EB.Action<GuildData>(this.Refresh));
		}
	}

	// Token: 0x06004AFC RID: 19196 RVA: 0x001827B8 File Offset: 0x001809B8
	public override void SetData(object genericData)
	{
		GuildMemberData data = (GuildMemberData)genericData;
		this._characterUid = data.Uid;
		if (data.Guild != null)
		{
			this._guildId = data.Guild.Id;
		}
		this.characterNameLabel.LiteralText = data.CharacterName;
		this.accountNameLabel.LiteralText = data.Name;
		this.levelLabel.LiteralText = data.CharacterLevel.ToString();
		this.guildXPLabel.LiteralText = data.Contribution.ToString();
		this.portrait.SetPlayerID(data.Uid);
		this.statusLabel.LiteralText = GuildUIController.GetTimeAgoString(data.LastActiveTime);
		if (this.positionLabel != null)
		{
			this.positionLabel.text = data.Role.GetRoleName();
		}
		if (this.guildXPLabel != null)
		{
			this.guildXPLabel.LiteralText = data.Contribution.ToString();
		}
		if (data.Guild == null)
		{
			this.acceptButton.gameObject.SetActive(true);
			this.declineButton.gameObject.SetActive(true);
			this.characterDetails.SetActive(false);
			this.rightSideTable.Reposition();
		}
		else
		{
			this.acceptButton.gameObject.SetActive(false);
			this.declineButton.gameObject.SetActive(false);
			this.characterDetails.SetActive(true);
			this.rightSideTable.Reposition();
		}
		if (null != this._menuHandler)
		{
			ContextMenuController.eContextMenuMode mode;
			if (data.Uid == Hub.Instance.LoginManager.LocalUserId)
			{
				mode = ContextMenuController.eContextMenuMode.LeaveGuildMenu;
			}
			else if (Hub.Instance.GetManager<GuildManager>().IsOwnGuild(data.Guild))
			{
				GuildMemberData ownData = Hub.Instance.GetManager<GuildManager>().OwnMemberData;
				if (ownData == null || !ownData.Role.CanEditMembers())
				{
					mode = ContextMenuController.eContextMenuMode.GuildMemberMenu;
				}
				else
				{
					mode = ContextMenuController.eContextMenuMode.GuildOfficerMenu;
					this._menuHandler.ActionFilter = delegate(ContextMenuButton.eAction action)
					{
						switch (action)
						{
						case ContextMenuButton.eAction.Promote:
							return ownData.Role.CanPromote(data.Role);
						case ContextMenuButton.eAction.Demote:
							return ownData.Role.CanDemote(data.Role);
						case ContextMenuButton.eAction.Kick:
							return ownData.Role > data.Role;
						default:
							return true;
						}
					};
				}
			}
			else
			{
				mode = ContextMenuController.eContextMenuMode.GuildMemberMenu;
			}
			this._menuHandler.SetPlayerInfo(mode, new ContextMenuController.PlayerInfo(data.Uid, data.Name, (data.Guild != null) ? data.Guild.Id : null, data.Role));
		}
	}

	// Token: 0x06004AFD RID: 19197 RVA: 0x00182AB0 File Offset: 0x00180CB0
	public void AcceptRequest()
	{
		SparxAPI.ShowLoadingSpinner();
		GuildUIController.GuildManager.ApproveJoin(this._characterUid, delegate(eResponseCode err, GuildData data)
		{
			SparxAPI.HideLoadingSpinner();
			if (this == null)
			{
				return;
			}
			if (err == eResponseCode.DbError)
			{
				eResponseCodeUIExtensions.ShowCustomErrorModal("ID_SPARX_ERROR_GUILD_APPLICATIONERROR");
			}
			else if (err.CheckAndShowModal(null))
			{
				if (this.onRequestAccepted != null)
				{
					this.onRequestAccepted(this);
				}
			}
			else if (err == eResponseCode.AlreadyInAGuild)
			{
				this.onRequestRejected(this);
			}
		});
	}

	// Token: 0x06004AFE RID: 19198 RVA: 0x00182AD4 File Offset: 0x00180CD4
	public void RejectRequest()
	{
		SparxAPI.ShowLoadingSpinner();
		GuildUIController.GuildManager.RejectJoin(this._characterUid, delegate(eResponseCode err)
		{
			SparxAPI.HideLoadingSpinner();
			if (this == null)
			{
				return;
			}
			if (err.CheckAndShowModal(null) && this.onRequestRejected != null)
			{
				this.onRequestRejected(this);
			}
		});
	}

	// Token: 0x06004AFF RID: 19199 RVA: 0x00182AF8 File Offset: 0x00180CF8
	public override void AnchorToScrollView(UIScrollView scrollView)
	{
		base.AnchorToScrollView(scrollView);
		if (null != this._menuHandler)
		{
			this._menuHandler.menuParent = scrollView.transform.parent.gameObject;
		}
	}

	// Token: 0x06004B00 RID: 19200 RVA: 0x00182B38 File Offset: 0x00180D38
	private void Refresh(GuildData guildData)
	{
		if (guildData != null && this._characterUid != null && guildData.Id == this._guildId)
		{
			GuildMemberData guildMemberData = null;
			IEnumerable<GuildMemberData> members = Hub.Instance.GetManager<GuildManager>().CurrentGuild.Members;
			foreach (GuildMemberData guildMemberData2 in members)
			{
				if (guildMemberData2.Uid == this._characterUid)
				{
					guildMemberData = guildMemberData2;
					break;
				}
			}
			if (guildMemberData == null)
			{
				base.gameObject.SetActive(false);
				UnityEngine.Object.Destroy(base.gameObject);
				base.transform.parent.GetComponent<UIGrid>().Reposition();
			}
			else
			{
				this.SetData(guildMemberData);
			}
		}
	}

	// Token: 0x04004FE6 RID: 20454
	public UILabel characterNameLabel;

	// Token: 0x04004FE7 RID: 20455
	public UILabel accountNameLabel;

	// Token: 0x04004FE8 RID: 20456
	public UILabel levelLabel;

	// Token: 0x04004FE9 RID: 20457
	public UILabel statusLabel;

	// Token: 0x04004FEA RID: 20458
	public UILabel positionLabel;

	// Token: 0x04004FEB RID: 20459
	public UILabel powerLabel;

	// Token: 0x04004FEC RID: 20460
	public UILabel guildXPLabel;

	// Token: 0x04004FED RID: 20461
	public UIButton acceptButton;

	// Token: 0x04004FEE RID: 20462
	public UIButton declineButton;

	// Token: 0x04004FEF RID: 20463
	public UITable rightSideTable;

	// Token: 0x04004FF0 RID: 20464
	public GameObject characterDetails;

	// Token: 0x04004FF1 RID: 20465
	public PlayerIconLogic portrait;

	// Token: 0x04004FF2 RID: 20466
	private Id _characterUid;

	// Token: 0x04004FF3 RID: 20467
	private string _guildId;

	// Token: 0x04004FF4 RID: 20468
	private ContextMenuHandler _menuHandler;

	// Token: 0x02000BA8 RID: 2984
	// (Invoke) Token: 0x060059DC RID: 23004
	public delegate void RequestHandledEventHandler(GuildMemberUIController memberUI);
}
