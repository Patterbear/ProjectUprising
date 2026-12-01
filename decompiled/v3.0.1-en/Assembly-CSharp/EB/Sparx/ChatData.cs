using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020007FF RID: 2047
	public class ChatData
	{
		// Token: 0x06003B21 RID: 15137 RVA: 0x0014AAD8 File Offset: 0x00148CD8
		public ChatData()
		{
			this.FromUserid = Id.Null;
			this.CharacterName = string.Empty;
			this.CharacterLevel = 0;
			this.TimeStamp = DateTime.Now.ToString("h:mm tt");
		}

		// Token: 0x06003B22 RID: 15138 RVA: 0x0014AB20 File Offset: 0x00148D20
		public ChatData(ChatItem chatItem)
		{
			this.FromUserid = new Id(Dot.String("uid", chatItem.attributes, string.Empty));
			this.FromName = chatItem.name;
			this.Message = chatItem.filtered;
			this.PosixTime = chatItem.ts;
			this.CharacterName = Dot.String("cn", chatItem.attributes, string.Empty);
			this.CharacterLevel = Dot.Integer("cl", chatItem.attributes, 0);
			this.TimeStamp = DateTime.SpecifyKind(Time.FromPosixTime(chatItem.ts), DateTimeKind.Utc).ToLocalTime().ToString("h:mm tt");
			this.GuildId = Dot.String("g_id", chatItem.attributes, string.Empty);
			this.GuildEmblem = Dot.Object("g_emb", chatItem.attributes, null);
			this.Extra = Dot.Object("ext", chatItem.attributes, null);
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06003B24 RID: 15140 RVA: 0x0014AC34 File Offset: 0x00148E34
		// (set) Token: 0x06003B25 RID: 15141 RVA: 0x0014AC3C File Offset: 0x00148E3C
		public Id FromUserid { get; set; }

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06003B26 RID: 15142 RVA: 0x0014AC48 File Offset: 0x00148E48
		// (set) Token: 0x06003B27 RID: 15143 RVA: 0x0014AC50 File Offset: 0x00148E50
		public string FromName { get; set; }

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06003B28 RID: 15144 RVA: 0x0014AC5C File Offset: 0x00148E5C
		// (set) Token: 0x06003B29 RID: 15145 RVA: 0x0014AC64 File Offset: 0x00148E64
		public string Message { get; set; }

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x06003B2A RID: 15146 RVA: 0x0014AC70 File Offset: 0x00148E70
		// (set) Token: 0x06003B2B RID: 15147 RVA: 0x0014AC78 File Offset: 0x00148E78
		public string CharacterName { get; set; }

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06003B2C RID: 15148 RVA: 0x0014AC84 File Offset: 0x00148E84
		// (set) Token: 0x06003B2D RID: 15149 RVA: 0x0014AC8C File Offset: 0x00148E8C
		public int CharacterLevel { get; set; }

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06003B2E RID: 15150 RVA: 0x0014AC98 File Offset: 0x00148E98
		// (set) Token: 0x06003B2F RID: 15151 RVA: 0x0014ACA0 File Offset: 0x00148EA0
		public string TimeStamp { get; set; }

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06003B30 RID: 15152 RVA: 0x0014ACAC File Offset: 0x00148EAC
		// (set) Token: 0x06003B31 RID: 15153 RVA: 0x0014ACB4 File Offset: 0x00148EB4
		public int PosixTime { get; set; }

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06003B32 RID: 15154 RVA: 0x0014ACC0 File Offset: 0x00148EC0
		// (set) Token: 0x06003B33 RID: 15155 RVA: 0x0014ACC8 File Offset: 0x00148EC8
		public string GuildId { get; set; }

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06003B34 RID: 15156 RVA: 0x0014ACD4 File Offset: 0x00148ED4
		// (set) Token: 0x06003B35 RID: 15157 RVA: 0x0014ACDC File Offset: 0x00148EDC
		public Hashtable GuildEmblem { get; set; }

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06003B36 RID: 15158 RVA: 0x0014ACE8 File Offset: 0x00148EE8
		// (set) Token: 0x06003B37 RID: 15159 RVA: 0x0014ACF0 File Offset: 0x00148EF0
		public Hashtable Extra { get; set; }

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06003B38 RID: 15160 RVA: 0x0014ACFC File Offset: 0x00148EFC
		// (set) Token: 0x06003B39 RID: 15161 RVA: 0x0014AD04 File Offset: 0x00148F04
		public eChatChannelType Channel { get; set; }

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06003B3A RID: 15162 RVA: 0x0014AD10 File Offset: 0x00148F10
		public bool IsChatSpiritAnnouncement
		{
			get
			{
				return this.Extra != null && this.Extra.Contains(ChatData.eExtraType.Announcement.ToString());
			}
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06003B3B RID: 15163 RVA: 0x0014AD44 File Offset: 0x00148F44
		public bool IsValidChatSpiritAnnouncement
		{
			get
			{
				return !GameEngine.Instance.AreBundlesAvailable || (this.Extra != null && this.Extra.Contains(ChatData.eExtraType.Announcement.ToString()) && this.Extra.Contains(ChatData.eExtraType.SpiritID.ToString()) && ModelLoader.Instance.GetDataModel<GearModel>(Dot.Integer(ChatData.eExtraType.SpiritID.ToString(), this.Extra, 0)) != null);
			}
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06003B3C RID: 15164 RVA: 0x0014ADD0 File Offset: 0x00148FD0
		public bool Valid
		{
			get
			{
				return !this.IsChatSpiritAnnouncement || this.IsValidChatSpiritAnnouncement;
			}
		}

		// Token: 0x040044C1 RID: 17601
		public const string ATTRIBUTE_KEY_CHANNEL_TYPE = "t";

		// Token: 0x040044C2 RID: 17602
		public const string ATTRIBUTE_KEY_CHARACTER_NAME = "cn";

		// Token: 0x040044C3 RID: 17603
		public const string ATTRIBUTE_KEY_CHARACTER_LEVEL = "cl";

		// Token: 0x040044C4 RID: 17604
		public const string ATTRIBUTE_KEY_GUILD_ID = "g_id";

		// Token: 0x040044C5 RID: 17605
		public const string ATTRIBUTE_KEY_GUILD_EMBLEM = "g_emb";

		// Token: 0x040044C6 RID: 17606
		public const string ATTRIBUTE_KEY_EXTRA = "ext";

		// Token: 0x040044C7 RID: 17607
		public const string ATTRIBUTE_KEY_RECIPIENT_UID = "r_u";

		// Token: 0x040044C8 RID: 17608
		protected static char[] _delimiter = "|".ToCharArray();

		// Token: 0x02000800 RID: 2048
		public enum eExtraType
		{
			// Token: 0x040044D5 RID: 17621
			Unknown,
			// Token: 0x040044D6 RID: 17622
			Announcement,
			// Token: 0x040044D7 RID: 17623
			SpiritID
		}
	}
}
