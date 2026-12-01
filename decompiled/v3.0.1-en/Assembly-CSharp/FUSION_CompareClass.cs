using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000666 RID: 1638
[ActionCategory("Fusion AI")]
public class FUSION_CompareClass : FsmStateAction
{
	// Token: 0x0600337E RID: 13182 RVA: 0x00124C80 File Offset: 0x00122E80
	public override void OnEnter()
	{
		base.OnEnter();
		GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.GameObject);
		if (ownerDefaultTarget != null)
		{
			Controller component = ownerDefaultTarget.GetComponent<Controller>();
			if (component != null)
			{
				bool flag = false;
				for (int i = 0; i < this.characterIDs.Length; i++)
				{
					if (this.characterIDs[i] == component.CharacterModel.GetId())
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					base.Fsm.Event(this.callIfEquals);
				}
				else
				{
					base.Fsm.Event(this.callIfDifferent);
				}
			}
		}
		base.Finish();
	}

	// Token: 0x04003B73 RID: 15219
	public FsmOwnerDefault GameObject;

	// Token: 0x04003B74 RID: 15220
	public FsmEvent callIfEquals;

	// Token: 0x04003B75 RID: 15221
	public FsmEvent callIfDifferent;

	// Token: 0x04003B76 RID: 15222
	public int[] characterIDs = new int[0];
}
