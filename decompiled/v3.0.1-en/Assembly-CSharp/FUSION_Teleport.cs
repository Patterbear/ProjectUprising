using System;
using System.Collections.Generic;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006C0 RID: 1728
[ActionCategory("Fusion")]
public class FUSION_Teleport : FsmStateAction
{
	// Token: 0x0600346D RID: 13421 RVA: 0x001286EC File Offset: 0x001268EC
	public override void OnEnter()
	{
		base.OnEnter();
		List<Controller> players = new List<Controller>();
		List<GameObject> list = new List<GameObject>();
		list.AddRange(this.locationGameObjects);
		if (this.onlyOnePlayer.Value)
		{
			if (this.player.Value != null)
			{
				players.Add(this.player.Value.GetComponent<Controller>());
			}
		}
		else
		{
			PlayerManager.sPlayerControllers.ForEach(delegate(PlayerController cont)
			{
				if (cont != null)
				{
					players.Add(cont);
				}
			});
		}
		for (int i = 0; i < players.Count; i++)
		{
			players[i].ForceTeleport(list[i].transform.position, list[i].transform.rotation);
		}
		base.Finish();
	}

	// Token: 0x04003C7F RID: 15487
	public FsmBool onlyOnePlayer;

	// Token: 0x04003C80 RID: 15488
	public FsmGameObject player;

	// Token: 0x04003C81 RID: 15489
	public GameObject[] locationGameObjects;
}
