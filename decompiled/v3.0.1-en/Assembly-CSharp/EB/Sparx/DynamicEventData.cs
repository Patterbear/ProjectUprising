using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000801 RID: 2049
	public class DynamicEventData
	{
		// Token: 0x06003B3D RID: 15165 RVA: 0x0014ADE8 File Offset: 0x00148FE8
		public DynamicEventData(Hashtable data)
		{
			string cdn = Dot.String("cdn", data, string.Empty);
			ArrayList arrayList = Dot.Array("events", data, null);
			this.Entries = new List<DynamicEventEntryData>();
			if (arrayList == null || arrayList.Count < 1)
			{
				return;
			}
			foreach (object obj in arrayList)
			{
				Hashtable data2 = (Hashtable)obj;
				DynamicEventEntryData dynamicEventEntryData = new DynamicEventEntryData(cdn, data2);
				if (dynamicEventEntryData.TemplateName != null)
				{
					this.Entries.Add(dynamicEventEntryData);
				}
			}
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x06003B3E RID: 15166 RVA: 0x0014AEB8 File Offset: 0x001490B8
		// (set) Token: 0x06003B3F RID: 15167 RVA: 0x0014AEC0 File Offset: 0x001490C0
		public List<DynamicEventEntryData> Entries { get; set; }

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06003B40 RID: 15168 RVA: 0x0014AECC File Offset: 0x001490CC
		public int Count
		{
			get
			{
				if (this.Entries == null)
				{
					return 0;
				}
				return this.Entries.Count;
			}
		}

		// Token: 0x06003B41 RID: 15169 RVA: 0x0014AEE8 File Offset: 0x001490E8
		public List<DynamicEventEntryData> GetAllEntriesOfType(DynamicEventData.eEventType type)
		{
			return this.Entries.FindAll((DynamicEventEntryData x) => x.Type == type);
		}

		// Token: 0x06003B42 RID: 15170 RVA: 0x0014AF1C File Offset: 0x0014911C
		public static DynamicEventData.eEventType ParseEventType(string typeString)
		{
			DynamicEventData.eEventType result = DynamicEventData.eEventType.News;
			switch (typeString)
			{
			case "news":
				result = DynamicEventData.eEventType.News;
				break;
			case "news_bullet_list":
				result = DynamicEventData.eEventType.NewsBulletList;
				break;
			case "news_icon_list":
				result = DynamicEventData.eEventType.NewsIconList;
				break;
			case "news_multiple":
				result = DynamicEventData.eEventType.NewsMultiple;
				break;
			case "news_single":
				result = DynamicEventData.eEventType.NewsSingle;
				break;
			case "news_small_ad":
				result = DynamicEventData.eEventType.NewsSmallAd;
				break;
			case "dungeon":
				result = DynamicEventData.eEventType.Dungeon;
				break;
			case "pve_dungeon_mod":
				result = DynamicEventData.eEventType.PVEDungeonMod;
				break;
			case "overworld_dungeon":
				result = DynamicEventData.eEventType.OverworldDungeon;
				break;
			}
			return result;
		}

		// Token: 0x02000802 RID: 2050
		public enum eEventType
		{
			// Token: 0x040044DB RID: 17627
			News,
			// Token: 0x040044DC RID: 17628
			NewsSingle,
			// Token: 0x040044DD RID: 17629
			NewsMultiple,
			// Token: 0x040044DE RID: 17630
			NewsBulletList,
			// Token: 0x040044DF RID: 17631
			NewsIconList,
			// Token: 0x040044E0 RID: 17632
			NewsSmallAd,
			// Token: 0x040044E1 RID: 17633
			Dungeon,
			// Token: 0x040044E2 RID: 17634
			PVEDungeonMod,
			// Token: 0x040044E3 RID: 17635
			OverworldDungeon
		}
	}
}
