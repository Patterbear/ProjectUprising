using System;
using UnityEngine;

// Token: 0x0200007B RID: 123
[ExecuteInEditMode]
public class NavMeshRenderer : MonoBehaviour
{
	// Token: 0x0600051B RID: 1307 RVA: 0x0002C8E4 File Offset: 0x0002AAE4
	public string SomeFunction()
	{
		return this.lastLevel;
	}

	// Token: 0x0600051C RID: 1308 RVA: 0x0002C8EC File Offset: 0x0002AAEC
	private void Update()
	{
	}

	// Token: 0x040003BD RID: 957
	private string lastLevel = string.Empty;
}
