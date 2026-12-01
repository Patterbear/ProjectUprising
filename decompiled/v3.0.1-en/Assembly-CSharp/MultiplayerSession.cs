using System;
using System.Collections;
using System.Collections.Generic;
using EB.Replication;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000606 RID: 1542
public static class MultiplayerSession
{
	// Token: 0x1400008B RID: 139
	// (add) Token: 0x0600318F RID: 12687 RVA: 0x0011B9F4 File Offset: 0x00119BF4
	// (remove) Token: 0x06003190 RID: 12688 RVA: 0x0011BA0C File Offset: 0x00119C0C
	public static event Action<TaskBase, QuestDifficulty.QuestDifficultyType, DungeonModel> TaskDifficultyChanged;

	// Token: 0x1400008C RID: 140
	// (add) Token: 0x06003191 RID: 12689 RVA: 0x0011BA24 File Offset: 0x00119C24
	// (remove) Token: 0x06003192 RID: 12690 RVA: 0x0011BA3C File Offset: 0x00119C3C
	public static event Action<DungeonModel> DungeonChanged;

	// Token: 0x1400008D RID: 141
	// (add) Token: 0x06003193 RID: 12691 RVA: 0x0011BA54 File Offset: 0x00119C54
	// (remove) Token: 0x06003194 RID: 12692 RVA: 0x0011BA6C File Offset: 0x00119C6C
	public static event Action<string, int, int, SocketDataSet> SocketDataChanged;

	// Token: 0x1400008E RID: 142
	// (add) Token: 0x06003195 RID: 12693 RVA: 0x0011BA84 File Offset: 0x00119C84
	// (remove) Token: 0x06003196 RID: 12694 RVA: 0x0011BA9C File Offset: 0x00119C9C
	public static event Action OnReadyStateChanged;

	// Token: 0x1400008F RID: 143
	// (add) Token: 0x06003197 RID: 12695 RVA: 0x0011BAB4 File Offset: 0x00119CB4
	// (remove) Token: 0x06003198 RID: 12696 RVA: 0x0011BACC File Offset: 0x00119CCC
	public static event Action PlayerReadyStateUpdatedEvent;

	// Token: 0x17000721 RID: 1825
	// (get) Token: 0x06003199 RID: 12697 RVA: 0x0011BAE4 File Offset: 0x00119CE4
	public static bool InMultiplayerGame
	{
		get
		{
			return Hub.Instance.GameManager.Game != null && Hub.Instance.GameManager.Game.Players.Count > 1;
		}
	}

	// Token: 0x17000722 RID: 1826
	// (get) Token: 0x0600319A RID: 12698 RVA: 0x0011BB24 File Offset: 0x00119D24
	public static int NumberOfPlayersInParty
	{
		get
		{
			if (PartyHandler.IsInParty)
			{
				return PartyHandler.PartyMembers.Count;
			}
			return 1;
		}
	}

	// Token: 0x17000723 RID: 1827
	// (get) Token: 0x0600319B RID: 12699 RVA: 0x0011BB3C File Offset: 0x00119D3C
	public static int NumberOfPlayersInGame
	{
		get
		{
			if (MultiplayerSession.InMultiplayerGame)
			{
				return Hub.Instance.GameManager.Game.Players.Count;
			}
			return 1;
		}
	}

	// Token: 0x17000724 RID: 1828
	// (get) Token: 0x0600319C RID: 12700 RVA: 0x0011BB70 File Offset: 0x00119D70
	public static int NumberOfReadyPlayersInGame
	{
		get
		{
			if (MultiplayerSession.InMultiplayerGame)
			{
				int num = 0;
				foreach (Player player in Hub.Instance.GameManager.Game.Players)
				{
					if (MultiplayerSession.GetPlayerReadyState(player.UserId) == MultiplayerSession.eReadyState.Ready)
					{
						num++;
					}
				}
				return num;
			}
			return 1;
		}
	}

	// Token: 0x17000725 RID: 1829
	// (get) Token: 0x0600319D RID: 12701 RVA: 0x0011BC04 File Offset: 0x00119E04
	public static bool AllPlayersReady
	{
		get
		{
			return MultiplayerSession.NumberOfReadyPlayersInGame >= MultiplayerSession.NumberOfPlayersInParty;
		}
	}

	// Token: 0x0600319E RID: 12702 RVA: 0x0011BC18 File Offset: 0x00119E18
	private static void SendTaskDifficultyChangedEvent(TaskBase taskBase, QuestDifficulty.QuestDifficultyType difficulty, DungeonModel dungeon)
	{
		if (MultiplayerSession.TaskDifficultyChanged != null)
		{
			MultiplayerSession.TaskDifficultyChanged(taskBase, difficulty, dungeon);
		}
	}

	// Token: 0x0600319F RID: 12703 RVA: 0x0011BC34 File Offset: 0x00119E34
	private static void SendDungeonChangedEvent(DungeonModel dungeon)
	{
		if (MultiplayerSession.DungeonChanged != null)
		{
			MultiplayerSession.DungeonChanged(dungeon);
		}
	}

	// Token: 0x060031A0 RID: 12704 RVA: 0x0011BC4C File Offset: 0x00119E4C
	private static void SendSocketDataChangedEvent(string levelToLoad, int dungeonLevel, int requiredChangelist, SocketDataSet socketData)
	{
		if (MultiplayerSession.SocketDataChanged != null)
		{
			MultiplayerSession.SocketDataChanged(levelToLoad, dungeonLevel, requiredChangelist, socketData);
		}
	}

	// Token: 0x060031A1 RID: 12705 RVA: 0x0011BC68 File Offset: 0x00119E68
	public static void InitRPCs()
	{
		EB.Replication.Manager.RegisterRPC("fsn.SetSocketDataRPC", new Action<string, int, int, SocketDataSet>(MultiplayerSession.SetSocketDataRPC));
		EB.Replication.Manager.RegisterRPC("fsn.SetDungeonRPC", new Action<int>(MultiplayerSession.SetDungeonRPC));
		EB.Replication.Manager.RegisterRPC("fsn.SetTaskDifficultyRPC", new Action<string, int, int>(MultiplayerSession.SetTaskDifficultyRPC));
		EB.Replication.Manager.RegisterRPC("fsn.SetPlayerReadyState", new Action<long, int>(MultiplayerSession.SetPlayerReadyStateRPC));
	}

	// Token: 0x060031A2 RID: 12706 RVA: 0x0011BCD0 File Offset: 0x00119ED0
	public static void UpdateSocketData(string levelToLoad, int dungeonLevel, int requiredChangelist, SocketDataSet socketData)
	{
		MultiplayerSession.SendSocketDataChangedEvent(levelToLoad, dungeonLevel, requiredChangelist, socketData);
		if (MultiplayerSession.InMultiplayerGame)
		{
			EB.Replication.Manager.RPC("fsn.SetSocketDataRPC", RPCMode.Others, new object[]
			{
				levelToLoad,
				dungeonLevel,
				requiredChangelist,
				socketData
			});
		}
	}

	// Token: 0x060031A3 RID: 12707 RVA: 0x0011BD1C File Offset: 0x00119F1C
	[FusionRPC]
	private static void SetSocketDataRPC(string levelToLoad, int dungeonLevel, int requiredChangelist, SocketDataSet socketData)
	{
		MultiplayerSession.SendSocketDataChangedEvent(levelToLoad, dungeonLevel, requiredChangelist, socketData);
	}

	// Token: 0x060031A4 RID: 12708 RVA: 0x0011BD28 File Offset: 0x00119F28
	public static void UpdateTaskDifficulty(TaskBase taskBase, QuestDifficulty.QuestDifficultyType difficulty, DungeonModel dungeon)
	{
		MultiplayerSession.SendTaskDifficultyChangedEvent(taskBase, difficulty, dungeon);
		if (MultiplayerSession.InMultiplayerGame)
		{
			string text = (taskBase != null) ? taskBase.Id : string.Empty;
			int num = (!(dungeon == null)) ? dungeon.GetId() : -1;
			EB.Replication.Manager.RPC("fsn.SetTaskDifficultyRPC", RPCMode.Others, new object[]
			{
				text,
				(int)difficulty,
				num
			});
		}
	}

	// Token: 0x060031A5 RID: 12709 RVA: 0x0011BDA0 File Offset: 0x00119FA0
	public static void UpdateDungeon(DungeonModel dungeon)
	{
		MultiplayerSession.SendDungeonChangedEvent(dungeon);
		if (MultiplayerSession.InMultiplayerGame)
		{
			if (dungeon == null)
			{
				EB.Replication.Manager.RPC("fsn.SetDungeonRPC", RPCMode.Others, new object[]
				{
					-1
				});
			}
			else
			{
				EB.Replication.Manager.RPC("fsn.SetDungeonRPC", RPCMode.Others, new object[]
				{
					dungeon.GetId()
				});
			}
		}
	}

	// Token: 0x060031A6 RID: 12710 RVA: 0x0011BE08 File Offset: 0x0011A008
	[FusionRPC]
	private static void SetTaskDifficultyRPC(string taskId, int difficulty, int dungeonId)
	{
		if (MultiplayerSession.GetPlayerReadyState() == MultiplayerSession.eReadyState.Ready)
		{
			long value = Hub.Instance.LoginManager.LocalUserId.Value;
			MultiplayerSession.SetPlayerReadyStateRPC(value, 1);
		}
		DungeonModel dungeon = (dungeonId == -1) ? null : DungeonCatalog.Instance.GetModel(dungeonId);
		TaskBase taskBase = StoryDataInterface.FindTaskBase(taskId);
		MultiplayerSession.SendTaskDifficultyChangedEvent(taskBase, (QuestDifficulty.QuestDifficultyType)difficulty, dungeon);
	}

	// Token: 0x060031A7 RID: 12711 RVA: 0x0011BE64 File Offset: 0x0011A064
	[FusionRPC]
	private static void SetDungeonRPC(int dungeonId)
	{
		DungeonModel dungeon = null;
		if (dungeonId != -1)
		{
			dungeon = DungeonCatalog.Instance.GetModel(dungeonId);
		}
		if (MultiplayerSession.GetPlayerReadyState() == MultiplayerSession.eReadyState.Ready)
		{
			long value = Hub.Instance.LoginManager.LocalUserId.Value;
			MultiplayerSession.SetPlayerReadyStateRPC(value, 1);
		}
		MultiplayerSession.SendDungeonChangedEvent(dungeon);
	}

	// Token: 0x060031A8 RID: 12712 RVA: 0x0011BEB4 File Offset: 0x0011A0B4
	public static void InitPlayerReadyStates()
	{
		MultiplayerSession._playerReadyStates = new Dictionary<Id, MultiplayerSession.eReadyState>();
	}

	// Token: 0x060031A9 RID: 12713 RVA: 0x0011BEC0 File Offset: 0x0011A0C0
	public static void SyncReadyState()
	{
		MultiplayerSession.UpdatePlayerReadyState(MultiplayerSession.GetPlayerReadyState());
	}

	// Token: 0x060031AA RID: 12714 RVA: 0x0011BECC File Offset: 0x0011A0CC
	public static void DetermineReadyState(DungeonModel dungeon)
	{
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		SpiritInventoryComponent spiritInventoryComponent = (!(playerController != null)) ? null : playerController.SpiritInventory;
		ItemInventoryComponent itemInventoryComponent = (!(playerController != null)) ? null : playerController.ItemInventory;
		if (dungeon != null && CharacterManager.Instance.CurrentCharacter != null && CharacterManager.Instance.CurrentCharacter.SparxCharacterData.Stamina < dungeon.GetCurrentStaminaCost())
		{
			if (CharacterManager.Instance.CurrentCharacter.SparxCharacterData.MaxStamina < dungeon.GetCurrentStaminaCost())
			{
				MultiplayerSession.UpdatePlayerReadyState(MultiplayerSession.eReadyState.NeverEnoughStamina);
			}
			else
			{
				MultiplayerSession.UpdatePlayerReadyState(MultiplayerSession.eReadyState.NotEnoughStamina);
			}
		}
		else if (spiritInventoryComponent != null && spiritInventoryComponent.AreSpiritsOverflowing)
		{
			MultiplayerSession.UpdatePlayerReadyState(MultiplayerSession.eReadyState.TooManySpirits);
		}
		else if (itemInventoryComponent != null && (itemInventoryComponent.IsOverflowingWithItems || itemInventoryComponent.IsOverflowingWithComponents))
		{
			MultiplayerSession.UpdatePlayerReadyState(MultiplayerSession.eReadyState.TooManyItems);
		}
		else
		{
			int num = (!(playerController.Stats != null) || !(dungeon != null)) ? 0 : playerController.Stats.GetCurrentMetaPower(dungeon.element, MultiplayerSession.NumberOfPlayersInParty);
			int num2;
			if (dungeon != null)
			{
				QuestDifficulty.QuestDifficultyType taskDifficulty = DungeonSetupManager.Instance.TaskDifficulty;
				int diff = (int)((taskDifficulty == QuestDifficulty.QuestDifficultyType.Unknown) ? dungeon.difficulty : ((eDungeonDifficulty)taskDifficulty));
				num2 = (int)dungeon.GetDungeonMetaPower(dungeon.GetDungeonLevelForPartyWithTask(DungeonSetupManager.Instance.Task), diff);
			}
			else
			{
				num2 = 0;
			}
			if (num < num2)
			{
				MultiplayerSession.UpdatePlayerReadyState(MultiplayerSession.eReadyState.NotEnoughMetaPower);
			}
			else if (MultiplayerSession.GetPlayerReadyState() != MultiplayerSession.eReadyState.Ready)
			{
				MultiplayerSession.UpdatePlayerReadyState(MultiplayerSession.eReadyState.Preparing);
			}
		}
	}

	// Token: 0x060031AB RID: 12715 RVA: 0x0011C084 File Offset: 0x0011A284
	public static void UpdatePlayerReadyState(MultiplayerSession.eReadyState readyState)
	{
		long value = Hub.Instance.LoginManager.LocalUserId.Value;
		MultiplayerSession.SetPlayerReadyStateRPC(value, (int)readyState);
		if (MultiplayerSession.InMultiplayerGame)
		{
			EB.Replication.Manager.RPC("fsn.SetPlayerReadyState", RPCMode.Others, new object[]
			{
				value,
				(int)readyState
			});
		}
		if (MultiplayerSession.OnReadyStateChanged != null)
		{
			MultiplayerSession.OnReadyStateChanged();
		}
	}

	// Token: 0x060031AC RID: 12716 RVA: 0x0011C0F0 File Offset: 0x0011A2F0
	public static MultiplayerSession.eReadyState GetPlayerReadyState()
	{
		return MultiplayerSession.GetPlayerReadyState(Hub.Instance.LoginManager.LocalUserId);
	}

	// Token: 0x060031AD RID: 12717 RVA: 0x0011C108 File Offset: 0x0011A308
	public static MultiplayerSession.eReadyState GetPlayerReadyState(Id playerId)
	{
		if (MultiplayerSession._playerReadyStates != null && MultiplayerSession._playerReadyStates.ContainsKey(playerId))
		{
			return MultiplayerSession._playerReadyStates[playerId];
		}
		return MultiplayerSession.eReadyState.NotConnected;
	}

	// Token: 0x060031AE RID: 12718 RVA: 0x0011C134 File Offset: 0x0011A334
	[FusionRPC]
	private static void SetPlayerReadyStateRPC(long playerIdLong, int readyStateInt)
	{
		Id id = new Id(playerIdLong);
		if (MultiplayerSession._playerReadyStates != null)
		{
			DebugSystem.Log(string.Concat(new object[]
			{
				"Setting player ready state to ",
				(MultiplayerSession.eReadyState)readyStateInt,
				" for player ",
				id
			}), LogType.Log);
			MultiplayerSession._playerReadyStates[id] = (MultiplayerSession.eReadyState)readyStateInt;
			if (MultiplayerSession.PlayerReadyStateUpdatedEvent != null)
			{
				MultiplayerSession.PlayerReadyStateUpdatedEvent();
			}
		}
	}

	// Token: 0x060031AF RID: 12719 RVA: 0x0011C1A8 File Offset: 0x0011A3A8
	public static void GatherPlayerAttributes(Hashtable attributes)
	{
		attributes["playerName"] = UserData.PlayerName;
		attributes["name"] = CharacterManager.Instance.CurrentCharacter.GeneralRecord.name;
		attributes["class"] = CharacterManager.Instance.CurrentCharacter.GeneralRecord.Class;
		attributes["gender"] = CharacterManager.Instance.CurrentCharacter.GeneralRecord.gender;
		attributes["level"] = CharacterManager.Instance.CurrentCharacter.GeneralRecord.level;
		attributes["characterId"] = CharacterManager.Instance.CurrentCharacter.Id;
		attributes["seed"] = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
		attributes["currentTitleId"] = CharacterManager.Instance.CurrentCharacter.GeneralRecord.currentTitleId;
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		if (playerController != null)
		{
			ItemInventoryComponent component = playerController.gameObject.GetComponent<ItemInventoryComponent>();
			if (component != null)
			{
				DyeModel dyeModel = component.GetSkinDye();
				if (dyeModel != null && dyeModel.id != 0)
				{
					attributes["skinDyeID"] = dyeModel.id;
				}
				dyeModel = component.GetHairDye();
				if (dyeModel != null && dyeModel.id != 0)
				{
					attributes["hairDyeID"] = dyeModel.id;
				}
				dyeModel = component.GetArmorDye();
				if (dyeModel != null && dyeModel.id != 0)
				{
					attributes["armorDyeID"] = dyeModel.id;
				}
				Equipment equipment = component.GetHair();
				if (equipment != null && equipment.EquipmentModel.id != 0)
				{
					attributes["hairID"] = (double)equipment.EquipmentModel.id;
				}
				equipment = component.GetHead();
				if (equipment != null && equipment.EquipmentModel.id != 0)
				{
					attributes["headID"] = (double)equipment.EquipmentModel.id;
				}
				foreach (object obj in Enum.GetValues(typeof(eItemSlot)))
				{
					eItemSlot eItemSlot = (eItemSlot)((int)obj);
					if (eItemSlot != eItemSlot.Invalid)
					{
						if (eItemSlot >= eItemSlot.CodeEnd)
						{
							break;
						}
						ItemInstance item = component.GetItem((int)eItemSlot);
						if (item != null)
						{
							Hashtable value = item.ToHashtable();
							attributes[eItemSlot.ToString()] = value;
						}
					}
				}
				if (CharacterManager.Instance.CurrentCharacter.CustomizationRecord.vanitySet != null)
				{
					attributes["vanity"] = CharacterManager.Instance.CurrentCharacter.CustomizationRecord.vanitySet.GetId();
				}
				attributes["showVanity"] = CharacterManager.Instance.CurrentCharacter.CustomizationRecord.GetShowVanity();
			}
			StatsComponent stats = playerController.Stats;
			if (stats != null)
			{
				attributes["MetaPower"] = stats.GetCurrentMetaPower(eDamageType.None, 1);
			}
		}
	}

	// Token: 0x040039A6 RID: 14758
	private const string SetSocketData = "fsn.SetSocketDataRPC";

	// Token: 0x040039A7 RID: 14759
	private const string SetTaskDifficulty = "fsn.SetTaskDifficultyRPC";

	// Token: 0x040039A8 RID: 14760
	private const string SetDungeon = "fsn.SetDungeonRPC";

	// Token: 0x040039A9 RID: 14761
	private const string SetPlayerReadyState = "fsn.SetPlayerReadyState";

	// Token: 0x040039AA RID: 14762
	private static Dictionary<Id, MultiplayerSession.eReadyState> _playerReadyStates;

	// Token: 0x02000607 RID: 1543
	public enum eReadyState
	{
		// Token: 0x040039B1 RID: 14769
		NotConnected,
		// Token: 0x040039B2 RID: 14770
		Preparing,
		// Token: 0x040039B3 RID: 14771
		Ready,
		// Token: 0x040039B4 RID: 14772
		NotEnoughStamina,
		// Token: 0x040039B5 RID: 14773
		NeverEnoughStamina,
		// Token: 0x040039B6 RID: 14774
		TooManySpirits,
		// Token: 0x040039B7 RID: 14775
		TooManyItems,
		// Token: 0x040039B8 RID: 14776
		NotEnoughMetaPower
	}
}
