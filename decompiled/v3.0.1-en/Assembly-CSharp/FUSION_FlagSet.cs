using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000677 RID: 1655
[ActionCategory("Fusion Quest")]
public class FUSION_FlagSet : FsmStateAction
{
	// Token: 0x060033A7 RID: 13223 RVA: 0x001255D8 File Offset: 0x001237D8
	public override void OnEnter()
	{
		base.OnEnter();
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		if (currentCharacter != null)
		{
			currentCharacter.FlagsRecord.FlagSet(this.flagID, this.val);
		}
		else
		{
			Debug.LogError("No character record found in flagSet");
		}
		base.Finish();
	}

	// Token: 0x04003BA5 RID: 15269
	public int flagID;

	// Token: 0x04003BA6 RID: 15270
	public bool val = true;
}
