using System;
using UnityEngine;

// Token: 0x0200033F RID: 831
public class ScalePlayerComponent : MonoBehaviour
{
	// Token: 0x06001CBC RID: 7356 RVA: 0x000C0E94 File Offset: 0x000BF094
	private void Start()
	{
		if (this.scale != 1f)
		{
			base.transform.localScale = new Vector3(this.scale, this.scale, this.scale);
		}
	}

	// Token: 0x06001CBD RID: 7357 RVA: 0x000C0ED4 File Offset: 0x000BF0D4
	private void Update()
	{
	}

	// Token: 0x04001686 RID: 5766
	public float scale = 1f;
}
