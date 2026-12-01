using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000867 RID: 2151
	public class PartyInvitationData
	{
		// Token: 0x06003EF2 RID: 16114 RVA: 0x001525D4 File Offset: 0x001507D4
		public PartyInvitationData(Hashtable data)
		{
			this.PartyId = Dot.String("partyId", data, string.Empty);
			this.Inviter = Dot.String("inviter", data, string.Empty);
			this.InviterCharacter = Dot.String("inviterCharacterName", data, string.Empty);
			this.GameKey = Dot.String("gameKey", data, string.Empty);
			this.InviterId = new Id(Dot.Find("inviterId", data));
			foreach (object obj in data.Keys)
			{
				string text = (string)obj;
				Debug.Log(text, new object[0]);
				Debug.Log(data[text], new object[0]);
			}
		}

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x06003EF3 RID: 16115 RVA: 0x001526D0 File Offset: 0x001508D0
		// (set) Token: 0x06003EF4 RID: 16116 RVA: 0x001526D8 File Offset: 0x001508D8
		public string PartyId { get; private set; }

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x06003EF5 RID: 16117 RVA: 0x001526E4 File Offset: 0x001508E4
		// (set) Token: 0x06003EF6 RID: 16118 RVA: 0x001526EC File Offset: 0x001508EC
		public string Inviter { get; private set; }

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x06003EF7 RID: 16119 RVA: 0x001526F8 File Offset: 0x001508F8
		// (set) Token: 0x06003EF8 RID: 16120 RVA: 0x00152700 File Offset: 0x00150900
		public string InviterCharacter { get; private set; }

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x06003EF9 RID: 16121 RVA: 0x0015270C File Offset: 0x0015090C
		// (set) Token: 0x06003EFA RID: 16122 RVA: 0x00152714 File Offset: 0x00150914
		public string GameKey { get; private set; }

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06003EFB RID: 16123 RVA: 0x00152720 File Offset: 0x00150920
		// (set) Token: 0x06003EFC RID: 16124 RVA: 0x00152728 File Offset: 0x00150928
		public Id InviterId { get; private set; }

		// Token: 0x06003EFD RID: 16125 RVA: 0x00152734 File Offset: 0x00150934
		public override bool Equals(object obj)
		{
			if (obj is PartyInvitationData)
			{
				PartyInvitationData partyInvitationData = (PartyInvitationData)obj;
				return partyInvitationData.Inviter.Equals(this.Inviter) && partyInvitationData.PartyId.Equals(this.PartyId) && partyInvitationData.GameKey.Equals(this.GameKey);
			}
			return false;
		}

		// Token: 0x06003EFE RID: 16126 RVA: 0x00152798 File Offset: 0x00150998
		public override int GetHashCode()
		{
			string text = string.Concat(new string[]
			{
				this.PartyId,
				":",
				this.Inviter,
				":",
				this.GameKey
			});
			return text.GetHashCode();
		}
	}
}
