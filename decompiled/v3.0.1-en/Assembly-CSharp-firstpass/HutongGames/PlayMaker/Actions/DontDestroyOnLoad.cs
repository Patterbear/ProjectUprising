using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000740 RID: 1856
	[Tooltip("Makes the Game Object not be destroyed automatically when loading a new scene.")]
	[ActionCategory(ActionCategory.Level)]
	public class DontDestroyOnLoad : FsmStateAction
	{
		// Token: 0x06003397 RID: 13207 RVA: 0x000DE300 File Offset: 0x000DC500
		public override void Reset()
		{
			this.gameObject = null;
		}

		// Token: 0x06003398 RID: 13208 RVA: 0x000DE30C File Offset: 0x000DC50C
		public override void OnEnter()
		{
			UnityEngine.Object.DontDestroyOnLoad(base.Owner.transform.root.gameObject);
			base.Finish();
		}

		// Token: 0x040021AF RID: 8623
		[Tooltip("GameObject to mark as DontDestroyOnLoad.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;
	}
}
