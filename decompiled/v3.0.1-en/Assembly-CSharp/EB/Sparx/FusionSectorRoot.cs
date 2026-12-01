using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000846 RID: 2118
	public class FusionSectorRoot
	{
		// Token: 0x06003D89 RID: 15753 RVA: 0x0014F3D0 File Offset: 0x0014D5D0
		public FusionSectorRoot()
		{
			this.Sectors = new List<FusionSector>();
			this.DataReady = false;
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06003D8A RID: 15754 RVA: 0x0014F3EC File Offset: 0x0014D5EC
		// (set) Token: 0x06003D8B RID: 15755 RVA: 0x0014F3F4 File Offset: 0x0014D5F4
		public List<FusionSector> Sectors { get; private set; }

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x06003D8C RID: 15756 RVA: 0x0014F400 File Offset: 0x0014D600
		// (set) Token: 0x06003D8D RID: 15757 RVA: 0x0014F408 File Offset: 0x0014D608
		public bool DataReady { get; private set; }

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06003D8E RID: 15758 RVA: 0x0014F414 File Offset: 0x0014D614
		// (set) Token: 0x06003D8F RID: 15759 RVA: 0x0014F41C File Offset: 0x0014D61C
		public Dictionary<string, FusionStarSystem> StarSystemsById { get; private set; }

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06003D90 RID: 15760 RVA: 0x0014F428 File Offset: 0x0014D628
		// (set) Token: 0x06003D91 RID: 15761 RVA: 0x0014F430 File Offset: 0x0014D630
		public Dictionary<string, FusionWorld> WorldsById { get; private set; }

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06003D92 RID: 15762 RVA: 0x0014F43C File Offset: 0x0014D63C
		// (set) Token: 0x06003D93 RID: 15763 RVA: 0x0014F444 File Offset: 0x0014D644
		public Dictionary<string, FusionSocialSpace> SocialSpacesById { get; private set; }

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06003D94 RID: 15764 RVA: 0x0014F450 File Offset: 0x0014D650
		// (set) Token: 0x06003D95 RID: 15765 RVA: 0x0014F458 File Offset: 0x0014D658
		public Dictionary<string, FusionSocialSpace> SocialSpacesByRegionId { get; private set; }

		// Token: 0x06003D96 RID: 15766 RVA: 0x0014F464 File Offset: 0x0014D664
		public void RepopulateData(Hashtable data)
		{
			Hashtable hashtable = Dot.Object("sectorMap.starSystems", data, null);
			if (hashtable != null)
			{
				ArrayList sectorBattleInstancesData = Dot.Array("sectorBattleInstances", data, new ArrayList());
				this.Sectors = this.ParseSectorsAndStarSystems(hashtable, sectorBattleInstancesData);
				this.PostProcessData();
				this.DataReady = true;
			}
		}

		// Token: 0x06003D97 RID: 15767 RVA: 0x0014F4B0 File Offset: 0x0014D6B0
		private void PostProcessData()
		{
			this.StarSystemsById = new Dictionary<string, FusionStarSystem>();
			this.WorldsById = new Dictionary<string, FusionWorld>();
			this.SocialSpacesById = new Dictionary<string, FusionSocialSpace>();
			this.SocialSpacesByRegionId = new Dictionary<string, FusionSocialSpace>();
			foreach (FusionSector fusionSector in this.Sectors)
			{
				foreach (FusionStarSystem fusionStarSystem in fusionSector.StarSystems)
				{
					this.StarSystemsById.Add(fusionStarSystem.Id, fusionStarSystem);
					foreach (FusionWorld fusionWorld in fusionStarSystem.Worlds)
					{
						this.WorldsById.Add(fusionWorld.Id, fusionWorld);
						fusionWorld.Parent = fusionStarSystem;
						foreach (FusionSocialSpace fusionSocialSpace in fusionWorld.SocialSpaces)
						{
							fusionSocialSpace.Parent = fusionWorld;
							this.SocialSpacesById.Add(fusionSocialSpace.Id, fusionSocialSpace);
							if (!this.SocialSpacesByRegionId.ContainsKey(fusionSocialSpace.RegionId))
							{
								this.SocialSpacesByRegionId.Add(fusionSocialSpace.RegionId, fusionSocialSpace);
							}
						}
					}
				}
			}
		}

		// Token: 0x06003D98 RID: 15768 RVA: 0x0014F6A4 File Offset: 0x0014D8A4
		private List<FusionSector> ParseSectorsAndStarSystems(Hashtable starSystemsData, ArrayList sectorBattleInstancesData)
		{
			List<FusionSector> list = new List<FusionSector>();
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			foreach (object obj in starSystemsData)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				FusionStarSystem fusionStarSystem = new FusionStarSystem();
				fusionStarSystem.Id = dictionaryEntry.Key.ToString();
				fusionStarSystem.InternalName = Dot.String("internalName", dictionaryEntry.Value, string.Empty);
				fusionStarSystem.DisplayName = Dot.Loc("displayName", dictionaryEntry.Value, string.Empty);
				fusionStarSystem.Description = Dot.Loc("description", dictionaryEntry.Value, string.Empty);
				fusionStarSystem.Enabled = Dot.Bool("enabled", dictionaryEntry.Value, false);
				fusionStarSystem.Prefab = Dot.String("starSystemPrefab", dictionaryEntry.Value, string.Empty);
				fusionStarSystem.MaxFreedomRating = Dot.UInteger("maxFreedomRating", dictionaryEntry.Value, uint.MaxValue);
				fusionStarSystem.FreedomRating = Dot.UInteger("freedomRating", dictionaryEntry.Value, 0U);
				fusionStarSystem.Status = Dot.Enum<eFusionStarSystemStatus>("status", dictionaryEntry.Value, eFusionStarSystemStatus.Open);
				fusionStarSystem.CounterAttackInProgress = Dot.Bool("counterAttackInProgress", dictionaryEntry.Value, false);
				fusionStarSystem.SystemControlGuildName = Dot.String("systemControl.guildName", dictionaryEntry.Value, string.Empty);
				fusionStarSystem.SystemControlGuildEmblem = Dot.Object("systemControl.guildEmblem", dictionaryEntry.Value, null);
				ArrayList arrayList = Dot.Array("battles", dictionaryEntry.Value, new ArrayList());
				foreach (object obj2 in arrayList)
				{
					string item = (string)obj2;
					fusionStarSystem.Battles.Add(item);
				}
				fusionStarSystem.FirstBattleParticipantLeaderboardName = "star_system_" + fusionStarSystem.Id + "_first_battle_participant";
				fusionStarSystem.FirstBattleGuildLeaderboardName = "star_system_" + fusionStarSystem.Id + "_first_battle_guild";
				fusionStarSystem.LastBattleParticipantLeaderboardName = "star_system_" + fusionStarSystem.Id + "_last_battle_participant";
				fusionStarSystem.LastBattleGuildLeaderboardName = "star_system_" + fusionStarSystem.Id + "_last_battle_guild";
				hashtable2.Add(fusionStarSystem.Id, fusionStarSystem);
				Hashtable hashtable3 = Dot.Object("worlds", dictionaryEntry.Value, null);
				if (hashtable3 != null)
				{
					fusionStarSystem.Worlds = this.ParseWorlds(hashtable3);
				}
				hashtable3 = Dot.Object("parentSector", dictionaryEntry.Value, null);
				if (hashtable3 != null)
				{
					string text = Dot.String("id", hashtable3, "0");
					FusionSector fusionSector;
					if (hashtable.ContainsKey(text))
					{
						fusionSector = (hashtable[text] as FusionSector);
					}
					else
					{
						fusionSector = new FusionSector();
						fusionSector.Id = text;
						fusionSector.InternalName = Dot.String("internalName", dictionaryEntry.Value, string.Empty);
						fusionSector.DisplayName = Dot.Loc("displayName", hashtable3, string.Empty);
						fusionSector.Description = Dot.Loc("description", hashtable3, string.Empty);
						hashtable.Add(text, fusionSector);
						list.Add(fusionSector);
					}
					fusionSector.StarSystems.Add(fusionStarSystem);
				}
				else
				{
					DebugSystem.LogWarning("Invalid sector sub-object.");
				}
			}
			for (int i = 0; i < sectorBattleInstancesData.Count; i++)
			{
				Hashtable data = sectorBattleInstancesData[i] as Hashtable;
				FusionSectorBattleInstance fusionSectorBattleInstance = this.ParseSectorBattleInstance(data);
				if (hashtable2.ContainsKey(fusionSectorBattleInstance.StarSystemId))
				{
					FusionStarSystem fusionStarSystem2 = hashtable2[fusionSectorBattleInstance.StarSystemId] as FusionStarSystem;
					fusionStarSystem2.SectorBattleInstances.Add(fusionSectorBattleInstance);
				}
			}
			return list;
		}

		// Token: 0x06003D99 RID: 15769 RVA: 0x0014FAD4 File Offset: 0x0014DCD4
		public FusionSectorBattleInstance ParseSectorBattleInstance(Hashtable data)
		{
			FusionSectorBattleInstance fusionSectorBattleInstance = new FusionSectorBattleInstance();
			fusionSectorBattleInstance.SectorBattleInstanceId = Dot.String("_id", data, string.Empty);
			fusionSectorBattleInstance.SectorBattleId = Dot.String("sectorBattleId", data, string.Empty);
			fusionSectorBattleInstance.Status = Dot.Enum<eFusionSectorBattleInstanceStatus>("status", data, eFusionSectorBattleInstanceStatus.Unknown);
			fusionSectorBattleInstance.StarSystemId = Dot.String("starSystemId", data, string.Empty);
			fusionSectorBattleInstance.Type = Dot.Enum<eFusionSectorBattleInstanceType>("type", data, eFusionSectorBattleInstanceType.Unknown);
			fusionSectorBattleInstance.Displayname = Dot.Loc("displayName", data, string.Empty);
			fusionSectorBattleInstance.Description = Dot.Loc("description", data, string.Empty);
			fusionSectorBattleInstance.BattleReadinessRequired = Dot.Long("battleReadinessRequired", data, 2147483647L);
			fusionSectorBattleInstance.Duration = Dot.Integer("duration", data, int.MaxValue);
			if (fusionSectorBattleInstance.Status == eFusionSectorBattleInstanceStatus.Live || fusionSectorBattleInstance.Status == eFusionSectorBattleInstanceStatus.Resolution || fusionSectorBattleInstance.Status == eFusionSectorBattleInstanceStatus.Ended)
			{
				ArrayList arrayList = Dot.Array("milestonePackageRedemptions", data, new ArrayList());
				for (int i = 0; i < arrayList.Count; i++)
				{
					if (arrayList[i] is Hashtable)
					{
						fusionSectorBattleInstance.MileStoneRewardRedemptions.Add(new FusionSectorBattleMilestoneReward((Hashtable)arrayList[i]));
					}
				}
				fusionSectorBattleInstance.MileStoneRewardRedemptions.Sort((FusionSectorBattleMilestoneReward a, FusionSectorBattleMilestoneReward b) => a.milestone.CompareTo(b.milestone));
				fusionSectorBattleInstance.DefeatFreedomRatingChange = Dot.Integer("defeatFreedomRatingChange", data, 0);
				fusionSectorBattleInstance.DefeatRankRewards = this.ParseRewards(Dot.Object("defeatRankRewards", data, new Hashtable()));
				fusionSectorBattleInstance.DefeatCartelRankRewards = this.ParseCartelRewards(Dot.Object("cartelDefeatRankRewards", data, new Hashtable()));
				fusionSectorBattleInstance.VictoryFreedomRatingChange = Dot.Integer("victoryFreedomRatingChange", data, 0);
				fusionSectorBattleInstance.VictoryPointsRequired = Dot.Long("victoryPointsRequired", data, 2147483647L);
				fusionSectorBattleInstance.VictoryRankRewards = this.ParseRewards(Dot.Object("victoryRankRewards", data, new Hashtable()));
				fusionSectorBattleInstance.VictoryCartelRankRewards = this.ParseCartelRewards(Dot.Object("cartelVictoryRankRewards", data, new Hashtable()));
				fusionSectorBattleInstance.StrongVictoryFreedomRatingChange = Dot.Integer("strongVictoryFreedomRatingChange", data, 0);
				fusionSectorBattleInstance.StrongVictoryPointsRequired = Dot.Long("strongVictoryPointsRequired", data, 2147483647L);
				fusionSectorBattleInstance.StrongVictoryRankRewards = this.ParseRewards(Dot.Object("strongVictoryRankRewards", data, new Hashtable()));
				fusionSectorBattleInstance.StrongVictoryCartelRankRewards = this.ParseCartelRewards(Dot.Object("cartelStrongVictoryRankRewards", data, new Hashtable()));
				fusionSectorBattleInstance.OverwhelmingVictoryPointsRequired = Dot.Long("overwhelmingVictoryPointsRequired", data, 2147483647L);
				fusionSectorBattleInstance.OverwhelmingVictoryFreedomRatingChange = Dot.Integer("overwhelmingVictoryFreedomRatingChange", data, 0);
				fusionSectorBattleInstance.OverwhelmingVictoryRankRewards = this.ParseRewards(Dot.Object("overwhelmingVictoryRankRewards", data, new Hashtable()));
				fusionSectorBattleInstance.OverwhelmingVictoryCartelRankRewards = this.ParseCartelRewards(Dot.Object("cartelOverwhelmingVictoryRankRewards", data, new Hashtable()));
			}
			fusionSectorBattleInstance.Readiness = Dot.Long("readiness", data, 0L);
			fusionSectorBattleInstance.VictoryPoints = Dot.Long("victoryPoints", data, 0L);
			fusionSectorBattleInstance.ImperialBattleReadinessPointsPerMinute = Dot.Double("imperialBattleReadinessPointsPerMinute", data, 0f);
			fusionSectorBattleInstance.LivedAt = Dot.Integer("livedAt", data, int.MaxValue);
			return fusionSectorBattleInstance;
		}

		// Token: 0x06003D9A RID: 15770 RVA: 0x0014FE08 File Offset: 0x0014E008
		private Dictionary<eFusionSectorBattleRank, FusionSectorBattleRankReward> ParseRewards(Hashtable data)
		{
			Dictionary<eFusionSectorBattleRank, FusionSectorBattleRankReward> dictionary = new Dictionary<eFusionSectorBattleRank, FusionSectorBattleRankReward>();
			List<FusionSectorBattleRankReward> list = new List<FusionSectorBattleRankReward>();
			foreach (object obj in data)
			{
				list.Add(new FusionSectorBattleRankReward(((DictionaryEntry)obj).Value as Hashtable));
			}
			list.Sort((FusionSectorBattleRankReward r1, FusionSectorBattleRankReward r2) => r1.RankMin.CompareTo(r2.RankMin));
			for (int i = 0; i < list.Count; i++)
			{
				dictionary.Add((eFusionSectorBattleRank)(list.Count - i - 1), list[i]);
			}
			return dictionary;
		}

		// Token: 0x06003D9B RID: 15771 RVA: 0x0014FEEC File Offset: 0x0014E0EC
		private Dictionary<eFusionSectorBattleCartelInfluenceLevel, FusionSectorBattleCartelRankReward> ParseCartelRewards(Hashtable data)
		{
			Dictionary<eFusionSectorBattleCartelInfluenceLevel, FusionSectorBattleCartelRankReward> dictionary = new Dictionary<eFusionSectorBattleCartelInfluenceLevel, FusionSectorBattleCartelRankReward>();
			foreach (object obj in data)
			{
				FusionSectorBattleCartelRankReward fusionSectorBattleCartelRankReward = new FusionSectorBattleCartelRankReward(((DictionaryEntry)obj).Value as Hashtable);
				dictionary.Add(fusionSectorBattleCartelRankReward.InfluenceLevel, fusionSectorBattleCartelRankReward);
			}
			return dictionary;
		}

		// Token: 0x06003D9C RID: 15772 RVA: 0x0014FF78 File Offset: 0x0014E178
		private List<FusionWorld> ParseWorlds(Hashtable data)
		{
			List<FusionWorld> list = new List<FusionWorld>();
			foreach (object obj in data)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				FusionWorld fusionWorld = new FusionWorld();
				fusionWorld.Id = dictionaryEntry.Key.ToString();
				fusionWorld.InternalName = Dot.String("internalName", dictionaryEntry.Value, string.Empty);
				fusionWorld.DisplayName = Dot.Loc("displayName", dictionaryEntry.Value, string.Empty);
				fusionWorld.Description = Dot.Loc("description", dictionaryEntry.Value, string.Empty);
				fusionWorld.SocialSpaceMapPrefab = Dot.String("socialSpaceMapPrefab", dictionaryEntry.Value, string.Empty);
				fusionWorld.ActivatePrefab = Dot.String("activatePrefab", dictionaryEntry.Value, string.Empty);
				fusionWorld.WorldIconPrefab = Dot.String("worldIconPrefab", dictionaryEntry.Value, string.Empty);
				fusionWorld.WorldType = Dot.Enum<eFusionWorldType>("worldType", dictionaryEntry.Value, eFusionWorldType.Social);
				fusionWorld.Conditions = new ConditionSet(Dot.Object("prereqs", dictionaryEntry.Value, new Hashtable()));
				if (fusionWorld.WorldType == eFusionWorldType.Social)
				{
					Hashtable hashtable = Dot.Object("info.socialSpaces", dictionaryEntry.Value, null);
					if (hashtable != null)
					{
						fusionWorld.SocialSpaces = this.ParseSocialSpaces(hashtable);
					}
				}
				list.Add(fusionWorld);
			}
			return list;
		}

		// Token: 0x06003D9D RID: 15773 RVA: 0x0015011C File Offset: 0x0014E31C
		private List<FusionSocialSpace> ParseSocialSpaces(Hashtable data)
		{
			List<FusionSocialSpace> list = new List<FusionSocialSpace>();
			foreach (object obj in data)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				list.Add(new FusionSocialSpace
				{
					Conditions = new ConditionSet(Dot.Object("prereqs", dictionaryEntry.Value, new Hashtable())),
					Id = dictionaryEntry.Key.ToString(),
					InternalName = Dot.String("internalName", dictionaryEntry.Value, string.Empty),
					DisplayName = Dot.Loc("displayName", dictionaryEntry.Value, string.Empty),
					RegionId = Dot.String("regionId", dictionaryEntry.Value, string.Empty),
					OverworldPOI = Dot.String("overworldPOI", dictionaryEntry.Value, string.Empty)
				});
			}
			return list;
		}
	}
}
