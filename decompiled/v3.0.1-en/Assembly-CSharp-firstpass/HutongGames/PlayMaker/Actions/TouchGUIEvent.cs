using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008CD RID: 2253
	[ActionCategory(ActionCategory.Device)]
	[Tooltip("Sends events when a GUI Texture or GUI Text is touched. Optionally filter by a fingerID.")]
	public class TouchGUIEvent : FsmStateAction
	{
		// Token: 0x06003A03 RID: 14851 RVA: 0x000F3E1C File Offset: 0x000F201C
		public override void Reset()
		{
			this.gameObject = null;
			this.fingerId = new FsmInt
			{
				UseVariable = true
			};
			this.touchBegan = null;
			this.touchMoved = null;
			this.touchStationary = null;
			this.touchEnded = null;
			this.touchCanceled = null;
			this.storeFingerId = null;
			this.storeHitPoint = null;
			this.normalizeHitPoint = false;
			this.storeOffset = null;
			this.relativeTo = TouchGUIEvent.OffsetOptions.Center;
			this.normalizeOffset = true;
			this.everyFrame = true;
		}

		// Token: 0x06003A04 RID: 14852 RVA: 0x000F3EA4 File Offset: 0x000F20A4
		public override void OnEnter()
		{
			this.DoTouchGUIEvent();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A05 RID: 14853 RVA: 0x000F3EC0 File Offset: 0x000F20C0
		public override void OnUpdate()
		{
			this.DoTouchGUIEvent();
		}

		// Token: 0x06003A06 RID: 14854 RVA: 0x000F3EC8 File Offset: 0x000F20C8
		private void DoTouchGUIEvent()
		{
			if (Input.touchCount > 0)
			{
				GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
				if (ownerDefaultTarget == null)
				{
					return;
				}
				this.guiElement = (ownerDefaultTarget.GetComponent<GUITexture>() ?? ownerDefaultTarget.GetComponent<GUIText>());
				if (this.guiElement == null)
				{
					return;
				}
				foreach (Touch touch in Input.touches)
				{
					this.DoTouch(touch);
				}
			}
		}

		// Token: 0x06003A07 RID: 14855 RVA: 0x000F3F58 File Offset: 0x000F2158
		private void DoTouch(Touch touch)
		{
			if (this.fingerId.IsNone || touch.fingerId == this.fingerId.Value)
			{
				Vector3 vector = touch.position;
				if (this.guiElement.HitTest(vector))
				{
					if (touch.phase == TouchPhase.Began)
					{
						this.touchStartPos = vector;
					}
					this.storeFingerId.Value = touch.fingerId;
					if (this.normalizeHitPoint.Value)
					{
						vector.x /= (float)Screen.width;
						vector.y /= (float)Screen.height;
					}
					this.storeHitPoint.Value = vector;
					this.DoTouchOffset(vector);
					switch (touch.phase)
					{
					case TouchPhase.Began:
						base.Fsm.Event(this.touchBegan);
						return;
					case TouchPhase.Moved:
						base.Fsm.Event(this.touchMoved);
						return;
					case TouchPhase.Stationary:
						base.Fsm.Event(this.touchStationary);
						return;
					case TouchPhase.Ended:
						base.Fsm.Event(this.touchEnded);
						return;
					case TouchPhase.Canceled:
						base.Fsm.Event(this.touchCanceled);
						return;
					}
				}
				else
				{
					base.Fsm.Event(this.notTouching);
				}
			}
		}

		// Token: 0x06003A08 RID: 14856 RVA: 0x000F40B4 File Offset: 0x000F22B4
		private void DoTouchOffset(Vector3 touchPos)
		{
			if (this.storeOffset.IsNone)
			{
				return;
			}
			Rect screenRect = this.guiElement.GetScreenRect();
			Vector3 value = default(Vector3);
			switch (this.relativeTo)
			{
			case TouchGUIEvent.OffsetOptions.TopLeft:
				value.x = touchPos.x - screenRect.x;
				value.y = touchPos.y - screenRect.y;
				break;
			case TouchGUIEvent.OffsetOptions.Center:
			{
				Vector3 b = new Vector3(screenRect.x + screenRect.width * 0.5f, screenRect.y + screenRect.height * 0.5f, 0f);
				value = touchPos - b;
				break;
			}
			case TouchGUIEvent.OffsetOptions.TouchStart:
				value = touchPos - this.touchStartPos;
				break;
			}
			if (this.normalizeOffset.Value)
			{
				value.x /= screenRect.width;
				value.y /= screenRect.height;
			}
			this.storeOffset.Value = value;
		}

		// Token: 0x04002882 RID: 10370
		[RequiredField]
		[Tooltip("The Game Object that owns the GUI Texture or GUI Text.")]
		[CheckForComponent(typeof(GUIElement))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002883 RID: 10371
		[Tooltip("Only detect touches that match this fingerID, or set to None.")]
		public FsmInt fingerId;

		// Token: 0x04002884 RID: 10372
		[Tooltip("Event to send on touch began.")]
		[ActionSection("Events")]
		public FsmEvent touchBegan;

		// Token: 0x04002885 RID: 10373
		[Tooltip("Event to send on touch moved.")]
		public FsmEvent touchMoved;

		// Token: 0x04002886 RID: 10374
		[Tooltip("Event to send on stationary touch.")]
		public FsmEvent touchStationary;

		// Token: 0x04002887 RID: 10375
		[Tooltip("Event to send on touch ended.")]
		public FsmEvent touchEnded;

		// Token: 0x04002888 RID: 10376
		[Tooltip("Event to send on touch cancel.")]
		public FsmEvent touchCanceled;

		// Token: 0x04002889 RID: 10377
		[Tooltip("Event to send if not touching (finger down but not over the GUI element)")]
		public FsmEvent notTouching;

		// Token: 0x0400288A RID: 10378
		[ActionSection("Store Results")]
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the fingerId of the touch.")]
		public FsmInt storeFingerId;

		// Token: 0x0400288B RID: 10379
		[Tooltip("Store the screen position where the GUI element was touched.")]
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeHitPoint;

		// Token: 0x0400288C RID: 10380
		[Tooltip("Normalize the hit point screen coordinates (0-1).")]
		public FsmBool normalizeHitPoint;

		// Token: 0x0400288D RID: 10381
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the offset position of the hit.")]
		public FsmVector3 storeOffset;

		// Token: 0x0400288E RID: 10382
		[Tooltip("How to measure the offset.")]
		public TouchGUIEvent.OffsetOptions relativeTo;

		// Token: 0x0400288F RID: 10383
		[Tooltip("Normalize the offset.")]
		public FsmBool normalizeOffset;

		// Token: 0x04002890 RID: 10384
		[ActionSection("")]
		[Tooltip("Repeate every frame.")]
		public bool everyFrame;

		// Token: 0x04002891 RID: 10385
		private Vector3 touchStartPos;

		// Token: 0x04002892 RID: 10386
		private GUIElement guiElement;

		// Token: 0x020008CE RID: 2254
		public enum OffsetOptions
		{
			// Token: 0x04002894 RID: 10388
			TopLeft,
			// Token: 0x04002895 RID: 10389
			Center,
			// Token: 0x04002896 RID: 10390
			TouchStart
		}
	}
}
