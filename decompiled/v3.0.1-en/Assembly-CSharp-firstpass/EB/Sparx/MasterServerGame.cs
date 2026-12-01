using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020005EA RID: 1514
	public class MasterServerGame
	{
		// Token: 0x06002A13 RID: 10771 RVA: 0x000AAB8C File Offset: 0x000A8D8C
		public MasterServerGame(object data)
		{
			this.Id = Dot.Long("id", data, 0L);
			this.PlayerCount = Dot.Integer("player_count", data, 0);
			this.MaxPlayers = Dot.Integer("max_players", data, 0);
			this.Attributes = Dot.Object("attributes", data, new Hashtable());
		}

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x06002A14 RID: 10772 RVA: 0x000AABEC File Offset: 0x000A8DEC
		// (set) Token: 0x06002A15 RID: 10773 RVA: 0x000AABF4 File Offset: 0x000A8DF4
		public long Id { get; private set; }

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06002A16 RID: 10774 RVA: 0x000AAC00 File Offset: 0x000A8E00
		// (set) Token: 0x06002A17 RID: 10775 RVA: 0x000AAC08 File Offset: 0x000A8E08
		public int PlayerCount { get; private set; }

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06002A18 RID: 10776 RVA: 0x000AAC14 File Offset: 0x000A8E14
		// (set) Token: 0x06002A19 RID: 10777 RVA: 0x000AAC1C File Offset: 0x000A8E1C
		public int MaxPlayers { get; private set; }

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06002A1A RID: 10778 RVA: 0x000AAC28 File Offset: 0x000A8E28
		// (set) Token: 0x06002A1B RID: 10779 RVA: 0x000AAC30 File Offset: 0x000A8E30
		public Hashtable Attributes { get; private set; }

		// Token: 0x06002A1C RID: 10780 RVA: 0x000AAC3C File Offset: 0x000A8E3C
		public override string ToString()
		{
			return Debug.Format("[MasterServerGame: Id={0}, PlayerCount={1}, MaxPlayers={2}, Attributes={3}]", new object[]
			{
				this.Id,
				this.PlayerCount,
				this.MaxPlayers,
				this.Attributes
			});
		}
	}
}
