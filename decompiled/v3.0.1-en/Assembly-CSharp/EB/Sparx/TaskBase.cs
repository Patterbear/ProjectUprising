using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200087C RID: 2172
	public class TaskBase
	{
		// Token: 0x06003FC9 RID: 16329 RVA: 0x00154E98 File Offset: 0x00153098
		public TaskBase(Hashtable data, QuestLine line = null)
		{
			this.Id = Dot.String("id", data, string.Empty);
			this.Line = line;
			this.InternalName = Dot.String("internalName", data, string.Empty);
			this.DisplayName = Dot.String("displayName", data, string.Empty);
			this.Objective = new QuestObjective(Dot.Object("objective", data, null));
			this.Difficulties = new Dictionary<QuestDifficulty.QuestDifficultyType, QuestDifficulty>();
			Hashtable hashtable = Dot.Object("difficulties", data, null);
			if (hashtable != null)
			{
				foreach (object obj in hashtable)
				{
					QuestDifficulty questDifficulty = new QuestDifficulty(((DictionaryEntry)obj).Value as Hashtable);
					this.Difficulties.Add(questDifficulty.DifficultyType, questDifficulty);
				}
			}
			this.ExitLocation = QuestExitLocation.CreateOrFind(Dot.Object("exitLocation", data, null));
			this.DungeonStartDialogue = Dot.String("dungeonStartDialogue", data, string.Empty);
			this.BossAggroDialogue = Dot.String("bossAggroDialogue", data, string.Empty);
			this.DungeonEndDialogue = Dot.String("dungeonEndDialogue", data, string.Empty);
			this.ExitDialogueIntro = Dot.String("exitDialogueIntro", data, string.Empty);
			this.ExitDialogueInteract = Dot.String("exitDialogueInteract", data, string.Empty);
			this.PreBossFightDialogueInteract = Dot.String("preBossFightDialogueInteract", data, string.Empty);
			this.TurnInNpc = Dot.String("turnInNpc", data, string.Empty);
			this.TurnInNpcDialogue = Dot.String("turnInNpcDialogue", data, string.Empty);
			this.KickOffDialogue = Dot.String("kickOffDialogue", data, string.Empty);
			this.FailureDialogue = Dot.String("failDialogue", data, string.Empty);
			this.ForceDungeon = (Dot.Integer("forceDungeon", Dot.Object("dungeon", data, null), 0) != 0);
			this.ExitObjectType = Dot.Enum<eExitObjectType>("exitObjectType", data, eExitObjectType.Location);
			if (this.ExitObjectType == eExitObjectType.Interactable)
			{
				this.ExitObjectPrefab = Dot.String("exitObject", data, string.Empty);
				this.ExitObjectCharacterName = string.Empty;
			}
			else if (this.ExitObjectType == eExitObjectType.NPC)
			{
				this.ExitObjectPrefab = string.Empty;
				this.ExitObjectCharacterName = Dot.String("exitObject", data, string.Empty);
			}
			TaskBase.LoadAdditionalNPCs(ref this._exitAdditionalNPCs, "exitAdditionalNPC", data);
			TaskBase.LoadAdditionalNPCs(ref this._preBossFightAdditionalNPCs, "preBossFightAdditionalNPC", data);
			this.PreBossFightObjectType = Dot.Enum<eExitObjectType>("preBossFightObjectType", data, eExitObjectType.NPC);
			this.PreBossFightObjectCharacterName = ((this.PreBossFightObjectType != eExitObjectType.NPC) ? string.Empty : Dot.String("preBossFightObject", data, string.Empty));
			this.DisplayInfo = OverworldPOI.CreateOrFindPOI_SWAT(Dot.Object("poi", data, null));
			this.BattlePlanCost = Dot.Integer("battlePlanCost", data, 0);
			this.StarSystemId = Dot.String("starSystem", data, string.Empty);
			if (QuestCatalogData._DataWhileConstructing != null)
			{
				if (QuestCatalogData._DataWhileConstructing.TaskData.ContainsKey(this.Id))
				{
					Debug.LogError("STORYMANAGER: Duplicate ID for Task {0}", new object[]
					{
						this.Id
					});
				}
				else
				{
					QuestCatalogData._DataWhileConstructing.TaskData.Add(this.Id, this);
				}
			}
		}

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x06003FCA RID: 16330 RVA: 0x00155224 File Offset: 0x00153424
		// (set) Token: 0x06003FCB RID: 16331 RVA: 0x0015522C File Offset: 0x0015342C
		public string Id { get; private set; }

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x06003FCC RID: 16332 RVA: 0x00155238 File Offset: 0x00153438
		// (set) Token: 0x06003FCD RID: 16333 RVA: 0x00155240 File Offset: 0x00153440
		public QuestLine Line { get; private set; }

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x06003FCE RID: 16334 RVA: 0x0015524C File Offset: 0x0015344C
		// (set) Token: 0x06003FCF RID: 16335 RVA: 0x00155254 File Offset: 0x00153454
		public string InternalName { get; private set; }

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x06003FD0 RID: 16336 RVA: 0x00155260 File Offset: 0x00153460
		// (set) Token: 0x06003FD1 RID: 16337 RVA: 0x00155268 File Offset: 0x00153468
		public string DisplayName { get; private set; }

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x06003FD2 RID: 16338 RVA: 0x00155274 File Offset: 0x00153474
		public string Briefing
		{
			get
			{
				return (this.Objective == null) ? string.Empty : this.Objective.Description;
			}
		}

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06003FD3 RID: 16339 RVA: 0x001552A4 File Offset: 0x001534A4
		// (set) Token: 0x06003FD4 RID: 16340 RVA: 0x001552AC File Offset: 0x001534AC
		public QuestObjective Objective { get; private set; }

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06003FD5 RID: 16341 RVA: 0x001552B8 File Offset: 0x001534B8
		public List<RedeemerItem> Rewards
		{
			get
			{
				QuestDifficulty.QuestDifficultyType? questDifficultyType = new QuestDifficulty.QuestDifficultyType?(DungeonSetupManager.Instance.TaskDifficulty);
				if (questDifficultyType == QuestDifficulty.QuestDifficultyType.Unknown || questDifficultyType == QuestDifficulty.QuestDifficultyType.NoneSetting)
				{
					questDifficultyType = StoryLogQuery.GetDifficultyForTask(this);
				}
				return this.GetDifficulty(questDifficultyType).Rewards;
			}
		}

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x06003FD6 RID: 16342 RVA: 0x0015531C File Offset: 0x0015351C
		// (set) Token: 0x06003FD7 RID: 16343 RVA: 0x00155324 File Offset: 0x00153524
		public Dictionary<QuestDifficulty.QuestDifficultyType, QuestDifficulty> Difficulties { get; private set; }

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x06003FD8 RID: 16344 RVA: 0x00155330 File Offset: 0x00153530
		// (set) Token: 0x06003FD9 RID: 16345 RVA: 0x00155338 File Offset: 0x00153538
		public QuestExitLocation ExitLocation { get; private set; }

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x06003FDA RID: 16346 RVA: 0x00155344 File Offset: 0x00153544
		// (set) Token: 0x06003FDB RID: 16347 RVA: 0x0015534C File Offset: 0x0015354C
		public string DungeonStartDialogue { get; private set; }

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06003FDC RID: 16348 RVA: 0x00155358 File Offset: 0x00153558
		// (set) Token: 0x06003FDD RID: 16349 RVA: 0x00155360 File Offset: 0x00153560
		public string BossAggroDialogue { get; private set; }

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06003FDE RID: 16350 RVA: 0x0015536C File Offset: 0x0015356C
		// (set) Token: 0x06003FDF RID: 16351 RVA: 0x00155374 File Offset: 0x00153574
		public string DungeonEndDialogue { get; private set; }

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06003FE0 RID: 16352 RVA: 0x00155380 File Offset: 0x00153580
		// (set) Token: 0x06003FE1 RID: 16353 RVA: 0x00155388 File Offset: 0x00153588
		public string ExitDialogueIntro { get; private set; }

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06003FE2 RID: 16354 RVA: 0x00155394 File Offset: 0x00153594
		// (set) Token: 0x06003FE3 RID: 16355 RVA: 0x0015539C File Offset: 0x0015359C
		public string ExitDialogueInteract { get; private set; }

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x06003FE4 RID: 16356 RVA: 0x001553A8 File Offset: 0x001535A8
		// (set) Token: 0x06003FE5 RID: 16357 RVA: 0x001553B0 File Offset: 0x001535B0
		public string PreBossFightDialogueInteract { get; private set; }

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x06003FE6 RID: 16358 RVA: 0x001553BC File Offset: 0x001535BC
		// (set) Token: 0x06003FE7 RID: 16359 RVA: 0x001553C4 File Offset: 0x001535C4
		public string KickOffDialogue { get; private set; }

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x06003FE8 RID: 16360 RVA: 0x001553D0 File Offset: 0x001535D0
		// (set) Token: 0x06003FE9 RID: 16361 RVA: 0x001553D8 File Offset: 0x001535D8
		public string FailureDialogue { get; private set; }

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x06003FEA RID: 16362 RVA: 0x001553E4 File Offset: 0x001535E4
		// (set) Token: 0x06003FEB RID: 16363 RVA: 0x001553EC File Offset: 0x001535EC
		public string TurnInNpc { get; private set; }

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x06003FEC RID: 16364 RVA: 0x001553F8 File Offset: 0x001535F8
		// (set) Token: 0x06003FED RID: 16365 RVA: 0x00155400 File Offset: 0x00153600
		public string TurnInNpcDialogue { get; private set; }

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06003FEE RID: 16366 RVA: 0x0015540C File Offset: 0x0015360C
		// (set) Token: 0x06003FEF RID: 16367 RVA: 0x00155414 File Offset: 0x00153614
		public bool ForceDungeon { get; private set; }

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06003FF0 RID: 16368 RVA: 0x00155420 File Offset: 0x00153620
		// (set) Token: 0x06003FF1 RID: 16369 RVA: 0x00155428 File Offset: 0x00153628
		public eExitObjectType ExitObjectType { get; private set; }

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06003FF2 RID: 16370 RVA: 0x00155434 File Offset: 0x00153634
		// (set) Token: 0x06003FF3 RID: 16371 RVA: 0x0015543C File Offset: 0x0015363C
		public string ExitObjectPrefab { get; private set; }

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06003FF4 RID: 16372 RVA: 0x00155448 File Offset: 0x00153648
		// (set) Token: 0x06003FF5 RID: 16373 RVA: 0x00155450 File Offset: 0x00153650
		public string ExitObjectCharacterName { get; private set; }

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x06003FF6 RID: 16374 RVA: 0x0015545C File Offset: 0x0015365C
		public List<string> ExitAdditionalNPCs
		{
			get
			{
				return this._exitAdditionalNPCs;
			}
		}

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x06003FF7 RID: 16375 RVA: 0x00155464 File Offset: 0x00153664
		// (set) Token: 0x06003FF8 RID: 16376 RVA: 0x0015546C File Offset: 0x0015366C
		public eExitObjectType PreBossFightObjectType { get; private set; }

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x06003FF9 RID: 16377 RVA: 0x00155478 File Offset: 0x00153678
		// (set) Token: 0x06003FFA RID: 16378 RVA: 0x00155480 File Offset: 0x00153680
		public string PreBossFightObjectCharacterName { get; private set; }

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x06003FFB RID: 16379 RVA: 0x0015548C File Offset: 0x0015368C
		public List<string> PreBossFightAdditionalNPCs
		{
			get
			{
				return this._preBossFightAdditionalNPCs;
			}
		}

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x06003FFC RID: 16380 RVA: 0x00155494 File Offset: 0x00153694
		// (set) Token: 0x06003FFD RID: 16381 RVA: 0x0015549C File Offset: 0x0015369C
		public OverworldPOI DisplayInfo { get; private set; }

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x06003FFE RID: 16382 RVA: 0x001554A8 File Offset: 0x001536A8
		// (set) Token: 0x06003FFF RID: 16383 RVA: 0x001554B0 File Offset: 0x001536B0
		public int BattlePlanCost { get; private set; }

		// Token: 0x06004000 RID: 16384 RVA: 0x001554BC File Offset: 0x001536BC
		public int GetDungeonIdForDifficulty(QuestDifficulty.QuestDifficultyType? type)
		{
			QuestDifficulty difficulty = this.GetDifficulty(type);
			return (difficulty == null) ? 0 : difficulty.DungeonId;
		}

		// Token: 0x06004001 RID: 16385 RVA: 0x001554E4 File Offset: 0x001536E4
		public QuestDifficulty GetDifficulty(QuestDifficulty.QuestDifficultyType? type)
		{
			QuestDifficulty questDifficulty = null;
			if (type == null)
			{
				if (this.Difficulties.Count > 1)
				{
					Debug.LogWarning("DIFFICULTY: No difficulty specified for task '{0}' with multiple choices available", new object[]
					{
						this.DisplayName
					});
				}
				else if (this.Difficulties.Count == 0)
				{
					Debug.LogWarning("DIFFICULTY: No dungeon exists for task '{0}'", new object[]
					{
						this.DisplayName
					});
				}
				questDifficulty = this.GetFirstDifficulty();
				return questDifficulty;
			}
			if (this.Difficulties.TryGetValue(type.Value, out questDifficulty) && questDifficulty != null)
			{
				return questDifficulty;
			}
			return null;
		}

		// Token: 0x06004002 RID: 16386 RVA: 0x00155588 File Offset: 0x00153788
		public QuestDifficulty GetFirstDifficulty()
		{
			for (int i = 0; i < 5; i++)
			{
				QuestDifficulty.QuestDifficultyType key = (QuestDifficulty.QuestDifficultyType)i;
				QuestDifficulty questDifficulty;
				if (this.Difficulties.TryGetValue(key, out questDifficulty) && questDifficulty != null)
				{
					return questDifficulty;
				}
			}
			return null;
		}

		// Token: 0x06004003 RID: 16387 RVA: 0x001555C8 File Offset: 0x001537C8
		private static void LoadAdditionalNPCs(ref List<string> additionalNPCs, string identifierPreFix, Hashtable data)
		{
			string text = Dot.String(string.Format("{0}1", identifierPreFix), data, string.Empty);
			string text2 = Dot.String(string.Format("{0}2", identifierPreFix), data, string.Empty);
			if (!string.IsNullOrEmpty(text) || !string.IsNullOrEmpty(text2))
			{
				additionalNPCs = new List<string>();
				additionalNPCs.Add(text);
				additionalNPCs.Add(text2);
			}
		}

		// Token: 0x040047AC RID: 18348
		private List<string> _exitAdditionalNPCs;

		// Token: 0x040047AD RID: 18349
		private List<string> _preBossFightAdditionalNPCs;

		// Token: 0x040047AE RID: 18350
		public string StarSystemId;
	}
}
