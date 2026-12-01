using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000876 RID: 2166
	public class QuestLine
	{
		// Token: 0x06003F75 RID: 16245 RVA: 0x0015418C File Offset: 0x0015238C
		public QuestLine(Hashtable data)
		{
			this.Id = Dot.String("id", data, string.Empty);
			this.Name = Dot.String("internalName", data, string.Empty);
			this.QuestGiver = QuestGiver.CreateOrFindQuestGiver(Dot.Object("questGiver", data, null));
			this._displayName = QuestCatalogData.TryGetLocalizedValue("displayName", data, null);
			this._defaultTask = QuestCatalogData.TryGetLocalizedValue("defaultTask", data, null);
			this.XpRequired = Dot.Integer("xpRequired", data, 999999999);
			this.DungeonMinLevel = Dot.Integer("dungeonMinLevel", data, 0);
			this.DungeonMaxLevel = Dot.Integer("dungeonMaxLevel", data, 0);
			this.DisplayType = QuestLine.ParseLineDisplayType(Dot.String("displayType", data, string.Empty));
			this.Type = QuestLine.ParseLineType(Dot.String("type", data, string.Empty));
			this.GreetingDialogueId = Dot.String("greeting", data, string.Empty);
			this.DisplayIfLocked = (Dot.Integer("displayIfLocked", data, 0) != 0);
			Hashtable hashtable = Dot.Object("prereqs", data, null);
			this.ForceIntoLog = (1U == Dot.UInteger("forceIntoQuestLog", data, 0U));
			this.Repeatable = (Dot.Integer("repeatable", data, 0) != 0);
			this.SpawnPackageDeprecated = QuestLine.ParseSpawnPackage(Dot.Object("socialSpawning", data, null));
			this.SpawnPackages = QuestLine.ParseSpawnPackagesSet(Dot.Object("socialSpawningSet", data, null));
			this.IsClosed = Dot.Bool("closed", data, false);
			this.ForceIntoDungeonId = Dot.Integer("forceIntoDungeonId", data, -1);
			if (hashtable != null)
			{
				Condition.HasFTEPrereq = false;
				this.Conditions = new ConditionSet(hashtable);
				if (Condition.HasFTEPrereq && QuestCatalogData._DataWhileConstructing != null)
				{
					QuestCatalogData._DataWhileConstructing.FTEPrereqedQuestLines.Add(this);
				}
			}
			DataPopulater.PopulateDataWithHashTableList<LinePointer, QuestLine>(data, "linePointers", this, delegate(List<LinePointer> output, object rawdata, QuestLine questline)
			{
				output.Add(new LinePointer(rawdata as Hashtable));
				questline.LinePointers = output;
			});
			if (this.LinePointers != null && QuestCatalogData._DataWhileConstructing != null)
			{
				QuestCatalogData._DataWhileConstructing.HasLinePointers = true;
			}
			DataPopulater.PopulateDataWithHashTableList<string, QuestLine>(data, "childLines", this, delegate(List<string> output, object rawdata, QuestLine questline)
			{
				output.Add(rawdata as string);
				questline.ChildLines = output;
			});
			DataPopulater.PopulateDataWithHashTableList<string, QuestLine>(data, "cleanUpLines", this, delegate(List<string> output, object rawdata, QuestLine questline)
			{
				output.Add(rawdata as string);
				questline.CleanUpLines = output;
			});
			DataPopulater.PopulateDataWithHashTableDict<BeatTask, QuestLine>(data, "beatTasks", this, delegate(List<BeatTask> output, DictionaryEntry entry, QuestLine questLine)
			{
				output.Add(new BeatTask(entry.Value as Hashtable, questLine));
				questLine.BeatTasks = output;
			});
			DataPopulater.PopulateDataWithHashTableDict<Task, QuestLine>(data, "tasks", this, delegate(List<Task> output, DictionaryEntry entry, QuestLine questLine)
			{
				output.Add(new Task(entry.Value as Hashtable, questLine));
				questLine.Tasks = output;
			});
			DataPopulater.PopulateDataWithHashTableDict<Task, QuestLine>(data, "defaultTasks", this, delegate(List<Task> output, DictionaryEntry entry, QuestLine questLine)
			{
				output.Add(new Task(entry.Value as Hashtable, questLine));
				questLine.DefaultTasks = output;
			});
			Hashtable data2 = Dot.Object("questGroup", data, null);
			this._localizedGroupName = QuestCatalogData.TryGetLocalizedValue("title", data2, string.Empty);
			this._localizedGroupDescription = QuestCatalogData.TryGetLocalizedValue("objectiveText", data2, string.Empty);
		}

		// Token: 0x06003F76 RID: 16246 RVA: 0x001544BC File Offset: 0x001526BC
		public static int QuestLineIdComp(string xId, string yId)
		{
			int num = xId.Length.CompareTo(yId.Length);
			if (num != 0)
			{
				return num;
			}
			return xId.CompareTo(yId);
		}

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x06003F77 RID: 16247 RVA: 0x001544F0 File Offset: 0x001526F0
		// (set) Token: 0x06003F78 RID: 16248 RVA: 0x001544F8 File Offset: 0x001526F8
		public bool Repeatable { get; private set; }

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x06003F79 RID: 16249 RVA: 0x00154504 File Offset: 0x00152704
		// (set) Token: 0x06003F7A RID: 16250 RVA: 0x0015450C File Offset: 0x0015270C
		public string Id { get; private set; }

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x06003F7B RID: 16251 RVA: 0x00154518 File Offset: 0x00152718
		// (set) Token: 0x06003F7C RID: 16252 RVA: 0x00154520 File Offset: 0x00152720
		public string Name { get; private set; }

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x06003F7D RID: 16253 RVA: 0x0015452C File Offset: 0x0015272C
		public string DebugName
		{
			get
			{
				return this.DisplayName + " : " + this.Name;
			}
		}

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x06003F7E RID: 16254 RVA: 0x00154544 File Offset: 0x00152744
		// (set) Token: 0x06003F7F RID: 16255 RVA: 0x0015454C File Offset: 0x0015274C
		public QuestGiver QuestGiver { get; private set; }

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x06003F80 RID: 16256 RVA: 0x00154558 File Offset: 0x00152758
		public string DisplayName
		{
			get
			{
				return this._displayName;
			}
		}

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x06003F81 RID: 16257 RVA: 0x00154568 File Offset: 0x00152768
		public string DefaultTask
		{
			get
			{
				return this._defaultTask;
			}
		}

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x06003F82 RID: 16258 RVA: 0x00154578 File Offset: 0x00152778
		// (set) Token: 0x06003F83 RID: 16259 RVA: 0x00154580 File Offset: 0x00152780
		public int XpRequired { get; private set; }

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x06003F84 RID: 16260 RVA: 0x0015458C File Offset: 0x0015278C
		// (set) Token: 0x06003F85 RID: 16261 RVA: 0x00154594 File Offset: 0x00152794
		public int DungeonMinLevel { get; private set; }

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x06003F86 RID: 16262 RVA: 0x001545A0 File Offset: 0x001527A0
		// (set) Token: 0x06003F87 RID: 16263 RVA: 0x001545A8 File Offset: 0x001527A8
		public int DungeonMaxLevel { get; private set; }

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x06003F88 RID: 16264 RVA: 0x001545B4 File Offset: 0x001527B4
		// (set) Token: 0x06003F89 RID: 16265 RVA: 0x001545BC File Offset: 0x001527BC
		public QuestLine.eType Type { get; private set; }

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x06003F8A RID: 16266 RVA: 0x001545C8 File Offset: 0x001527C8
		// (set) Token: 0x06003F8B RID: 16267 RVA: 0x001545D0 File Offset: 0x001527D0
		public QuestLine.eDisplayType DisplayType { get; private set; }

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x06003F8C RID: 16268 RVA: 0x001545DC File Offset: 0x001527DC
		// (set) Token: 0x06003F8D RID: 16269 RVA: 0x001545E4 File Offset: 0x001527E4
		public string GreetingDialogueId { get; private set; }

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x06003F8E RID: 16270 RVA: 0x001545F0 File Offset: 0x001527F0
		// (set) Token: 0x06003F8F RID: 16271 RVA: 0x001545F8 File Offset: 0x001527F8
		public bool DisplayIfLocked { get; private set; }

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x06003F90 RID: 16272 RVA: 0x00154604 File Offset: 0x00152804
		// (set) Token: 0x06003F91 RID: 16273 RVA: 0x0015460C File Offset: 0x0015280C
		public bool ForceIntoLog { get; private set; }

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x06003F92 RID: 16274 RVA: 0x00154618 File Offset: 0x00152818
		public List<Condition> UserConditions
		{
			get
			{
				return (this.Conditions == null) ? null : this.Conditions.UserConditions;
			}
		}

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x06003F93 RID: 16275 RVA: 0x00154638 File Offset: 0x00152838
		public List<Condition> CharacterConditions
		{
			get
			{
				return (this.Conditions == null) ? null : this.Conditions.CharacterConditions;
			}
		}

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x06003F94 RID: 16276 RVA: 0x00154658 File Offset: 0x00152858
		public List<Condition> DateConditions
		{
			get
			{
				return (this.Conditions == null) ? null : this.Conditions.DateConditions;
			}
		}

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x06003F95 RID: 16277 RVA: 0x00154678 File Offset: 0x00152878
		public List<Condition> SectorBattleConditions
		{
			get
			{
				return (this.Conditions == null) ? null : this.Conditions.SectorBattleConditions;
			}
		}

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x06003F96 RID: 16278 RVA: 0x00154698 File Offset: 0x00152898
		public List<Condition> StarSystemConditions
		{
			get
			{
				return (this.Conditions == null) ? null : this.Conditions.StarSystemConditions;
			}
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x06003F97 RID: 16279 RVA: 0x001546B8 File Offset: 0x001528B8
		// (set) Token: 0x06003F98 RID: 16280 RVA: 0x001546C0 File Offset: 0x001528C0
		public ConditionSet Conditions { get; private set; }

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x06003F99 RID: 16281 RVA: 0x001546CC File Offset: 0x001528CC
		// (set) Token: 0x06003F9A RID: 16282 RVA: 0x001546D4 File Offset: 0x001528D4
		public int ForceIntoDungeonId { get; private set; }

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x06003F9B RID: 16283 RVA: 0x001546E0 File Offset: 0x001528E0
		// (set) Token: 0x06003F9C RID: 16284 RVA: 0x001546E8 File Offset: 0x001528E8
		public List<LinePointer> LinePointers { get; set; }

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x06003F9D RID: 16285 RVA: 0x001546F4 File Offset: 0x001528F4
		// (set) Token: 0x06003F9E RID: 16286 RVA: 0x001546FC File Offset: 0x001528FC
		public List<string> ChildLines { get; set; }

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x06003F9F RID: 16287 RVA: 0x00154708 File Offset: 0x00152908
		// (set) Token: 0x06003FA0 RID: 16288 RVA: 0x00154710 File Offset: 0x00152910
		public List<string> CleanUpLines { get; set; }

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x06003FA1 RID: 16289 RVA: 0x0015471C File Offset: 0x0015291C
		// (set) Token: 0x06003FA2 RID: 16290 RVA: 0x00154724 File Offset: 0x00152924
		public List<BeatTask> BeatTasks { get; set; }

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x06003FA3 RID: 16291 RVA: 0x00154730 File Offset: 0x00152930
		// (set) Token: 0x06003FA4 RID: 16292 RVA: 0x00154738 File Offset: 0x00152938
		public List<Task> Tasks { get; set; }

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x06003FA5 RID: 16293 RVA: 0x00154744 File Offset: 0x00152944
		// (set) Token: 0x06003FA6 RID: 16294 RVA: 0x0015474C File Offset: 0x0015294C
		public List<Task> DefaultTasks { get; set; }

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x06003FA7 RID: 16295 RVA: 0x00154758 File Offset: 0x00152958
		public string LocalizedGroupName
		{
			get
			{
				return this._localizedGroupName;
			}
		}

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x06003FA8 RID: 16296 RVA: 0x00154768 File Offset: 0x00152968
		public string LocalizedGroupDescription
		{
			get
			{
				return this._localizedGroupDescription;
			}
		}

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x06003FA9 RID: 16297 RVA: 0x00154778 File Offset: 0x00152978
		// (set) Token: 0x06003FAA RID: 16298 RVA: 0x00154780 File Offset: 0x00152980
		public QuestLine.SocialSpaceSpawnPackage SpawnPackageDeprecated { get; private set; }

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x06003FAB RID: 16299 RVA: 0x0015478C File Offset: 0x0015298C
		// (set) Token: 0x06003FAC RID: 16300 RVA: 0x00154794 File Offset: 0x00152994
		public bool IsClosed { get; private set; }

		// Token: 0x06003FAD RID: 16301 RVA: 0x001547A0 File Offset: 0x001529A0
		public bool IsEvent()
		{
			return QuestLine.eType.Event == this.Type;
		}

		// Token: 0x06003FAE RID: 16302 RVA: 0x001547AC File Offset: 0x001529AC
		public void ForEachSpawnPackage(Action<QuestLine.SocialSpaceSpawnPackage> Func, bool includeDeprecated)
		{
			int count = this.SpawnPackages.Count;
			for (int i = 0; i < count; i++)
			{
				Func(this.SpawnPackages[i]);
			}
			if (includeDeprecated)
			{
				Func(this.SpawnPackageDeprecated);
			}
		}

		// Token: 0x06003FAF RID: 16303 RVA: 0x001547FC File Offset: 0x001529FC
		public QuestLine.SocialSpaceSpawnPackage GetSocialSpaceSpawningPackage(string socialSpace)
		{
			int count = this.SpawnPackages.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.SpawnPackages[i].socialSpace == socialSpace)
				{
					return this.SpawnPackages[i];
				}
			}
			if (this.SpawnPackageDeprecated != null && this.SpawnPackageDeprecated.socialSpace == socialSpace)
			{
				return this.SpawnPackageDeprecated;
			}
			return null;
		}

		// Token: 0x06003FB0 RID: 16304 RVA: 0x0015487C File Offset: 0x00152A7C
		public static QuestLine.eType ParseLineType(string typeString)
		{
			QuestLine.eType result;
			try
			{
				result = (QuestLine.eType)((int)Enum.Parse(typeof(QuestLine.eType), typeString, true));
			}
			catch
			{
				Debug.LogError("Failed to parse quest type: " + typeString, new object[0]);
				result = QuestLine.eType.Unknown;
			}
			return result;
		}

		// Token: 0x06003FB1 RID: 16305 RVA: 0x001548EC File Offset: 0x00152AEC
		public static QuestLine.eDisplayType ParseLineDisplayType(string typeString)
		{
			if (string.IsNullOrEmpty(typeString))
			{
				return QuestLine.eDisplayType.Unknown;
			}
			QuestLine.eDisplayType result;
			try
			{
				result = (QuestLine.eDisplayType)((int)Enum.Parse(typeof(QuestLine.eDisplayType), typeString, true));
			}
			catch
			{
				Debug.LogError("Failed to parse quest DISPLAY type: " + typeString, new object[0]);
				result = QuestLine.eDisplayType.Unknown;
			}
			return result;
		}

		// Token: 0x06003FB2 RID: 16306 RVA: 0x00154968 File Offset: 0x00152B68
		public TaskBase GetFirstTask()
		{
			if (this.Tasks != null)
			{
				foreach (Task task in this.Tasks)
				{
					if (task != null)
					{
						return task;
					}
				}
			}
			if (this.BeatTasks != null)
			{
				foreach (BeatTask beatTask in this.BeatTasks)
				{
					if (beatTask != null)
					{
						return beatTask;
					}
				}
			}
			if (this.DefaultTasks != null)
			{
				foreach (Task task2 in this.DefaultTasks)
				{
					if (task2 != null)
					{
						return task2;
					}
				}
			}
			return null;
		}

		// Token: 0x06003FB3 RID: 16307 RVA: 0x00154AB8 File Offset: 0x00152CB8
		private static string GetSpawnPackageInternalName(Hashtable spawnPackageData)
		{
			return Dot.String("internalName", spawnPackageData, string.Empty);
		}

		// Token: 0x06003FB4 RID: 16308 RVA: 0x00154ACC File Offset: 0x00152CCC
		private static QuestLine.SocialSpaceSpawnPackage ParseSpawnPackage(Hashtable spawnPackageData)
		{
			if (spawnPackageData == null)
			{
				return null;
			}
			Hashtable hashtable = Dot.Object("questSpawners", spawnPackageData, null);
			if (hashtable == null)
			{
				return null;
			}
			string text = Dot.String("socialSpaceId", spawnPackageData, string.Empty);
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			QuestLine.SocialSpaceSpawnPackage socialSpaceSpawnPackage = new QuestLine.SocialSpaceSpawnPackage();
			socialSpaceSpawnPackage.socialSpace = text;
			socialSpaceSpawnPackage.internalName = QuestLine.GetSpawnPackageInternalName(spawnPackageData);
			socialSpaceSpawnPackage.toSpawn = new Dictionary<int, string>();
			for (int i = 1; i <= 20; i++)
			{
				string value = Dot.String(i.ToString(), hashtable, string.Empty);
				if (!string.IsNullOrEmpty(value))
				{
					socialSpaceSpawnPackage.toSpawn.Add(i, value);
				}
			}
			return socialSpaceSpawnPackage;
		}

		// Token: 0x06003FB5 RID: 16309 RVA: 0x00154B7C File Offset: 0x00152D7C
		private static List<QuestLine.SocialSpaceSpawnPackage> ParseSpawnPackagesSet(Hashtable spawnPackagesData)
		{
			List<QuestLine.SocialSpaceSpawnPackage> list = new List<QuestLine.SocialSpaceSpawnPackage>();
			if (spawnPackagesData != null)
			{
				for (int i = 0; i < 20; i++)
				{
					Hashtable hashtable = Dot.Object(i.ToString(), spawnPackagesData, null);
					if (hashtable != null)
					{
						string spawnPackageInternalName = QuestLine.GetSpawnPackageInternalName(hashtable);
						if (!string.IsNullOrEmpty(spawnPackageInternalName))
						{
							QuestLine.SocialSpaceSpawnPackage socialSpaceSpawnPackage = null;
							if (QuestCatalogData._DataWhileConstructing != null)
							{
								QuestCatalogData._DataWhileConstructing.SocialSpaceSpawningPackageData.TryGetValue(spawnPackageInternalName, out socialSpaceSpawnPackage);
							}
							if (socialSpaceSpawnPackage == null)
							{
								socialSpaceSpawnPackage = QuestLine.ParseSpawnPackage(hashtable);
								if (socialSpaceSpawnPackage != null && QuestCatalogData._DataWhileConstructing != null)
								{
									QuestCatalogData._DataWhileConstructing.SocialSpaceSpawningPackageData.Add(spawnPackageInternalName, socialSpaceSpawnPackage);
								}
							}
							if (socialSpaceSpawnPackage != null)
							{
								list.Add(socialSpaceSpawnPackage);
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06003FB6 RID: 16310 RVA: 0x00154C38 File Offset: 0x00152E38
		public override bool Equals(object obj)
		{
			return obj is QuestLine && (QuestLine)obj == this;
		}

		// Token: 0x06003FB7 RID: 16311 RVA: 0x00154C5C File Offset: 0x00152E5C
		public override int GetHashCode()
		{
			return string.IsNullOrEmpty(this.Id) ? 0 : this.Id.GetHashCode();
		}

		// Token: 0x06003FB8 RID: 16312 RVA: 0x00154C8C File Offset: 0x00152E8C
		public static bool operator ==(QuestLine lhs, QuestLine rhs)
		{
			return object.ReferenceEquals(lhs, rhs) || (lhs != null && rhs != null && lhs.Id == rhs.Id);
		}

		// Token: 0x06003FB9 RID: 16313 RVA: 0x00154CC8 File Offset: 0x00152EC8
		public static bool operator !=(QuestLine lhs, QuestLine rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x04004770 RID: 18288
		private SM_LocalizedString _displayName;

		// Token: 0x04004771 RID: 18289
		private SM_LocalizedString _defaultTask;

		// Token: 0x04004772 RID: 18290
		private SM_LocalizedString _localizedGroupName;

		// Token: 0x04004773 RID: 18291
		private SM_LocalizedString _localizedGroupDescription;

		// Token: 0x04004774 RID: 18292
		private List<QuestLine.SocialSpaceSpawnPackage> SpawnPackages;

		// Token: 0x02000877 RID: 2167
		public enum eType
		{
			// Token: 0x04004792 RID: 18322
			Unknown,
			// Token: 0x04004793 RID: 18323
			Main,
			// Token: 0x04004794 RID: 18324
			Side,
			// Token: 0x04004795 RID: 18325
			Event,
			// Token: 0x04004796 RID: 18326
			Spirit,
			// Token: 0x04004797 RID: 18327
			Daily,
			// Token: 0x04004798 RID: 18328
			Battle,
			// Token: 0x04004799 RID: 18329
			Opportunity,
			// Token: 0x0400479A RID: 18330
			ForceLight,
			// Token: 0x0400479B RID: 18331
			ForceDark,
			// Token: 0x0400479C RID: 18332
			ForceNeutral
		}

		// Token: 0x02000878 RID: 2168
		public enum eDisplayType
		{
			// Token: 0x0400479E RID: 18334
			Unknown,
			// Token: 0x0400479F RID: 18335
			Basic_Repeatable,
			// Token: 0x040047A0 RID: 18336
			Assault,
			// Token: 0x040047A1 RID: 18337
			Lando
		}

		// Token: 0x02000879 RID: 2169
		public enum eOriginType
		{
			// Token: 0x040047A3 RID: 18339
			Unknown,
			// Token: 0x040047A4 RID: 18340
			Opportunity
		}

		// Token: 0x0200087A RID: 2170
		public class SocialSpaceSpawnPackage
		{
			// Token: 0x06003FC1 RID: 16321 RVA: 0x00154D94 File Offset: 0x00152F94
			public bool WillSpawn(string characterToCheck)
			{
				if (this.toSpawn != null)
				{
					foreach (string b in this.toSpawn.Values)
					{
						if (characterToCheck == b)
						{
							return true;
						}
					}
					return false;
				}
				return false;
			}

			// Token: 0x040047A5 RID: 18341
			public const int MaxSpawnSlots = 20;

			// Token: 0x040047A6 RID: 18342
			public string socialSpace;

			// Token: 0x040047A7 RID: 18343
			public string internalName;

			// Token: 0x040047A8 RID: 18344
			public Dictionary<int, string> toSpawn;
		}
	}
}
