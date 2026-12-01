using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006B7 RID: 1719
[ActionCategory("Fusion")]
public class FUSION_StartCinematic : FsmStateAction
{
	// Token: 0x06003452 RID: 13394 RVA: 0x00127F00 File Offset: 0x00126100
	public override void OnEnter()
	{
		if (this.cinematicGameObject != null && null != this.cinematicGameObject.Value)
		{
			Cinematic component = this.cinematicGameObject.Value.GetComponent<Cinematic>();
			if (null != component)
			{
				if (Cinematic.Play(component, null))
				{
					Cinematic.AddProgressPointCallback(new Cinematic.ProgressPointDelegate(this.CinematicProgressPoint));
					if (!FsmEvent.IsNullOrEmpty(this.callOnStart))
					{
						base.Fsm.Event(this.callOnStart);
					}
				}
				else
				{
					Debug.LogWarning("FUSION_StartCinematic.OnEnter() : Cinematic.Play failed");
					base.Finish();
				}
			}
			else
			{
				Debug.LogWarning("FUSION_StartCinematic.OnEnter() : cinematicGameObject does not have a Cinematic component");
				base.Finish();
			}
		}
		else
		{
			Debug.LogWarning("FUSION_ShowChatBubble.OnEnter() : cinematicGameObject has not been set");
			base.Finish();
		}
	}

	// Token: 0x06003453 RID: 13395 RVA: 0x00127FC8 File Offset: 0x001261C8
	public override void OnExit()
	{
		Cinematic.RemoveProgressPointCallback(new Cinematic.ProgressPointDelegate(this.CinematicProgressPoint));
	}

	// Token: 0x06003454 RID: 13396 RVA: 0x00127FDC File Offset: 0x001261DC
	private void CinematicProgressPoint()
	{
		if (!FsmEvent.IsNullOrEmpty(this.callOnEnd))
		{
			base.Fsm.Event(this.callOnEnd);
		}
		base.Finish();
	}

	// Token: 0x04003C65 RID: 15461
	public FsmGameObject cinematicGameObject;

	// Token: 0x04003C66 RID: 15462
	public FsmEvent callOnStart;

	// Token: 0x04003C67 RID: 15463
	public FsmEvent callOnEnd;
}
