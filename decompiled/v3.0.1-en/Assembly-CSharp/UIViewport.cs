using System;
using UnityEngine;

// Token: 0x02000190 RID: 400
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("NGUI/UI/Viewport Camera")]
public class UIViewport : MonoBehaviour
{
	// Token: 0x06000F00 RID: 3840 RVA: 0x0007F0A0 File Offset: 0x0007D2A0
	private void Start()
	{
		this.mCam = base.GetComponent<Camera>();
		if (this.sourceCamera == null)
		{
			this.sourceCamera = Camera.main;
		}
	}

	// Token: 0x06000F01 RID: 3841 RVA: 0x0007F0D8 File Offset: 0x0007D2D8
	private void LateUpdate()
	{
		if (this.topLeft != null && this.bottomRight != null)
		{
			Vector3 vector = this.sourceCamera.WorldToScreenPoint(this.topLeft.position);
			Vector3 vector2 = this.sourceCamera.WorldToScreenPoint(this.bottomRight.position);
			Rect rect = new Rect(vector.x / (float)Screen.width, vector2.y / (float)Screen.height, (vector2.x - vector.x) / (float)Screen.width, (vector.y - vector2.y) / (float)Screen.height);
			float num = this.fullSize * rect.height;
			if (rect != this.mCam.rect)
			{
				this.mCam.rect = rect;
			}
			if (this.mCam.orthographicSize != num)
			{
				this.mCam.orthographicSize = num;
			}
		}
	}

	// Token: 0x04000BF0 RID: 3056
	public Camera sourceCamera;

	// Token: 0x04000BF1 RID: 3057
	public Transform topLeft;

	// Token: 0x04000BF2 RID: 3058
	public Transform bottomRight;

	// Token: 0x04000BF3 RID: 3059
	public float fullSize = 1f;

	// Token: 0x04000BF4 RID: 3060
	private Camera mCam;
}
