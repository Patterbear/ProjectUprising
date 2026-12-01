using System;
using UnityEngine;

// Token: 0x02000A5C RID: 2652
public class RotateCharacter : MonoBehaviour
{
	// Token: 0x0600512B RID: 20779 RVA: 0x001A1714 File Offset: 0x0019F914
	private void OnDragStart()
	{
		if (this.scene != null)
		{
			this.scene.SetPaused(true);
		}
	}

	// Token: 0x0600512C RID: 20780 RVA: 0x001A1734 File Offset: 0x0019F934
	private void OnDragEnd()
	{
		if (this.scene != null)
		{
			this.scene.SetPaused(false);
		}
	}

	// Token: 0x0600512D RID: 20781 RVA: 0x001A1754 File Offset: 0x0019F954
	private void OnDrag(Vector2 delta)
	{
		if (!base.enabled)
		{
			return;
		}
		if (this.scene != null)
		{
			this.scene.Rotate(-1f * delta.x * this.smoothSpeed * Time.deltaTime);
		}
	}

	// Token: 0x040055C7 RID: 21959
	public UIScene scene;

	// Token: 0x040055C8 RID: 21960
	public float smoothSpeed = 20f;
}
