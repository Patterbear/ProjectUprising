using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000853 RID: 2131
	[Tooltip("Creates an FSM from a saved FSM Template.")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class RunFSM : FsmStateAction
	{
		// Token: 0x060037DF RID: 14303 RVA: 0x000EC8B0 File Offset: 0x000EAAB0
		public override void Reset()
		{
			this.fsmTemplateControl = new FsmTemplateControl();
			this.storeID = null;
			this.runFsm = null;
		}

		// Token: 0x060037E0 RID: 14304 RVA: 0x000EC8CC File Offset: 0x000EAACC
		public override void Awake()
		{
			if (this.fsmTemplateControl.fsmTemplate != null && Application.isPlaying)
			{
				this.runFsm = base.Fsm.CreateSubFsm(this.fsmTemplateControl);
			}
		}

		// Token: 0x060037E1 RID: 14305 RVA: 0x000EC908 File Offset: 0x000EAB08
		public override bool Event(FsmEvent fsmEvent)
		{
			if (this.runFsm != null && (fsmEvent.IsGlobal || fsmEvent.IsSystemEvent))
			{
				this.runFsm.Event(fsmEvent);
			}
			return false;
		}

		// Token: 0x060037E2 RID: 14306 RVA: 0x000EC944 File Offset: 0x000EAB44
		public override void OnEnter()
		{
			if (this.runFsm == null)
			{
				base.Finish();
				return;
			}
			this.runFsm.OnEnable();
			if (!this.runFsm.Started)
			{
				this.runFsm.Start();
			}
			this.storeID.Value = this.fsmTemplateControl.ID;
			this.CheckIfFinished();
		}

		// Token: 0x060037E3 RID: 14307 RVA: 0x000EC9A8 File Offset: 0x000EABA8
		public override void OnUpdate()
		{
			if (this.runFsm != null)
			{
				this.runFsm.Update();
				this.CheckIfFinished();
			}
			else
			{
				base.Finish();
			}
		}

		// Token: 0x060037E4 RID: 14308 RVA: 0x000EC9D4 File Offset: 0x000EABD4
		public override void OnFixedUpdate()
		{
			if (this.runFsm != null)
			{
				this.runFsm.FixedUpdate();
				this.CheckIfFinished();
			}
			else
			{
				base.Finish();
			}
		}

		// Token: 0x060037E5 RID: 14309 RVA: 0x000ECA00 File Offset: 0x000EAC00
		public override void OnLateUpdate()
		{
			if (this.runFsm != null)
			{
				this.runFsm.LateUpdate();
				this.CheckIfFinished();
			}
			else
			{
				base.Finish();
			}
		}

		// Token: 0x060037E6 RID: 14310 RVA: 0x000ECA2C File Offset: 0x000EAC2C
		public override void DoTriggerEnter(Collider other)
		{
			if (this.runFsm.HandleTriggerEnter)
			{
				this.runFsm.OnTriggerEnter(other);
			}
		}

		// Token: 0x060037E7 RID: 14311 RVA: 0x000ECA4C File Offset: 0x000EAC4C
		public override void DoTriggerStay(Collider other)
		{
			if (this.runFsm.HandleTriggerStay)
			{
				this.runFsm.OnTriggerStay(other);
			}
		}

		// Token: 0x060037E8 RID: 14312 RVA: 0x000ECA6C File Offset: 0x000EAC6C
		public override void DoTriggerExit(Collider other)
		{
			if (this.runFsm.HandleTriggerExit)
			{
				this.runFsm.OnTriggerExit(other);
			}
		}

		// Token: 0x060037E9 RID: 14313 RVA: 0x000ECA8C File Offset: 0x000EAC8C
		public override void DoCollisionEnter(Collision collisionInfo)
		{
			if (this.runFsm.HandleCollisionEnter)
			{
				this.runFsm.OnCollisionEnter(collisionInfo);
			}
		}

		// Token: 0x060037EA RID: 14314 RVA: 0x000ECAAC File Offset: 0x000EACAC
		public override void DoCollisionStay(Collision collisionInfo)
		{
			if (this.runFsm.HandleCollisionStay)
			{
				this.runFsm.OnCollisionStay(collisionInfo);
			}
		}

		// Token: 0x060037EB RID: 14315 RVA: 0x000ECACC File Offset: 0x000EACCC
		public override void DoCollisionExit(Collision collisionInfo)
		{
			if (this.runFsm.HandleCollisionExit)
			{
				this.runFsm.OnCollisionExit(collisionInfo);
			}
		}

		// Token: 0x060037EC RID: 14316 RVA: 0x000ECAEC File Offset: 0x000EACEC
		public override void DoControllerColliderHit(ControllerColliderHit collisionInfo)
		{
			this.runFsm.OnControllerColliderHit(collisionInfo);
		}

		// Token: 0x060037ED RID: 14317 RVA: 0x000ECAFC File Offset: 0x000EACFC
		public override void OnGUI()
		{
			if (this.runFsm != null && this.runFsm.HandleOnGUI)
			{
				this.runFsm.OnGUI();
			}
		}

		// Token: 0x060037EE RID: 14318 RVA: 0x000ECB30 File Offset: 0x000EAD30
		public override void OnExit()
		{
			if (this.runFsm != null)
			{
				this.runFsm.Stop();
			}
		}

		// Token: 0x060037EF RID: 14319 RVA: 0x000ECB48 File Offset: 0x000EAD48
		private void CheckIfFinished()
		{
			if (this.runFsm == null || this.runFsm.Finished)
			{
				base.Fsm.Event(this.finishEvent);
				base.Finish();
			}
		}

		// Token: 0x04002671 RID: 9841
		public FsmTemplateControl fsmTemplateControl = new FsmTemplateControl();

		// Token: 0x04002672 RID: 9842
		[UIHint(UIHint.Variable)]
		public FsmInt storeID;

		// Token: 0x04002673 RID: 9843
		[Tooltip("Event to send when the FSM has finished (usually because it ran a Finish FSM action).")]
		public FsmEvent finishEvent;

		// Token: 0x04002674 RID: 9844
		private Fsm runFsm;
	}
}
