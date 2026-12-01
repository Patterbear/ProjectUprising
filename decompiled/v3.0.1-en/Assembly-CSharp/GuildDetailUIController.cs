using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009A1 RID: 2465
public class GuildDetailUIController : GuildTabContents
{
	// Token: 0x06004AAC RID: 19116 RVA: 0x00180D38 File Offset: 0x0017EF38
	protected override void Awake()
	{
		base.Awake();
		UIWidget component = base.GetComponent<UIWidget>();
		if (component != null)
		{
			component.alpha = 0f;
		}
	}

	// Token: 0x06004AAD RID: 19117 RVA: 0x00180D6C File Offset: 0x0017EF6C
	protected override void Start()
	{
		base.Start();
		GuildManager guildManager = this._guildManager;
		guildManager.OnGuildInfoUpdate = (EB.Action<GuildData>)Delegate.Combine(guildManager.OnGuildInfoUpdate, new EB.Action<GuildData>(delegate(GuildData data)
		{
			if (data == null || (this._guildData != null && data.Id != this._guildData.Id))
			{
				return;
			}
			if (data.MemberCount > this._memberCount)
			{
				this.OnGuildDataReceived(eResponseCode.Success, data);
			}
		}));
	}

	// Token: 0x06004AAE RID: 19118 RVA: 0x00180D9C File Offset: 0x0017EF9C
	public void OnActionClick()
	{
		if (this.guildUIController == null || this._guildData == null)
		{
			return;
		}
		if (this._guildManager.IsOwnGuild(this._guildData))
		{
			this.guildUIController.SetSubScreen(eGuildScreen.Create, null);
		}
		else
		{
			this._guildManager.Join(this._guildData.Id, delegate(eResponseCode err, bool status)
			{
				if (this == null || this.guildUIController == null || this._guildData == null)
				{
					return;
				}
				if (err == eResponseCode.GuildJoinPending || err == eResponseCode.GuildApplicationAlreadySent || err.CheckAndShowModal(null))
				{
					if (err != eResponseCode.Success && !this._isApplied)
					{
						this._isApplied = true;
						this.actionButton.isEnabled = false;
						UIModalModel.ShowDialog("ID_UI_Guild_Modal_RestrictedJoin_Title", "ID_UI_Guild_Modal_RestrictedJoin_Body", delegate(eModalButtons button)
						{
						}, false, true, true);
					}
					else if (this._guildManager.CurrentGuild != null)
					{
						this.guildUIController.SetScreen(eGuildScreen.GuildDetails, null);
					}
				}
			});
		}
	}

	// Token: 0x06004AAF RID: 19119 RVA: 0x00180E10 File Offset: 0x0017F010
	public void OnCartelFocusClick()
	{
		UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/Guild/UI_CartelFocus_Modal", UIHierarchyHelper.eUIType.None, null, false);
	}

	// Token: 0x06004AB0 RID: 19120 RVA: 0x00180E38 File Offset: 0x0017F038
	private void OnCartelFocusClose(ScreenClosedEvent e)
	{
		EventManager.instance.RemoveListener<ScreenClosedEvent>(new EventManager.EventDelegate<ScreenClosedEvent>(this.OnCartelFocusClose));
	}

	// Token: 0x06004AB1 RID: 19121 RVA: 0x00180E50 File Offset: 0x0017F050
	public override void OnScreenRestored()
	{
		base.OnScreenRestored();
		this.detailBar.SetData(this._guildManager.CurrentGuild);
	}

	// Token: 0x06004AB2 RID: 19122 RVA: 0x00180E70 File Offset: 0x0017F070
	public override void AddScreenParameters(Hashtable parameters)
	{
		string text = Dot.String("guildId", parameters, null);
		if (text != null)
		{
			SparxAPI.ShowLoadingSpinner();
			this._guildManager.Get(text, delegate(eResponseCode error, GuildData data)
			{
				SparxAPI.HideLoadingSpinner();
				this.OnGuildDataReceived(error, data);
			});
		}
		else
		{
			this.OnGuildDataReceived(eResponseCode.Success, this._guildManager.CurrentGuild);
		}
	}

	// Token: 0x06004AB3 RID: 19123 RVA: 0x00180EC4 File Offset: 0x0017F0C4
	private void OnGuildDataReceived(eResponseCode response, GuildData data)
	{
		if (this == null)
		{
			return;
		}
		UIWidget component = base.GetComponent<UIWidget>();
		if (component != null)
		{
			component.alpha = 1f;
		}
		if (response != eResponseCode.Success)
		{
			string key = (response != eResponseCode.RecordNotFound) ? null : "ID_SPARX_ERROR_GUILD_DOES_NOT_EXIST";
			response.ShowErrorModal(null, GlobalStringData.GetLocalizedString(key, true));
		}
		if (response == eResponseCode.Success && data != null)
		{
			this._memberCount = data.MemberCount;
			this._guildData = data;
			this.detailBar.SetData(this._guildData);
			this._isOwnGuild = this._guildManager.IsOwnGuild(this._guildData);
			if (!this._guildManager.IsOwnGuild(this._guildData) || !this._guildManager.OwnMemberData.Role.CanEditGuild())
			{
				this.actionButton.gameObject.SetActive(false);
			}
			if (!this._guildManager.IsOwnGuild(this._guildData))
			{
				this.rosterWidget.rightAnchor.absolute = 0;
				this.rosterWidget.UpdateAnchors();
				this.activity.gameObject.SetActive(false);
				this.actionButton.gameObject.SetActive(true);
				this.actionButton.isEnabled = true;
				this._isApplied = false;
				UILabel componentInChildren = this.actionButton.GetComponentInChildren<UILabel>();
				if (this._guildData.RecruitmentType == GuildData.eRecruitmentType.Restricted)
				{
					componentInChildren.text = "ID_UI_Guild_Apply";
				}
				else
				{
					componentInChildren.text = "ID_UI_Guild_Join";
				}
				if (!this._guildData.IsJoinable || this._guildManager.CurrentGuild != null)
				{
					this.actionButton.isEnabled = false;
				}
			}
			this.PopulateMembers(this._guildData.Members, false);
			if (this._isOwnGuild)
			{
				if (this._guildManager.OwnMemberData.Role.CanHandleRequests())
				{
					this._guildManager.GetApplications(new EB.Action<eResponseCode, GuildApplicationsData>(this.OnReceivedApplications));
				}
				if (this._guildManager.OwnMemberData.Role.CanEditGuild())
				{
					this.focusButton.gameObject.SetActive(true);
					int majordomoUnlockLevel = GuildUIController.GuildConfig.majordomoUnlockLevel;
					if (this._guildManager.CurrentGuild.Rank >= majordomoUnlockLevel)
					{
						this.focusButtonLocked.SetActive(false);
					}
					else
					{
						this.focusButtonLocked.SetActive(true);
						UILabel componentInChildren2 = this.focusButtonLocked.GetComponentInChildren<UILabel>();
						componentInChildren2.SetFormattedText("ID_UI_RankReq", new object[]
						{
							majordomoUnlockLevel
						});
						this.focusButton.isEnabled = false;
					}
				}
				else
				{
					this.focusButton.gameObject.SetActive(false);
				}
			}
		}
		else
		{
			GuildUIController.Instance.CloseSubScreen();
		}
	}

	// Token: 0x06004AB4 RID: 19124 RVA: 0x00181188 File Offset: 0x0017F388
	public void PopulateMembers(IEnumerable<GuildMemberData> members, bool isApplications = false)
	{
		if (this == null)
		{
			return;
		}
		List<GuildMemberData> list = null;
		if (members != null)
		{
			list = new List<GuildMemberData>(members);
			list.Sort(delegate(GuildMemberData a, GuildMemberData b)
			{
				if (a.Role != b.Role)
				{
					return ((int)a.Role).CompareTo((int)b.Role);
				}
				if (a.Contribution != b.Contribution)
				{
					return a.Contribution.CompareTo(b.Contribution);
				}
				if (a.CharacterLevel != b.CharacterLevel)
				{
					return a.CharacterLevel.CompareTo(b.CharacterLevel);
				}
				return a.Name.CompareTo(b.Name);
			});
		}
		UIGrid uigrid = (!(null != this.rosterScrollView)) ? null : this.rosterScrollView.GetComponentInChildren<UIGrid>();
		if (null != uigrid)
		{
			if (!isApplications)
			{
				Queue<GameObject> queue = null;
				foreach (object obj in uigrid.transform)
				{
					Transform transform = (Transform)obj;
					if (queue == null)
					{
						queue = new Queue<GameObject>();
					}
					queue.Enqueue(transform.gameObject);
				}
				if (queue != null)
				{
					while (queue.Count > 0)
					{
						UnityEngine.Object.Destroy(queue.Dequeue());
					}
				}
			}
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					GuildMemberData data = list[i];
					GameObject gameObject = NGUITools.AddChild(uigrid.gameObject, this.guildMemberPrefab.Value as GameObject);
					if (gameObject != null)
					{
						GuildMemberUIController component = gameObject.GetComponent<GuildMemberUIController>();
						component.SetData(data);
						component.AnchorToScrollView(this.rosterScrollView);
						component.transform.position = new Vector3(0f, (float)((!isApplications) ? i : (9999 + i)), 0f);
						component.onRequestAccepted += this.OnRequestAccepted;
						component.onRequestRejected += this.OnRequestRejected;
						uigrid.cellHeight = (float)(component.anchorWidget.height + 5 + this.gridPadding);
					}
				}
			}
			uigrid.Reposition();
		}
	}

	// Token: 0x06004AB5 RID: 19125 RVA: 0x00181394 File Offset: 0x0017F594
	private void OnReceivedApplications(eResponseCode err, GuildApplicationsData applications)
	{
		if (this == null)
		{
			return;
		}
		if (err == eResponseCode.Success)
		{
			this.PopulateMembers(applications.Members, true);
		}
	}

	// Token: 0x06004AB6 RID: 19126 RVA: 0x001813C4 File Offset: 0x0017F5C4
	private void OnRequestAccepted(GuildMemberUIController memberUI)
	{
		if (this._guildManager.CurrentGuild != null)
		{
			foreach (GuildMemberData guildMemberData in this._guildManager.CurrentGuild.Members)
			{
				if (guildMemberData.Uid == memberUI.CharacterUid)
				{
					memberUI.SetData(guildMemberData);
				}
			}
		}
	}

	// Token: 0x06004AB7 RID: 19127 RVA: 0x0018145C File Offset: 0x0017F65C
	private void OnRequestRejected(GuildMemberUIController memberUI)
	{
		if (memberUI != null && memberUI.gameObject != null)
		{
			memberUI.gameObject.SetActive(false);
			UnityEngine.Object.Destroy(memberUI.gameObject);
		}
		if (this.rosterScrollView != null)
		{
			UIGrid componentInChildren = this.rosterScrollView.GetComponentInChildren<UIGrid>();
			if (componentInChildren != null)
			{
				componentInChildren.Reposition();
			}
		}
	}

	// Token: 0x06004AB8 RID: 19128 RVA: 0x001814CC File Offset: 0x0017F6CC
	protected override void OnLeftGuild()
	{
		base.OnLeftGuild();
		if (this._isOwnGuild)
		{
			GuildUIController.Instance.SetScreen(eGuildScreen.Create, null);
		}
	}

	// Token: 0x06004AB9 RID: 19129 RVA: 0x001814EC File Offset: 0x0017F6EC
	protected override void OnStatsChanged(GuildStatsChangeData data)
	{
		base.OnStatsChanged(data);
		if (this._isOwnGuild)
		{
			this.detailBar.SetData(this._guildManager.CurrentGuild);
		}
	}

	// Token: 0x04004FAA RID: 20394
	public UIScrollView rosterScrollView;

	// Token: 0x04004FAB RID: 20395
	public UIWidget rosterWidget;

	// Token: 0x04004FAC RID: 20396
	public GuildDetailBarUIController detailBar;

	// Token: 0x04004FAD RID: 20397
	public GuildActivityUIController activity;

	// Token: 0x04004FAE RID: 20398
	public UIButton actionButton;

	// Token: 0x04004FAF RID: 20399
	public UIButton focusButton;

	// Token: 0x04004FB0 RID: 20400
	public GameObject focusButtonLocked;

	// Token: 0x04004FB1 RID: 20401
	public int gridPadding;

	// Token: 0x04004FB2 RID: 20402
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference guildMemberPrefab;

	// Token: 0x04004FB3 RID: 20403
	private GuildData _guildData;

	// Token: 0x04004FB4 RID: 20404
	private bool _isOwnGuild;

	// Token: 0x04004FB5 RID: 20405
	private bool _isApplied;

	// Token: 0x04004FB6 RID: 20406
	private int _memberCount;
}
