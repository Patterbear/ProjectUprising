using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000793 RID: 1939
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Sends an Event based on a Game Object's Tag.")]
	public class GameObjectTagSwitch : FsmStateAction
	{
		// Token: 0x060034C8 RID: 13512 RVA: 0x000E2750 File Offset: 0x000E0950
		public override void Reset()
		{
			this.gameObject = null;
			this.compareTo = new FsmString[1];
			this.sendEvent = new FsmEvent[1];
			this.everyFrame = false;
		}

		// Token: 0x060034C9 RID: 13513 RVA: 0x000E2784 File Offset: 0x000E0984
		public override void OnEnter()
		{
			this.DoTagSwitch();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060034CA RID: 13514 RVA: 0x000E27A0 File Offset: 0x000E09A0
		public override void OnUpdate()
		{
			this.DoTagSwitch();
		}

		// Token: 0x060034CB RID: 13515 RVA: 0x000E27A8 File Offset: 0x000E09A8
		private void DoTagSwitch()
		{
			GameObject value = this.gameObject.Value;
			if (value == null)
			{
				return;
			}
			for (int i = 0; i < this.compareTo.Length; i++)
			{
				if (value.tag == this.compareTo[i].Value)
				{
					base.Fsm.Event(this.sendEvent[i]);
					return;
				}
			}
		}

		// Token: 0x04002308 RID: 8968
		[Tooltip("The GameObject to test.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmGameObject gameObject;

		// Token: 0x04002309 RID: 8969
		[UIHint(UIHint.Tag)]
		[CompoundArray("Tag Switches", "Compare Tag", "Send Event")]
		public FsmString[] compareTo;

		// Token: 0x0400230A RID: 8970
		public FsmEvent[] sendEvent;

		// Token: 0x0400230B RID: 8971
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
