using System;

namespace EB.Sparx
{
	// Token: 0x02000808 RID: 2056
	public class FusionCharacterXPChangedData
	{
		// Token: 0x06003B6F RID: 15215 RVA: 0x0014B4AC File Offset: 0x001496AC
		public FusionCharacterXPChangedData(int characterId, int xp, int level)
		{
			this.CharacterId = characterId;
			this.XP = xp;
			this.Level = level;
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06003B70 RID: 15216 RVA: 0x0014B4D4 File Offset: 0x001496D4
		// (set) Token: 0x06003B71 RID: 15217 RVA: 0x0014B4DC File Offset: 0x001496DC
		public int CharacterId { get; set; }

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06003B72 RID: 15218 RVA: 0x0014B4E8 File Offset: 0x001496E8
		// (set) Token: 0x06003B73 RID: 15219 RVA: 0x0014B4F0 File Offset: 0x001496F0
		public int XP { get; set; }

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x06003B74 RID: 15220 RVA: 0x0014B4FC File Offset: 0x001496FC
		// (set) Token: 0x06003B75 RID: 15221 RVA: 0x0014B504 File Offset: 0x00149704
		public int Level { get; set; }
	}
}
