using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008E6 RID: 2278
	[Tooltip("Rotates a Vector3 direction from Current towards Target.")]
	[ActionCategory(ActionCategory.Vector3)]
	public class Vector3RotateTowards : FsmStateAction
	{
		// Token: 0x06003A69 RID: 14953 RVA: 0x000F58AC File Offset: 0x000F3AAC
		public override void Reset()
		{
			this.currentDirection = new FsmVector3
			{
				UseVariable = true
			};
			this.targetDirection = new FsmVector3
			{
				UseVariable = true
			};
			this.rotateSpeed = 360f;
			this.maxMagnitude = 1f;
		}

		// Token: 0x06003A6A RID: 14954 RVA: 0x000F5904 File Offset: 0x000F3B04
		public override void OnUpdate()
		{
			this.currentDirection.Value = Vector3.RotateTowards(this.currentDirection.Value, this.targetDirection.Value, this.rotateSpeed.Value * 0.017453292f * Time.deltaTime, this.maxMagnitude.Value);
		}

		// Token: 0x04002903 RID: 10499
		[RequiredField]
		public FsmVector3 currentDirection;

		// Token: 0x04002904 RID: 10500
		[RequiredField]
		public FsmVector3 targetDirection;

		// Token: 0x04002905 RID: 10501
		[Tooltip("Rotation speed in degrees per second")]
		[RequiredField]
		public FsmFloat rotateSpeed;

		// Token: 0x04002906 RID: 10502
		[Tooltip("Max Magnitude per second")]
		[RequiredField]
		public FsmFloat maxMagnitude;
	}
}
