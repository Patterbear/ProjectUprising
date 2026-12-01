using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200085B RID: 2139
	public class GuildMemberData
	{
		// Token: 0x06003E78 RID: 15992 RVA: 0x001519F8 File Offset: 0x0014FBF8
		public GuildMemberData(Hashtable data)
		{
			this.Uid = new Id(Dot.Find("uid", data));
			this.Name = Dot.String("name", data, "PlaceHolder");
			Hashtable hashtable = Dot.Object("char", data, null);
			if (hashtable == null)
			{
				hashtable = new Hashtable();
			}
			this.CharacterName = Dot.String("name", hashtable, "CN PlaceHolder");
			this.CharacterLevel = Dot.Integer("level", hashtable, 0);
			this.CharacterClass = Dot.Enum<eClass>("class", hashtable, eClass.Player);
			this.Role = Dot.Enum<GuildMemberData.eRoleType>("role", data, GuildMemberData.eRoleType.Unknown);
			this.Contribution = Dot.Integer("contribution", data, 0);
			this.LastActiveTime = Dot.Integer("lastActiveTime", data, 0);
		}

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06003E79 RID: 15993 RVA: 0x00151AC0 File Offset: 0x0014FCC0
		// (set) Token: 0x06003E7A RID: 15994 RVA: 0x00151AC8 File Offset: 0x0014FCC8
		public Id Uid { get; set; }

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06003E7B RID: 15995 RVA: 0x00151AD4 File Offset: 0x0014FCD4
		// (set) Token: 0x06003E7C RID: 15996 RVA: 0x00151ADC File Offset: 0x0014FCDC
		public string Name { get; set; }

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x06003E7D RID: 15997 RVA: 0x00151AE8 File Offset: 0x0014FCE8
		// (set) Token: 0x06003E7E RID: 15998 RVA: 0x00151AF0 File Offset: 0x0014FCF0
		public string CharacterName { get; set; }

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x06003E7F RID: 15999 RVA: 0x00151AFC File Offset: 0x0014FCFC
		// (set) Token: 0x06003E80 RID: 16000 RVA: 0x00151B04 File Offset: 0x0014FD04
		public int CharacterLevel { get; set; }

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x06003E81 RID: 16001 RVA: 0x00151B10 File Offset: 0x0014FD10
		// (set) Token: 0x06003E82 RID: 16002 RVA: 0x00151B18 File Offset: 0x0014FD18
		public eClass CharacterClass { get; set; }

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x06003E83 RID: 16003 RVA: 0x00151B24 File Offset: 0x0014FD24
		// (set) Token: 0x06003E84 RID: 16004 RVA: 0x00151B2C File Offset: 0x0014FD2C
		public GuildMemberData.eRoleType Role { get; set; }

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06003E85 RID: 16005 RVA: 0x00151B38 File Offset: 0x0014FD38
		// (set) Token: 0x06003E86 RID: 16006 RVA: 0x00151B40 File Offset: 0x0014FD40
		public int Contribution { get; set; }

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x06003E87 RID: 16007 RVA: 0x00151B4C File Offset: 0x0014FD4C
		// (set) Token: 0x06003E88 RID: 16008 RVA: 0x00151B54 File Offset: 0x0014FD54
		public int LastActiveTime { get; set; }

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x06003E89 RID: 16009 RVA: 0x00151B60 File Offset: 0x0014FD60
		// (set) Token: 0x06003E8A RID: 16010 RVA: 0x00151B68 File Offset: 0x0014FD68
		public GuildData Guild { get; set; }

		// Token: 0x0200085C RID: 2140
		public enum eRoleType
		{
			// Token: 0x040046F1 RID: 18161
			Unknown,
			// Token: 0x040046F2 RID: 18162
			Recruit,
			// Token: 0x040046F3 RID: 18163
			Regular,
			// Token: 0x040046F4 RID: 18164
			Officer,
			// Token: 0x040046F5 RID: 18165
			Master
		}
	}
}
