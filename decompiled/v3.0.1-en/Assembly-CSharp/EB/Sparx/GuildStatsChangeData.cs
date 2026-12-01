using System;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200085F RID: 2143
	public class GuildStatsChangeData
	{
		// Token: 0x06003E9F RID: 16031 RVA: 0x00151D14 File Offset: 0x0014FF14
		public GuildStatsChangeData(GuildData guild, List<string> data)
		{
			if (data.Count < 3)
			{
				this.ContributorUid = new Id(-1);
				this.NewXp = -1;
				this.OldXp = -1;
				this.ContributorNewContribution = -1;
				return;
			}
			this.NewXp = Convert.ToInt32(data[0]);
			this.ContributorUid = new Id(data[1]);
			this.ContributorNewContribution = Convert.ToInt32(data[2]);
			if (guild != null)
			{
				this.OldXp = guild.XP;
			}
			else
			{
				this.OldXp = -1;
			}
		}

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x06003EA0 RID: 16032 RVA: 0x00151DB0 File Offset: 0x0014FFB0
		// (set) Token: 0x06003EA1 RID: 16033 RVA: 0x00151DB8 File Offset: 0x0014FFB8
		public int NewXp { get; private set; }

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06003EA2 RID: 16034 RVA: 0x00151DC4 File Offset: 0x0014FFC4
		// (set) Token: 0x06003EA3 RID: 16035 RVA: 0x00151DCC File Offset: 0x0014FFCC
		public int OldXp { get; private set; }

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x06003EA4 RID: 16036 RVA: 0x00151DD8 File Offset: 0x0014FFD8
		// (set) Token: 0x06003EA5 RID: 16037 RVA: 0x00151DE0 File Offset: 0x0014FFE0
		public Id ContributorUid { get; private set; }

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x06003EA6 RID: 16038 RVA: 0x00151DEC File Offset: 0x0014FFEC
		// (set) Token: 0x06003EA7 RID: 16039 RVA: 0x00151DF4 File Offset: 0x0014FFF4
		public int ContributorNewContribution { get; private set; }
	}
}
