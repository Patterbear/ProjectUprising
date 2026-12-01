using System;
using UnityEngine;

// Token: 0x02000181 RID: 385
[RequireComponent(typeof(Camera))]
[AddComponentMenu("NGUI/UI/Orthographic Camera")]
[ExecuteInEditMode]
public class UIOrthoCamera : MonoBehaviour
{
	// Token: 0x06000E46 RID: 3654 RVA: 0x00079640 File Offset: 0x00077840
	private void Start()
	{
		this.mCam = base.GetComponent<Camera>();
		this.mTrans = base.transform;
		this.mCam.orthographic = true;
	}

	// Token: 0x06000E47 RID: 3655 RVA: 0x00079674 File Offset: 0x00077874
	private void Update()
	{
		float num = this.mCam.rect.yMin * (float)Screen.height;
		float num2 = this.mCam.rect.yMax * (float)Screen.height;
		float num3 = (num2 - num) * 0.5f * this.mTrans.lossyScale.y;
		if (!Mathf.Approximately(this.mCam.orthographicSize, num3))
		{
			this.mCam.orthographicSize = num3;
		}
	}

	// Token: 0x04000B5E RID: 2910
	private Camera mCam;

	// Token: 0x04000B5F RID: 2911
	private Transform mTrans;
}
