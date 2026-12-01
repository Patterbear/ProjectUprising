using System;

namespace EB.Sparx
{
	// Token: 0x0200089C RID: 2204
	public class TitlesChangedData
	{
		// Token: 0x06004115 RID: 16661 RVA: 0x00157F8C File Offset: 0x0015618C
		public TitlesChangedData(int characterId, string titleId)
		{
			this.CharacterId = characterId;
			this.TitleId = titleId;
		}

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x06004116 RID: 16662 RVA: 0x00157FA4 File Offset: 0x001561A4
		// (set) Token: 0x06004117 RID: 16663 RVA: 0x00157FAC File Offset: 0x001561AC
		public int CharacterId { get; private set; }

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x06004118 RID: 16664 RVA: 0x00157FB8 File Offset: 0x001561B8
		// (set) Token: 0x06004119 RID: 16665 RVA: 0x00157FC0 File Offset: 0x001561C0
		public string TitleId { get; private set; }
	}
}
