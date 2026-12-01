using System;
using UnityEngine;

// Token: 0x02000AEC RID: 2796
public class UIDragDropSurface : MonoBehaviour
{
	// Token: 0x0600558A RID: 21898 RVA: 0x001B8B00 File Offset: 0x001B6D00
	private void OnDrop(GameObject go)
	{
		go.transform.localPosition = new Vector3(0f, 0f, -1f);
	}
}
