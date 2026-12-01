using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008CA RID: 2250
	[Tooltip("Sends an event when a swipe is detected.")]
	[ActionCategory(ActionCategory.Device)]
	public class SwipeGestureEvent : FsmStateAction
	{
		// Token: 0x060039F8 RID: 14840 RVA: 0x000F3A48 File Offset: 0x000F1C48
		public override void Reset()
		{
			this.minSwipeDistance = 0.1f;
			this.swipeLeftEvent = null;
			this.swipeRightEvent = null;
			this.swipeUpEvent = null;
			this.swipeDownEvent = null;
		}

		// Token: 0x060039F9 RID: 14841 RVA: 0x000F3A84 File Offset: 0x000F1C84
		public override void OnEnter()
		{
			this.screenDiagonalSize = Mathf.Sqrt((float)(Screen.width * Screen.width + Screen.height * Screen.height));
			this.minSwipeDistancePixels = this.minSwipeDistance.Value * this.screenDiagonalSize;
		}

		// Token: 0x060039FA RID: 14842 RVA: 0x000F3ACC File Offset: 0x000F1CCC
		public override void OnUpdate()
		{
			if (Input.touchCount > 0)
			{
				Touch touch = Input.touches[0];
				switch (touch.phase)
				{
				case TouchPhase.Began:
					this.touchStarted = true;
					this.touchStartPos = touch.position;
					break;
				case TouchPhase.Ended:
					if (this.touchStarted)
					{
						this.TestForSwipeGesture(touch);
						this.touchStarted = false;
					}
					break;
				case TouchPhase.Canceled:
					this.touchStarted = false;
					break;
				}
			}
		}

		// Token: 0x060039FB RID: 14843 RVA: 0x000F3B6C File Offset: 0x000F1D6C
		private void TestForSwipeGesture(Touch touch)
		{
			Vector2 position = touch.position;
			float num = Vector2.Distance(position, this.touchStartPos);
			if (num > this.minSwipeDistancePixels)
			{
				float x = position.y - this.touchStartPos.y;
				float y = position.x - this.touchStartPos.x;
				float num2 = 57.29578f * Mathf.Atan2(y, x);
				num2 = (360f + num2 - 45f) % 360f;
				Debug.Log(num2);
				if (num2 < 90f)
				{
					base.Fsm.Event(this.swipeRightEvent);
				}
				else if (num2 < 180f)
				{
					base.Fsm.Event(this.swipeDownEvent);
				}
				else if (num2 < 270f)
				{
					base.Fsm.Event(this.swipeLeftEvent);
				}
				else
				{
					base.Fsm.Event(this.swipeUpEvent);
				}
			}
		}

		// Token: 0x04002872 RID: 10354
		[Tooltip("How far a touch has to travel to be considered a swipe. Uses normalized distance (e.g. 1 = 1 screen diagonal distance). Should generally be a very small number.")]
		public FsmFloat minSwipeDistance;

		// Token: 0x04002873 RID: 10355
		[Tooltip("Event to send when swipe left detected.")]
		public FsmEvent swipeLeftEvent;

		// Token: 0x04002874 RID: 10356
		[Tooltip("Event to send when swipe right detected.")]
		public FsmEvent swipeRightEvent;

		// Token: 0x04002875 RID: 10357
		[Tooltip("Event to send when swipe up detected.")]
		public FsmEvent swipeUpEvent;

		// Token: 0x04002876 RID: 10358
		[Tooltip("Event to send when swipe down detected.")]
		public FsmEvent swipeDownEvent;

		// Token: 0x04002877 RID: 10359
		private float screenDiagonalSize;

		// Token: 0x04002878 RID: 10360
		private float minSwipeDistancePixels;

		// Token: 0x04002879 RID: 10361
		private bool touchStarted;

		// Token: 0x0400287A RID: 10362
		private Vector2 touchStartPos;
	}
}
