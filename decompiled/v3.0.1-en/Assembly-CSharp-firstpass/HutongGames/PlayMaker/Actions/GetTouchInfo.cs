using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007E3 RID: 2019
	[Tooltip("Gets info on a touch event.")]
	[ActionCategory(ActionCategory.Device)]
	public class GetTouchInfo : FsmStateAction
	{
		// Token: 0x06003618 RID: 13848 RVA: 0x000E675C File Offset: 0x000E495C
		public override void Reset()
		{
			this.fingerId = new FsmInt
			{
				UseVariable = true
			};
			this.normalize = true;
			this.storePosition = null;
			this.storeDeltaPosition = null;
			this.storeDeltaTime = null;
			this.storeTapCount = null;
			this.everyFrame = true;
		}

		// Token: 0x06003619 RID: 13849 RVA: 0x000E67AC File Offset: 0x000E49AC
		public override void OnEnter()
		{
			this.screenWidth = (float)Screen.width;
			this.screenHeight = (float)Screen.height;
			this.DoGetTouchInfo();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600361A RID: 13850 RVA: 0x000E67E0 File Offset: 0x000E49E0
		public override void OnUpdate()
		{
			this.DoGetTouchInfo();
		}

		// Token: 0x0600361B RID: 13851 RVA: 0x000E67E8 File Offset: 0x000E49E8
		private void DoGetTouchInfo()
		{
			if (Input.touchCount > 0)
			{
				foreach (Touch touch in Input.touches)
				{
					if (this.fingerId.IsNone || touch.fingerId == this.fingerId.Value)
					{
						float num = this.normalize.Value ? (touch.position.x / this.screenWidth) : touch.position.x;
						float num2 = this.normalize.Value ? (touch.position.y / this.screenHeight) : touch.position.y;
						if (!this.storePosition.IsNone)
						{
							this.storePosition.Value = new Vector3(num, num2, 0f);
						}
						this.storeX.Value = num;
						this.storeY.Value = num2;
						float num3 = this.normalize.Value ? (touch.deltaPosition.x / this.screenWidth) : touch.deltaPosition.x;
						float num4 = this.normalize.Value ? (touch.deltaPosition.y / this.screenHeight) : touch.deltaPosition.y;
						if (!this.storeDeltaPosition.IsNone)
						{
							this.storeDeltaPosition.Value = new Vector3(num3, num4, 0f);
						}
						this.storeDeltaX.Value = num3;
						this.storeDeltaY.Value = num4;
						this.storeDeltaTime.Value = touch.deltaTime;
						this.storeTapCount.Value = touch.tapCount;
					}
				}
			}
		}

		// Token: 0x04002478 RID: 9336
		[Tooltip("Filter by a Finger ID. You can store a Finger ID in other Touch actions, e.g., Touch Event.")]
		public FsmInt fingerId;

		// Token: 0x04002479 RID: 9337
		[Tooltip("If true, all screen coordinates are returned normalized (0-1), otherwise in pixels.")]
		public FsmBool normalize;

		// Token: 0x0400247A RID: 9338
		[UIHint(UIHint.Variable)]
		public FsmVector3 storePosition;

		// Token: 0x0400247B RID: 9339
		[UIHint(UIHint.Variable)]
		public FsmFloat storeX;

		// Token: 0x0400247C RID: 9340
		[UIHint(UIHint.Variable)]
		public FsmFloat storeY;

		// Token: 0x0400247D RID: 9341
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeDeltaPosition;

		// Token: 0x0400247E RID: 9342
		[UIHint(UIHint.Variable)]
		public FsmFloat storeDeltaX;

		// Token: 0x0400247F RID: 9343
		[UIHint(UIHint.Variable)]
		public FsmFloat storeDeltaY;

		// Token: 0x04002480 RID: 9344
		[UIHint(UIHint.Variable)]
		public FsmFloat storeDeltaTime;

		// Token: 0x04002481 RID: 9345
		[UIHint(UIHint.Variable)]
		public FsmInt storeTapCount;

		// Token: 0x04002482 RID: 9346
		public bool everyFrame = true;

		// Token: 0x04002483 RID: 9347
		private float screenWidth;

		// Token: 0x04002484 RID: 9348
		private float screenHeight;
	}
}
