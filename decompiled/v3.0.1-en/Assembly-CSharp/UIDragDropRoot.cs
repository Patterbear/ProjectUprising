using System;
using UnityEngine;

// Token: 0x02000102 RID: 258
[AddComponentMenu("NGUI/Interaction/Drag and Drop Root")]
public class UIDragDropRoot : MonoBehaviour
{
	// Token: 0x06000911 RID: 2321 RVA: 0x0005291C File Offset: 0x00050B1C
	private void OnEnable()
	{
		UIDragDropRoot.root = base.transform;
	}

	// Token: 0x06000912 RID: 2322 RVA: 0x0005292C File Offset: 0x00050B2C
	private void OnDisable()
	{
		if (UIDragDropRoot.root == base.transform)
		{
			UIDragDropRoot.root = null;
		}
	}

	// Token: 0x0400070E RID: 1806
	public static Transform root;
}
