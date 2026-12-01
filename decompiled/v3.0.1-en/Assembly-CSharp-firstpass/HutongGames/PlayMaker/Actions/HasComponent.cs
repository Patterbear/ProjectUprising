using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007EC RID: 2028
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Checks if an Object has a Component. Optionally remove the Component on exiting the state.")]
	public class HasComponent : FsmStateAction
	{
		// Token: 0x06003641 RID: 13889 RVA: 0x000E6F90 File Offset: 0x000E5190
		public override void Reset()
		{
			this.aComponent = null;
			this.gameObject = null;
			this.trueEvent = null;
			this.falseEvent = null;
			this.component = null;
			this.store = null;
			this.everyFrame = false;
		}

		// Token: 0x06003642 RID: 13890 RVA: 0x000E6FC4 File Offset: 0x000E51C4
		public override void OnEnter()
		{
			this.DoHasComponent((this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner);
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003643 RID: 13891 RVA: 0x000E7014 File Offset: 0x000E5214
		public override void OnUpdate()
		{
			this.DoHasComponent((this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner);
		}

		// Token: 0x06003644 RID: 13892 RVA: 0x000E7054 File Offset: 0x000E5254
		public override void OnExit()
		{
			if (this.removeOnExit.Value && this.aComponent != null)
			{
				UnityEngine.Object.Destroy(this.aComponent);
			}
		}

		// Token: 0x06003645 RID: 13893 RVA: 0x000E7090 File Offset: 0x000E5290
		private void DoHasComponent(GameObject go)
		{
			this.aComponent = go.GetComponent(this.component.Value);
			base.Fsm.Event((!(this.aComponent != null)) ? this.falseEvent : this.trueEvent);
		}

		// Token: 0x040024A0 RID: 9376
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024A1 RID: 9377
		[UIHint(UIHint.ScriptComponent)]
		[RequiredField]
		public FsmString component;

		// Token: 0x040024A2 RID: 9378
		public FsmBool removeOnExit;

		// Token: 0x040024A3 RID: 9379
		public FsmEvent trueEvent;

		// Token: 0x040024A4 RID: 9380
		public FsmEvent falseEvent;

		// Token: 0x040024A5 RID: 9381
		[UIHint(UIHint.Variable)]
		public FsmBool store;

		// Token: 0x040024A6 RID: 9382
		public bool everyFrame;

		// Token: 0x040024A7 RID: 9383
		private Component aComponent;
	}
}
