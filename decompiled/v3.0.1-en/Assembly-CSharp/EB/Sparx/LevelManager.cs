using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020008BA RID: 2234
	public class LevelManager : Manager
	{
		// Token: 0x060042B8 RID: 17080 RVA: 0x0015E0DC File Offset: 0x0015C2DC
		public override void Initialize(Config config)
		{
			this._api = new LevelAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x060042B9 RID: 17081 RVA: 0x0015E0F4 File Offset: 0x0015C2F4
		public static void SetStartFlow(LevelManager.eLevelStartFlow flow)
		{
			if (flow == LevelManager.eLevelStartFlow.Lobby && LevelManager._lastLevelStartFlow == LevelManager.eLevelStartFlow.MOTD)
			{
				return;
			}
			LevelManager._lastLevelStartFlow = flow;
		}

		// Token: 0x060042BA RID: 17082 RVA: 0x0015E110 File Offset: 0x0015C310
		public void GetSocketInfo(DungeonModel dungeon, List<Player> players, bool isManifestFromTask, Action<eResponseCode, string, int, int, SocketDataSet> callback)
		{
			Hashtable hashtable = new Hashtable();
			hashtable["flow"] = (int)LevelManager._lastLevelStartFlow;
			Hashtable hashtable2 = new Hashtable();
			ArrayList arrayList = new ArrayList();
			foreach (Player player in players)
			{
				Hashtable hashtable3 = new Hashtable();
				hashtable3["uid"] = player.UserId;
				hashtable3["characterId"] = player.Attributes["characterId"];
				arrayList.Add(hashtable3);
				hashtable2[player.UserId] = Dot.Integer("MetaPower", player.Attributes, 0);
			}
			hashtable["meta_power"] = hashtable2;
			hashtable["control_mode"] = UserData.ControlScheme.ToString();
			this._api.Get(CharacterManager.Instance.CurrentCharacter.Id, dungeon.id, arrayList, hashtable, isManifestFromTask, delegate(eResponseCode response, string levelToLoad, int dungeonLevel, Hashtable character, ArrayList sockets, Hashtable fullManifest)
			{
				if (response != eResponseCode.Success)
				{
					callback(response, string.Empty, 0, 0, null);
					return;
				}
				int obj = Dot.Integer("requiredChangelist", fullManifest, 1);
				CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
				if (currentCharacter != null)
				{
					CharacterManager.Instance.CurrentCharacter.Load(new CharacterData(character), true, false);
					callback(response, levelToLoad, dungeonLevel, obj, LevelManager.ParseSocketData(sockets, fullManifest));
				}
			});
			LevelManager._lastLevelStartFlow = LevelManager.eLevelStartFlow.Unknown;
		}

		// Token: 0x060042BB RID: 17083 RVA: 0x0015E260 File Offset: 0x0015C460
		public void Fail(DungeonModel dungeon, List<SpiritInstance> newSpirits, List<ItemInstance> newItems, int gold, Action<eResponseCode> callback)
		{
			CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
			if (currentCharacter == null)
			{
				return;
			}
			ArrayList arrayList = new ArrayList();
			foreach (ItemInstance itemInstance in newItems)
			{
				arrayList.Add(itemInstance.ToHashtable());
			}
			ArrayList arrayList2 = new ArrayList();
			foreach (SpiritInstance spiritInstance in newSpirits)
			{
				arrayList2.Add(spiritInstance.ToHashtable());
			}
			this._api.Fail(currentCharacter.Id, dungeon.id, arrayList2, arrayList, gold, callback);
		}

		// Token: 0x060042BC RID: 17084 RVA: 0x0015E360 File Offset: 0x0015C560
		public void Complete(DungeonModel dungeon, Hashtable equipment, Hashtable spirits, List<SpiritInstance> newSpirits, List<ItemInstance> newItems, int xp, int gold, Hashtable biData, MiscInventoryComponent inventory, Action<eResponseCode> callback)
		{
			CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
			ArrayList arrayList = new ArrayList();
			foreach (ItemInstance itemInstance in newItems)
			{
				arrayList.Add(itemInstance.ToHashtable());
			}
			ArrayList arrayList2 = new ArrayList();
			foreach (SpiritInstance spiritInstance in newSpirits)
			{
				arrayList2.Add(spiritInstance.ToHashtable());
			}
			biData["control_mode"] = UserData.ControlScheme.ToString();
			biData["meta_power"] = MetaPowerCalculator.GetLocalPlayerMetaPower();
			Hashtable properties = new Hashtable();
			currentCharacter.Dump(properties);
			this._api.Complete(currentCharacter.Id, dungeon.id, properties, equipment, spirits, arrayList2, arrayList, xp, gold, biData, delegate(eResponseCode responseCode, Hashtable result)
			{
				if (responseCode != eResponseCode.Success)
				{
					Debug.LogError("Failed to complete level: " + responseCode.ToString(), new object[0]);
					callback(responseCode);
					return;
				}
				if (result.ContainsKey("cheatStatus"))
				{
					eResponseCode cheatStatus = SparxAPI.CheckError(result["cheatStatus"].ToString());
					if (cheatStatus != eResponseCode.Success)
					{
						UIModalModel uimodalModel = new UIModalModel();
						uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
						uimodalModel.textBody = "ID_UI_ERROR_COULD_NOT_VALIDATE";
						uimodalModel.ShowOverLoadingScreen();
						uimodalModel.action = delegate(eModalButtons buttons)
						{
							callback(cheatStatus);
						};
						UIModalWindow uimodalWindow = uimodalModel.CreateAndShow();
						uimodalWindow.SetButtonsEnabled(eModalButtons.Cancel, false);
					}
					else if (callback != null)
					{
						callback(responseCode);
					}
				}
				else if (callback != null)
				{
					callback(responseCode);
				}
				if (result.ContainsKey("xpEarned"))
				{
					inventory.UpdateXP(Dot.Integer("xpEarned", result, 0));
				}
				currentCharacter.SparxCharacterData.ParseAndSetGold(result);
				if (result.ContainsKey("equipment"))
				{
					currentCharacter.EquipmentRecord.Load((Hashtable)result["equipment"]);
				}
				if (result.ContainsKey("spirits"))
				{
					currentCharacter.SpiritsRecord.Load((Hashtable)result["spirits"]);
				}
				if (result.ContainsKey("general"))
				{
					currentCharacter.GeneralRecord.Load((Hashtable)result["general"]);
				}
				GuildManager manager = Hub.Instance.GetManager<GuildManager>();
				if (manager.CurrentGuild != null)
				{
					manager.XPEarnedFromDungeon = Dot.Integer("guildXPEarned", result, 0);
				}
			});
		}

		// Token: 0x060042BD RID: 17085 RVA: 0x0015E4D8 File Offset: 0x0015C6D8
		public static SocketDataSet ParseSocketData(ArrayList sockets, Hashtable fullManifest)
		{
			SocketDataSet socketDataSet = new SocketDataSet();
			socketDataSet.HostInstanceId = Dot.String("hostInstanceId", fullManifest, string.Empty);
			socketDataSet.ZoneSet = (eZoneSet)Dot.Integer("zoneSet", fullManifest, 0);
			socketDataSet.TotalXP = Dot.Integer("totalXP", fullManifest, 0);
			foreach (object obj in sockets)
			{
				Hashtable obj2 = (Hashtable)obj;
				float positionX = Dot.Single("posX", obj2, 0f);
				float positionZ = Dot.Single("posZ", obj2, 0f);
				string selectedZone = Dot.String("selectedZone", obj2, string.Empty);
				ArrayList arrayList = Dot.Array("tags", obj2, new ArrayList());
				Hashtable obj3 = Dot.Object("selectedInteractionSet", obj2, new Hashtable());
				List<string> list = new List<string>();
				foreach (object obj4 in arrayList)
				{
					string item = (string)obj4;
					list.Add(item);
				}
				int interactionSetIndex = Dot.Integer("index", obj3, -1);
				SocketData socketData = new SocketData(positionX, positionZ, list, selectedZone, interactionSetIndex);
				socketData.Spawners = new List<SocketData.SpawnerData>();
				foreach (object obj5 in Dot.Array("spawners", obj3, new ArrayList()))
				{
					Hashtable obj6 = (Hashtable)obj5;
					SocketData.SpawnerData spawnerData = new SocketData.SpawnerData();
					spawnerData.SpawnerIndex = Dot.Integer("index", obj6, -1);
					spawnerData.SpawnedCharacters = new List<SocketData.CharacterData>();
					foreach (object obj7 in Dot.Array("results", obj6, new ArrayList()))
					{
						Hashtable hashtable = (Hashtable)obj7;
						SocketData.CharacterData characterData = new SocketData.CharacterData();
						characterData.CharacterId = Dot.Integer("characterId", hashtable, -1);
						characterData.XP = Dot.Integer("xp", hashtable, 0);
						characterData.DropGroup = LevelManager.ParseDrops(hashtable);
						characterData.Wave = Dot.Integer("wave", hashtable, 0);
						spawnerData.SpawnedCharacters.Add(characterData);
					}
					socketData.Spawners.Add(spawnerData);
				}
				socketData.Lootables = new List<SocketData.LootableData>();
				foreach (object obj8 in Dot.Array("loot", obj3, new ArrayList()))
				{
					Hashtable hashtable2 = (Hashtable)obj8;
					SocketData.LootableData lootableData = new SocketData.LootableData();
					lootableData.LootableIndex = Dot.Integer("index", hashtable2, -1);
					lootableData.DropGroup = LevelManager.ParseDrops(hashtable2);
					socketData.Lootables.Add(lootableData);
				}
				socketDataSet.socketData.Add(socketData);
			}
			return socketDataSet;
		}

		// Token: 0x060042BE RID: 17086 RVA: 0x0015E890 File Offset: 0x0015CA90
		public static SocketData.DropGroupData ParseDrops(Hashtable result)
		{
			SocketData.DropGroupData dropGroupData = new SocketData.DropGroupData();
			Hashtable hashtable = Dot.Object("drops", result, new Hashtable());
			foreach (object obj in hashtable.Keys)
			{
				string text = (string)obj;
				List<SocketData.DropData> list = new List<SocketData.DropData>();
				foreach (object obj2 in Dot.Array(text, hashtable, new ArrayList()))
				{
					Hashtable obj3 = (Hashtable)obj2;
					SocketData.DropData dropData = new SocketData.DropData();
					dropData.ItemId = Dot.Integer("itemId", obj3, 0);
					dropData.Rarity = Dot.Integer("rarity", obj3, 0);
					dropData.SpiritId = Dot.Integer("spiritId", obj3, 0);
					dropData.Level = Dot.Integer("level", obj3, 0);
					dropData.PowerUpLevel = Dot.Integer("powerUpLevel", obj3, 0);
					dropData.Gold = Dot.Integer("gold", obj3, 0);
					dropData.Uid = Dot.Integer("uid", obj3, 0);
					dropData.AffixIds = new List<int>();
					ArrayList arrayList = Dot.Array("affixIds", obj3, new ArrayList());
					foreach (object value in arrayList)
					{
						dropData.AffixIds.Add(Convert.ToInt32(value));
					}
					list.Add(dropData);
				}
				dropGroupData.Drops.Add(text, list);
			}
			return dropGroupData;
		}

		// Token: 0x0400493A RID: 18746
		private static LevelManager.eLevelStartFlow _lastLevelStartFlow;

		// Token: 0x0400493B RID: 18747
		private LevelAPI _api;

		// Token: 0x020008BB RID: 2235
		public enum eLevelStartFlow
		{
			// Token: 0x0400493D RID: 18749
			Unknown,
			// Token: 0x0400493E RID: 18750
			QuestsMenu,
			// Token: 0x0400493F RID: 18751
			FinishDungeon,
			// Token: 0x04004940 RID: 18752
			Overworld,
			// Token: 0x04004941 RID: 18753
			Lobby,
			// Token: 0x04004942 RID: 18754
			MOTD,
			// Token: 0x04004943 RID: 18755
			MainMenu
		}
	}
}
