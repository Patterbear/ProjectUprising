using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000855 RID: 2133
	public class GuildConfigData
	{
		// Token: 0x06003E21 RID: 15905 RVA: 0x001510F0 File Offset: 0x0014F2F0
		public GuildConfigData(Hashtable data)
		{
			this.NameMinCharacters = Dot.Integer("nameMinCharacters", data, 4);
			this.NameMaxCharacters = Dot.Integer("nameMaxCharacters", data, 15);
			this.MemberLimit = Dot.Integer("memberLimit", data, 20);
			this.CreateMinCharacterLevel = Dot.Integer("guildBasic.createMinCharacterLevel", data, 5);
			this.CreateCost = Dot.Integer("guildBasic.createCost", data, -1);
			this.majordomoNameDefault = Dot.String("guildBasic.majordomoNameDefault", data, "Cartel Contact");
			this.majordomoUnlockLevel = Dot.Integer("guildBasic.majordomoUnlockLevel", data, 10);
			this.nameRegex = Dot.String("guildBasic.nameRegex", data, "^[0-9A-Za-z][0-9A-Za-z]{2,14}[0-9A-Za-z]$");
			this.descriptionRegex = Dot.String("guildBasic.descriptionRegex", data, ".*");
			this.RankCurve = new List<GuildRankCurveData>();
			ArrayList arrayList = Dot.Array("rankCurve", data, null);
			if (arrayList != null)
			{
				for (int i = 0; i < arrayList.Count; i++)
				{
					this.RankCurve.Add(new GuildRankCurveData((Hashtable)arrayList[i]));
				}
			}
		}

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x06003E22 RID: 15906 RVA: 0x00151208 File Offset: 0x0014F408
		// (set) Token: 0x06003E23 RID: 15907 RVA: 0x00151210 File Offset: 0x0014F410
		public int CreateCost { get; private set; }

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x06003E24 RID: 15908 RVA: 0x0015121C File Offset: 0x0014F41C
		// (set) Token: 0x06003E25 RID: 15909 RVA: 0x00151224 File Offset: 0x0014F424
		public int CreateMinCharacterLevel { get; private set; }

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x06003E26 RID: 15910 RVA: 0x00151230 File Offset: 0x0014F430
		// (set) Token: 0x06003E27 RID: 15911 RVA: 0x00151238 File Offset: 0x0014F438
		public int NameMinCharacters { get; private set; }

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x06003E28 RID: 15912 RVA: 0x00151244 File Offset: 0x0014F444
		// (set) Token: 0x06003E29 RID: 15913 RVA: 0x0015124C File Offset: 0x0014F44C
		public int NameMaxCharacters { get; private set; }

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x06003E2A RID: 15914 RVA: 0x00151258 File Offset: 0x0014F458
		// (set) Token: 0x06003E2B RID: 15915 RVA: 0x00151260 File Offset: 0x0014F460
		public int MemberLimit { get; private set; }

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x06003E2C RID: 15916 RVA: 0x0015126C File Offset: 0x0014F46C
		// (set) Token: 0x06003E2D RID: 15917 RVA: 0x00151274 File Offset: 0x0014F474
		public string majordomoNameDefault { get; private set; }

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x06003E2E RID: 15918 RVA: 0x00151280 File Offset: 0x0014F480
		// (set) Token: 0x06003E2F RID: 15919 RVA: 0x00151288 File Offset: 0x0014F488
		public int majordomoUnlockLevel { get; private set; }

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x06003E30 RID: 15920 RVA: 0x00151294 File Offset: 0x0014F494
		// (set) Token: 0x06003E31 RID: 15921 RVA: 0x0015129C File Offset: 0x0014F49C
		public string nameRegex { get; private set; }

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x06003E32 RID: 15922 RVA: 0x001512A8 File Offset: 0x0014F4A8
		// (set) Token: 0x06003E33 RID: 15923 RVA: 0x001512B0 File Offset: 0x0014F4B0
		public string descriptionRegex { get; private set; }

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x06003E34 RID: 15924 RVA: 0x001512BC File Offset: 0x0014F4BC
		// (set) Token: 0x06003E35 RID: 15925 RVA: 0x001512C4 File Offset: 0x0014F4C4
		public List<GuildRankCurveData> RankCurve { get; private set; }
	}
}
