using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000768 RID: 1896
	[ActionCategory(ActionCategory.GUIElement)]
	[Tooltip("Performs a Hit Test on a Game Object with a GUITexture or GUIText component.")]
	public class GUIElementHitTest : FsmStateAction
	{
		// Token: 0x06003437 RID: 13367 RVA: 0x000E0454 File Offset: 0x000DE654
		public override void Reset()
		{
			this.gameObject = null;
			this.camera = null;
			this.screenPoint = new FsmVector3
			{
				UseVariable = true
			};
			this.screenX = new FsmFloat
			{
				UseVariable = true
			};
			this.screenY = new FsmFloat
			{
				UseVariable = true
			};
			this.normalized = true;
			this.hitEvent = null;
			this.everyFrame = true;
		}

		// Token: 0x06003438 RID: 13368 RVA: 0x000E04CC File Offset: 0x000DE6CC
		public override void OnEnter()
		{
			this.DoHitTest();
			if (!this.everyFrame.Value)
			{
				base.Finish();
			}
		}

		// Token: 0x06003439 RID: 13369 RVA: 0x000E04EC File Offset: 0x000DE6EC
		public override void OnUpdate()
		{
			this.DoHitTest();
		}

		// Token: 0x0600343A RID: 13370 RVA: 0x000E04F4 File Offset: 0x000DE6F4
		private void DoHitTest()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (ownerDefaultTarget != this.gameObjectCached)
			{
				this.guiElement = (ownerDefaultTarget.GetComponent<GUITexture>() ?? ownerDefaultTarget.GetComponent<GUIText>());
				this.gameObjectCached = ownerDefaultTarget;
			}
			if (this.guiElement == null)
			{
				base.Finish();
				return;
			}
			Vector3 screenPosition = (!this.screenPoint.IsNone) ? this.screenPoint.Value : new Vector3(0f, 0f);
			if (!this.screenX.IsNone)
			{
				screenPosition.x = this.screenX.Value;
			}
			if (!this.screenY.IsNone)
			{
				screenPosition.y = this.screenY.Value;
			}
			if (this.normalized.Value)
			{
				screenPosition.x *= (float)Screen.width;
				screenPosition.y *= (float)Screen.height;
			}
			if (this.guiElement.HitTest(screenPosition, this.camera))
			{
				this.storeResult.Value = true;
				base.Fsm.Event(this.hitEvent);
			}
			else
			{
				this.storeResult.Value = false;
			}
		}

		// Token: 0x04002260 RID: 8800
		[RequiredField]
		[Tooltip("The GameObject that has a GUITexture or GUIText component.")]
		[CheckForComponent(typeof(GUIElement))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002261 RID: 8801
		[Tooltip("Specify camera or use MainCamera as default.")]
		public Camera camera;

		// Token: 0x04002262 RID: 8802
		[Tooltip("A vector position on screen. Usually stored by actions like GetTouchInfo, or World To Screen Point.")]
		public FsmVector3 screenPoint;

		// Token: 0x04002263 RID: 8803
		[Tooltip("Specify screen X coordinate.")]
		public FsmFloat screenX;

		// Token: 0x04002264 RID: 8804
		[Tooltip("Specify screen Y coordinate.")]
		public FsmFloat screenY;

		// Token: 0x04002265 RID: 8805
		[Tooltip("Whether the specified screen coordinates are normalized (0-1).")]
		public FsmBool normalized;

		// Token: 0x04002266 RID: 8806
		[Tooltip("Event to send if the Hit Test is true.")]
		public FsmEvent hitEvent;

		// Token: 0x04002267 RID: 8807
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result of the Hit Test in a bool variable (true/false).")]
		public FsmBool storeResult;

		// Token: 0x04002268 RID: 8808
		[Tooltip("Repeat every frame. Useful if you want to wait for the hit test to return true.")]
		public FsmBool everyFrame;

		// Token: 0x04002269 RID: 8809
		private GUIElement guiElement;

		// Token: 0x0400226A RID: 8810
		private GameObject gameObjectCached;
	}
}
