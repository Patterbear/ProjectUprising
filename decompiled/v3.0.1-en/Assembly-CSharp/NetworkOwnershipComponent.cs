using System;
using EB.Replication;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000327 RID: 807
public class NetworkOwnershipComponent : BaseComponent
{
	// Token: 0x170003C4 RID: 964
	// (get) Token: 0x06001B73 RID: 7027 RVA: 0x000B98C0 File Offset: 0x000B7AC0
	public bool IsLocallyOwned
	{
		get
		{
			return this._networkOwnershipComponentViewRPC == null || ((!this._ownedDuringPause || global::PlayerManager.sPlayerControllers.Count < 2) && this._networkOwnershipComponentViewRPC.isMine);
		}
	}

	// Token: 0x170003C5 RID: 965
	// (get) Token: 0x06001B74 RID: 7028 RVA: 0x000B9908 File Offset: 0x000B7B08
	public bool IsOwnershipTransferAllowed
	{
		get
		{
			return this._isOwnershipTransferAllowed && Time.realtimeSinceStartup - this._lastOwnershipTransferActivity > NetworkOwnershipComponent.OwnershipTransferCooldown;
		}
	}

	// Token: 0x170003C6 RID: 966
	// (get) Token: 0x06001B75 RID: 7029 RVA: 0x000B992C File Offset: 0x000B7B2C
	public static float OwnershipTransferCooldown
	{
		get
		{
			return 5f;
		}
	}

	// Token: 0x06001B76 RID: 7030 RVA: 0x000B9934 File Offset: 0x000B7B34
	public static bool IsGameObjectLocallyOwned(GameObject obj, NetworkOwnershipComponent ownershipCompPassedIn = null)
	{
		NetworkOwnershipComponent networkOwnershipComponent = ownershipCompPassedIn ?? obj.GetComponent<NetworkOwnershipComponent>();
		if (!(null == networkOwnershipComponent))
		{
			return networkOwnershipComponent.IsLocallyOwned;
		}
		if (global::PlayerManager.IsPlayer(obj))
		{
			return global::PlayerManager.IsLocalPlayer(obj);
		}
		return EB.Replication.Manager.IsHost;
	}

	// Token: 0x06001B77 RID: 7031 RVA: 0x000B997C File Offset: 0x000B7B7C
	public bool IsOwner(Player player)
	{
		return !(this._networkOwnershipComponentViewRPC == null) && player != null && this._networkOwnershipComponentViewRPC.ownerId == player.PlayerId;
	}

	// Token: 0x06001B78 RID: 7032 RVA: 0x000B99B8 File Offset: 0x000B7BB8
	public Player GetOwner()
	{
		if (this._networkOwnershipComponentViewRPC == null)
		{
			return null;
		}
		return this._networkOwnershipComponentViewRPC.ownerPlayer;
	}

	// Token: 0x06001B79 RID: 7033 RVA: 0x000B99D8 File Offset: 0x000B7BD8
	public void ForceNoOwner()
	{
		this._ownedDuringPause = true;
	}

	// Token: 0x06001B7A RID: 7034 RVA: 0x000B99E4 File Offset: 0x000B7BE4
	public void ChangeOwner(Player newOwner, Player oldOwner, bool force = false)
	{
		if (!force && !LevelOwnerComponent.IsLevelOwner(global::PlayerManager.LocalPlayerController().ReplicationPlayer))
		{
			Debug.LogWarning("NetworkOwnershipComponent: ChangeOwner called on a machine other than the level owner has potential for bugs");
		}
		if ((force || this.IsOwnershipTransferAllowed) && !this.IsOwner(newOwner.PlayerId) && this._networkOwnershipComponentViewRPC != null)
		{
			if (oldOwner == null)
			{
				this.SetNewOwner(newOwner.PlayerId);
				this._networkOwnershipComponentViewRPC.RPC("SetNewOwnerRPC", RPCMode.Others, new object[]
				{
					newOwner.PlayerId
				});
			}
			else
			{
				this.SetNewOwnerFromOld(newOwner.PlayerId, oldOwner.PlayerId);
				this._networkOwnershipComponentViewRPC.RPC("SetNewOwnerFromOldRPC", RPCMode.Others, new object[]
				{
					newOwner.PlayerId,
					oldOwner.PlayerId
				});
			}
		}
	}

	// Token: 0x06001B7B RID: 7035 RVA: 0x000B9ACC File Offset: 0x000B7CCC
	public void OnEnable()
	{
		this.allGameObjectViews = base.GetComponents<ReplicationView>();
		LevelOwnerComponent.Register(this);
		this._ownedDuringPause = false;
	}

	// Token: 0x06001B7C RID: 7036 RVA: 0x000B9AE8 File Offset: 0x000B7CE8
	public void OnDisable()
	{
		LevelOwnerComponent.Unregister(this);
	}

	// Token: 0x06001B7D RID: 7037 RVA: 0x000B9AF0 File Offset: 0x000B7CF0
	public void Awake()
	{
		this._networkOwnershipComponentViewRPC = base.FindReplicationViewForComponent<NetworkOwnershipComponent>();
	}

	// Token: 0x06001B7E RID: 7038 RVA: 0x000B9B00 File Offset: 0x000B7D00
	public void ClearViewRPC()
	{
		this._networkOwnershipComponentViewRPC = null;
	}

	// Token: 0x06001B7F RID: 7039 RVA: 0x000B9B0C File Offset: 0x000B7D0C
	private bool IsOwner(uint playerID)
	{
		return this._networkOwnershipComponentViewRPC == null || this._networkOwnershipComponentViewRPC.ownerId == playerID;
	}

	// Token: 0x06001B80 RID: 7040 RVA: 0x000B9B30 File Offset: 0x000B7D30
	private void SetNewOwner(uint newOwnerID)
	{
		this._ownedDuringPause = false;
		if (EB.Replication.Manager.IsConnected && newOwnerID == global::PlayerManager.LocalPlayerController().ReplicationPlayer.PlayerId && !this.IsLocallyOwned)
		{
			if (this.allGameObjectViews == null)
			{
				this.allGameObjectViews = base.GetComponents<ReplicationView>();
			}
			foreach (ReplicationView replicationView in this.allGameObjectViews)
			{
				if (replicationView.migrationSynchronization == NetworkMigrationSynchronization.Host)
				{
					EB.Replication.Manager.TransferOwnership(replicationView.viewId);
				}
			}
			EB.Replication.Manager.Flush();
		}
		this._lastOwnershipTransferActivity = Time.realtimeSinceStartup;
	}

	// Token: 0x06001B81 RID: 7041 RVA: 0x000B9BCC File Offset: 0x000B7DCC
	private void SetNewOwnerFromOld(uint newOwnerID, uint oldOwnerID)
	{
		this._ownedDuringPause = false;
		if (EB.Replication.Manager.IsConnected && oldOwnerID == global::PlayerManager.LocalPlayerController().ReplicationPlayer.PlayerId)
		{
			if (this.allGameObjectViews == null)
			{
				this.allGameObjectViews = base.GetComponents<ReplicationView>();
			}
			foreach (ReplicationView replicationView in this.allGameObjectViews)
			{
				if (replicationView.migrationSynchronization == NetworkMigrationSynchronization.Host)
				{
					EB.Replication.Manager.TransferOwnershipAway(replicationView.viewId, newOwnerID);
				}
			}
			EB.Replication.Manager.Flush();
		}
		this._lastOwnershipTransferActivity = Time.realtimeSinceStartup;
	}

	// Token: 0x06001B82 RID: 7042 RVA: 0x000B9C60 File Offset: 0x000B7E60
	[FusionRPC]
	private void SetNewOwnerRPC(uint newOwnerID)
	{
		this.SetNewOwner(newOwnerID);
	}

	// Token: 0x06001B83 RID: 7043 RVA: 0x000B9C6C File Offset: 0x000B7E6C
	[FusionRPC]
	private void SetNewOwnerFromOldRPC(uint newOwnerID, uint oldOwnerID)
	{
		this.SetNewOwnerFromOld(newOwnerID, oldOwnerID);
	}

	// Token: 0x040015B4 RID: 5556
	private const float TranferCooldown = 5f;

	// Token: 0x040015B5 RID: 5557
	private ReplicationView _networkOwnershipComponentViewRPC;

	// Token: 0x040015B6 RID: 5558
	private bool _isOwnershipTransferAllowed = true;

	// Token: 0x040015B7 RID: 5559
	private float _lastOwnershipTransferActivity;

	// Token: 0x040015B8 RID: 5560
	private ReplicationView[] allGameObjectViews;

	// Token: 0x040015B9 RID: 5561
	private bool _ownedDuringPause;
}
