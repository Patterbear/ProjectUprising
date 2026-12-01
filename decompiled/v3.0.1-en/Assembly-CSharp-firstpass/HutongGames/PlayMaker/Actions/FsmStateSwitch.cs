using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000762 RID: 1890
	[Tooltip("Sends Events based on the current State of an FSM.")]
	[ActionCategory(ActionCategory.Logic)]
	public class FsmStateSwitch : FsmStateAction
	{
		// Token: 0x06003422 RID: 13346 RVA: 0x000DFEE0 File Offset: 0x000DE0E0
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = null;
			this.compareTo = new FsmString[1];
			this.sendEvent = new FsmEvent[1];
			this.everyFrame = false;
		}

		// Token: 0x06003423 RID: 13347 RVA: 0x000DFF10 File Offset: 0x000DE110
		public override void OnEnter()
		{
			this.DoFsmStateSwitch();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003424 RID: 13348 RVA: 0x000DFF2C File Offset: 0x000DE12C
		public override void OnUpdate()
		{
			this.DoFsmStateSwitch();
		}

		// Token: 0x06003425 RID: 13349 RVA: 0x000DFF34 File Offset: 0x000DE134
		private void DoFsmStateSwitch()
		{
			GameObject value = this.gameObject.Value;
			if (value == null)
			{
				return;
			}
			if (value != this.previousGo)
			{
				this.fsm = ActionHelpers.GetGameObjectFsm(value, this.fsmName.Value);
				this.previousGo = value;
			}
			if (this.fsm == null)
			{
				return;
			}
			string activeStateName = this.fsm.ActiveStateName;
			for (int i = 0; i < this.compareTo.Length; i++)
			{
				if (activeStateName == this.compareTo[i].Value)
				{
					base.Fsm.Event(this.sendEvent[i]);
					return;
				}
			}
		}

		// Token: 0x04002242 RID: 8770
		[Tooltip("The GameObject that owns the FSM.")]
		[RequiredField]
		public FsmGameObject gameObject;

		// Token: 0x04002243 RID: 8771
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of Fsm on GameObject. Useful if there is more than one FSM on the GameObject.")]
		public FsmString fsmName;

		// Token: 0x04002244 RID: 8772
		[CompoundArray("State Switches", "Compare State", "Send Event")]
		public FsmString[] compareTo;

		// Token: 0x04002245 RID: 8773
		public FsmEvent[] sendEvent;

		// Token: 0x04002246 RID: 8774
		[Tooltip("Repeat every frame. Useful if you're waiting for a particular result.")]
		public bool everyFrame;

		// Token: 0x04002247 RID: 8775
		private GameObject previousGo;

		// Token: 0x04002248 RID: 8776
		private PlayMakerFSM fsm;
	}
}
