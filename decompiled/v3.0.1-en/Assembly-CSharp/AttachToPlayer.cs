using System;
using UnityEngine;

// Token: 0x02000704 RID: 1796
public class AttachToPlayer : MonoBehaviour
{
	// Token: 0x06003534 RID: 13620 RVA: 0x0012AB14 File Offset: 0x00128D14
	private void Update()
	{
		if (this.t < 0.01f)
		{
			GameObject gameObject = GameObject.Find("Player0");
			if (gameObject != null)
			{
				base.transform.parent = gameObject.transform;
				base.transform.localPosition = Vector3.zero;
				base.transform.localRotation = Quaternion.identity;
				UnityEngine.Object.Destroy(this);
			}
		}
		this.t += Time.deltaTime;
		if (this.t > 0.4f)
		{
			this.t = 0f;
		}
	}

	// Token: 0x04003D44 RID: 15684
	private float t;
}
