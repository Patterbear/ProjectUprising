using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006A0 RID: 1696
[ActionCategory("Fusion")]
public class FUSION_SearchCinematic : FsmStateAction
{
	// Token: 0x06003414 RID: 13332 RVA: 0x00126F70 File Offset: 0x00125170
	public override void OnEnter()
	{
		this.Search();
		base.Finish();
	}

	// Token: 0x06003415 RID: 13333 RVA: 0x00126F80 File Offset: 0x00125180
	private void Search()
	{
		switch (this.doPauseAction)
		{
		case FUSION_SearchCinematic.PauseAction.pause:
			Cinematic.PauseActiveCinematic();
			break;
		case FUSION_SearchCinematic.PauseAction.unPause:
			Cinematic.UnpauseActiveCinematic();
			break;
		case FUSION_SearchCinematic.PauseAction.noAction:
			break;
		default:
			Debug.LogError("FUSION_SearchCinematic.Search() : New enum value in PauseAction");
			break;
		}
		if (this.searchTo >= 0f)
		{
			Cinematic.SearchActiveCinematic(this.searchTo);
		}
	}

	// Token: 0x04003C24 RID: 15396
	public FUSION_SearchCinematic.PauseAction doPauseAction = FUSION_SearchCinematic.PauseAction.noAction;

	// Token: 0x04003C25 RID: 15397
	public float searchTo = -1f;

	// Token: 0x020006A1 RID: 1697
	public enum PauseAction
	{
		// Token: 0x04003C27 RID: 15399
		pause,
		// Token: 0x04003C28 RID: 15400
		unPause,
		// Token: 0x04003C29 RID: 15401
		noAction
	}
}
