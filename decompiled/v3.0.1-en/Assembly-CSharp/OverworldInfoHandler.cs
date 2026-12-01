using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000495 RID: 1173
public class OverworldInfoHandler
{
	// Token: 0x060025FB RID: 9723 RVA: 0x000E455C File Offset: 0x000E275C
	private OverworldInfoHandler()
	{
		this._proxyPlayerManager = Hub.Instance.GetManager<ProxyPlayerManager>();
		this._pushManager = Hub.Instance.GetManager<PushManager>();
		PushManager pushManager = this._pushManager;
		pushManager.OnConnected = (EB.Action)Delegate.Combine(pushManager.OnConnected, new EB.Action(this.OnConnected));
		PushManager pushManager2 = this._pushManager;
		pushManager2.OnDisconnected = (EB.Action)Delegate.Combine(pushManager2.OnDisconnected, new EB.Action(this.OnDisconnected));
	}

	// Token: 0x17000546 RID: 1350
	// (get) Token: 0x060025FD RID: 9725 RVA: 0x000E45E8 File Offset: 0x000E27E8
	public static OverworldInfoHandler Instance
	{
		get
		{
			OverworldInfoHandler.Initialize();
			return OverworldInfoHandler._instance;
		}
	}

	// Token: 0x17000547 RID: 1351
	// (get) Token: 0x060025FE RID: 9726 RVA: 0x000E45F4 File Offset: 0x000E27F4
	// (set) Token: 0x060025FF RID: 9727 RVA: 0x000E45FC File Offset: 0x000E27FC
	public bool AreProxyPlayersLoading { get; private set; }

	// Token: 0x06002600 RID: 9728 RVA: 0x000E4608 File Offset: 0x000E2808
	public static void Initialize()
	{
		if (OverworldInfoHandler._instance == null)
		{
			OverworldInfoHandler._instance = new OverworldInfoHandler();
		}
	}

	// Token: 0x06002601 RID: 9729 RVA: 0x000E4620 File Offset: 0x000E2820
	public GameObject Spawn(Vector3 position, Quaternion rotation)
	{
		GameObject newPlayerCreated = null;
		TrackedProxyPlayerManager.Instance.ForEachOverworldPlayer(delegate(TrackedProxyPlayer player)
		{
			if (null == newPlayerCreated && !player.OverworldPlayerInfo.HasGameObject)
			{
				newPlayerCreated = this.CreateProxyPlayerGameObject(player.OverworldPlayerInfo, position, rotation);
			}
		});
		return newPlayerCreated;
	}

	// Token: 0x06002602 RID: 9730 RVA: 0x000E466C File Offset: 0x000E286C
	public void RenderAllProxyPlayers(bool active)
	{
		this._areProxyPlayerGameObjectsRendered = active;
		TrackedProxyPlayerManager.Instance.ForEachOverworldPlayer(delegate(TrackedProxyPlayer player)
		{
			this.RenderProxyPlayerGameObject(player.OverworldPlayerInfo);
		});
	}

	// Token: 0x06002603 RID: 9731 RVA: 0x000E468C File Offset: 0x000E288C
	public void OnEnter()
	{
		if (!this._inOverworld)
		{
			this.AreProxyPlayersLoading = false;
			this._inOverworld = true;
			this.Connect();
		}
	}

	// Token: 0x06002604 RID: 9732 RVA: 0x000E46B0 File Offset: 0x000E28B0
	public static void OnExit()
	{
		if (OverworldInfoHandler._instance != null)
		{
			OverworldInfoHandler._instance.ExitScene();
			OverworldInfoHandler._instance = null;
		}
	}

	// Token: 0x06002605 RID: 9733 RVA: 0x000E46CC File Offset: 0x000E28CC
	public void SetStatusToOnlineAndLoadProxyPlayers(int numProxyPlayersRequired, long[] fallbackIDs)
	{
		this.AreProxyPlayersLoading = true;
		string cartelId = (Hub.Instance.GetManager<GuildManager>().CurrentGuild == null) ? string.Empty : Hub.Instance.GetManager<GuildManager>().CurrentGuild.Id;
		fallbackIDs = (fallbackIDs ?? new long[0]);
		Id[] onlineFriends = TrackedProxyPlayerManager.Instance.GetOnlineFriends();
		this._proxyPlayerManager.GetRandomPeers(onlineFriends, numProxyPlayersRequired, cartelId, fallbackIDs);
	}

	// Token: 0x06002606 RID: 9734 RVA: 0x000E4740 File Offset: 0x000E2940
	private void OnRandomPeersUpdate(List<SocialSpacePeerData> peers)
	{
		DebugSystem.Log("[OverworldInfoHandler] OnRandomPeersUpdate.Received " + ((peers == null) ? 0 : peers.Count) + " peers", "Overworld", LogType.Log);
		if (peers != null)
		{
			for (int i = 0; i < peers.Count; i++)
			{
				Id uid = peers[i].UID;
				Hashtable inventory = peers[i].Inventory;
				this.AddPlayer(uid, inventory);
			}
		}
		this.AreProxyPlayersLoading = false;
	}

	// Token: 0x06002607 RID: 9735 RVA: 0x000E47C4 File Offset: 0x000E29C4
	private void ExitScene()
	{
		if (this._inOverworld)
		{
			this.Disconnect();
			this._inOverworld = false;
			this.RemoveAllPlayers();
		}
	}

	// Token: 0x06002608 RID: 9736 RVA: 0x000E47E4 File Offset: 0x000E29E4
	private void Connect()
	{
		if (this._pushManager.State != SubSystemState.Connected)
		{
			return;
		}
		Hashtable localPlayerAttributes = CharacterUtils.GetLocalPlayerAttributes(CharacterUtils.eHashtableUseCase.Overworld);
		ProxyPlayerManager proxyPlayerManager = this._proxyPlayerManager;
		proxyPlayerManager.OnRandomPeersUpdate = (EB.Action<List<SocialSpacePeerData>>)Delegate.Combine(proxyPlayerManager.OnRandomPeersUpdate, new EB.Action<List<SocialSpacePeerData>>(this.OnRandomPeersUpdate));
		this._proxyPlayerManager.Enter(localPlayerAttributes);
		ProfileManager.Instance.onPlayerMuted += this.OnPlayerMuted;
		this._connected = true;
	}

	// Token: 0x06002609 RID: 9737 RVA: 0x000E485C File Offset: 0x000E2A5C
	private void Disconnect()
	{
		ProxyPlayerManager proxyPlayerManager = this._proxyPlayerManager;
		proxyPlayerManager.OnRandomPeersUpdate = (EB.Action<List<SocialSpacePeerData>>)Delegate.Remove(proxyPlayerManager.OnRandomPeersUpdate, new EB.Action<List<SocialSpacePeerData>>(this.OnRandomPeersUpdate));
		ProfileManager.Instance.onPlayerMuted -= this.OnPlayerMuted;
		this._proxyPlayerManager.Leave(null);
		this._connected = false;
	}

	// Token: 0x0600260A RID: 9738 RVA: 0x000E48BC File Offset: 0x000E2ABC
	private void OnConnected()
	{
		if (this._inOverworld && !this._connected)
		{
			this.Connect();
		}
	}

	// Token: 0x0600260B RID: 9739 RVA: 0x000E48DC File Offset: 0x000E2ADC
	private void OnDisconnected()
	{
		if (this._inOverworld && this._connected)
		{
			this.Disconnect();
		}
	}

	// Token: 0x0600260C RID: 9740 RVA: 0x000E48FC File Offset: 0x000E2AFC
	private void OnPlayerMuted(Id playerId)
	{
		OverworldPlayerInfo overworldPlayerInfo = TrackedProxyPlayerManager.Instance.GetOverworldPlayerInfo(playerId);
		if (overworldPlayerInfo != null)
		{
			this.RemovePlayer(overworldPlayerInfo);
		}
	}

	// Token: 0x0600260D RID: 9741 RVA: 0x000E4924 File Offset: 0x000E2B24
	private void AddPlayer(Id playerId, Hashtable data)
	{
		OverworldPlayerInfo overworldPlayerInfo = TrackedProxyPlayerManager.Instance.GetOverworldPlayerInfo(playerId);
		if (overworldPlayerInfo != null)
		{
			return;
		}
		if (ProfileManager.Instance.IsPlayerMuted(playerId))
		{
			return;
		}
		TrackedProxyPlayerManager.Instance.AddOverworldPlayer(new OverworldPlayerInfo(playerId, data));
	}

	// Token: 0x0600260E RID: 9742 RVA: 0x000E4968 File Offset: 0x000E2B68
	private void RemovePlayer(OverworldPlayerInfo player)
	{
		this.DestroyProxyPlayerGameObject(player);
		TrackedProxyPlayerManager.Instance.RemoveOverworldPlayer(player.Id);
	}

	// Token: 0x0600260F RID: 9743 RVA: 0x000E4984 File Offset: 0x000E2B84
	private GameObject CreateProxyPlayerGameObject(OverworldPlayerInfo player, Vector3 position, Quaternion rotation)
	{
		if (!player.HasGameObject)
		{
			player.CreateGameObject(position, rotation);
			this.InitProxyPlayerGameObjectRendering(player);
			return player.GameObject;
		}
		return null;
	}

	// Token: 0x06002610 RID: 9744 RVA: 0x000E49B4 File Offset: 0x000E2BB4
	private void DestroyProxyPlayerGameObject(OverworldPlayerInfo player)
	{
		if (player.HasGameObject)
		{
			player.DestroyGameObject();
		}
	}

	// Token: 0x06002611 RID: 9745 RVA: 0x000E49C8 File Offset: 0x000E2BC8
	public void RenderProxyPlayerGameObject(OverworldPlayerInfo player)
	{
		if (player.HasGameObject)
		{
			player.Render(this._areProxyPlayerGameObjectsRendered);
		}
	}

	// Token: 0x06002612 RID: 9746 RVA: 0x000E49E4 File Offset: 0x000E2BE4
	private void InitProxyPlayerGameObjectRendering(OverworldPlayerInfo player)
	{
		if (player.HasGameObject)
		{
			player.InitRender(this._areProxyPlayerGameObjectsRendered);
		}
	}

	// Token: 0x06002613 RID: 9747 RVA: 0x000E4A00 File Offset: 0x000E2C00
	private void RemoveAllPlayers()
	{
		TrackedProxyPlayerManager.Instance.ForEachOverworldPlayer(delegate(TrackedProxyPlayer player)
		{
			this.DestroyProxyPlayerGameObject(player.OverworldPlayerInfo);
		});
		TrackedProxyPlayerManager.Instance.RemoveAllOverworldPlayers();
	}

	// Token: 0x040030E6 RID: 12518
	private ProxyPlayerManager _proxyPlayerManager;

	// Token: 0x040030E7 RID: 12519
	private PushManager _pushManager;

	// Token: 0x040030E8 RID: 12520
	private bool _areProxyPlayerGameObjectsRendered = true;

	// Token: 0x040030E9 RID: 12521
	private bool _inOverworld;

	// Token: 0x040030EA RID: 12522
	private bool _connected;

	// Token: 0x040030EB RID: 12523
	private static OverworldInfoHandler _instance;
}
