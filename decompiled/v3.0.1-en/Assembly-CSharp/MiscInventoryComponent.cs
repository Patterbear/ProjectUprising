using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200031F RID: 799
public class MiscInventoryComponent : BaseComponent
{
	// Token: 0x1400003D RID: 61
	// (add) Token: 0x06001B1D RID: 6941 RVA: 0x000B7980 File Offset: 0x000B5B80
	// (remove) Token: 0x06001B1E RID: 6942 RVA: 0x000B799C File Offset: 0x000B5B9C
	public event MiscInventoryComponent.OnXPChange onXPChange;

	// Token: 0x1400003E RID: 62
	// (add) Token: 0x06001B1F RID: 6943 RVA: 0x000B79B8 File Offset: 0x000B5BB8
	// (remove) Token: 0x06001B20 RID: 6944 RVA: 0x000B79D4 File Offset: 0x000B5BD4
	public event MiscInventoryComponent.OnKillCountChange onKillCountChange;

	// Token: 0x1400003F RID: 63
	// (add) Token: 0x06001B21 RID: 6945 RVA: 0x000B79F0 File Offset: 0x000B5BF0
	// (remove) Token: 0x06001B22 RID: 6946 RVA: 0x000B7A0C File Offset: 0x000B5C0C
	public event MiscInventoryComponent.OnGoldChange onGoldChange;

	// Token: 0x170003B6 RID: 950
	// (get) Token: 0x06001B23 RID: 6947 RVA: 0x000B7A28 File Offset: 0x000B5C28
	public int XP
	{
		get
		{
			return this._characterRecord.GeneralRecord.xp;
		}
	}

	// Token: 0x170003B7 RID: 951
	// (get) Token: 0x06001B24 RID: 6948 RVA: 0x000B7A3C File Offset: 0x000B5C3C
	// (set) Token: 0x06001B25 RID: 6949 RVA: 0x000B7A44 File Offset: 0x000B5C44
	public int TemporaryXP { get; private set; }

	// Token: 0x170003B8 RID: 952
	// (get) Token: 0x06001B26 RID: 6950 RVA: 0x000B7A50 File Offset: 0x000B5C50
	public long Gold
	{
		get
		{
			if (this._characterRecord == null || this._characterRecord.SparxCharacterData == null)
			{
				return 0L;
			}
			return this._characterRecord.SparxCharacterData.Gold;
		}
	}

	// Token: 0x170003B9 RID: 953
	// (get) Token: 0x06001B27 RID: 6951 RVA: 0x000B7A8C File Offset: 0x000B5C8C
	// (set) Token: 0x06001B28 RID: 6952 RVA: 0x000B7A94 File Offset: 0x000B5C94
	public int TemporaryGold
	{
		get
		{
			return this._tempGold;
		}
		set
		{
			this._tempGold = value;
			this.OnGoldChanged(null);
		}
	}

	// Token: 0x170003BA RID: 954
	// (get) Token: 0x06001B29 RID: 6953 RVA: 0x000B7AA4 File Offset: 0x000B5CA4
	// (set) Token: 0x06001B2A RID: 6954 RVA: 0x000B7AAC File Offset: 0x000B5CAC
	public int Level
	{
		get
		{
			return this._level;
		}
		private set
		{
			this._level = value;
			base.GetComponent<StatsComponent>().Level = this._level;
		}
	}

	// Token: 0x170003BB RID: 955
	// (get) Token: 0x06001B2B RID: 6955 RVA: 0x000B7AC8 File Offset: 0x000B5CC8
	public int KillCount
	{
		get
		{
			return this._killCount;
		}
	}

	// Token: 0x170003BC RID: 956
	// (get) Token: 0x06001B2C RID: 6956 RVA: 0x000B7AD0 File Offset: 0x000B5CD0
	public bool IsAtMaxLevel
	{
		get
		{
			return this._level >= MiscInventoryComponent.MaxLevel;
		}
	}

	// Token: 0x170003BD RID: 957
	// (get) Token: 0x06001B2D RID: 6957 RVA: 0x000B7AE4 File Offset: 0x000B5CE4
	public static int MaxXP
	{
		get
		{
			return GlobalBalanceData.Instance.MaxXP;
		}
	}

	// Token: 0x170003BE RID: 958
	// (get) Token: 0x06001B2E RID: 6958 RVA: 0x000B7AF0 File Offset: 0x000B5CF0
	public static int MaxLevel
	{
		get
		{
			FusionGlobalSettingsData settings = Hub.Instance.GetManager<FusionGlobalSettingsManager>().Settings;
			return settings.LevelCap;
		}
	}

	// Token: 0x06001B2F RID: 6959 RVA: 0x000B7B14 File Offset: 0x000B5D14
	public static int GetLevelFromXP(int xp)
	{
		List<int> levelXPCap = GlobalBalanceData.Instance.levelXPCap;
		for (int i = 0; i < levelXPCap.Count; i++)
		{
			if (xp < levelXPCap[i])
			{
				return i;
			}
		}
		return levelXPCap.Count - 1;
	}

	// Token: 0x06001B30 RID: 6960 RVA: 0x000B7B5C File Offset: 0x000B5D5C
	public static int GetXPCapForLevel(int level)
	{
		List<int> levelXPCap = GlobalBalanceData.Instance.levelXPCap;
		if (level > 0 && level < levelXPCap.Count)
		{
			return levelXPCap[level];
		}
		return levelXPCap[levelXPCap.Count - 1];
	}

	// Token: 0x06001B31 RID: 6961 RVA: 0x000B7BA0 File Offset: 0x000B5DA0
	public static void SetupLevelSliderAndLabel(int xp, UISlider slider, UILabel label)
	{
		float value = 1f;
		MiscInventoryComponent.SetupLevelLabelAndGetFillAmount(xp, label, out value);
		slider.value = value;
	}

	// Token: 0x06001B32 RID: 6962 RVA: 0x000B7BC4 File Offset: 0x000B5DC4
	public static void SetupLevelSliderAndLabel(int xp, UISprite slider, UILabel label)
	{
		float fillAmount = 1f;
		MiscInventoryComponent.SetupLevelLabelAndGetFillAmount(xp, label, out fillAmount);
		slider.fillAmount = fillAmount;
	}

	// Token: 0x06001B33 RID: 6963 RVA: 0x000B7BE8 File Offset: 0x000B5DE8
	public static void SetupLevelLabelAndGetFillAmount(int xp, UILabel label, out float fillAmount)
	{
		int levelFromXP = MiscInventoryComponent.GetLevelFromXP(xp);
		int xpcapForLevel = MiscInventoryComponent.GetXPCapForLevel(levelFromXP);
		int num = (levelFromXP <= 1) ? 0 : MiscInventoryComponent.GetXPCapForLevel(levelFromXP - 1);
		int num2 = xp - num;
		if (levelFromXP < MiscInventoryComponent.MaxLevel)
		{
			label.SetFormattedText("ID_UI_AMT_OF_AMT", new object[]
			{
				num2,
				xpcapForLevel - num
			});
			fillAmount = (float)num2 / (float)(xpcapForLevel - num);
		}
		else
		{
			label.text = "ID_UI_MAX";
			fillAmount = 1f;
		}
	}

	// Token: 0x06001B34 RID: 6964 RVA: 0x000B7C70 File Offset: 0x000B5E70
	public int GetTotalXP()
	{
		List<int> levelXPCap = GlobalBalanceData.Instance.levelXPCap;
		return Mathf.Min(this.XP + this.TemporaryXP, levelXPCap[levelXPCap.Count - 2]);
	}

	// Token: 0x06001B35 RID: 6965 RVA: 0x000B7CA8 File Offset: 0x000B5EA8
	private void Awake()
	{
		this._viewRPC = base.FindReplicationViewForComponent<MiscInventoryComponent>();
		this._network = base.GetComponent<NetworkOwnershipComponent>();
		this._characterRecord = CharacterManager.Instance.CurrentCharacter;
		this.TemporaryXP = 0;
		this.Level = this._characterRecord.GeneralRecord.level;
		this._killCount = this._characterRecord.StatisticsRecord.killCount;
	}

	// Token: 0x06001B36 RID: 6966 RVA: 0x000B7D10 File Offset: 0x000B5F10
	private void OnEnable()
	{
		EventManager.instance.AddListener<GoldChangedEvent>(new EventManager.EventDelegate<GoldChangedEvent>(this.OnGoldChanged), 0);
	}

	// Token: 0x06001B37 RID: 6967 RVA: 0x000B7D2C File Offset: 0x000B5F2C
	private void OnDisable()
	{
		EventManager.instance.RemoveListener<GoldChangedEvent>(new EventManager.EventDelegate<GoldChangedEvent>(this.OnGoldChanged));
	}

	// Token: 0x06001B38 RID: 6968 RVA: 0x000B7D44 File Offset: 0x000B5F44
	public void AddXP(int xp, bool isKiller)
	{
		if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, this._network))
		{
			return;
		}
		EventManager.instance.Raise(new OnXPGainedEvent(base.gameObject, xp));
		if (this.XP < MiscInventoryComponent.MaxXP)
		{
			this.UpdateXP(Mathf.Clamp(this.XP + this.TemporaryXP + xp, 0, MiscInventoryComponent.MaxXP) - this.XP);
		}
		if (isKiller)
		{
			this.UpdateKillCount(this._killCount + 1);
			this._viewRPC.RPC("UpdateKillCount", RPCMode.Others, new object[]
			{
				this._killCount
			});
		}
	}

	// Token: 0x06001B39 RID: 6969 RVA: 0x000B7DF0 File Offset: 0x000B5FF0
	public void UpdateXP(int xp)
	{
		this.TemporaryXP = xp;
		if (this.onXPChange != null)
		{
			this.onXPChange(this.TemporaryXP);
		}
	}

	// Token: 0x06001B3A RID: 6970 RVA: 0x000B7E18 File Offset: 0x000B6018
	[FusionRPC]
	private void UpdateKillCount(int killCount)
	{
		this._killCount = killCount;
		if (this.onKillCountChange != null)
		{
			this.onKillCountChange(this._killCount);
		}
		if (global::PlayerManager.IsLocalPlayer(base.gameObject))
		{
			this._characterRecord.StatisticsRecord.killCount = this._killCount;
		}
	}

	// Token: 0x06001B3B RID: 6971 RVA: 0x000B7E70 File Offset: 0x000B6070
	private void OnGoldChanged(GoldChangedEvent e = null)
	{
		if (this.onGoldChange != null)
		{
			if (e != null)
			{
				this.onGoldChange(e._newGold);
			}
			else
			{
				this.onGoldChange((long)this._tempGold + this.Gold);
			}
		}
	}

	// Token: 0x04001569 RID: 5481
	private int _level = 1;

	// Token: 0x0400156A RID: 5482
	private int _killCount;

	// Token: 0x0400156B RID: 5483
	private ReplicationView _viewRPC;

	// Token: 0x0400156C RID: 5484
	private NetworkOwnershipComponent _network;

	// Token: 0x0400156D RID: 5485
	private CharacterRecord _characterRecord;

	// Token: 0x0400156E RID: 5486
	private int _tempGold;

	// Token: 0x02000B6B RID: 2923
	// (Invoke) Token: 0x060058E8 RID: 22760
	public delegate void OnXPChange(int newXP);

	// Token: 0x02000B6C RID: 2924
	// (Invoke) Token: 0x060058EC RID: 22764
	public delegate void OnKillCountChange(int killCount);

	// Token: 0x02000B6D RID: 2925
	// (Invoke) Token: 0x060058F0 RID: 22768
	public delegate void OnGoldChange(long newGold);
}
