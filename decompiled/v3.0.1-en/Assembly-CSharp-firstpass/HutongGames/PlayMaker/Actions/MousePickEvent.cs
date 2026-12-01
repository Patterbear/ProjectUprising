using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000803 RID: 2051
	[ActionCategory(ActionCategory.Input)]
	[Tooltip("Sends Events based on mouse interactions with a Game Object: MouseOver, MouseDown, MouseUp, MouseOff. Use Ray Distance to set how close the camera must be to pick the object.")]
	public class MousePickEvent : FsmStateAction
	{
		// Token: 0x060036A6 RID: 13990 RVA: 0x000E8628 File Offset: 0x000E6828
		public override void Reset()
		{
			this.GameObject = null;
			this.rayDistance = 100f;
			this.mouseOver = null;
			this.mouseDown = null;
			this.mouseUp = null;
			this.mouseOff = null;
			this.layerMask = new FsmInt[0];
			this.invertMask = false;
			this.everyFrame = true;
		}

		// Token: 0x060036A7 RID: 13991 RVA: 0x000E8688 File Offset: 0x000E6888
		public override void OnEnter()
		{
			this.DoMousePickEvent();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060036A8 RID: 13992 RVA: 0x000E86A4 File Offset: 0x000E68A4
		public override void OnUpdate()
		{
			this.DoMousePickEvent();
		}

		// Token: 0x060036A9 RID: 13993 RVA: 0x000E86AC File Offset: 0x000E68AC
		private void DoMousePickEvent()
		{
			bool flag = this.DoRaycast();
			base.Fsm.RaycastHitInfo = ActionHelpers.mousePickInfo;
			if (flag)
			{
				if (this.mouseDown != null && Input.GetMouseButtonDown(0))
				{
					base.Fsm.Event(this.mouseDown);
				}
				if (this.mouseOver != null)
				{
					base.Fsm.Event(this.mouseOver);
				}
				if (this.mouseUp != null && Input.GetMouseButtonUp(0))
				{
					base.Fsm.Event(this.mouseUp);
				}
			}
			else if (this.mouseOff != null)
			{
				base.Fsm.Event(this.mouseOff);
			}
		}

		// Token: 0x060036AA RID: 13994 RVA: 0x000E8764 File Offset: 0x000E6964
		private bool DoRaycast()
		{
			GameObject gameObject = (this.GameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.GameObject.GameObject.Value : base.Owner;
			return ActionHelpers.IsMouseOver(gameObject, this.rayDistance.Value, ActionHelpers.LayerArrayToLayerMask(this.layerMask, this.invertMask.Value));
		}

		// Token: 0x060036AB RID: 13995 RVA: 0x000E87C4 File Offset: 0x000E69C4
		public override string ErrorCheck()
		{
			string str = string.Empty;
			str += ActionHelpers.CheckRayDistance(this.rayDistance.Value);
			return str + ActionHelpers.CheckPhysicsSetup(this.GameObject);
		}

		// Token: 0x04002520 RID: 9504
		[CheckForComponent(typeof(Collider))]
		public FsmOwnerDefault GameObject;

		// Token: 0x04002521 RID: 9505
		[Tooltip("Length of the ray to cast from the camera.")]
		public FsmFloat rayDistance = 100f;

		// Token: 0x04002522 RID: 9506
		[Tooltip("Event to send when the mouse is over the GameObject.")]
		public FsmEvent mouseOver;

		// Token: 0x04002523 RID: 9507
		[Tooltip("Event to send when the mouse is pressed while over the GameObject.")]
		public FsmEvent mouseDown;

		// Token: 0x04002524 RID: 9508
		[Tooltip("Event to send when the mouse is released while over the GameObject.")]
		public FsmEvent mouseUp;

		// Token: 0x04002525 RID: 9509
		[Tooltip("Event to send when the mouse moves off the GameObject.")]
		public FsmEvent mouseOff;

		// Token: 0x04002526 RID: 9510
		[Tooltip("Pick only from these layers.")]
		[UIHint(UIHint.Layer)]
		public FsmInt[] layerMask;

		// Token: 0x04002527 RID: 9511
		[Tooltip("Invert the mask, so you pick from all layers except those defined above.")]
		public FsmBool invertMask;

		// Token: 0x04002528 RID: 9512
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
