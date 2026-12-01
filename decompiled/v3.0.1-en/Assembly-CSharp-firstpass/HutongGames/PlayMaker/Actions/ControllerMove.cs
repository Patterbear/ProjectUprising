using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200071D RID: 1821
	[ActionCategory(ActionCategory.Character)]
	[Tooltip("Moves a Game Object with a Character Controller. See also Controller Simple Move. NOTE: It is recommended that you make only one call to Move or SimpleMove per frame.")]
	public class ControllerMove : FsmStateAction
	{
		// Token: 0x06003313 RID: 13075 RVA: 0x000DCCA4 File Offset: 0x000DAEA4
		public override void Reset()
		{
			this.gameObject = null;
			this.moveVector = new FsmVector3
			{
				UseVariable = true
			};
			this.space = Space.World;
			this.perSecond = true;
		}

		// Token: 0x06003314 RID: 13076 RVA: 0x000DCCE0 File Offset: 0x000DAEE0
		public override void OnUpdate()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (ownerDefaultTarget != this.previousGo)
			{
				this.controller = ownerDefaultTarget.GetComponent<CharacterController>();
				this.previousGo = ownerDefaultTarget;
			}
			if (this.controller != null)
			{
				Vector3 vector = (this.space != Space.World) ? ownerDefaultTarget.transform.TransformDirection(this.moveVector.Value) : this.moveVector.Value;
				if (this.perSecond.Value)
				{
					this.controller.Move(vector * Time.deltaTime);
				}
				else
				{
					this.controller.Move(vector);
				}
			}
		}

		// Token: 0x04002135 RID: 8501
		[CheckForComponent(typeof(CharacterController))]
		[Tooltip("The GameObject to move.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002136 RID: 8502
		[RequiredField]
		[Tooltip("The movement vector.")]
		public FsmVector3 moveVector;

		// Token: 0x04002137 RID: 8503
		[Tooltip("Move in local or word space.")]
		public Space space;

		// Token: 0x04002138 RID: 8504
		[Tooltip("Movement vector is defined in units per second. Makes movement frame rate independent.")]
		public FsmBool perSecond;

		// Token: 0x04002139 RID: 8505
		private GameObject previousGo;

		// Token: 0x0400213A RID: 8506
		private CharacterController controller;
	}
}
