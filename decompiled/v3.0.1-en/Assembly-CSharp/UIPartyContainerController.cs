using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000AFD RID: 2813
public class UIPartyContainerController : MonoBehaviour
{
	// Token: 0x06005611 RID: 22033 RVA: 0x001BB424 File Offset: 0x001B9624
	private void Awake()
	{
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
		PartyHandler.Instance.PartyInfoUpdatedEvent += this.OnPartyChanged;
		PartyHandler.Instance.LeftPartyEvent += this.OnPartyState;
		PartyHandler.Instance.JoinedPartyEvent += this.OnPartyState;
		this.quickChatMenu.SetActive(false);
	}

	// Token: 0x06005612 RID: 22034 RVA: 0x001BB498 File Offset: 0x001B9698
	private void Start()
	{
		this.ForceRefresh();
	}

	// Token: 0x06005613 RID: 22035 RVA: 0x001BB4A0 File Offset: 0x001B96A0
	private void OnDestroy()
	{
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
		PartyHandler.Instance.PartyInfoUpdatedEvent -= this.OnPartyChanged;
		PartyHandler.Instance.LeftPartyEvent -= this.OnPartyState;
		PartyHandler.Instance.JoinedPartyEvent -= this.OnPartyState;
	}

	// Token: 0x06005614 RID: 22036 RVA: 0x001BB508 File Offset: 0x001B9708
	public void OnEnable()
	{
		UIPartyContainerController.RequestShowEmptyList = (Action<bool>)Delegate.Combine(UIPartyContainerController.RequestShowEmptyList, new Action<bool>(this.SetVisibleIfEmpty));
	}

	// Token: 0x06005615 RID: 22037 RVA: 0x001BB538 File Offset: 0x001B9738
	public void OnDisable()
	{
		UIPartyContainerController.RequestShowEmptyList = (Action<bool>)Delegate.Remove(UIPartyContainerController.RequestShowEmptyList, new Action<bool>(this.SetVisibleIfEmpty));
	}

	// Token: 0x06005616 RID: 22038 RVA: 0x001BB568 File Offset: 0x001B9768
	public void ShowQuickChat()
	{
		if (GameStateManager.Instance.IsInDungeon)
		{
			this.quickChatMenu.SetActive(true);
			foreach (UIPartySlotController uipartySlotController in this._partySlots)
			{
				uipartySlotController.HideQuickChatBubble();
			}
		}
	}

	// Token: 0x06005617 RID: 22039 RVA: 0x001BB5E8 File Offset: 0x001B97E8
	public void HideQuickChat()
	{
		this.quickChatMenu.SetActive(false);
	}

	// Token: 0x06005618 RID: 22040 RVA: 0x001BB5F8 File Offset: 0x001B97F8
	private void OnPartyState(PartyInfoData partyInfo)
	{
		if (base.gameObject != null)
		{
			this.Refresh(partyInfo.LeaderUserId, partyInfo.Members, partyInfo.Invitations);
		}
	}

	// Token: 0x06005619 RID: 22041 RVA: 0x001BB630 File Offset: 0x001B9830
	private void OnPartyChanged(Id leader, List<PartyMemberData> members, List<PartyInviteeData> invitees)
	{
		if (base.gameObject != null)
		{
			this.Refresh(leader, members, invitees);
		}
	}

	// Token: 0x0600561A RID: 22042 RVA: 0x001BB64C File Offset: 0x001B984C
	private void OnLevelStart(LevelStartEvent evt)
	{
		if (base.gameObject != null)
		{
			this.ForceRefresh();
		}
	}

	// Token: 0x0600561B RID: 22043 RVA: 0x001BB668 File Offset: 0x001B9868
	private void ForceRefresh()
	{
		this.Refresh(PartyHandler.PartyLeader, PartyHandler.PartyMembers, PartyHandler.Invitees);
	}

	// Token: 0x0600561C RID: 22044 RVA: 0x001BB680 File Offset: 0x001B9880
	private void Refresh(Id leader, List<PartyMemberData> members, List<PartyInviteeData> invitees)
	{
		this._partySlotsContainer.SetActive(PartyHandler.IsInParty || this.shouldShowWhenEmpty);
		if (this._partySlotsContainer.activeSelf)
		{
			List<PartyMemberData> list = new List<PartyMemberData>();
			if (members != null)
			{
				foreach (PartyMemberData partyMemberData in members)
				{
					if (partyMemberData.UserId != Hub.Instance.LoginManager.LocalUserId)
					{
						list.Add(partyMemberData);
					}
				}
			}
			int num = 0;
			foreach (UIPartySlotController uipartySlotController in this._partySlots)
			{
				uipartySlotController.Clear();
				uipartySlotController.gameObject.SetActive(num + 1 <= DungeonSetupManager.Instance.MaxCharacters - 1);
				num++;
			}
			int num2 = 0;
			foreach (PartyMemberData partyMemberData2 in list)
			{
				this._partySlots[num2++].SetPartyMember(partyMemberData2, partyMemberData2.UserId == leader);
			}
			if (invitees != null)
			{
				foreach (PartyInviteeData invitee in invitees)
				{
					if (num2 >= this._partySlots.Count)
					{
						break;
					}
					this._partySlots[num2++].SetInvitee(invitee);
				}
			}
		}
	}

	// Token: 0x0600561D RID: 22045 RVA: 0x001BB8B0 File Offset: 0x001B9AB0
	private void SetVisibleIfEmpty(bool shouldBeVisible)
	{
	}

	// Token: 0x04005AE1 RID: 23265
	public static Action<bool> RequestShowEmptyList;

	// Token: 0x04005AE2 RID: 23266
	public List<UIPartySlotController> _partySlots;

	// Token: 0x04005AE3 RID: 23267
	public GameObject _partySlotsContainer;

	// Token: 0x04005AE4 RID: 23268
	public GameObject quickChatMenu;

	// Token: 0x04005AE5 RID: 23269
	public bool shouldShowWhenEmpty = true;
}
