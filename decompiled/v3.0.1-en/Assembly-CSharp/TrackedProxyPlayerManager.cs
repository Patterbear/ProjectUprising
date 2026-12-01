using System;
using System.Collections.Generic;
using EB.Sparx;

// Token: 0x0200049C RID: 1180
public class TrackedProxyPlayerManager
{
	// Token: 0x17000566 RID: 1382
	// (get) Token: 0x06002683 RID: 9859 RVA: 0x000E66A0 File Offset: 0x000E48A0
	public static TrackedProxyPlayerManager Instance
	{
		get
		{
			if (TrackedProxyPlayerManager._instance == null)
			{
				TrackedProxyPlayerManager._instance = new TrackedProxyPlayerManager();
			}
			return TrackedProxyPlayerManager._instance;
		}
	}

	// Token: 0x06002684 RID: 9860 RVA: 0x000E66BC File Offset: 0x000E48BC
	public BasicProxyPlayerInfo GetBasicPlayerInfo(Id id)
	{
		TrackedProxyPlayer trackedProxyPlayer = null;
		return (!this._trackedPlayers.TryGetValue(id, out trackedProxyPlayer)) ? null : trackedProxyPlayer.BasicInfo;
	}

	// Token: 0x06002685 RID: 9861 RVA: 0x000E66EC File Offset: 0x000E48EC
	public bool IsInOverworld(Id id)
	{
		return this._overworldMembers.ContainsKey(id);
	}

	// Token: 0x06002686 RID: 9862 RVA: 0x000E66FC File Offset: 0x000E48FC
	public OverworldPlayerInfo GetOverworldPlayerInfo(Id id)
	{
		TrackedProxyPlayer trackedProxyPlayer = null;
		return (!this._overworldMembers.TryGetValue(id, out trackedProxyPlayer)) ? null : trackedProxyPlayer.OverworldPlayerInfo;
	}

	// Token: 0x06002687 RID: 9863 RVA: 0x000E672C File Offset: 0x000E492C
	public void AddOverworldPlayer(OverworldPlayerInfo player)
	{
		TrackedProxyPlayer orCreateTrackedProxyPlayer = this.GetOrCreateTrackedProxyPlayer(player.Id, player.PlayerName);
		this._overworldMembers[player.Id] = orCreateTrackedProxyPlayer;
		orCreateTrackedProxyPlayer.AddToOverworld(player);
	}

	// Token: 0x06002688 RID: 9864 RVA: 0x000E6768 File Offset: 0x000E4968
	public void RemoveOverworldPlayer(Id id)
	{
		TrackedProxyPlayer trackedProxyPlayer = null;
		if (this._trackedPlayers.TryGetValue(id, out trackedProxyPlayer))
		{
			this._overworldMembers.Remove(id);
			trackedProxyPlayer.RemoveFromOverworld();
			this.TryClearSingleUnusedProxyPlayer(id);
		}
	}

	// Token: 0x06002689 RID: 9865 RVA: 0x000E67A4 File Offset: 0x000E49A4
	public void RemoveAllOverworldPlayers()
	{
		foreach (KeyValuePair<Id, TrackedProxyPlayer> keyValuePair in this._overworldMembers)
		{
			keyValuePair.Value.RemoveFromOverworld();
		}
		this._overworldMembers.Clear();
		this.TryClearUnusedProxyPlayers();
	}

	// Token: 0x0600268A RID: 9866 RVA: 0x000E6820 File Offset: 0x000E4A20
	public void ForEachOverworldPlayer(Action<TrackedProxyPlayer> Func)
	{
		foreach (KeyValuePair<Id, TrackedProxyPlayer> keyValuePair in this._overworldMembers)
		{
			Func(keyValuePair.Value);
		}
	}

	// Token: 0x0600268B RID: 9867 RVA: 0x000E688C File Offset: 0x000E4A8C
	public int CalculateNumFriends()
	{
		int num = 0;
		foreach (KeyValuePair<Id, TrackedProxyPlayer> keyValuePair in this._trackedPlayers)
		{
			if (keyValuePair.Value.BasicInfo.IsFriend)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x0600268C RID: 9868 RVA: 0x000E6908 File Offset: 0x000E4B08
	public int CalculateNumOnlineFriends()
	{
		int num = 0;
		foreach (KeyValuePair<Id, TrackedProxyPlayer> keyValuePair in this._trackedPlayers)
		{
			if (keyValuePair.Value.BasicInfo.IsOnlineFriend())
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x0600268D RID: 9869 RVA: 0x000E6984 File Offset: 0x000E4B84
	public int GetNumOverworldPlayers()
	{
		return this._overworldMembers.Count;
	}

	// Token: 0x0600268E RID: 9870 RVA: 0x000E6994 File Offset: 0x000E4B94
	public ICollection<Id> GetOverworldPlayerIds()
	{
		return this._overworldMembers.Keys;
	}

	// Token: 0x0600268F RID: 9871 RVA: 0x000E69A4 File Offset: 0x000E4BA4
	public void ForEachOnlineFriend(Action<BasicProxyPlayerInfo> Func)
	{
		foreach (KeyValuePair<Id, TrackedProxyPlayer> keyValuePair in this._trackedPlayers)
		{
			if (keyValuePair.Value.BasicInfo.IsOnlineFriend())
			{
				Func(keyValuePair.Value.BasicInfo);
			}
		}
	}

	// Token: 0x06002690 RID: 9872 RVA: 0x000E6A2C File Offset: 0x000E4C2C
	public Id[] GetOnlineFriends()
	{
		Id[] array = new Id[this.CalculateNumOnlineFriends()];
		int num = 0;
		foreach (KeyValuePair<Id, TrackedProxyPlayer> keyValuePair in this._trackedPlayers)
		{
			if (keyValuePair.Value.BasicInfo.IsOnlineFriend())
			{
				array[num++] = keyValuePair.Key;
			}
		}
		return array;
	}

	// Token: 0x06002691 RID: 9873 RVA: 0x000E6AC0 File Offset: 0x000E4CC0
	public void ForEachFriend(Action<BasicProxyPlayerInfo> Func)
	{
		foreach (KeyValuePair<Id, TrackedProxyPlayer> keyValuePair in this._trackedPlayers)
		{
			if (keyValuePair.Value.BasicInfo.IsFriend)
			{
				Func(keyValuePair.Value.BasicInfo);
			}
		}
	}

	// Token: 0x06002692 RID: 9874 RVA: 0x000E6B48 File Offset: 0x000E4D48
	public bool CanBeInvited(Id playerID)
	{
		TrackedProxyPlayer trackedProxyPlayer = null;
		return this._trackedPlayers.TryGetValue(playerID, out trackedProxyPlayer) && trackedProxyPlayer.BasicInfo.CanBeInvited;
	}

	// Token: 0x06002693 RID: 9875 RVA: 0x000E6B78 File Offset: 0x000E4D78
	public bool IsGuildMember(Id playerID)
	{
		GuildMemberData memberByUid = this._guildManager.GetMemberByUid(playerID);
		return memberByUid != null;
	}

	// Token: 0x06002694 RID: 9876 RVA: 0x000E6B9C File Offset: 0x000E4D9C
	public void ForEachGuildMember(Action<BasicProxyPlayerInfo> Func)
	{
		if (this._guildManager == null || this._guildManager.CurrentGuild == null || this._guildManager.CurrentGuild.Members == null)
		{
			return;
		}
		for (int i = 0; i < this._guildManager.CurrentGuild.Members.Count; i++)
		{
			GuildMemberData guildMemberData = this._guildManager.CurrentGuild.Members[i];
			Id uid = guildMemberData.Uid;
			TrackedProxyPlayer trackedProxyPlayer = null;
			if (this._trackedPlayers.TryGetValue(uid, out trackedProxyPlayer))
			{
				Func(trackedProxyPlayer.BasicInfo);
			}
			else if (this._overworldMembers.TryGetValue(uid, out trackedProxyPlayer))
			{
				Func(trackedProxyPlayer.BasicInfo);
			}
			else
			{
				BasicProxyPlayerInfo obj = new BasicProxyPlayerInfo(guildMemberData);
				Func(obj);
			}
		}
	}

	// Token: 0x06002695 RID: 9877 RVA: 0x000E6C78 File Offset: 0x000E4E78
	public bool IsFriend(Id playerID)
	{
		TrackedProxyPlayer trackedProxyPlayer = null;
		return this._trackedPlayers.TryGetValue(playerID, out trackedProxyPlayer) && trackedProxyPlayer.BasicInfo.IsFriend;
	}

	// Token: 0x06002696 RID: 9878 RVA: 0x000E6CA8 File Offset: 0x000E4EA8
	public bool IsFriendOnline(Id playerID)
	{
		TrackedProxyPlayer trackedProxyPlayer = null;
		return this._trackedPlayers.TryGetValue(playerID, out trackedProxyPlayer) && trackedProxyPlayer.BasicInfo.IsOnlineFriend();
	}

	// Token: 0x06002697 RID: 9879 RVA: 0x000E6CD8 File Offset: 0x000E4ED8
	public TrackedProxyPlayer GetTrackedProxyPlayer(Id id)
	{
		TrackedProxyPlayer result = null;
		this._trackedPlayers.TryGetValue(id, out result);
		return result;
	}

	// Token: 0x06002698 RID: 9880 RVA: 0x000E6CF8 File Offset: 0x000E4EF8
	public TrackedProxyPlayer GetOrCreateTrackedProxyPlayer(Id id, string userName)
	{
		TrackedProxyPlayer trackedProxyPlayer = this.GetTrackedProxyPlayer(id);
		if (trackedProxyPlayer == null)
		{
			trackedProxyPlayer = new TrackedProxyPlayer();
			this._trackedPlayers[id] = trackedProxyPlayer;
			trackedProxyPlayer.BasicInfo.PlayerId = id;
			trackedProxyPlayer.BasicInfo.UserName = userName;
		}
		return trackedProxyPlayer;
	}

	// Token: 0x06002699 RID: 9881 RVA: 0x000E6D40 File Offset: 0x000E4F40
	public void TryClearUnusedProxyPlayers()
	{
		List<Id> list = null;
		foreach (KeyValuePair<Id, TrackedProxyPlayer> keyValuePair in this._trackedPlayers)
		{
			if (!this.ShouldTrackPlayer(keyValuePair.Value))
			{
				if (list == null)
				{
					list = new List<Id>();
				}
				list.Add(keyValuePair.Key);
			}
		}
		if (list != null)
		{
			foreach (Id key in list)
			{
				this._trackedPlayers.Remove(key);
			}
		}
	}

	// Token: 0x0600269A RID: 9882 RVA: 0x000E6E2C File Offset: 0x000E502C
	public void TryClearSingleUnusedProxyPlayer(Id id)
	{
		TrackedProxyPlayer tracked = null;
		if (this._trackedPlayers.TryGetValue(id, out tracked) && !this.ShouldTrackPlayer(tracked))
		{
			this._trackedPlayers.Remove(id);
		}
	}

	// Token: 0x0600269B RID: 9883 RVA: 0x000E6E68 File Offset: 0x000E5068
	private bool ShouldTrackPlayer(TrackedProxyPlayer tracked)
	{
		return tracked.BasicInfo.IsFriend || tracked.IsInOverworld() || tracked.BasicInfo.IsGuildMember;
	}

	// Token: 0x0600269C RID: 9884 RVA: 0x000E6EA0 File Offset: 0x000E50A0
	public void RegisterForBasicInfoUpdates(Id playerId, Action callback)
	{
		TrackedProxyPlayer trackedProxyPlayer = null;
		if (playerId != null && this._trackedPlayers.TryGetValue(playerId, out trackedProxyPlayer))
		{
			trackedProxyPlayer.BasicInfo.OnBasicInfoUpdated += callback;
		}
	}

	// Token: 0x0600269D RID: 9885 RVA: 0x000E6EDC File Offset: 0x000E50DC
	public void UnregisterForBasicInfoUpdates(Id playerId, Action callback)
	{
		TrackedProxyPlayer trackedProxyPlayer = null;
		if (playerId != null && this._trackedPlayers.TryGetValue(playerId, out trackedProxyPlayer))
		{
			trackedProxyPlayer.BasicInfo.OnBasicInfoUpdated -= callback;
		}
	}

	// Token: 0x04003109 RID: 12553
	private Dictionary<Id, TrackedProxyPlayer> _trackedPlayers = new Dictionary<Id, TrackedProxyPlayer>();

	// Token: 0x0400310A RID: 12554
	private Dictionary<Id, TrackedProxyPlayer> _overworldMembers = new Dictionary<Id, TrackedProxyPlayer>();

	// Token: 0x0400310B RID: 12555
	private GuildManager _guildManager = Hub.Instance.GetManager<GuildManager>();

	// Token: 0x0400310C RID: 12556
	private static TrackedProxyPlayerManager _instance;
}
