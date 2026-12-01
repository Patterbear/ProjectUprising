using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A16 RID: 2582
public class MainHudNumberContainer : NotificationBase
{
	// Token: 0x17000CCD RID: 3277
	// (get) Token: 0x06004EC0 RID: 20160 RVA: 0x00195488 File Offset: 0x00193688
	private ItemInventoryComponent MyItemInventoryComponent
	{
		get
		{
			if (this._itemInventoryComponent == null)
			{
				GameObject gameObject = global::PlayerManager.LocalPlayerGameObject();
				if (gameObject != null)
				{
					this._itemInventoryComponent = gameObject.GetComponent<ItemInventoryComponent>();
				}
			}
			return this._itemInventoryComponent;
		}
	}

	// Token: 0x17000CCE RID: 3278
	// (get) Token: 0x06004EC1 RID: 20161 RVA: 0x001954CC File Offset: 0x001936CC
	private SpiritInventoryComponent MySpiritInventoryComponent
	{
		get
		{
			if (this._spiritInventoryComponent == null)
			{
				GameObject gameObject = global::PlayerManager.LocalPlayerGameObject();
				if (gameObject != null)
				{
					this._spiritInventoryComponent = gameObject.GetComponent<SpiritInventoryComponent>();
				}
			}
			return this._spiritInventoryComponent;
		}
	}

	// Token: 0x17000CCF RID: 3279
	// (get) Token: 0x06004EC2 RID: 20162 RVA: 0x00195510 File Offset: 0x00193710
	protected override bool DisplayVFX
	{
		get
		{
			MainHudNumberContainer.eHudNumberType hudNumberType = this._hudNumberType;
			switch (hudNumberType)
			{
			case MainHudNumberContainer.eHudNumberType.InfluenceNotifications:
			case MainHudNumberContainer.eHudNumberType.PendingFriendRequest:
				break;
			default:
				switch (hudNumberType)
				{
				case MainHudNumberContainer.eHudNumberType.Mail:
				case MainHudNumberContainer.eHudNumberType.Relic:
					return false;
				}
				return true;
			}
			return false;
		}
	}

	// Token: 0x06004EC3 RID: 20163 RVA: 0x0019555C File Offset: 0x0019375C
	private void Awake()
	{
		this._messageManager = Hub.Instance.GetManager<FusionMessageManager>();
		this._missionsManager = Hub.Instance.GetManager<FusionMissionsManager>();
		this._basicInfoHandler = BasicInfoHandler.Instance;
		ProfileManager.Instance.onCurrencyChange += this.OnCurrencyChange;
		EventManager.instance.AddListener<FriendOnlineEvent>(new EventManager.EventDelegate<FriendOnlineEvent>(this.OnOnlineFriendsChanged), 0);
		EventManager.instance.AddListener<FriendsChangedEvent>(new EventManager.EventDelegate<FriendsChangedEvent>(this.OnFriendsListChanged), 0);
		EventManager.instance.AddListener<MailReadEvent>(new EventManager.EventDelegate<MailReadEvent>(this.OnMailRead), 0);
		EventManager.instance.AddListener<MainHUDNumberChangedEvent>(new EventManager.EventDelegate<MainHUDNumberChangedEvent>(this.OnForceUpdated), 0);
		FusionMessageManager messageManager = this._messageManager;
		messageManager.OnNewMessage = (EB.Action)Delegate.Combine(messageManager.OnNewMessage, new EB.Action(this.OnMessageUpdated));
		if (this._hudNumberType == MainHudNumberContainer.eHudNumberType.Relic)
		{
			UIHierarchyHelper.Instance.onHudCurrenciesUnfrozen += this.UpdateNumLabel;
		}
		if (this._hudNumberType == MainHudNumberContainer.eHudNumberType.Guild)
		{
			GuildManager manager = Hub.Instance.GetManager<GuildManager>();
			manager.OnGuildInfoUpdate = (EB.Action<GuildData>)Delegate.Combine(manager.OnGuildInfoUpdate, new EB.Action<GuildData>(this.OnGuildInfoUpdate));
			GuildManager manager2 = Hub.Instance.GetManager<GuildManager>();
			manager2.OnInvitationCountChanged = (EB.Action<int>)Delegate.Combine(manager2.OnInvitationCountChanged, new EB.Action<int>(this.OnGuildInvitationCountChanged));
			GuildManager manager3 = Hub.Instance.GetManager<GuildManager>();
			manager3.OnApplicationCountChanged = (EB.Action<int>)Delegate.Combine(manager3.OnApplicationCountChanged, new EB.Action<int>(this.OnGuildApplicationCountChanged));
		}
		if (this._hudNumberType == MainHudNumberContainer.eHudNumberType.Missions || this._hudNumberType == MainHudNumberContainer.eHudNumberType.InfluenceNotifications)
		{
			Hub.Instance.GetManager<FusionMissionsManager>().OnMissionsChanged += this.OnMissionsChanged;
		}
		if (this._hudNumberType == MainHudNumberContainer.eHudNumberType.Components || this._hudNumberType == MainHudNumberContainer.eHudNumberType.Items || this._hudNumberType == MainHudNumberContainer.eHudNumberType.Items_And_Components_And_Abilities_And_Armory || this._hudNumberType == MainHudNumberContainer.eHudNumberType.Abilities || this._hudNumberType == MainHudNumberContainer.eHudNumberType.Spirit || this._hudNumberType == MainHudNumberContainer.eHudNumberType.InfluenceNotifications || this._hudNumberType == MainHudNumberContainer.eHudNumberType.Armory)
		{
			if (CharacterManager.Instance.CurrentCharacter != null)
			{
				this.OnCharacterLoaded(null);
			}
			else
			{
				EventManager.instance.AddListener<OnCharacterLoadedEvent>(new EventManager.EventDelegate<OnCharacterLoadedEvent>(this.OnCharacterLoaded), 0);
			}
			base.StartCoroutine(this.RefreshNotifications());
		}
		if (this._hudNumberType == MainHudNumberContainer.eHudNumberType.Missions)
		{
			base.StartCoroutine(this.RefreshNotifications());
		}
	}

	// Token: 0x06004EC4 RID: 20164 RVA: 0x001957C0 File Offset: 0x001939C0
	private void OnEnable()
	{
		this.UpdateNumLabel();
	}

	// Token: 0x06004EC5 RID: 20165 RVA: 0x001957C8 File Offset: 0x001939C8
	private void OnDestroy()
	{
		ProfileManager.Instance.onCurrencyChange -= this.OnCurrencyChange;
		EventManager.instance.RemoveListener<FriendOnlineEvent>(new EventManager.EventDelegate<FriendOnlineEvent>(this.OnOnlineFriendsChanged));
		EventManager.instance.RemoveListener<FriendsChangedEvent>(new EventManager.EventDelegate<FriendsChangedEvent>(this.OnFriendsListChanged));
		EventManager.instance.RemoveListener<MailReadEvent>(new EventManager.EventDelegate<MailReadEvent>(this.OnMailRead));
		EventManager.instance.RemoveListener<MainHUDNumberChangedEvent>(new EventManager.EventDelegate<MainHUDNumberChangedEvent>(this.OnForceUpdated));
		FusionMessageManager messageManager = this._messageManager;
		messageManager.OnNewMessage = (EB.Action)Delegate.Remove(messageManager.OnNewMessage, new EB.Action(this.OnMessageUpdated));
		if (UIHierarchyHelper.Instance != null && this._hudNumberType == MainHudNumberContainer.eHudNumberType.Relic)
		{
			UIHierarchyHelper.Instance.onHudCurrenciesUnfrozen -= this.UpdateNumLabel;
		}
		if (this._hudNumberType == MainHudNumberContainer.eHudNumberType.Guild)
		{
			GuildManager manager = Hub.Instance.GetManager<GuildManager>();
			manager.OnGuildInfoUpdate = (EB.Action<GuildData>)Delegate.Remove(manager.OnGuildInfoUpdate, new EB.Action<GuildData>(this.OnGuildInfoUpdate));
			GuildManager manager2 = Hub.Instance.GetManager<GuildManager>();
			manager2.OnInvitationCountChanged = (EB.Action<int>)Delegate.Remove(manager2.OnInvitationCountChanged, new EB.Action<int>(this.OnGuildInvitationCountChanged));
			GuildManager manager3 = Hub.Instance.GetManager<GuildManager>();
			manager3.OnApplicationCountChanged = (EB.Action<int>)Delegate.Remove(manager3.OnApplicationCountChanged, new EB.Action<int>(this.OnGuildApplicationCountChanged));
		}
		if (this._hudNumberType == MainHudNumberContainer.eHudNumberType.Missions || this._hudNumberType == MainHudNumberContainer.eHudNumberType.InfluenceNotifications)
		{
			Hub.Instance.GetManager<FusionMissionsManager>().OnMissionsChanged -= this.OnMissionsChanged;
		}
		if (this._hudNumberType == MainHudNumberContainer.eHudNumberType.Abilities || this._hudNumberType == MainHudNumberContainer.eHudNumberType.Components || this._hudNumberType == MainHudNumberContainer.eHudNumberType.Items || this._hudNumberType == MainHudNumberContainer.eHudNumberType.Items_And_Components_And_Abilities_And_Armory || this._hudNumberType == MainHudNumberContainer.eHudNumberType.Spirit || this._hudNumberType == MainHudNumberContainer.eHudNumberType.InfluenceNotifications || this._hudNumberType == MainHudNumberContainer.eHudNumberType.Armory)
		{
			EventManager.instance.RemoveListener<OnCharacterLoadedEvent>(new EventManager.EventDelegate<OnCharacterLoadedEvent>(this.OnCharacterLoaded));
			if (CharacterManager.Instance.CurrentCharacter != null)
			{
				CharacterManager.Instance.CurrentCharacter.EquipmentRecord.onMaxItemsChange -= this.OnItemsRecordChange;
				CharacterManager.Instance.CurrentCharacter.EquipmentRecord.onNewItemsChange -= this.OnItemsRecordChange;
				CharacterManager.Instance.CurrentCharacter.SpiritsRecord.onMaxSpiritsChange -= this.OnSpiritsRecordChange;
				CharacterManager.Instance.CurrentCharacter.SpiritsRecord.onNewSpiritsChange -= this.OnSpiritsRecordChange;
				CharacterManager.Instance.CurrentCharacter.AbilitiesRecord.onNewAbilitiesChange -= this.OnNewAbilitiesChange;
				CharacterManager.Instance.CurrentCharacter.ArmoryRecord.onNotificationNumberChanged -= this.UpdateNumLabel;
			}
			if (this._itemInventoryComponent != null)
			{
				this._itemInventoryComponent.ItemInventoryChangedEvent -= this.UpdateNumLabel;
			}
		}
	}

	// Token: 0x06004EC6 RID: 20166 RVA: 0x00195AC4 File Offset: 0x00193CC4
	private void OnCharacterLoaded(OnCharacterLoadedEvent evt)
	{
		if (CharacterManager.Instance.CurrentCharacter != null)
		{
			if (this._hudNumberType == MainHudNumberContainer.eHudNumberType.Components || this._hudNumberType == MainHudNumberContainer.eHudNumberType.Items || this._hudNumberType == MainHudNumberContainer.eHudNumberType.Items_And_Components_And_Abilities_And_Armory)
			{
				CharacterManager.Instance.CurrentCharacter.EquipmentRecord.onMaxItemsChange -= this.OnItemsRecordChange;
				CharacterManager.Instance.CurrentCharacter.EquipmentRecord.onNewItemsChange -= this.OnItemsRecordChange;
				CharacterManager.Instance.CurrentCharacter.EquipmentRecord.onNewItemsChange += this.OnItemsRecordChange;
				CharacterManager.Instance.CurrentCharacter.EquipmentRecord.onMaxItemsChange += this.OnItemsRecordChange;
				Coroutines.Run(this.WaitInventoryComponent());
			}
			if (this._hudNumberType == MainHudNumberContainer.eHudNumberType.Abilities || this._hudNumberType == MainHudNumberContainer.eHudNumberType.Items_And_Components_And_Abilities_And_Armory)
			{
				CharacterManager.Instance.CurrentCharacter.AbilitiesRecord.onNewAbilitiesChange -= this.OnNewAbilitiesChange;
				CharacterManager.Instance.CurrentCharacter.AbilitiesRecord.onNewAbilitiesChange += this.OnNewAbilitiesChange;
			}
			if (this._hudNumberType == MainHudNumberContainer.eHudNumberType.Spirit || this._hudNumberType == MainHudNumberContainer.eHudNumberType.InfluenceNotifications)
			{
				CharacterManager.Instance.CurrentCharacter.SpiritsRecord.onMaxSpiritsChange -= this.OnSpiritsRecordChange;
				CharacterManager.Instance.CurrentCharacter.SpiritsRecord.onNewSpiritsChange -= this.OnSpiritsRecordChange;
				CharacterManager.Instance.CurrentCharacter.SpiritsRecord.onMaxSpiritsChange += this.OnSpiritsRecordChange;
				CharacterManager.Instance.CurrentCharacter.SpiritsRecord.onNewSpiritsChange += this.OnSpiritsRecordChange;
			}
			if (this._hudNumberType == MainHudNumberContainer.eHudNumberType.Armory || this._hudNumberType == MainHudNumberContainer.eHudNumberType.Items_And_Components_And_Abilities_And_Armory)
			{
				CharacterManager.Instance.CurrentCharacter.ArmoryRecord.onNotificationNumberChanged += this.UpdateNumLabel;
			}
			this.UpdateNumLabel();
		}
	}

	// Token: 0x06004EC7 RID: 20167 RVA: 0x00195CC4 File Offset: 0x00193EC4
	private IEnumerator WaitInventoryComponent()
	{
		WaitForSeconds wait = new WaitForSeconds(1f);
		while (this != null && this.MyItemInventoryComponent == null)
		{
			yield return wait;
		}
		if (this == null)
		{
			yield break;
		}
		this.MyItemInventoryComponent.ItemInventoryChangedEvent -= this.UpdateNumLabel;
		this.MyItemInventoryComponent.ItemInventoryChangedEvent += this.UpdateNumLabel;
		this.UpdateNumLabel();
		yield break;
	}

	// Token: 0x06004EC8 RID: 20168 RVA: 0x00195CE0 File Offset: 0x00193EE0
	private void Start()
	{
		this.UpdateNumLabel();
	}

	// Token: 0x06004EC9 RID: 20169 RVA: 0x00195CE8 File Offset: 0x00193EE8
	public void UpdateNumLabel()
	{
		int number = 0;
		switch (this._hudNumberType)
		{
		case MainHudNumberContainer.eHudNumberType.Friend:
			number = TrackedProxyPlayerManager.Instance.CalculateNumOnlineFriends();
			break;
		case MainHudNumberContainer.eHudNumberType.Mail:
			this.CheckMail();
			break;
		case MainHudNumberContainer.eHudNumberType.Spirit:
			if (this.MySpiritInventoryComponent != null && this.MySpiritInventoryComponent.AreSpiritsOverflowing)
			{
				base.SetLabel("!", true);
				return;
			}
			number = 0;
			break;
		case MainHudNumberContainer.eHudNumberType.Relic:
			number = ProfileManager.Instance.SocialCurrency;
			break;
		case MainHudNumberContainer.eHudNumberType.Guild:
			number = this.GetGuildCount();
			break;
		case MainHudNumberContainer.eHudNumberType.HUDMenu:
			this.CheckForHudMenu();
			break;
		case MainHudNumberContainer.eHudNumberType.Missions:
			number = this.GetCompletedMissionsCount();
			break;
		case MainHudNumberContainer.eHudNumberType.Abilities:
			if (CharacterManager.Instance.CurrentCharacter != null)
			{
				number = CharacterManager.Instance.CurrentCharacter.AbilitiesRecord.newAbilities.Count;
			}
			break;
		case MainHudNumberContainer.eHudNumberType.Items:
			if (this.MyItemInventoryComponent != null)
			{
				if (this.MyItemInventoryComponent.IsOverflowingWithItems)
				{
					base.SetLabel("!", true);
					return;
				}
				number = this.MyItemInventoryComponent.CountNewItemsOfType(eItemType.Equipment);
			}
			break;
		case MainHudNumberContainer.eHudNumberType.Components:
			if (this.MyItemInventoryComponent != null && this.MyItemInventoryComponent.IsOverflowingWithComponents)
			{
				base.SetLabel("!", true);
				return;
			}
			break;
		case MainHudNumberContainer.eHudNumberType.Items_And_Components_And_Abilities_And_Armory:
			if (this.MyItemInventoryComponent != null)
			{
				if (this.MyItemInventoryComponent.IsOverflowingWithItems || this.MyItemInventoryComponent.IsOverflowingWithComponents)
				{
					base.SetLabel("!", true);
					return;
				}
				if (CharacterManager.Instance.CurrentCharacter != null)
				{
					number = this.MyItemInventoryComponent.CountNewItemsOfType(eItemType.Equipment) + CharacterManager.Instance.CurrentCharacter.AbilitiesRecord.newAbilities.Count + CharacterManager.Instance.CurrentCharacter.ArmoryRecord.GetNotificationNumber();
				}
			}
			break;
		case MainHudNumberContainer.eHudNumberType.InfluenceNotifications:
			if (CharacterManager.Instance.CurrentCharacter != null && CharacterManager.Instance.CurrentCharacter.SpiritsRecord.spirits.Count > CharacterManager.Instance.CurrentCharacter.SpiritsRecord.maxSpirits)
			{
				base.SetLabel("!", true);
				return;
			}
			number = this.GetCompletedMissionsCount() + this.GetUnlockedPrimaryFactionCount() + this.GetPendingFriendRequestCount();
			break;
		case MainHudNumberContainer.eHudNumberType.Armory:
			number = CharacterManager.Instance.CurrentCharacter.ArmoryRecord.GetNotificationNumber();
			break;
		case MainHudNumberContainer.eHudNumberType.Factions:
			number = this.GetUnlockedPrimaryFactionCount();
			break;
		case MainHudNumberContainer.eHudNumberType.PendingFriendRequest:
			number = this._basicInfoHandler.GetPendingFriendRequestCount();
			break;
		}
		base.SetNumber(number);
	}

	// Token: 0x06004ECA RID: 20170 RVA: 0x00195FA0 File Offset: 0x001941A0
	private int GetGuildCount()
	{
		GuildManager manager = Hub.Instance.GetManager<GuildManager>();
		if (manager.CurrentGuild != null)
		{
			return manager.ApplicationCount;
		}
		return manager.InvitationCount;
	}

	// Token: 0x06004ECB RID: 20171 RVA: 0x00195FD0 File Offset: 0x001941D0
	private int GetCompletedMissionsCount()
	{
		return (this._missionsManager == null) ? 0 : this._missionsManager.GetCompletedMissionsCount();
	}

	// Token: 0x06004ECC RID: 20172 RVA: 0x00195FF0 File Offset: 0x001941F0
	private int GetUnlockedPrimaryFactionCount()
	{
		int num = 0;
		for (int i = 0; i < 6; i++)
		{
			if (((eFaction)i).IsNewPrimaryFaction())
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06004ECD RID: 20173 RVA: 0x00196024 File Offset: 0x00194224
	private int GetPendingFriendRequestCount()
	{
		return (this._basicInfoHandler == null) ? 0 : this._basicInfoHandler.GetPendingFriendRequestCount();
	}

	// Token: 0x06004ECE RID: 20174 RVA: 0x00196044 File Offset: 0x00194244
	private void CheckForHudMenu()
	{
		this._messageManager.GetMessageHeaders(0, 10, new EB.Action<eResponseCode, MessageHeadersData>(this.OnGotHeadersForHudMenu));
	}

	// Token: 0x06004ECF RID: 20175 RVA: 0x00196060 File Offset: 0x00194260
	private void OnGotHeadersForHudMenu(eResponseCode response, MessageHeadersData headers)
	{
		int guildCount = this.GetGuildCount();
		this.OnGetMessageHeaders(response, headers, guildCount);
	}

	// Token: 0x06004ED0 RID: 20176 RVA: 0x00196080 File Offset: 0x00194280
	private void CheckMail()
	{
		this._messageManager.GetMessageHeaders(0, 10, new EB.Action<eResponseCode, MessageHeadersData>(this.OnGetMessageHeaders));
	}

	// Token: 0x06004ED1 RID: 20177 RVA: 0x0019609C File Offset: 0x0019429C
	private void OnGetMessageHeaders(eResponseCode response, MessageHeadersData headers, int amount)
	{
		if (this == null)
		{
			return;
		}
		if (response != eResponseCode.Success)
		{
			UnityEngine.Debug.LogError(response);
			return;
		}
		amount += headers.UnreadCount;
		base.SetNumber(amount);
	}

	// Token: 0x06004ED2 RID: 20178 RVA: 0x001960DC File Offset: 0x001942DC
	private void OnGetMessageHeaders(eResponseCode response, MessageHeadersData headers)
	{
		this.OnGetMessageHeaders(response, headers, 0);
	}

	// Token: 0x06004ED3 RID: 20179 RVA: 0x001960E8 File Offset: 0x001942E8
	private void OnCurrencyChange(ProfileManager.eCurrencyType currency, int amount)
	{
		if (UIHierarchyHelper.Instance.AreHudCurrenciesFrozen)
		{
			return;
		}
		if (currency == ProfileManager.eCurrencyType.Social && this._hudNumberType == MainHudNumberContainer.eHudNumberType.Relic)
		{
			this.UpdateNumLabel();
		}
	}

	// Token: 0x06004ED4 RID: 20180 RVA: 0x00196114 File Offset: 0x00194314
	private void OnOnlineFriendsChanged(FriendOnlineEvent e)
	{
		if (this._hudNumberType == MainHudNumberContainer.eHudNumberType.Friend)
		{
			this.UpdateNumLabel();
		}
	}

	// Token: 0x06004ED5 RID: 20181 RVA: 0x00196128 File Offset: 0x00194328
	private void OnFriendsListChanged(FriendsChangedEvent e)
	{
		if (this._hudNumberType == MainHudNumberContainer.eHudNumberType.PendingFriendRequest)
		{
			this.UpdateNumLabel();
		}
	}

	// Token: 0x06004ED6 RID: 20182 RVA: 0x00196140 File Offset: 0x00194340
	private void OnGuildInfoUpdate(GuildData data)
	{
		this.UpdateNumLabel();
	}

	// Token: 0x06004ED7 RID: 20183 RVA: 0x00196148 File Offset: 0x00194348
	private void OnGuildApplicationCountChanged(int count)
	{
		this.UpdateNumLabel();
	}

	// Token: 0x06004ED8 RID: 20184 RVA: 0x00196150 File Offset: 0x00194350
	private void OnGuildInvitationCountChanged(int count)
	{
		this.UpdateNumLabel();
	}

	// Token: 0x06004ED9 RID: 20185 RVA: 0x00196158 File Offset: 0x00194358
	private void OnMailRead(MailReadEvent e)
	{
		this.OnMessageUpdated();
	}

	// Token: 0x06004EDA RID: 20186 RVA: 0x00196160 File Offset: 0x00194360
	private void OnMessageUpdated()
	{
		this.UpdateNumLabel();
	}

	// Token: 0x06004EDB RID: 20187 RVA: 0x00196168 File Offset: 0x00194368
	private void OnMissionsChanged(List<FusionMission> missions)
	{
		this.UpdateNumLabel();
	}

	// Token: 0x06004EDC RID: 20188 RVA: 0x00196170 File Offset: 0x00194370
	private void OnNewAbilitiesChange(SecureCharacterRecordEntryAbilities record)
	{
		this.UpdateNumLabel();
	}

	// Token: 0x06004EDD RID: 20189 RVA: 0x00196178 File Offset: 0x00194378
	private void OnItemsRecordChange(SecureCharacterRecordEntryEquipment record)
	{
		this.UpdateNumLabel();
	}

	// Token: 0x06004EDE RID: 20190 RVA: 0x00196180 File Offset: 0x00194380
	private void OnSpiritsRecordChange(SecureCharacterRecordEntrySpirits record)
	{
		this.UpdateNumLabel();
	}

	// Token: 0x06004EDF RID: 20191 RVA: 0x00196188 File Offset: 0x00194388
	private void OnForceUpdated(MainHUDNumberChangedEvent evt)
	{
		this.UpdateNumLabel();
	}

	// Token: 0x06004EE0 RID: 20192 RVA: 0x00196190 File Offset: 0x00194390
	private IEnumerator RefreshNotifications()
	{
		WaitForSeconds wait = new WaitForSeconds(1f);
		for (;;)
		{
			yield return wait;
			this.UpdateNumLabel();
		}
		yield break;
	}

	// Token: 0x04005323 RID: 21283
	public MainHudNumberContainer.eHudNumberType _hudNumberType;

	// Token: 0x04005324 RID: 21284
	private FusionMessageManager _messageManager;

	// Token: 0x04005325 RID: 21285
	private FusionMissionsManager _missionsManager;

	// Token: 0x04005326 RID: 21286
	private BasicInfoHandler _basicInfoHandler;

	// Token: 0x04005327 RID: 21287
	private ItemInventoryComponent _itemInventoryComponent;

	// Token: 0x04005328 RID: 21288
	private SpiritInventoryComponent _spiritInventoryComponent;

	// Token: 0x02000A17 RID: 2583
	public enum eHudNumberType
	{
		// Token: 0x0400532A RID: 21290
		Friend,
		// Token: 0x0400532B RID: 21291
		Mail,
		// Token: 0x0400532C RID: 21292
		Spirit,
		// Token: 0x0400532D RID: 21293
		Relic,
		// Token: 0x0400532E RID: 21294
		Guild,
		// Token: 0x0400532F RID: 21295
		HUDMenu,
		// Token: 0x04005330 RID: 21296
		Missions,
		// Token: 0x04005331 RID: 21297
		Abilities,
		// Token: 0x04005332 RID: 21298
		Items,
		// Token: 0x04005333 RID: 21299
		Components,
		// Token: 0x04005334 RID: 21300
		Items_And_Components_And_Abilities_And_Armory,
		// Token: 0x04005335 RID: 21301
		InfluenceNotifications,
		// Token: 0x04005336 RID: 21302
		Armory,
		// Token: 0x04005337 RID: 21303
		Factions,
		// Token: 0x04005338 RID: 21304
		PendingFriendRequest
	}
}
