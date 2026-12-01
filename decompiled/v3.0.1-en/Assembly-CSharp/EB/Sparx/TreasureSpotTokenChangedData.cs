using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200089F RID: 2207
	public class TreasureSpotTokenChangedData
	{
		// Token: 0x06004128 RID: 16680 RVA: 0x00158224 File Offset: 0x00156424
		public TreasureSpotTokenChangedData(int characterId, TreasureSpotData.eSpotType type, Hashtable data)
		{
			this.CharacterId = characterId;
			this.Type = type;
			this.Data = data;
		}

		// Token: 0x06004129 RID: 16681 RVA: 0x0015824C File Offset: 0x0015644C
		public TreasureSpotTokenChangedData(Hashtable payload)
		{
			this.CharacterId = Dot.Integer("c", payload, -1);
			this.Data = Dot.Object("d", payload, null);
			string text = Dot.String("t", payload, string.Empty);
			text = char.ToUpper(text[0]) + text.Substring(1);
			this.Type = TreasureSpotData.ParseTypeString(text);
		}

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x0600412A RID: 16682 RVA: 0x001582C0 File Offset: 0x001564C0
		// (set) Token: 0x0600412B RID: 16683 RVA: 0x001582C8 File Offset: 0x001564C8
		public int CharacterId { get; set; }

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x0600412C RID: 16684 RVA: 0x001582D4 File Offset: 0x001564D4
		// (set) Token: 0x0600412D RID: 16685 RVA: 0x001582DC File Offset: 0x001564DC
		public TreasureSpotData.eSpotType Type { get; set; }

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x0600412E RID: 16686 RVA: 0x001582E8 File Offset: 0x001564E8
		// (set) Token: 0x0600412F RID: 16687 RVA: 0x001582F0 File Offset: 0x001564F0
		public Hashtable Data { get; set; }
	}
}
