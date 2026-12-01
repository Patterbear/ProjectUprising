using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200085E RID: 2142
	public class GuildRankCurveData
	{
		// Token: 0x06003E92 RID: 16018 RVA: 0x00151C08 File Offset: 0x0014FE08
		public GuildRankCurveData(Hashtable data)
		{
			this.XpRequired = Dot.Integer("xp", data, -1);
			this.UltimateChargerBoost = Dot.Double("ultimateChargerBoost", data, 0f);
			this.SellBoost = Dot.Double("sellBoost", data, 0f);
			this.GoldBoost = Dot.Double("goldBoost", data, 0f);
			this.SpiritXpBoost = Dot.Double("spiritXpBoost", data, 0f);
			this.MagicFindBoost = Dot.Double("magicFindBoost", data, 0f);
		}

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x06003E93 RID: 16019 RVA: 0x00151C9C File Offset: 0x0014FE9C
		// (set) Token: 0x06003E94 RID: 16020 RVA: 0x00151CA4 File Offset: 0x0014FEA4
		public int XpRequired { get; private set; }

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x06003E95 RID: 16021 RVA: 0x00151CB0 File Offset: 0x0014FEB0
		// (set) Token: 0x06003E96 RID: 16022 RVA: 0x00151CB8 File Offset: 0x0014FEB8
		public double UltimateChargerBoost { get; private set; }

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x06003E97 RID: 16023 RVA: 0x00151CC4 File Offset: 0x0014FEC4
		// (set) Token: 0x06003E98 RID: 16024 RVA: 0x00151CCC File Offset: 0x0014FECC
		public double SellBoost { get; private set; }

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x06003E99 RID: 16025 RVA: 0x00151CD8 File Offset: 0x0014FED8
		// (set) Token: 0x06003E9A RID: 16026 RVA: 0x00151CE0 File Offset: 0x0014FEE0
		public double GoldBoost { get; private set; }

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x06003E9B RID: 16027 RVA: 0x00151CEC File Offset: 0x0014FEEC
		// (set) Token: 0x06003E9C RID: 16028 RVA: 0x00151CF4 File Offset: 0x0014FEF4
		public double SpiritXpBoost { get; private set; }

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x06003E9D RID: 16029 RVA: 0x00151D00 File Offset: 0x0014FF00
		// (set) Token: 0x06003E9E RID: 16030 RVA: 0x00151D08 File Offset: 0x0014FF08
		public double MagicFindBoost { get; private set; }
	}
}
