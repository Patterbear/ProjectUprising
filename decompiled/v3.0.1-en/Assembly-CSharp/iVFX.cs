using System;
using UnityEngine;

// Token: 0x020000F0 RID: 240
public class iVFX : MonoBehaviour
{
	// Token: 0x060008AA RID: 2218 RVA: 0x000504E4 File Offset: 0x0004E6E4
	private void Start()
	{
	}

	// Token: 0x060008AB RID: 2219 RVA: 0x000504E8 File Offset: 0x0004E6E8
	private void Update()
	{
		if (Input.GetKeyDown("w"))
		{
			UnityEngine.Object.Instantiate<GameObject>(this.spawnEffect);
		}
	}

	// Token: 0x040006AC RID: 1708
	public GameObject spawnEffect;
}
