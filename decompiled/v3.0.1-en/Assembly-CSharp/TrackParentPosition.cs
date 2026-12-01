using System;
using UnityEngine;

// Token: 0x02000347 RID: 839
public class TrackParentPosition : MonoBehaviour
{
	// Token: 0x06001CE2 RID: 7394 RVA: 0x000C1BC4 File Offset: 0x000BFDC4
	private void Update()
	{
		if (base.transform == null || this.parent == null)
		{
			return;
		}
		if (this.offset == Vector3.zero)
		{
			base.transform.position = this.parent.position;
		}
		else
		{
			base.transform.position = this.parent.position + this.offset;
		}
	}

	// Token: 0x040016AE RID: 5806
	public Transform parent;

	// Token: 0x040016AF RID: 5807
	public Vector3 offset = Vector3.zero;
}
