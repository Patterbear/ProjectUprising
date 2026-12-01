using System;
using UnityEngine;

// Token: 0x02000B07 RID: 2823
public class AutoSizeCollider : MonoBehaviour
{
	// Token: 0x06005685 RID: 22149 RVA: 0x001BDF58 File Offset: 0x001BC158
	[ContextMenu("Resize")]
	public void Resize()
	{
		Bounds bounds = this.widget.CalculateBounds(base.transform);
		this.colliderToAutoSize.size = bounds.size;
		this.colliderToAutoSize.center = bounds.center;
	}

	// Token: 0x06005686 RID: 22150 RVA: 0x001BDF9C File Offset: 0x001BC19C
	private void Start()
	{
		this.Resize();
	}

	// Token: 0x04005B3C RID: 23356
	public BoxCollider colliderToAutoSize;

	// Token: 0x04005B3D RID: 23357
	public UIWidget widget;
}
