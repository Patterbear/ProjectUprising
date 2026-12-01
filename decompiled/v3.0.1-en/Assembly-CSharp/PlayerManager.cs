using System;
using System.Collections.Generic;
using EB.Replication;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000480 RID: 1152
public class PlayerManager
{
	// Token: 0x17000528 RID: 1320
	// (get) Token: 0x06002505 RID: 9477 RVA: 0x000DFBE4 File Offset: 0x000DDDE4
	public static List<PlayerController> sPlayerControllers
	{
		get
		{
			return global::PlayerManager._sPlayerControllers;
		}
	}

	// Token: 0x06002506 RID: 9478 RVA: 0x000DFBEC File Offset: 0x000DDDEC
	public static void ShutDown()
	{
		global::PlayerManager._sPlayerControllers.Clear();
		global::PlayerManager._localPlayerGameObject = null;
		global::PlayerManager._localPlayerController = null;
	}

	// Token: 0x06002507 RID: 9479 RVA: 0x000DFC04 File Offset: 0x000DDE04
	public static void RegisterPlayerController(PlayerController player)
	{
		global::PlayerManager._sPlayerControllers.Add(player);
	}

	// Token: 0x06002508 RID: 9480 RVA: 0x000DFC14 File Offset: 0x000DDE14
	public static void UnregisterPlayerController(PlayerController player)
	{
		int num = global::PlayerManager._sPlayerControllers.IndexOf(player);
		if (num >= 0)
		{
			global::PlayerManager._sPlayerControllers.RemoveAt(num);
		}
	}

	// Token: 0x06002509 RID: 9481 RVA: 0x000DFC40 File Offset: 0x000DDE40
	public static GameObject LocalPlayerGameObject()
	{
		if (global::PlayerManager._localPlayerGameObject != null)
		{
			return global::PlayerManager._localPlayerGameObject;
		}
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		if (null != playerController)
		{
			return playerController.gameObject;
		}
		return null;
	}

	// Token: 0x0600250A RID: 9482 RVA: 0x000DFC80 File Offset: 0x000DDE80
	public static PlayerController LocalPlayerController()
	{
		if (global::PlayerManager._localPlayerController == null)
		{
			if (global::PlayerManager._localPlayerGameObject != null)
			{
				global::PlayerManager._localPlayerController = global::PlayerManager._localPlayerGameObject.GetComponent<PlayerController>();
			}
			for (int i = 0; i < global::PlayerManager._sPlayerControllers.Count; i++)
			{
				PlayerController playerController = global::PlayerManager._sPlayerControllers[i];
				ReplicationView component = playerController.gameObject.GetComponent<ReplicationView>();
				if ((component != null && component.instantiatorPlayer == EB.Replication.Manager.LocalPlayer) || !GameStateManager.HasSparxGame || EB.Replication.Manager.IsLocalGame)
				{
					global::PlayerManager._localPlayerController = playerController;
					global::PlayerManager._localPlayerGameObject = global::PlayerManager._localPlayerController.gameObject;
					break;
				}
			}
		}
		return global::PlayerManager._localPlayerController;
	}

	// Token: 0x0600250B RID: 9483 RVA: 0x000DFD40 File Offset: 0x000DDF40
	public static T GetLocalPlayerComponent<T>() where T : Component
	{
		GameObject gameObject = global::PlayerManager.LocalPlayerGameObject();
		if (gameObject != null)
		{
			return gameObject.GetComponent<T>();
		}
		return (T)((object)null);
	}

	// Token: 0x0600250C RID: 9484 RVA: 0x000DFD6C File Offset: 0x000DDF6C
	public static bool IsLocalPlayer(GameObject player)
	{
		return global::PlayerManager.LocalPlayerGameObject() == player;
	}

	// Token: 0x0600250D RID: 9485 RVA: 0x000DFD7C File Offset: 0x000DDF7C
	public static bool IsPlayer(GameObject obj)
	{
		return obj.layer == LayerMask.NameToLayer("Player");
	}

	// Token: 0x0600250E RID: 9486 RVA: 0x000DFD90 File Offset: 0x000DDF90
	public static PlayerController GetPlayerController(Player player)
	{
		if (player == null)
		{
			Debug.LogWarning("Player is null in PlayerManager.GetPlayerController");
			return null;
		}
		foreach (PlayerController playerController in global::PlayerManager._sPlayerControllers)
		{
			if (playerController != null && playerController.ReplicationPlayer != null && playerController.ReplicationPlayer.PlayerId == player.PlayerId)
			{
				return playerController;
			}
		}
		return null;
	}

	// Token: 0x0600250F RID: 9487 RVA: 0x000DFE38 File Offset: 0x000DE038
	public static PlayerController GetPlayerController(Id id)
	{
		if (id == Id.Null)
		{
			return null;
		}
		foreach (PlayerController playerController in global::PlayerManager._sPlayerControllers)
		{
			if (!(playerController == null) && playerController.ReplicationPlayer != null)
			{
				if (playerController.ReplicationPlayer.UserId == id)
				{
					return playerController;
				}
			}
		}
		return null;
	}

	// Token: 0x06002510 RID: 9488 RVA: 0x000DFEE4 File Offset: 0x000DE0E4
	public static void Preload()
	{
		foreach (PlayerController playerController in global::PlayerManager._sPlayerControllers)
		{
			if (!(playerController == null))
			{
				playerController.Preload();
			}
		}
	}

	// Token: 0x06002511 RID: 9489 RVA: 0x000DFF5C File Offset: 0x000DE15C
	public static void BlockLocalPlayerDamage()
	{
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		if (playerController != null)
		{
			playerController.BlockDamage = true;
		}
	}

	// Token: 0x0400307E RID: 12414
	private static List<PlayerController> _sPlayerControllers = new List<PlayerController>();

	// Token: 0x0400307F RID: 12415
	private static GameObject _localPlayerGameObject = null;

	// Token: 0x04003080 RID: 12416
	private static PlayerController _localPlayerController = null;
}
