using System;
using UnityEngine;

// Token: 0x02000B06 RID: 2822
public class AutoClosingContainer : MonoBehaviour
{
	// Token: 0x06005683 RID: 22147 RVA: 0x001BDF30 File Offset: 0x001BC130
	private void Update()
	{
		if (base.transform.childCount == 0)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}
}
