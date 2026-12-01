using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200084B RID: 2123
	[Tooltip("Tests if a point is inside a rectangle.")]
	[ActionCategory(ActionCategory.Rect)]
	public class RectContains : FsmStateAction
	{
		// Token: 0x060037BF RID: 14271 RVA: 0x000EC224 File Offset: 0x000EA424
		public override void Reset()
		{
			this.rectangle = new FsmRect
			{
				UseVariable = true
			};
			this.point = new FsmVector3
			{
				UseVariable = true
			};
			this.x = new FsmFloat
			{
				UseVariable = true
			};
			this.y = new FsmFloat
			{
				UseVariable = true
			};
			this.storeResult = null;
			this.trueEvent = null;
			this.falseEvent = null;
			this.everyFrame = false;
		}

		// Token: 0x060037C0 RID: 14272 RVA: 0x000EC2A0 File Offset: 0x000EA4A0
		public override void OnEnter()
		{
			this.DoRectContains();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060037C1 RID: 14273 RVA: 0x000EC2BC File Offset: 0x000EA4BC
		public override void OnUpdate()
		{
			this.DoRectContains();
		}

		// Token: 0x060037C2 RID: 14274 RVA: 0x000EC2C4 File Offset: 0x000EA4C4
		private void DoRectContains()
		{
			if (this.rectangle.IsNone)
			{
				return;
			}
			Vector3 value = this.point.Value;
			if (!this.x.IsNone)
			{
				value.x = this.x.Value;
			}
			if (!this.y.IsNone)
			{
				value.y = this.y.Value;
			}
			bool flag = this.rectangle.Value.Contains(value);
			this.storeResult.Value = flag;
			base.Fsm.Event((!flag) ? this.falseEvent : this.trueEvent);
		}

		// Token: 0x04002654 RID: 9812
		[Tooltip("Rectangle to test.")]
		[RequiredField]
		public FsmRect rectangle;

		// Token: 0x04002655 RID: 9813
		[Tooltip("Point to test.")]
		public FsmVector3 point;

		// Token: 0x04002656 RID: 9814
		[Tooltip("Specify/override X value.")]
		public FsmFloat x;

		// Token: 0x04002657 RID: 9815
		[Tooltip("Specify/override Y value.")]
		public FsmFloat y;

		// Token: 0x04002658 RID: 9816
		[Tooltip("Event to send if the Point is inside the Rectangle.")]
		public FsmEvent trueEvent;

		// Token: 0x04002659 RID: 9817
		[Tooltip("Event to send if the Point is outside the Rectangle.")]
		public FsmEvent falseEvent;

		// Token: 0x0400265A RID: 9818
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result in a variable.")]
		public FsmBool storeResult;

		// Token: 0x0400265B RID: 9819
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
