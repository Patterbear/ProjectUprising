using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007D0 RID: 2000
	[Tooltip("Gets a Random Game Object from the scene.\nOptionally filter by Tag.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class GetRandomObject : FsmStateAction
	{
		// Token: 0x060035C6 RID: 13766 RVA: 0x000E5ADC File Offset: 0x000E3CDC
		public override void Reset()
		{
			this.withTag = "Untagged";
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060035C7 RID: 13767 RVA: 0x000E5AFC File Offset: 0x000E3CFC
		public override void OnEnter()
		{
			this.DoGetRandomObject();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060035C8 RID: 13768 RVA: 0x000E5B18 File Offset: 0x000E3D18
		public override void OnUpdate()
		{
			this.DoGetRandomObject();
		}

		// Token: 0x060035C9 RID: 13769 RVA: 0x000E5B20 File Offset: 0x000E3D20
		private void DoGetRandomObject()
		{
			GameObject[] array;
			if (this.withTag.Value != "Untagged")
			{
				array = GameObject.FindGameObjectsWithTag(this.withTag.Value);
			}
			else
			{
				array = (GameObject[])UnityEngine.Object.FindObjectsOfType(typeof(GameObject));
			}
			if (array.Length > 0)
			{
				this.storeResult.Value = array[UnityEngine.Random.Range(0, array.Length)];
				return;
			}
			this.storeResult.Value = null;
		}

		// Token: 0x0400242E RID: 9262
		[UIHint(UIHint.Tag)]
		public FsmString withTag;

		// Token: 0x0400242F RID: 9263
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmGameObject storeResult;

		// Token: 0x04002430 RID: 9264
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
