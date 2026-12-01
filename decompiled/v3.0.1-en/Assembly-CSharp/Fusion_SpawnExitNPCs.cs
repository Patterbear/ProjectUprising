using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006B2 RID: 1714
[ActionCategory("Fusion")]
public class Fusion_SpawnExitNPCs : FsmStateAction
{
	// Token: 0x06003447 RID: 13383 RVA: 0x00127BB4 File Offset: 0x00125DB4
	public override void OnEnter()
	{
		Fusion_SpawnExitNPCs.Spawn(this.spawnPreBossfightNPC, this.spawnExitNPC);
		base.Finish();
	}

	// Token: 0x06003448 RID: 13384 RVA: 0x00127BD0 File Offset: 0x00125DD0
	public static void Spawn(bool spawnPreBossfightNPC, bool spawnExitNPC)
	{
		ExitStone exitStone = null;
		GameObject gameObject = ExitStone.FindExitStone();
		if (null != gameObject)
		{
			exitStone = gameObject.GetComponent<ExitStone>();
			if (null != exitStone)
			{
				exitStone.SpawnExitNPCs(spawnPreBossfightNPC, spawnExitNPC);
			}
		}
		if (null == exitStone)
		{
			DebugSystem.LogError("Fusion_SpawnExitNPC.OnEnter() : Exit stone could not be found in the scene");
		}
	}

	// Token: 0x04003C5A RID: 15450
	public bool spawnPreBossfightNPC;

	// Token: 0x04003C5B RID: 15451
	public bool spawnExitNPC;
}
