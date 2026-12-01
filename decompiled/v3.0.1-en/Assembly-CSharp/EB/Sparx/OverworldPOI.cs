using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000887 RID: 2183
	public class OverworldPOI
	{
		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x0600406A RID: 16490 RVA: 0x00156330 File Offset: 0x00154530
		public string DisplayName
		{
			get
			{
				return this._displayName;
			}
		}

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x0600406B RID: 16491 RVA: 0x00156340 File Offset: 0x00154540
		public string Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x0600406C RID: 16492 RVA: 0x00156350 File Offset: 0x00154550
		// (set) Token: 0x0600406D RID: 16493 RVA: 0x00156358 File Offset: 0x00154558
		public string OverworldRegion { get; private set; }

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x0600406E RID: 16494 RVA: 0x00156364 File Offset: 0x00154564
		// (set) Token: 0x0600406F RID: 16495 RVA: 0x0015636C File Offset: 0x0015456C
		public int ID { get; private set; }

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x06004070 RID: 16496 RVA: 0x00156378 File Offset: 0x00154578
		// (set) Token: 0x06004071 RID: 16497 RVA: 0x00156380 File Offset: 0x00154580
		public string DungeonImage { get; private set; }

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x06004072 RID: 16498 RVA: 0x0015638C File Offset: 0x0015458C
		// (set) Token: 0x06004073 RID: 16499 RVA: 0x00156394 File Offset: 0x00154594
		public string DungeonImage2 { get; private set; }

		// Token: 0x06004074 RID: 16500 RVA: 0x001563A0 File Offset: 0x001545A0
		public static OverworldPOI CreateOrFindPOI(Hashtable data)
		{
			if (data == null)
			{
				return null;
			}
			OverworldPOI result = null;
			string[] array = Dot.String("id", data, string.Empty).Split(new char[]
			{
				'/'
			});
			if (array != null)
			{
				int id = (array.Length <= 1) ? -1 : Convert.ToInt32(array[1]);
				string region = (array.Length <= 0) ? string.Empty : array[0];
				result = OverworldPOI.CreateOrFindPOI(id, region, data);
			}
			return result;
		}

		// Token: 0x06004075 RID: 16501 RVA: 0x00156418 File Offset: 0x00154618
		public static OverworldPOI CreateOrFindPOI_SWAT(Hashtable data)
		{
			if (data == null)
			{
				return null;
			}
			string text = Dot.String("id", data, string.Empty);
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			return OverworldPOI.CreateOrFindPOI(text.GetHashCode(), string.Empty, data);
		}

		// Token: 0x06004076 RID: 16502 RVA: 0x00156460 File Offset: 0x00154660
		private static OverworldPOI CreateOrFindPOI(int id, string region, Hashtable data)
		{
			OverworldPOI overworldPOI = null;
			if (QuestCatalogData._DataWhileConstructing != null && QuestCatalogData._DataWhileConstructing.OverworldPOIData.TryGetValue(id, out overworldPOI))
			{
				return overworldPOI;
			}
			overworldPOI = new OverworldPOI
			{
				_displayName = QuestCatalogData.TryGetLocalizedValue("displayName", data, string.Empty),
				_description = QuestCatalogData.TryGetLocalizedValue("description", data, string.Empty),
				OverworldRegion = region,
				ID = id,
				DungeonImage = Dot.String("dungeonImage", data, string.Empty),
				DungeonImage2 = Dot.String("dungeonImage2", data, string.Empty)
			};
			if (QuestCatalogData._DataWhileConstructing != null)
			{
				QuestCatalogData._DataWhileConstructing.OverworldPOIData.Add(id, overworldPOI);
			}
			return overworldPOI;
		}

		// Token: 0x04004820 RID: 18464
		private SM_LocalizedString _displayName;

		// Token: 0x04004821 RID: 18465
		private SM_LocalizedString _description;
	}
}
