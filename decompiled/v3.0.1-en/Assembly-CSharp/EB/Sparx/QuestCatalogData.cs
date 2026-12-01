using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace EB.Sparx
{
	// Token: 0x02000871 RID: 2161
	public class QuestCatalogData
	{
		// Token: 0x06003F3B RID: 16187 RVA: 0x001537E8 File Offset: 0x001519E8
		public QuestCatalogData()
		{
			this.QuestLines = new List<QuestLine>();
			this.QuestLinesById = new Dictionary<string, QuestLine>();
			this.ExitLocationData = new Dictionary<string, QuestExitLocation>();
			this.OverworldPOIData = new Dictionary<int, OverworldPOI>();
			this.QuestGiverData = new Dictionary<string, QuestGiver>();
			this.TaskData = new Dictionary<string, TaskBase>();
			this.SocialSpaceSpawningPackageData = new Dictionary<string, QuestLine.SocialSpaceSpawnPackage>();
			this.FTEPrereqedQuestLines = new List<QuestLine>();
			this.HasLinePointers = false;
		}

		// Token: 0x06003F3C RID: 16188 RVA: 0x0015385C File Offset: 0x00151A5C
		public QuestCatalogData(Hashtable data)
		{
			if (data != null)
			{
				Hashtable counts = Dot.Object("counts", data, null);
				this.InitCounts(counts);
				Hashtable hashtable = Dot.Object("lines", data, null);
				foreach (object obj in hashtable)
				{
					Hashtable data2 = ((DictionaryEntry)obj).Value as Hashtable;
					this.AddQuestLine(data2);
				}
			}
			this.PostConstruct();
		}

		// Token: 0x06003F3D RID: 16189 RVA: 0x0015390C File Offset: 0x00151B0C
		public QuestCatalogData(JsonTextReader jsonTextReader)
		{
			bool flag = false;
			while (jsonTextReader.Read())
			{
				if (jsonTextReader.TokenType == JsonToken.StartObject)
				{
					if (!flag)
					{
						Hashtable counts = Response.ParseHashtable(jsonTextReader);
						this.InitCounts(counts);
						flag = true;
						while (jsonTextReader.TokenType != JsonToken.StartObject)
						{
							jsonTextReader.Read();
						}
					}
					else
					{
						Hashtable data = Response.ParseHashtable(jsonTextReader);
						this.AddQuestLine(data);
					}
				}
				else if (jsonTextReader.TokenType == JsonToken.EndObject)
				{
					break;
				}
			}
			jsonTextReader.Read();
			this.PostConstruct();
		}

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x06003F3E RID: 16190 RVA: 0x001539A4 File Offset: 0x00151BA4
		// (set) Token: 0x06003F3F RID: 16191 RVA: 0x001539AC File Offset: 0x00151BAC
		public List<QuestLine> FTEPrereqedQuestLines { get; private set; }

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x06003F40 RID: 16192 RVA: 0x001539B8 File Offset: 0x00151BB8
		// (set) Token: 0x06003F41 RID: 16193 RVA: 0x001539C0 File Offset: 0x00151BC0
		public List<QuestLine> QuestLines { get; private set; }

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x06003F42 RID: 16194 RVA: 0x001539CC File Offset: 0x00151BCC
		// (set) Token: 0x06003F43 RID: 16195 RVA: 0x001539D4 File Offset: 0x00151BD4
		public Dictionary<string, QuestLine> QuestLinesById { get; private set; }

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x06003F44 RID: 16196 RVA: 0x001539E0 File Offset: 0x00151BE0
		// (set) Token: 0x06003F45 RID: 16197 RVA: 0x001539E8 File Offset: 0x00151BE8
		public Dictionary<int, OverworldPOI> OverworldPOIData { get; private set; }

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x06003F46 RID: 16198 RVA: 0x001539F4 File Offset: 0x00151BF4
		// (set) Token: 0x06003F47 RID: 16199 RVA: 0x001539FC File Offset: 0x00151BFC
		public Dictionary<string, QuestExitLocation> ExitLocationData { get; private set; }

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x06003F48 RID: 16200 RVA: 0x00153A08 File Offset: 0x00151C08
		// (set) Token: 0x06003F49 RID: 16201 RVA: 0x00153A10 File Offset: 0x00151C10
		public Dictionary<string, QuestGiver> QuestGiverData { get; private set; }

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x06003F4A RID: 16202 RVA: 0x00153A1C File Offset: 0x00151C1C
		// (set) Token: 0x06003F4B RID: 16203 RVA: 0x00153A24 File Offset: 0x00151C24
		public Dictionary<string, TaskBase> TaskData { get; private set; }

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x06003F4C RID: 16204 RVA: 0x00153A30 File Offset: 0x00151C30
		// (set) Token: 0x06003F4D RID: 16205 RVA: 0x00153A38 File Offset: 0x00151C38
		public Dictionary<string, QuestLine.SocialSpaceSpawnPackage> SocialSpaceSpawningPackageData { get; private set; }

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x06003F4E RID: 16206 RVA: 0x00153A44 File Offset: 0x00151C44
		// (set) Token: 0x06003F4F RID: 16207 RVA: 0x00153A4C File Offset: 0x00151C4C
		public bool HasLinePointers { get; set; }

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x06003F50 RID: 16208 RVA: 0x00153A58 File Offset: 0x00151C58
		// (set) Token: 0x06003F51 RID: 16209 RVA: 0x00153A60 File Offset: 0x00151C60
		public static QuestCatalogData _DataWhileConstructing { get; private set; }

		// Token: 0x06003F52 RID: 16210 RVA: 0x00153A68 File Offset: 0x00151C68
		public static SM_LocalizedString TryGetLocalizedValue(string key, Hashtable data, string defaultValue)
		{
			if (Dot.Is<IDictionary>(key, data))
			{
				return new SM_LocalizedString(Dot.Loc(key, data, defaultValue), true);
			}
			return new SM_LocalizedString(Dot.String(key, data, defaultValue), false);
		}

		// Token: 0x06003F53 RID: 16211 RVA: 0x00153A94 File Offset: 0x00151C94
		private void AddQuestLine(Hashtable data)
		{
			QuestLine questLine = new QuestLine(data);
			this.QuestLines.Add(questLine);
			this.QuestLinesById.Add(questLine.Id, questLine);
		}

		// Token: 0x06003F54 RID: 16212 RVA: 0x00153AC8 File Offset: 0x00151CC8
		private void PostConstruct()
		{
			this.QuestLines.Sort((QuestLine x, QuestLine y) => QuestLine.QuestLineIdComp(x.Id, y.Id));
			QuestCatalogData._DataWhileConstructing = null;
		}

		// Token: 0x06003F55 RID: 16213 RVA: 0x00153B04 File Offset: 0x00151D04
		private void InitCounts(Hashtable counts)
		{
			int capacity = Dot.Integer("lines", counts, 3200);
			int capacity2 = Dot.Integer("tasks", counts, 3200);
			int capacity3 = Dot.Integer("givers", counts, 60);
			int capacity4 = Dot.Integer("pois", counts, 30);
			int capacity5 = Dot.Integer("social_sets", counts, 20);
			int capacity6 = Dot.Integer("exit_pois", counts, 20);
			this.QuestLines = new List<QuestLine>(capacity);
			this.QuestLinesById = new Dictionary<string, QuestLine>(capacity);
			this.ExitLocationData = new Dictionary<string, QuestExitLocation>(capacity6);
			this.OverworldPOIData = new Dictionary<int, OverworldPOI>(capacity4);
			this.QuestGiverData = new Dictionary<string, QuestGiver>(capacity3);
			this.TaskData = new Dictionary<string, TaskBase>(capacity2);
			this.SocialSpaceSpawningPackageData = new Dictionary<string, QuestLine.SocialSpaceSpawnPackage>(capacity5);
			this.FTEPrereqedQuestLines = new List<QuestLine>(1);
			QuestCatalogData._DataWhileConstructing = this;
			this.HasLinePointers = false;
		}
	}
}
