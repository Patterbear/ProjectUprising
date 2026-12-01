using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020005F4 RID: 1524
public class ProfileManager
{
	// Token: 0x0600306E RID: 12398 RVA: 0x00116644 File Offset: 0x00114844
	public ProfileManager()
	{
		if (this._playerManager == null)
		{
			this._playerManager = Hub.Instance.GetManager<EB.Sparx.PlayerManager>();
			this._playerManager.CharacterSlotsUpdateEvent += this.OnCharacterSlotsUpdate;
		}
		if (this._resourcesManager == null)
		{
			this._resourcesManager = Hub.Instance.GetManager<ResourcesManager>();
			ResourcesManager resourcesManager = this._resourcesManager;
			resourcesManager.OnResourceChange = (ResourcesManager.ResourceChangeDel)Delegate.Combine(resourcesManager.OnResourceChange, new ResourcesManager.ResourceChangeDel(this.OnResourceChange));
		}
		this._mutedPlayers = new HashSet<Id>();
		GameEngine.Instance.LoginListener.LoginEvent += this.OnLogin;
		FusionCooldownsManager manager = Hub.Instance.GetManager<FusionCooldownsManager>();
		manager.OnCooldownsChanged = (EB.Action<FusionCooldownsChangedData>)Delegate.Combine(manager.OnCooldownsChanged, new EB.Action<FusionCooldownsChangedData>(this.OnCooldownsChanged));
	}

	// Token: 0x1400007D RID: 125
	// (add) Token: 0x0600306F RID: 12399 RVA: 0x0011671C File Offset: 0x0011491C
	// (remove) Token: 0x06003070 RID: 12400 RVA: 0x00116738 File Offset: 0x00114938
	public event System.Action<ProfileManager.eCurrencyType, int> onCurrencyChange;

	// Token: 0x1400007E RID: 126
	// (add) Token: 0x06003071 RID: 12401 RVA: 0x00116754 File Offset: 0x00114954
	// (remove) Token: 0x06003072 RID: 12402 RVA: 0x00116770 File Offset: 0x00114970
	public event System.Action<Id> onPlayerMuted;

	// Token: 0x170006F9 RID: 1785
	// (get) Token: 0x06003073 RID: 12403 RVA: 0x0011678C File Offset: 0x0011498C
	public static ProfileManager Instance
	{
		get
		{
			if (ProfileManager._instance == null)
			{
				ProfileManager._instance = new ProfileManager();
			}
			return ProfileManager._instance;
		}
	}

	// Token: 0x06003074 RID: 12404 RVA: 0x001167A8 File Offset: 0x001149A8
	public static ProfileManager Initialize()
	{
		return ProfileManager.Instance;
	}

	// Token: 0x170006FA RID: 1786
	// (get) Token: 0x06003075 RID: 12405 RVA: 0x001167B0 File Offset: 0x001149B0
	// (set) Token: 0x06003076 RID: 12406 RVA: 0x001167B8 File Offset: 0x001149B8
	public int HardCurrency
	{
		get
		{
			return this._hardCurrency;
		}
		set
		{
			this._hardCurrency = value;
			if (this.onCurrencyChange != null)
			{
				this.onCurrencyChange(ProfileManager.eCurrencyType.Hard, this._hardCurrency);
			}
		}
	}

	// Token: 0x170006FB RID: 1787
	// (get) Token: 0x06003077 RID: 12407 RVA: 0x001167EC File Offset: 0x001149EC
	// (set) Token: 0x06003078 RID: 12408 RVA: 0x001167F4 File Offset: 0x001149F4
	public int SocialCurrency
	{
		get
		{
			return this._socialCurrency;
		}
		set
		{
			this._socialCurrency = value;
			if (this.onCurrencyChange != null)
			{
				this.onCurrencyChange(ProfileManager.eCurrencyType.Social, this._socialCurrency);
			}
		}
	}

	// Token: 0x170006FC RID: 1788
	// (get) Token: 0x06003079 RID: 12409 RVA: 0x00116828 File Offset: 0x00114A28
	// (set) Token: 0x0600307A RID: 12410 RVA: 0x00116830 File Offset: 0x00114A30
	public int NumCharacterSlots
	{
		get
		{
			return this._numCharacterSlots;
		}
		set
		{
			this._numCharacterSlots = value;
		}
	}

	// Token: 0x170006FD RID: 1789
	// (get) Token: 0x0600307B RID: 12411 RVA: 0x0011683C File Offset: 0x00114A3C
	public int MaxCharacterSlots
	{
		get
		{
			return this._maxCharacterSlots;
		}
	}

	// Token: 0x170006FE RID: 1790
	// (get) Token: 0x0600307C RID: 12412 RVA: 0x00116844 File Offset: 0x00114A44
	public int CharacterSlotCost
	{
		get
		{
			return this._characterSlotCost;
		}
	}

	// Token: 0x170006FF RID: 1791
	// (get) Token: 0x0600307D RID: 12413 RVA: 0x0011684C File Offset: 0x00114A4C
	public int MaxItemSlots
	{
		get
		{
			return this._maxItemSlots;
		}
	}

	// Token: 0x17000700 RID: 1792
	// (get) Token: 0x0600307E RID: 12414 RVA: 0x00116854 File Offset: 0x00114A54
	public int MaxSpiritSlots
	{
		get
		{
			return this._maxSpiritSlots;
		}
	}

	// Token: 0x17000701 RID: 1793
	// (get) Token: 0x0600307F RID: 12415 RVA: 0x0011685C File Offset: 0x00114A5C
	// (set) Token: 0x06003080 RID: 12416 RVA: 0x00116864 File Offset: 0x00114A64
	public int CreditExchangeCooldownEnd { get; private set; }

	// Token: 0x17000702 RID: 1794
	// (get) Token: 0x06003081 RID: 12417 RVA: 0x00116870 File Offset: 0x00114A70
	// (set) Token: 0x06003082 RID: 12418 RVA: 0x00116878 File Offset: 0x00114A78
	public int SubscriptionCooldownEnd { get; private set; }

	// Token: 0x06003083 RID: 12419 RVA: 0x00116884 File Offset: 0x00114A84
	private void OnCooldownsChanged(FusionCooldownsChangedData data)
	{
		this.SubscriptionCooldownEnd = data.SubscriptionCooldownEndTime;
		this.CreditExchangeCooldownEnd = data.CreditExchangeCooldownEndTime;
	}

	// Token: 0x06003084 RID: 12420 RVA: 0x001168AC File Offset: 0x00114AAC
	public void OnLogin()
	{
		this._numCharacterSlots = Dot.Integer("characterSlots", Hub.Instance.LoginManager.LoginData, 1);
		this._characterSlotCost = Dot.Integer("characterSlotCost", Hub.Instance.LoginManager.LoginData, 1);
		this._maxCharacterSlots = Dot.Integer("maxCharacterSlots", Hub.Instance.LoginManager.LoginData, 4);
		this._maxItemSlots = Dot.Integer("inventoryLimits.items", Hub.Instance.LoginManager.LoginData, 100);
		this._maxSpiritSlots = Dot.Integer("inventoryLimits.spirits", Hub.Instance.LoginManager.LoginData, 100);
		this.CreditExchangeCooldownEnd = Dot.Integer("userCooldowns.shadowMarketExchange.expiresAt", Hub.Instance.LoginManager.LoginData, -1);
		this.SubscriptionCooldownEnd = Dot.Integer("userCooldowns.longTermSmugglingContract.expiresAt", Hub.Instance.LoginManager.LoginData, -1);
	}

	// Token: 0x06003085 RID: 12421 RVA: 0x0011699C File Offset: 0x00114B9C
	public void OnCharacterSlotsUpdate(int numCharacterSlots)
	{
		this.NumCharacterSlots = numCharacterSlots;
	}

	// Token: 0x06003086 RID: 12422 RVA: 0x001169A8 File Offset: 0x00114BA8
	public void OnResourceChange(ResourcesStatus resourceStatus)
	{
		ResourcesType resource = resourceStatus.GetResource("hc");
		if (resource != null)
		{
			this.HardCurrency = (int)resource.Amount;
		}
		resource = resourceStatus.GetResource("sc");
		if (resource != null)
		{
			this.SocialCurrency = (int)resource.Amount;
		}
	}

	// Token: 0x06003087 RID: 12423 RVA: 0x001169F4 File Offset: 0x00114BF4
	public void MutePlayer(Id playerId)
	{
		this._mutedPlayers.Add(playerId);
		this.onPlayerMuted(playerId);
	}

	// Token: 0x06003088 RID: 12424 RVA: 0x00116A10 File Offset: 0x00114C10
	public bool IsPlayerMuted(Id playerId)
	{
		return this._mutedPlayers.Contains(playerId);
	}

	// Token: 0x06003089 RID: 12425 RVA: 0x00116A20 File Offset: 0x00114C20
	public void OnDrawDebug()
	{
	}

	// Token: 0x0600308A RID: 12426 RVA: 0x00116A24 File Offset: 0x00114C24
	public void OnDebugGUI()
	{
	}

	// Token: 0x0600308B RID: 12427 RVA: 0x00116A28 File Offset: 0x00114C28
	public void OnDebugPanelGUI()
	{
		if (GUILayout.Button("Reset monthly rank modal progress flag", new GUILayoutOption[0]))
		{
			CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord.hasCheckedRank = false;
			CharacterManager.Instance.UpdateCharacter(CharacterManager.Instance.CurrentCharacter, false, null, true, false);
		}
	}

	// Token: 0x04003922 RID: 14626
	private static ProfileManager _instance;

	// Token: 0x04003923 RID: 14627
	private ResourcesManager _resourcesManager;

	// Token: 0x04003924 RID: 14628
	private EB.Sparx.PlayerManager _playerManager;

	// Token: 0x04003925 RID: 14629
	private int _hardCurrency;

	// Token: 0x04003926 RID: 14630
	private int _socialCurrency;

	// Token: 0x04003927 RID: 14631
	private int _numCharacterSlots;

	// Token: 0x04003928 RID: 14632
	private int _maxCharacterSlots;

	// Token: 0x04003929 RID: 14633
	private int _characterSlotCost;

	// Token: 0x0400392A RID: 14634
	private int _maxItemSlots;

	// Token: 0x0400392B RID: 14635
	private int _maxSpiritSlots;

	// Token: 0x0400392C RID: 14636
	private HashSet<Id> _mutedPlayers;

	// Token: 0x020005F5 RID: 1525
	public enum eCurrencyType
	{
		// Token: 0x04003932 RID: 14642
		Hard,
		// Token: 0x04003933 RID: 14643
		Gold,
		// Token: 0x04003934 RID: 14644
		Social,
		// Token: 0x04003935 RID: 14645
		Real,
		// Token: 0x04003936 RID: 14646
		None
	}
}
