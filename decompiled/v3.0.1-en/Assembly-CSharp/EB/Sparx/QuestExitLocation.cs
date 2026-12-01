using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000883 RID: 2179
	public class QuestExitLocation
	{
		// Token: 0x0600403D RID: 16445 RVA: 0x00155D88 File Offset: 0x00153F88
		private QuestExitLocation()
		{
		}

		// Token: 0x0600403E RID: 16446 RVA: 0x00155D90 File Offset: 0x00153F90
		public QuestExitLocation(QuestExitLocation.eQuestExitLocationType t, Hashtable data)
		{
			this.ExitLocationType = t;
			this.ParseExitLocation(data);
		}

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x06004040 RID: 16448 RVA: 0x00155DC8 File Offset: 0x00153FC8
		// (set) Token: 0x06004041 RID: 16449 RVA: 0x00155DD0 File Offset: 0x00153FD0
		public QuestExitLocation.eQuestExitLocationType ExitLocationType { get; private set; }

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x06004042 RID: 16450 RVA: 0x00155DDC File Offset: 0x00153FDC
		// (set) Token: 0x06004043 RID: 16451 RVA: 0x00155DE4 File Offset: 0x00153FE4
		public OverworldPOI POI { get; private set; }

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x06004044 RID: 16452 RVA: 0x00155DF0 File Offset: 0x00153FF0
		public string POIOverworldRegion
		{
			get
			{
				return (this.POI == null) ? string.Empty : this.POI.OverworldRegion;
			}
		}

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x06004045 RID: 16453 RVA: 0x00155E20 File Offset: 0x00154020
		public int POIID
		{
			get
			{
				return (this.POI == null) ? -1 : this.POI.ID;
			}
		}

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x06004046 RID: 16454 RVA: 0x00155E40 File Offset: 0x00154040
		// (set) Token: 0x06004047 RID: 16455 RVA: 0x00155E48 File Offset: 0x00154048
		public string StarSystemID { get; private set; }

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x06004048 RID: 16456 RVA: 0x00155E54 File Offset: 0x00154054
		// (set) Token: 0x06004049 RID: 16457 RVA: 0x00155E5C File Offset: 0x0015405C
		public int DungeonId { get; private set; }

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x0600404A RID: 16458 RVA: 0x00155E68 File Offset: 0x00154068
		// (set) Token: 0x0600404B RID: 16459 RVA: 0x00155E70 File Offset: 0x00154070
		public string RegionName { get; private set; }

		// Token: 0x0600404C RID: 16460 RVA: 0x00155E7C File Offset: 0x0015407C
		public static QuestExitLocation CreateOrFind(Hashtable data)
		{
			if (data == null)
			{
				return QuestExitLocation.emptyLocation;
			}
			QuestExitLocation.eQuestExitLocationType eQuestExitLocationType = Dot.Enum<QuestExitLocation.eQuestExitLocationType>("type", data, QuestExitLocation.eQuestExitLocationType.Unknown);
			if (eQuestExitLocationType == QuestExitLocation.eQuestExitLocationType.Unknown)
			{
				return QuestExitLocation.emptyLocation;
			}
			string text = Dot.String("name", data, null);
			if (string.IsNullOrEmpty(text))
			{
				return QuestExitLocation.emptyLocation;
			}
			QuestExitLocation questExitLocation;
			if (QuestCatalogData._DataWhileConstructing != null && QuestCatalogData._DataWhileConstructing.ExitLocationData.TryGetValue(text, out questExitLocation))
			{
				return questExitLocation;
			}
			questExitLocation = new QuestExitLocation(eQuestExitLocationType, data);
			if (QuestCatalogData._DataWhileConstructing != null)
			{
				QuestCatalogData._DataWhileConstructing.ExitLocationData.Add(text, questExitLocation);
			}
			return questExitLocation;
		}

		// Token: 0x0600404D RID: 16461 RVA: 0x00155F14 File Offset: 0x00154114
		public void ParseExitLocation(Hashtable data)
		{
			this.RegionName = string.Empty;
			this.POI = null;
			this.DungeonId = -1;
			switch (this.ExitLocationType)
			{
			case QuestExitLocation.eQuestExitLocationType.poi:
			{
				Hashtable hashtable = Dot.Object("poi", data, null);
				this.POI = ((hashtable == null) ? null : OverworldPOI.CreateOrFindPOI(hashtable));
				break;
			}
			case QuestExitLocation.eQuestExitLocationType.dungeon:
				this.DungeonId = Dot.Integer("dungeonId", data, -1);
				break;
			case QuestExitLocation.eQuestExitLocationType.region:
				this.RegionName = Dot.String("region", data, string.Empty);
				break;
			case QuestExitLocation.eQuestExitLocationType.starsystem:
				this.StarSystemID = Dot.String("starSystem", data, string.Empty);
				break;
			}
		}

		// Token: 0x04004804 RID: 18436
		private static QuestExitLocation emptyLocation = new QuestExitLocation
		{
			ExitLocationType = QuestExitLocation.eQuestExitLocationType.Unknown
		};

		// Token: 0x02000884 RID: 2180
		public enum eQuestExitLocationType
		{
			// Token: 0x0400480B RID: 18443
			Unknown,
			// Token: 0x0400480C RID: 18444
			poi,
			// Token: 0x0400480D RID: 18445
			dungeon,
			// Token: 0x0400480E RID: 18446
			region,
			// Token: 0x0400480F RID: 18447
			starsystem
		}
	}
}
