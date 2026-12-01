using System;
using System.Collections.Generic;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x0200067F RID: 1663
[ActionCategory("Fusion")]
public class FUSION_GetPlayer : FsmStateAction
{
	// Token: 0x060033C2 RID: 13250 RVA: 0x00125B1C File Offset: 0x00123D1C
	public override void OnEnter()
	{
		base.OnEnter();
		List<PlayerController> validPlayers = new List<PlayerController>();
		PlayerManager.sPlayerControllers.ForEach(delegate(PlayerController cont)
		{
			if (!this.aliveOnly.Value || !cont.IsDead)
			{
				validPlayers.Add(cont);
			}
		});
		int num = Mathf.Min(this.storePlayers.Length, validPlayers.Count);
		FUSION_GetPlayer.eGetMethod eGetMethod = this.method;
		if (eGetMethod != FUSION_GetPlayer.eGetMethod.Nearest)
		{
			if (eGetMethod == FUSION_GetPlayer.eGetMethod.Random)
			{
				for (int i = 0; i < num; i++)
				{
					int index = UnityEngine.Random.Range(0, validPlayers.Count);
					this.storePlayers[i].Value = validPlayers[index].gameObject;
					validPlayers.RemoveAt(index);
				}
			}
		}
		else
		{
			validPlayers.Sort((PlayerController p1, PlayerController p2) => (p1.transform.position - this.Owner.transform.position).sqrMagnitude.CompareTo((p2.transform.position - this.Owner.transform.position).sqrMagnitude));
			for (int j = 0; j < num; j++)
			{
				this.storePlayers[j].Value = validPlayers[j].gameObject;
			}
		}
		if (num < this.storePlayers.Length)
		{
			for (int k = num; k < this.storePlayers.Length; k++)
			{
				this.storePlayers[k].Value = null;
			}
		}
		base.Finish();
	}

	// Token: 0x04003BBA RID: 15290
	public FUSION_GetPlayer.eGetMethod method;

	// Token: 0x04003BBB RID: 15291
	public FsmBool aliveOnly;

	// Token: 0x04003BBC RID: 15292
	public FsmGameObject[] storePlayers;

	// Token: 0x02000680 RID: 1664
	public enum eGetMethod
	{
		// Token: 0x04003BBE RID: 15294
		Nearest,
		// Token: 0x04003BBF RID: 15295
		Random
	}
}
