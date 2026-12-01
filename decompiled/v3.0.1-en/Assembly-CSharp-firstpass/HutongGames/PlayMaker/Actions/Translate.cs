using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008D5 RID: 2261
	[ActionCategory(ActionCategory.Transform)]
	[Tooltip("Translates a Game Object. Use a Vector3 variable and/or XYZ components. To leave any axis unchanged, set variable to 'None'.")]
	public class Translate : FsmStateAction
	{
		// Token: 0x06003A1D RID: 14877 RVA: 0x000F476C File Offset: 0x000F296C
		public override void Reset()
		{
			this.gameObject = null;
			this.vector = null;
			this.x = new FsmFloat
			{
				UseVariable = true
			};
			this.y = new FsmFloat
			{
				UseVariable = true
			};
			this.z = new FsmFloat
			{
				UseVariable = true
			};
			this.space = Space.Self;
			this.perSecond = true;
			this.everyFrame = true;
			this.lateUpdate = false;
			this.fixedUpdate = false;
		}

		// Token: 0x06003A1E RID: 14878 RVA: 0x000F47E8 File Offset: 0x000F29E8
		public override void Awake()
		{
			base.Fsm.HandleFixedUpdate = true;
		}

		// Token: 0x06003A1F RID: 14879 RVA: 0x000F47F8 File Offset: 0x000F29F8
		public override void OnEnter()
		{
			if (!this.everyFrame && !this.lateUpdate && !this.fixedUpdate)
			{
				this.DoTranslate();
				base.Finish();
			}
		}

		// Token: 0x06003A20 RID: 14880 RVA: 0x000F4828 File Offset: 0x000F2A28
		public override void OnUpdate()
		{
			if (!this.lateUpdate && !this.fixedUpdate)
			{
				this.DoTranslate();
			}
		}

		// Token: 0x06003A21 RID: 14881 RVA: 0x000F4848 File Offset: 0x000F2A48
		public override void OnLateUpdate()
		{
			if (this.lateUpdate)
			{
				this.DoTranslate();
			}
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A22 RID: 14882 RVA: 0x000F4878 File Offset: 0x000F2A78
		public override void OnFixedUpdate()
		{
			if (this.fixedUpdate)
			{
				this.DoTranslate();
			}
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A23 RID: 14883 RVA: 0x000F48A8 File Offset: 0x000F2AA8
		private void DoTranslate()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			Vector3 vector = (!this.vector.IsNone) ? this.vector.Value : new Vector3(this.x.Value, this.y.Value, this.z.Value);
			if (!this.x.IsNone)
			{
				vector.x = this.x.Value;
			}
			if (!this.y.IsNone)
			{
				vector.y = this.y.Value;
			}
			if (!this.z.IsNone)
			{
				vector.z = this.z.Value;
			}
			if (!this.perSecond)
			{
				ownerDefaultTarget.transform.Translate(vector, this.space);
			}
			else
			{
				ownerDefaultTarget.transform.Translate(vector * Time.deltaTime, this.space);
			}
		}

		// Token: 0x040028B5 RID: 10421
		[RequiredField]
		[Tooltip("The game object to translate.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040028B6 RID: 10422
		[UIHint(UIHint.Variable)]
		[Tooltip("A translation vector. NOTE: You can override individual axis below.")]
		public FsmVector3 vector;

		// Token: 0x040028B7 RID: 10423
		[Tooltip("Translation along x axis.")]
		public FsmFloat x;

		// Token: 0x040028B8 RID: 10424
		[Tooltip("Translation along y axis.")]
		public FsmFloat y;

		// Token: 0x040028B9 RID: 10425
		[Tooltip("Translation along z axis.")]
		public FsmFloat z;

		// Token: 0x040028BA RID: 10426
		[Tooltip("Translate in local or world space.")]
		public Space space;

		// Token: 0x040028BB RID: 10427
		[Tooltip("Translate over one second")]
		public bool perSecond;

		// Token: 0x040028BC RID: 10428
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x040028BD RID: 10429
		[Tooltip("Perform the translate in LateUpdate. This is useful if you want to override the position of objects that are animated or otherwise positioned in Update.")]
		public bool lateUpdate;

		// Token: 0x040028BE RID: 10430
		[Tooltip("Perform the translate in FixedUpdate. This is useful when working with rigid bodies and physics.")]
		public bool fixedUpdate;
	}
}
