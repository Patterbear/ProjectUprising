using System;
using System.Collections;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008FF RID: 2303
	[Tooltip("Similar to RotateTo but incredibly less expensive for usage inside the Update function or similar looping situations involving a 'live' set of changing values. Does not utilize an EaseType.")]
	[ActionCategory("iTween")]
	public class iTweenRotateUpdate : FsmStateAction
	{
		// Token: 0x06003ADD RID: 15069 RVA: 0x000F9D58 File Offset: 0x000F7F58
		public override void Reset()
		{
			this.transformRotation = new FsmGameObject
			{
				UseVariable = true
			};
			this.vectorRotation = new FsmVector3
			{
				UseVariable = true
			};
			this.time = 1f;
			this.space = Space.World;
		}

		// Token: 0x06003ADE RID: 15070 RVA: 0x000F9DA4 File Offset: 0x000F7FA4
		public override void OnEnter()
		{
			this.hash = new Hashtable();
			this.go = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (this.go == null)
			{
				base.Finish();
				return;
			}
			if (this.transformRotation.IsNone)
			{
				this.hash.Add("rotation", (!this.vectorRotation.IsNone) ? this.vectorRotation.Value : Vector3.zero);
			}
			else if (this.vectorRotation.IsNone)
			{
				this.hash.Add("rotation", this.transformRotation.Value.transform);
			}
			else if (this.space == Space.World)
			{
				this.hash.Add("rotation", this.transformRotation.Value.transform.eulerAngles + this.vectorRotation.Value);
			}
			else
			{
				this.hash.Add("rotation", this.transformRotation.Value.transform.localEulerAngles + this.vectorRotation.Value);
			}
			this.hash.Add("time", (!this.time.IsNone) ? this.time.Value : 1f);
			this.hash.Add("islocal", this.space == Space.Self);
			this.DoiTween();
		}

		// Token: 0x06003ADF RID: 15071 RVA: 0x000F9F54 File Offset: 0x000F8154
		public override void OnExit()
		{
		}

		// Token: 0x06003AE0 RID: 15072 RVA: 0x000F9F58 File Offset: 0x000F8158
		public override void OnUpdate()
		{
			this.hash.Remove("rotation");
			if (this.transformRotation.IsNone)
			{
				this.hash.Add("rotation", (!this.vectorRotation.IsNone) ? this.vectorRotation.Value : Vector3.zero);
			}
			else if (this.vectorRotation.IsNone)
			{
				this.hash.Add("rotation", this.transformRotation.Value.transform);
			}
			else if (this.space == Space.World)
			{
				this.hash.Add("rotation", this.transformRotation.Value.transform.eulerAngles + this.vectorRotation.Value);
			}
			else
			{
				this.hash.Add("rotation", this.transformRotation.Value.transform.localEulerAngles + this.vectorRotation.Value);
			}
			this.DoiTween();
		}

		// Token: 0x06003AE1 RID: 15073 RVA: 0x000FA084 File Offset: 0x000F8284
		private void DoiTween()
		{
			iTween.RotateUpdate(this.go, this.hash);
		}

		// Token: 0x040029D5 RID: 10709
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040029D6 RID: 10710
		[Tooltip("Rotate to a transform rotation.")]
		public FsmGameObject transformRotation;

		// Token: 0x040029D7 RID: 10711
		[Tooltip("A rotation the GameObject will animate from.")]
		public FsmVector3 vectorRotation;

		// Token: 0x040029D8 RID: 10712
		[Tooltip("The time in seconds the animation will take to complete. If transformRotation is set, this is used as an offset.")]
		public FsmFloat time;

		// Token: 0x040029D9 RID: 10713
		[Tooltip("Whether to animate in local or world space.")]
		public Space space;

		// Token: 0x040029DA RID: 10714
		private Hashtable hash;

		// Token: 0x040029DB RID: 10715
		private GameObject go;
	}
}
