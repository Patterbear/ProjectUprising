using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008B2 RID: 2226
	[Tooltip("Sets the Scale of a Game Object. To leave any axis unchanged, set variable to 'None'.")]
	[ActionCategory(ActionCategory.Transform)]
	public class SetScale : FsmStateAction
	{
		// Token: 0x06003988 RID: 14728 RVA: 0x000F1E30 File Offset: 0x000F0030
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
			this.everyFrame = false;
			this.lateUpdate = false;
		}

		// Token: 0x06003989 RID: 14729 RVA: 0x000F1E98 File Offset: 0x000F0098
		public override void OnEnter()
		{
			this.DoSetScale();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600398A RID: 14730 RVA: 0x000F1EB4 File Offset: 0x000F00B4
		public override void OnUpdate()
		{
			if (!this.lateUpdate)
			{
				this.DoSetScale();
			}
		}

		// Token: 0x0600398B RID: 14731 RVA: 0x000F1EC8 File Offset: 0x000F00C8
		public override void OnLateUpdate()
		{
			if (this.lateUpdate)
			{
				this.DoSetScale();
			}
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600398C RID: 14732 RVA: 0x000F1EF8 File Offset: 0x000F00F8
		private void DoSetScale()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			Vector3 localScale = (!this.vector.IsNone) ? this.vector.Value : ownerDefaultTarget.transform.localScale;
			if (!this.x.IsNone)
			{
				localScale.x = this.x.Value;
			}
			if (!this.y.IsNone)
			{
				localScale.y = this.y.Value;
			}
			if (!this.z.IsNone)
			{
				localScale.z = this.z.Value;
			}
			ownerDefaultTarget.transform.localScale = localScale;
		}

		// Token: 0x040027FA RID: 10234
		[Tooltip("The GameObject to scale.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040027FB RID: 10235
		[UIHint(UIHint.Variable)]
		[Tooltip("Use stored Vector3 value, and/or set each axis below.")]
		public FsmVector3 vector;

		// Token: 0x040027FC RID: 10236
		public FsmFloat x;

		// Token: 0x040027FD RID: 10237
		public FsmFloat y;

		// Token: 0x040027FE RID: 10238
		public FsmFloat z;

		// Token: 0x040027FF RID: 10239
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x04002800 RID: 10240
		[Tooltip("Perform in LateUpdate. This is useful if you want to override the position of objects that are animated or otherwise positioned in Update.")]
		public bool lateUpdate;
	}
}
