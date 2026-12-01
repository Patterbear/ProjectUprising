using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007F1 RID: 2033
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Sends Events based on the comparison of 2 Integers.")]
	public class IntCompare : FsmStateAction
	{
		// Token: 0x06003657 RID: 13911 RVA: 0x000E72BC File Offset: 0x000E54BC
		public override void Reset()
		{
			this.integer1 = 0;
			this.integer2 = 0;
			this.equal = null;
			this.lessThan = null;
			this.greaterThan = null;
			this.everyFrame = false;
		}

		// Token: 0x06003658 RID: 13912 RVA: 0x000E7300 File Offset: 0x000E5500
		public override void OnEnter()
		{
			this.DoIntCompare();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003659 RID: 13913 RVA: 0x000E731C File Offset: 0x000E551C
		public override void OnUpdate()
		{
			this.DoIntCompare();
		}

		// Token: 0x0600365A RID: 13914 RVA: 0x000E7324 File Offset: 0x000E5524
		private void DoIntCompare()
		{
			if (this.integer1.Value == this.integer2.Value)
			{
				base.Fsm.Event(this.equal);
				return;
			}
			if (this.integer1.Value < this.integer2.Value)
			{
				base.Fsm.Event(this.lessThan);
				return;
			}
			if (this.integer1.Value > this.integer2.Value)
			{
				base.Fsm.Event(this.greaterThan);
			}
		}

		// Token: 0x0600365B RID: 13915 RVA: 0x000E73B8 File Offset: 0x000E55B8
		public override string ErrorCheck()
		{
			if (FsmEvent.IsNullOrEmpty(this.equal) && FsmEvent.IsNullOrEmpty(this.lessThan) && FsmEvent.IsNullOrEmpty(this.greaterThan))
			{
				return "Action sends no events!";
			}
			return string.Empty;
		}

		// Token: 0x040024B3 RID: 9395
		[RequiredField]
		public FsmInt integer1;

		// Token: 0x040024B4 RID: 9396
		[RequiredField]
		public FsmInt integer2;

		// Token: 0x040024B5 RID: 9397
		[Tooltip("Event sent if Int 1 equals Int 2")]
		public FsmEvent equal;

		// Token: 0x040024B6 RID: 9398
		[Tooltip("Event sent if Int 1 is less than Int 2")]
		public FsmEvent lessThan;

		// Token: 0x040024B7 RID: 9399
		[Tooltip("Event sent if Int 1 is greater than Int 2")]
		public FsmEvent greaterThan;

		// Token: 0x040024B8 RID: 9400
		public bool everyFrame;
	}
}
