using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008EC RID: 2284
	[Tooltip("iTween base action - don't use!")]
	public abstract class iTweenFsmAction : FsmStateAction
	{
		// Token: 0x06003A82 RID: 14978 RVA: 0x000F5E10 File Offset: 0x000F4010
		public override void Reset()
		{
			this.startEvent = null;
			this.finishEvent = null;
			this.realTime = new FsmBool
			{
				Value = false
			};
			this.stopOnExit = new FsmBool
			{
				Value = true
			};
			this.loopDontFinish = new FsmBool
			{
				Value = true
			};
			this.itweenType = string.Empty;
		}

		// Token: 0x06003A83 RID: 14979 RVA: 0x000F5E74 File Offset: 0x000F4074
		protected void OnEnteriTween(FsmOwnerDefault anOwner)
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(anOwner);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			this.itweenEvents = (iTweenFSMEvents)ownerDefaultTarget.AddComponent(Type.GetType("iTweenFSMEvents"));
			this.itweenEvents.itweenFSMAction = this;
			iTweenFSMEvents.itweenIDCount++;
			this.itweenID = iTweenFSMEvents.itweenIDCount;
			this.itweenEvents.itweenID = iTweenFSMEvents.itweenIDCount;
			this.itweenEvents.donotfinish = (!this.loopDontFinish.IsNone && this.loopDontFinish.Value);
		}

		// Token: 0x06003A84 RID: 14980 RVA: 0x000F5F18 File Offset: 0x000F4118
		protected void IsLoop(bool aValue)
		{
			if (this.itweenEvents != null)
			{
				this.itweenEvents.islooping = aValue;
			}
		}

		// Token: 0x06003A85 RID: 14981 RVA: 0x000F5F38 File Offset: 0x000F4138
		protected void OnExitiTween(FsmOwnerDefault anOwner)
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(anOwner);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (this.itweenEvents)
			{
				UnityEngine.Object.Destroy(this.itweenEvents);
			}
			if (this.stopOnExit.IsNone)
			{
				iTween.Stop(ownerDefaultTarget, this.itweenType);
			}
			else if (this.stopOnExit.Value)
			{
				iTween.Stop(ownerDefaultTarget, this.itweenType);
			}
		}

		// Token: 0x0400291B RID: 10523
		[ActionSection("Events")]
		public FsmEvent startEvent;

		// Token: 0x0400291C RID: 10524
		public FsmEvent finishEvent;

		// Token: 0x0400291D RID: 10525
		[Tooltip("Setting this to true will allow the animation to continue independent of the current time which is helpful for animating menus after a game has been paused by setting Time.timeScale=0.")]
		public FsmBool realTime;

		// Token: 0x0400291E RID: 10526
		public FsmBool stopOnExit;

		// Token: 0x0400291F RID: 10527
		public FsmBool loopDontFinish;

		// Token: 0x04002920 RID: 10528
		internal iTweenFSMEvents itweenEvents;

		// Token: 0x04002921 RID: 10529
		protected string itweenType = string.Empty;

		// Token: 0x04002922 RID: 10530
		protected int itweenID = -1;

		// Token: 0x020008ED RID: 2285
		public enum AxisRestriction
		{
			// Token: 0x04002924 RID: 10532
			none,
			// Token: 0x04002925 RID: 10533
			x,
			// Token: 0x04002926 RID: 10534
			y,
			// Token: 0x04002927 RID: 10535
			z,
			// Token: 0x04002928 RID: 10536
			xy,
			// Token: 0x04002929 RID: 10537
			xz,
			// Token: 0x0400292A RID: 10538
			yz
		}
	}
}
