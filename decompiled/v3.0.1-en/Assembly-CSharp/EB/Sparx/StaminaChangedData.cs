using System;

namespace EB.Sparx
{
	// Token: 0x02000898 RID: 2200
	public class StaminaChangedData
	{
		// Token: 0x060040EE RID: 16622 RVA: 0x00157B74 File Offset: 0x00155D74
		public StaminaChangedData(int characterId, int originalStamina, int newStamina)
		{
			this.CharacterId = characterId;
			this.OriginalStamina = originalStamina;
			this.NewStamina = newStamina;
		}

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x060040EF RID: 16623 RVA: 0x00157B9C File Offset: 0x00155D9C
		// (set) Token: 0x060040F0 RID: 16624 RVA: 0x00157BA4 File Offset: 0x00155DA4
		public int CharacterId { get; set; }

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x060040F1 RID: 16625 RVA: 0x00157BB0 File Offset: 0x00155DB0
		// (set) Token: 0x060040F2 RID: 16626 RVA: 0x00157BB8 File Offset: 0x00155DB8
		public int OriginalStamina { get; set; }

		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x060040F3 RID: 16627 RVA: 0x00157BC4 File Offset: 0x00155DC4
		// (set) Token: 0x060040F4 RID: 16628 RVA: 0x00157BCC File Offset: 0x00155DCC
		public int NewStamina { get; set; }
	}
}
