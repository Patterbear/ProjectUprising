using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200073A RID: 1850
	[Tooltip("Destroys a Game Object.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class DestroyObject : FsmStateAction
	{
		// Token: 0x06003381 RID: 13185 RVA: 0x000DE0B8 File Offset: 0x000DC2B8
		public override void Reset()
		{
			this.gameObject = null;
			this.delay = 0f;
		}

		// Token: 0x06003382 RID: 13186 RVA: 0x000DE0D4 File Offset: 0x000DC2D4
		public override void OnEnter()
		{
			GameObject value = this.gameObject.Value;
			if (value != null)
			{
				if (this.delay.Value <= 0f)
				{
					UnityEngine.Object.Destroy(value);
				}
				else
				{
					UnityEngine.Object.Destroy(value, this.delay.Value);
				}
				if (this.detachChildren.Value)
				{
					value.transform.DetachChildren();
				}
			}
			base.Finish();
		}

		// Token: 0x06003383 RID: 13187 RVA: 0x000DE14C File Offset: 0x000DC34C
		public override void OnUpdate()
		{
		}

		// Token: 0x040021A5 RID: 8613
		[RequiredField]
		[Tooltip("The GameObject to destroy.")]
		public FsmGameObject gameObject;

		// Token: 0x040021A6 RID: 8614
		[Tooltip("Optional delay before destroying the Game Object.")]
		[HasFloatSlider(0f, 5f)]
		public FsmFloat delay;

		// Token: 0x040021A7 RID: 8615
		[Tooltip("Detach children before destroying the Game Object.")]
		public FsmBool detachChildren;
	}
}
