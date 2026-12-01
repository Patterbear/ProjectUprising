using System;
using System.Collections;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000904 RID: 2308
	[ActionCategory("iTween")]
	[Tooltip("CSimilar to ScaleTo but incredibly less expensive for usage inside the Update function or similar looping situations involving a 'live' set of changing values. Does not utilize an EaseType.")]
	public class iTweenScaleUpdate : FsmStateAction
	{
		// Token: 0x06003AF7 RID: 15095 RVA: 0x000FACA8 File Offset: 0x000F8EA8
		public override void Reset()
		{
			this.transformScale = new FsmGameObject
			{
				UseVariable = true
			};
			this.vectorScale = new FsmVector3
			{
				UseVariable = true
			};
			this.time = 1f;
		}

		// Token: 0x06003AF8 RID: 15096 RVA: 0x000FACF0 File Offset: 0x000F8EF0
		public override void OnEnter()
		{
			this.hash = new Hashtable();
			this.go = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (this.go == null)
			{
				base.Finish();
				return;
			}
			if (this.transformScale.IsNone)
			{
				this.hash.Add("scale", (!this.vectorScale.IsNone) ? this.vectorScale.Value : Vector3.zero);
			}
			else if (this.vectorScale.IsNone)
			{
				this.hash.Add("scale", this.transformScale.Value.transform);
			}
			else
			{
				this.hash.Add("scale", this.transformScale.Value.transform.localScale + this.vectorScale.Value);
			}
			this.hash.Add("time", (!this.time.IsNone) ? this.time.Value : 1f);
			this.DoiTween();
		}

		// Token: 0x06003AF9 RID: 15097 RVA: 0x000FAE38 File Offset: 0x000F9038
		public override void OnExit()
		{
		}

		// Token: 0x06003AFA RID: 15098 RVA: 0x000FAE3C File Offset: 0x000F903C
		public override void OnUpdate()
		{
			this.hash.Remove("scale");
			if (this.transformScale.IsNone)
			{
				this.hash.Add("scale", (!this.vectorScale.IsNone) ? this.vectorScale.Value : Vector3.zero);
			}
			else if (this.vectorScale.IsNone)
			{
				this.hash.Add("scale", this.transformScale.Value.transform);
			}
			else
			{
				this.hash.Add("scale", this.transformScale.Value.transform.localScale + this.vectorScale.Value);
			}
			this.DoiTween();
		}

		// Token: 0x06003AFB RID: 15099 RVA: 0x000FAF20 File Offset: 0x000F9120
		private void DoiTween()
		{
			iTween.ScaleUpdate(this.go, this.hash);
		}

		// Token: 0x040029FE RID: 10750
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040029FF RID: 10751
		[Tooltip("Scale To a transform scale.")]
		public FsmGameObject transformScale;

		// Token: 0x04002A00 RID: 10752
		[Tooltip("A scale vector the GameObject will animate To.")]
		public FsmVector3 vectorScale;

		// Token: 0x04002A01 RID: 10753
		[Tooltip("The time in seconds the animation will take to complete. If transformScale is set, this is used as an offset.")]
		public FsmFloat time;

		// Token: 0x04002A02 RID: 10754
		private Hashtable hash;

		// Token: 0x04002A03 RID: 10755
		private GameObject go;
	}
}
