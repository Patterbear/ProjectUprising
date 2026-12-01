using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008AE RID: 2222
	[ActionCategory(ActionCategory.Transform)]
	[Tooltip("Sets Random Rotation for a Game Object. Uncheck an axis to keep its current value.")]
	public class SetRandomRotation : FsmStateAction
	{
		// Token: 0x06003975 RID: 14709 RVA: 0x000F194C File Offset: 0x000EFB4C
		public override void Reset()
		{
			this.gameObject = null;
			this.x = true;
			this.y = true;
			this.z = true;
		}

		// Token: 0x06003976 RID: 14710 RVA: 0x000F197C File Offset: 0x000EFB7C
		public override void OnEnter()
		{
			this.DoRandomRotation();
			base.Finish();
		}

		// Token: 0x06003977 RID: 14711 RVA: 0x000F198C File Offset: 0x000EFB8C
		private void DoRandomRotation()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			Vector3 localEulerAngles = ownerDefaultTarget.transform.localEulerAngles;
			float num = localEulerAngles.x;
			float num2 = localEulerAngles.y;
			float num3 = localEulerAngles.z;
			if (this.x.Value)
			{
				num = (float)UnityEngine.Random.Range(0, 360);
			}
			if (this.y.Value)
			{
				num2 = (float)UnityEngine.Random.Range(0, 360);
			}
			if (this.z.Value)
			{
				num3 = (float)UnityEngine.Random.Range(0, 360);
			}
			ownerDefaultTarget.transform.localEulerAngles = new Vector3(num, num2, num3);
		}

		// Token: 0x040027E4 RID: 10212
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040027E5 RID: 10213
		[RequiredField]
		public FsmBool x;

		// Token: 0x040027E6 RID: 10214
		[RequiredField]
		public FsmBool y;

		// Token: 0x040027E7 RID: 10215
		[RequiredField]
		public FsmBool z;
	}
}
