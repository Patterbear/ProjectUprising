using System;
using System.Collections.Generic;
using EB.Replication;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000316 RID: 790
public class LevelOwnerComponent : BaseComponent
{
	// Token: 0x06001A74 RID: 6772 RVA: 0x000B4600 File Offset: 0x000B2800
	public static void Register(NetworkOwnershipComponent component)
	{
		if (!LevelOwnerComponent._networkedObjects.Exists((LevelOwnerComponent.NetworkedObject obj) => obj.NetworkOwnership == component))
		{
			LevelOwnerComponent._networkedObjects.Add(new LevelOwnerComponent.NetworkedObject(component));
		}
	}

	// Token: 0x06001A75 RID: 6773 RVA: 0x000B464C File Offset: 0x000B284C
	public static void Unregister(NetworkOwnershipComponent component)
	{
		LevelOwnerComponent.NetworkedObject networkedObject = LevelOwnerComponent._networkedObjects.Find((LevelOwnerComponent.NetworkedObject obj) => obj.NetworkOwnership == component);
		if (networkedObject != null)
		{
			LevelOwnerComponent._networkedObjects.Remove(networkedObject);
		}
	}

	// Token: 0x06001A76 RID: 6774 RVA: 0x000B4690 File Offset: 0x000B2890
	public static bool IsLevelOwner(Player player)
	{
		return player.IsHost;
	}

	// Token: 0x06001A77 RID: 6775 RVA: 0x000B4698 File Offset: 0x000B2898
	public static void AssignLevelOwner(GameObject player)
	{
		if (EB.Replication.Manager.IsHost && global::PlayerManager.IsLocalPlayer(player) && null == player.GetComponent<LevelOwnerComponent>())
		{
			player.AddComponent<LevelOwnerComponent>();
		}
	}

	// Token: 0x06001A78 RID: 6776 RVA: 0x000B46C8 File Offset: 0x000B28C8
	public void OnDisable()
	{
	}

	// Token: 0x06001A79 RID: 6777 RVA: 0x000B46CC File Offset: 0x000B28CC
	public void OnDestroy()
	{
	}

	// Token: 0x06001A7A RID: 6778 RVA: 0x000B46D0 File Offset: 0x000B28D0
	public void Update()
	{
		if (global::PlayerManager.sPlayerControllers.Count < 2)
		{
			return;
		}
	}

	// Token: 0x06001A7B RID: 6779 RVA: 0x000B46E4 File Offset: 0x000B28E4
	private void TryTransferOwnership()
	{
		for (int i = 0; i < LevelOwnerComponent._networkedObjects.Count; i++)
		{
			NetworkOwnershipComponent networkOwnership = LevelOwnerComponent._networkedObjects[i].NetworkOwnership;
			LevelOwnerComponent.CheckClearPendingOwner(LevelOwnerComponent._networkedObjects[i]);
			if (LevelOwnerComponent._networkedObjects[i].IsOwnershipTransferAllowed)
			{
				if (null != LevelOwnerComponent._networkedObjects[i].Enemy)
				{
					PlayerController playerController = LevelOwnerComponent.CalculateBestOwner(LevelOwnerComponent._networkedObjects[i]);
					if (null != playerController && !networkOwnership.IsOwner(playerController.ReplicationPlayer))
					{
						LevelOwnerComponent.ChangeOwner(LevelOwnerComponent._networkedObjects[i], playerController.ReplicationPlayer, networkOwnership.GetOwner());
					}
				}
			}
		}
	}

	// Token: 0x06001A7C RID: 6780 RVA: 0x000B47AC File Offset: 0x000B29AC
	private static void OnPaused(GameObject player)
	{
		PlayerController component = player.GetComponent<PlayerController>();
		for (int i = 0; i < LevelOwnerComponent._networkedObjects.Count; i++)
		{
			NetworkOwnershipComponent networkOwnership = LevelOwnerComponent._networkedObjects[i].NetworkOwnership;
			if (null != LevelOwnerComponent._networkedObjects[i].Enemy && networkOwnership.IsOwner(component.ReplicationPlayer))
			{
				networkOwnership.ChangeOwner(global::PlayerManager.LocalPlayerController().ReplicationPlayer, null, true);
			}
		}
	}

	// Token: 0x06001A7D RID: 6781 RVA: 0x000B482C File Offset: 0x000B2A2C
	private static void OnPauseLocal(GameObject player)
	{
		PlayerController component = player.GetComponent<PlayerController>();
		for (int i = 0; i < LevelOwnerComponent._networkedObjects.Count; i++)
		{
			NetworkOwnershipComponent networkOwnership = LevelOwnerComponent._networkedObjects[i].NetworkOwnership;
			if (null != LevelOwnerComponent._networkedObjects[i].Enemy && networkOwnership.IsOwner(component.ReplicationPlayer))
			{
				networkOwnership.ForceNoOwner();
			}
		}
	}

	// Token: 0x06001A7E RID: 6782 RVA: 0x000B48A0 File Offset: 0x000B2AA0
	private static PlayerController FirstNonPausedPlayer()
	{
		PlayerController playerController = null;
		int num = int.MaxValue;
		foreach (PlayerController playerController2 in global::PlayerManager.sPlayerControllers)
		{
			if (!playerController2.PauseState)
			{
				if (playerController == null || playerController2.ReplicationPlayer.Index < num)
				{
					num = playerController2.ReplicationPlayer.Index;
					playerController = playerController2;
				}
			}
		}
		return playerController;
	}

	// Token: 0x06001A7F RID: 6783 RVA: 0x000B4944 File Offset: 0x000B2B44
	private static bool WasHostAndIAmNextHost(GameObject playerObject)
	{
		PlayerController component = playerObject.GetComponent<PlayerController>();
		if (!LevelOwnerComponent.IsLevelOwner(component.ReplicationPlayer))
		{
			return false;
		}
		PlayerController playerController = LevelOwnerComponent.FirstNonPausedPlayer();
		return playerController != null && global::PlayerManager.IsLocalPlayer(playerController.gameObject);
	}

	// Token: 0x06001A80 RID: 6784 RVA: 0x000B498C File Offset: 0x000B2B8C
	public static void PauseState(GameObject player)
	{
		if (global::PlayerManager.sPlayerControllers.Count < 2)
		{
			return;
		}
		if (global::PlayerManager.IsLocalPlayer(player) && LevelOwnerComponent.FirstNonPausedPlayer() != null)
		{
			LevelOwnerComponent.OnPauseLocal(player);
		}
		if (!global::PlayerManager.LocalPlayerController().PauseState && (LevelOwnerComponent.IsLevelOwner(global::PlayerManager.LocalPlayerController().ReplicationPlayer) || LevelOwnerComponent.WasHostAndIAmNextHost(player)))
		{
			LevelOwnerComponent.OnPaused(player);
		}
	}

	// Token: 0x06001A81 RID: 6785 RVA: 0x000B4A00 File Offset: 0x000B2C00
	private static PlayerController CalculateBestOwner(LevelOwnerComponent.NetworkedObject netObj)
	{
		EnemyController enemy = netObj.Enemy;
		NetworkOwnershipComponent networkOwnership = netObj.NetworkOwnership;
		CharacterTargetingComponent enemyTargeting = netObj.EnemyTargeting;
		PlayerController playerController = null;
		float num = float.MaxValue;
		for (int i = 0; i < global::PlayerManager.sPlayerControllers.Count; i++)
		{
			PlayerController playerController2 = global::PlayerManager.sPlayerControllers[i];
			if (!(playerController2 == null) && !playerController2.PauseState)
			{
				if (playerController2.Targeting.AttackTarget == enemy.gameObject)
				{
					return playerController2;
				}
				float distSqXZ = GameUtils.GetDistSqXZ(playerController2.transform.position, enemy.transform.position);
				if (distSqXZ < num)
				{
					num = distSqXZ;
					playerController = playerController2;
				}
			}
		}
		if (null != enemyTargeting.AttackTarget && global::PlayerManager.IsPlayer(enemyTargeting.AttackTarget))
		{
			PlayerController component = enemyTargeting.AttackTarget.GetComponent<PlayerController>();
			if (component != null && !component.PauseState)
			{
				return component;
			}
		}
		if (playerController != null && !networkOwnership.IsOwner(playerController.ReplicationPlayer))
		{
			Player owner = networkOwnership.GetOwner();
			if (owner == null)
			{
				return playerController;
			}
			PlayerController playerController3 = global::PlayerManager.GetPlayerController(owner);
			float distSqXZ2 = GameUtils.GetDistSqXZ(playerController3.transform.position, enemy.transform.position);
			if (playerController3.PauseState || (distSqXZ2 > 144f && num < 25f))
			{
				return playerController;
			}
		}
		return null;
	}

	// Token: 0x06001A82 RID: 6786 RVA: 0x000B4B8C File Offset: 0x000B2D8C
	private static PlayerController CalculateRandomNewOwner(NetworkOwnershipComponent network)
	{
		int num = global::PlayerManager.sPlayerControllers.FindIndex((PlayerController control) => network.IsOwner(control.ReplicationPlayer));
		int num2 = UnityEngine.Random.Range(0, global::PlayerManager.sPlayerControllers.Count - 1);
		if (num2 == num)
		{
			num2 = (num2 + 1) % global::PlayerManager.sPlayerControllers.Count;
		}
		return global::PlayerManager.sPlayerControllers[num2];
	}

	// Token: 0x06001A83 RID: 6787 RVA: 0x000B4BF4 File Offset: 0x000B2DF4
	private static void ChangeOwner(LevelOwnerComponent.NetworkedObject netObj, Player newOwner, Player oldOwner)
	{
		netObj.PendingOwner = newOwner;
		netObj.NetworkOwnership.ChangeOwner(newOwner, oldOwner, false);
	}

	// Token: 0x06001A84 RID: 6788 RVA: 0x000B4C18 File Offset: 0x000B2E18
	private static void CheckClearPendingOwner(LevelOwnerComponent.NetworkedObject netObj)
	{
		if (netObj.PendingOwner != null && netObj.NetworkOwnership.IsOwner(netObj.PendingOwner))
		{
			netObj.PendingOwner = null;
			netObj.OnOwnershipTransferComplete();
		}
	}

	// Token: 0x040014F2 RID: 5362
	private static List<LevelOwnerComponent.NetworkedObject> _networkedObjects = new List<LevelOwnerComponent.NetworkedObject>();

	// Token: 0x02000317 RID: 791
	private class NetworkedObject
	{
		// Token: 0x06001A85 RID: 6789 RVA: 0x000B4C54 File Offset: 0x000B2E54
		public NetworkedObject(NetworkOwnershipComponent networkOwnership)
		{
			this._networkOwnership = networkOwnership;
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06001A86 RID: 6790 RVA: 0x000B4C64 File Offset: 0x000B2E64
		public bool IsOwnershipTransferAllowed
		{
			get
			{
				return this.PendingOwner == null && Time.realtimeSinceStartup - this._lastOwnershipTransferCompletion > NetworkOwnershipComponent.OwnershipTransferCooldown * 0.2f && this._networkOwnership.IsOwnershipTransferAllowed;
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06001A87 RID: 6791 RVA: 0x000B4C9C File Offset: 0x000B2E9C
		// (set) Token: 0x06001A88 RID: 6792 RVA: 0x000B4CA4 File Offset: 0x000B2EA4
		public Player PendingOwner { get; set; }

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06001A89 RID: 6793 RVA: 0x000B4CB0 File Offset: 0x000B2EB0
		public NetworkOwnershipComponent NetworkOwnership
		{
			get
			{
				return this._networkOwnership;
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06001A8A RID: 6794 RVA: 0x000B4CB8 File Offset: 0x000B2EB8
		public EnemyController Enemy
		{
			get
			{
				if (null == this._enemy)
				{
					this._enemy = this._networkOwnership.gameObject.GetComponent<EnemyController>();
				}
				return this._enemy;
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06001A8B RID: 6795 RVA: 0x000B4CE8 File Offset: 0x000B2EE8
		public CharacterTargetingComponent EnemyTargeting
		{
			get
			{
				if (null == this._enemyTargeting)
				{
					this._enemyTargeting = this._networkOwnership.gameObject.GetComponent<CharacterTargetingComponent>();
				}
				return this._enemyTargeting;
			}
		}

		// Token: 0x06001A8C RID: 6796 RVA: 0x000B4D18 File Offset: 0x000B2F18
		public void OnOwnershipTransferComplete()
		{
			this._lastOwnershipTransferCompletion = Time.realtimeSinceStartup;
		}

		// Token: 0x040014F3 RID: 5363
		private const float PostOwnershipTranferCooldown = 0.2f;

		// Token: 0x040014F4 RID: 5364
		private NetworkOwnershipComponent _networkOwnership;

		// Token: 0x040014F5 RID: 5365
		private EnemyController _enemy;

		// Token: 0x040014F6 RID: 5366
		private CharacterTargetingComponent _enemyTargeting;

		// Token: 0x040014F7 RID: 5367
		private float _lastOwnershipTransferCompletion;
	}
}
