using System;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

// Token: 0x02000909 RID: 2313
public class iTweenFSMEvents : MonoBehaviour
{
	// Token: 0x06003B11 RID: 15121 RVA: 0x000FB814 File Offset: 0x000F9A14
	private void iTweenOnStart(int aniTweenID)
	{
		if (this.itweenID == aniTweenID)
		{
			this.itweenFSMAction.Fsm.Event(this.itweenFSMAction.startEvent);
		}
	}

	// Token: 0x06003B12 RID: 15122 RVA: 0x000FB840 File Offset: 0x000F9A40
	private void iTweenOnComplete(int aniTweenID)
	{
		if (this.itweenID == aniTweenID)
		{
			if (this.islooping)
			{
				if (!this.donotfinish)
				{
					this.itweenFSMAction.Fsm.Event(this.itweenFSMAction.finishEvent);
					this.itweenFSMAction.Finish();
				}
			}
			else
			{
				this.itweenFSMAction.Fsm.Event(this.itweenFSMAction.finishEvent);
				this.itweenFSMAction.Finish();
			}
		}
	}

	// Token: 0x04002A1E RID: 10782
	public static int itweenIDCount;

	// Token: 0x04002A1F RID: 10783
	public int itweenID;

	// Token: 0x04002A20 RID: 10784
	public iTweenFsmAction itweenFSMAction;

	// Token: 0x04002A21 RID: 10785
	public bool donotfinish;

	// Token: 0x04002A22 RID: 10786
	public bool islooping;
}
