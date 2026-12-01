using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000492 RID: 1170
public class BasicProxyPlayerInfo
{
	// Token: 0x060025D4 RID: 9684 RVA: 0x000E4078 File Offset: 0x000E2278
	public BasicProxyPlayerInfo()
	{
	}

	// Token: 0x060025D5 RID: 9685 RVA: 0x000E409C File Offset: 0x000E229C
	public BasicProxyPlayerInfo(GuildMemberData member)
	{
		this.PlayerId = member.Uid;
		this.UserName = member.CharacterName;
		this.GuildID = member.Guild.Id;
		this.GuildEmblem = member.Guild.Emblem;
	}

	// Token: 0x14000060 RID: 96
	// (add) Token: 0x060025D6 RID: 9686 RVA: 0x000E4104 File Offset: 0x000E2304
	// (remove) Token: 0x060025D7 RID: 9687 RVA: 0x000E4120 File Offset: 0x000E2320
	public event System.Action OnBasicInfoUpdated;

	// Token: 0x17000535 RID: 1333
	// (get) Token: 0x060025D8 RID: 9688 RVA: 0x000E413C File Offset: 0x000E233C
	// (set) Token: 0x060025D9 RID: 9689 RVA: 0x000E4144 File Offset: 0x000E2344
	public Id PlayerId { get; set; }

	// Token: 0x17000536 RID: 1334
	// (get) Token: 0x060025DA RID: 9690 RVA: 0x000E4150 File Offset: 0x000E2350
	// (set) Token: 0x060025DB RID: 9691 RVA: 0x000E4158 File Offset: 0x000E2358
	public string UserName { get; set; }

	// Token: 0x17000537 RID: 1335
	// (get) Token: 0x060025DC RID: 9692 RVA: 0x000E4164 File Offset: 0x000E2364
	// (set) Token: 0x060025DD RID: 9693 RVA: 0x000E41A4 File Offset: 0x000E23A4
	public bool IsOnline
	{
		get
		{
			return this._data.ContainsKey("isOnline") && (bool)this._data["isOnline"];
		}
		set
		{
			this._data["isOnline"] = value;
		}
	}

	// Token: 0x17000538 RID: 1336
	// (get) Token: 0x060025DE RID: 9694 RVA: 0x000E41BC File Offset: 0x000E23BC
	public bool InParty
	{
		get
		{
			return PartyHandler.IsInParty && PartyHandler.Instance != null && PartyHandler.Instance.FindPlaceInParty(this.PlayerId) >= 0;
		}
	}

	// Token: 0x17000539 RID: 1337
	// (get) Token: 0x060025DF RID: 9695 RVA: 0x000E41F8 File Offset: 0x000E23F8
	public bool HasCanBeInvited
	{
		get
		{
			return this._data.ContainsKey("canBeInvited");
		}
	}

	// Token: 0x1700053A RID: 1338
	// (get) Token: 0x060025E0 RID: 9696 RVA: 0x000E420C File Offset: 0x000E240C
	// (set) Token: 0x060025E1 RID: 9697 RVA: 0x000E4244 File Offset: 0x000E2444
	public bool CanBeInvited
	{
		get
		{
			return this._data.ContainsKey("canBeInvited") && Convert.ToInt32(this._data["canBeInvited"]) == 1;
		}
		set
		{
			this._data["canBeInvited"] = ((!value) ? 0 : 1);
		}
	}

	// Token: 0x1700053B RID: 1339
	// (get) Token: 0x060025E2 RID: 9698 RVA: 0x000E4274 File Offset: 0x000E2474
	public bool IsLocalPlayer
	{
		get
		{
			return this.PlayerId == Hub.Instance.LoginManager.LocalUserId;
		}
	}

	// Token: 0x1700053C RID: 1340
	// (get) Token: 0x060025E3 RID: 9699 RVA: 0x000E429C File Offset: 0x000E249C
	public bool HasStamina
	{
		get
		{
			return this._data.ContainsKey("stamina");
		}
	}

	// Token: 0x1700053D RID: 1341
	// (get) Token: 0x060025E4 RID: 9700 RVA: 0x000E42B0 File Offset: 0x000E24B0
	// (set) Token: 0x060025E5 RID: 9701 RVA: 0x000E42F0 File Offset: 0x000E24F0
	public int Stamina
	{
		get
		{
			return (!this._data.ContainsKey("stamina")) ? 0 : Convert.ToInt32(this._data["stamina"]);
		}
		set
		{
			this._data["stamina"] = value;
		}
	}

	// Token: 0x1700053E RID: 1342
	// (get) Token: 0x060025E6 RID: 9702 RVA: 0x000E4308 File Offset: 0x000E2508
	public bool HasLevel
	{
		get
		{
			return this._data.ContainsKey("level");
		}
	}

	// Token: 0x1700053F RID: 1343
	// (get) Token: 0x060025E7 RID: 9703 RVA: 0x000E431C File Offset: 0x000E251C
	// (set) Token: 0x060025E8 RID: 9704 RVA: 0x000E435C File Offset: 0x000E255C
	public int Level
	{
		get
		{
			return (!this._data.ContainsKey("level")) ? 0 : Convert.ToInt32(this._data["level"]);
		}
		set
		{
			this._data["level"] = value;
		}
	}

	// Token: 0x17000540 RID: 1344
	// (get) Token: 0x060025E9 RID: 9705 RVA: 0x000E4374 File Offset: 0x000E2574
	// (set) Token: 0x060025EA RID: 9706 RVA: 0x000E4388 File Offset: 0x000E2588
	public string GuildID
	{
		get
		{
			return Dot.String("guildID", this._data, null);
		}
		set
		{
			this._data["guildID"] = value;
		}
	}

	// Token: 0x17000541 RID: 1345
	// (get) Token: 0x060025EB RID: 9707 RVA: 0x000E439C File Offset: 0x000E259C
	// (set) Token: 0x060025EC RID: 9708 RVA: 0x000E43B0 File Offset: 0x000E25B0
	public Hashtable GuildEmblem
	{
		get
		{
			return Dot.Object("guildEmblem", this._data, null);
		}
		set
		{
			this._data["guildEmblem"] = value;
		}
	}

	// Token: 0x17000542 RID: 1346
	// (get) Token: 0x060025ED RID: 9709 RVA: 0x000E43C4 File Offset: 0x000E25C4
	// (set) Token: 0x060025EE RID: 9710 RVA: 0x000E43CC File Offset: 0x000E25CC
	public bool IsFriend { get; set; }

	// Token: 0x17000543 RID: 1347
	// (get) Token: 0x060025EF RID: 9711 RVA: 0x000E43D8 File Offset: 0x000E25D8
	public Hashtable Data
	{
		get
		{
			return this._data;
		}
	}

	// Token: 0x17000544 RID: 1348
	// (get) Token: 0x060025F0 RID: 9712 RVA: 0x000E43E0 File Offset: 0x000E25E0
	// (set) Token: 0x060025F1 RID: 9713 RVA: 0x000E43E8 File Offset: 0x000E25E8
	public float LastUpdateTimestamp { get; set; }

	// Token: 0x060025F2 RID: 9714 RVA: 0x000E43F4 File Offset: 0x000E25F4
	public void ApplyAndCopyData(Hashtable newData)
	{
		this.ApplyData(newData);
		this.CopyData(newData);
	}

	// Token: 0x060025F3 RID: 9715 RVA: 0x000E4404 File Offset: 0x000E2604
	public void CopyData(Hashtable data)
	{
		foreach (object key in data.Keys)
		{
			this._data[key] = data[key];
			if (this.OnBasicInfoUpdated != null)
			{
				this.OnBasicInfoUpdated();
			}
		}
		this.LastUpdateTimestamp = UnityEngine.Time.time;
	}

	// Token: 0x060025F4 RID: 9716 RVA: 0x000E449C File Offset: 0x000E269C
	public void ApplyData(Hashtable newData)
	{
	}

	// Token: 0x060025F5 RID: 9717 RVA: 0x000E44A0 File Offset: 0x000E26A0
	public bool IsOnlineFriend()
	{
		return this.IsFriend && this.IsOnline;
	}

	// Token: 0x17000545 RID: 1349
	// (get) Token: 0x060025F6 RID: 9718 RVA: 0x000E44B8 File Offset: 0x000E26B8
	public bool IsGuildMember
	{
		get
		{
			GuildMemberData memberByUid = this._guildManager.GetMemberByUid(this.PlayerId);
			return memberByUid != null;
		}
	}

	// Token: 0x040030D3 RID: 12499
	public const string KeyIsOnline = "isOnline";

	// Token: 0x040030D4 RID: 12500
	public const string KeyStamina = "stamina";

	// Token: 0x040030D5 RID: 12501
	public const string KeyLevel = "level";

	// Token: 0x040030D6 RID: 12502
	public const string KeyGuildID = "guildID";

	// Token: 0x040030D7 RID: 12503
	public const string KeyGuildEmblem = "guildEmblem";

	// Token: 0x040030D8 RID: 12504
	public const string KeyCanBeInvited = "canBeInvited";

	// Token: 0x040030D9 RID: 12505
	private GuildManager _guildManager = Hub.Instance.GetManager<GuildManager>();

	// Token: 0x040030DA RID: 12506
	private Hashtable _data = new Hashtable();
}
