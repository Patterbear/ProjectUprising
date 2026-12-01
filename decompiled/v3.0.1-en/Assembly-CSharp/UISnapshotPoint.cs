using System;
using UnityEngine;

// Token: 0x02000153 RID: 339
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Internal/Snapshot Point")]
public class UISnapshotPoint : MonoBehaviour
{
	// Token: 0x06000C27 RID: 3111 RVA: 0x0006B8A4 File Offset: 0x00069AA4
	private void Start()
	{
		if (base.tag != "EditorOnly")
		{
			base.tag = "EditorOnly";
		}
	}

	// Token: 0x040009AC RID: 2476
	public bool isOrthographic = true;

	// Token: 0x040009AD RID: 2477
	public float nearClip = -100f;

	// Token: 0x040009AE RID: 2478
	public float farClip = 100f;

	// Token: 0x040009AF RID: 2479
	[Range(10f, 80f)]
	public int fieldOfView = 35;

	// Token: 0x040009B0 RID: 2480
	public float orthoSize = 30f;
}
