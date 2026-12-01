using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000676 RID: 1654
[ActionCategory("Fusion Quest")]
public class FUSION_FlagCheck : FsmStateAction
{
	// Token: 0x060033A3 RID: 13219 RVA: 0x00125538 File Offset: 0x00123738
	public override void OnEnter()
	{
		this.CheckForCondition();
		if (!this.everyFrame)
		{
			base.Finish();
		}
	}

	// Token: 0x060033A4 RID: 13220 RVA: 0x00125554 File Offset: 0x00123754
	public override void OnUpdate()
	{
		this.CheckForCondition();
	}

	// Token: 0x060033A5 RID: 13221 RVA: 0x0012555C File Offset: 0x0012375C
	public void CheckForCondition()
	{
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		if (currentCharacter != null)
		{
			if (currentCharacter.FlagsRecord.FlagCheck(this.flagID))
			{
				base.Fsm.Event(this.eventToCallTrue);
			}
			else
			{
				base.Fsm.Event(this.eventToCallFalse);
			}
		}
		else
		{
			Debug.LogError("No character record found in FlagCheck");
		}
	}

	// Token: 0x04003BA1 RID: 15265
	public int flagID;

	// Token: 0x04003BA2 RID: 15266
	public FsmEvent eventToCallTrue;

	// Token: 0x04003BA3 RID: 15267
	public FsmEvent eventToCallFalse;

	// Token: 0x04003BA4 RID: 15268
	public bool everyFrame;
}
