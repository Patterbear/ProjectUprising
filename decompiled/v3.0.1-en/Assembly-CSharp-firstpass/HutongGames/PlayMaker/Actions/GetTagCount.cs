using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007DF RID: 2015
	[Tooltip("Gets the number of Game Objects in the scene with the specified Tag.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class GetTagCount : FsmStateAction
	{
		// Token: 0x0600360B RID: 13835 RVA: 0x000E6540 File Offset: 0x000E4740
		public override void Reset()
		{
			this.tag = "Untagged";
			this.storeResult = null;
		}

		// Token: 0x0600360C RID: 13836 RVA: 0x000E655C File Offset: 0x000E475C
		public override void OnEnter()
		{
			GameObject[] array = GameObject.FindGameObjectsWithTag(this.tag.Value);
			if (this.storeResult != null)
			{
				this.storeResult.Value = ((array == null) ? 0 : array.Length);
			}
			base.Finish();
		}

		// Token: 0x04002468 RID: 9320
		[UIHint(UIHint.Tag)]
		public FsmString tag;

		// Token: 0x04002469 RID: 9321
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmInt storeResult;
	}
}
