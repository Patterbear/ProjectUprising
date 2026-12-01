using System;
using UnityEngine;

// Token: 0x02000B05 RID: 2821
public class UnitHUD : MonoBehaviour
{
	// Token: 0x06005680 RID: 22144 RVA: 0x001BDD48 File Offset: 0x001BBF48
	private void Start()
	{
		if (this.target == null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		this.mTrans = base.transform;
		this.mGameCam = Camera.main;
		this.mUICam = UICamera.mainCamera;
	}

	// Token: 0x06005681 RID: 22145 RVA: 0x001BDD94 File Offset: 0x001BBF94
	private void LateUpdate()
	{
		if (this.target == null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (this.mGameCam == null)
		{
			this.mGameCam = Camera.main;
			if (this.mGameCam == null)
			{
				return;
			}
		}
		this.mPos = this.mGameCam.WorldToViewportPoint(this.target.position) + this.offset;
		bool flag = this.mPos.z > 0f && this.mPos.x > 0f && this.mPos.x < 1f && this.mPos.y > 0f && this.mPos.y < 1f;
		if (this.mVisible != flag)
		{
			this.mVisible = flag;
			UIWidget[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIWidget>(true);
			foreach (UIWidget uiwidget in componentsInChildren)
			{
				uiwidget.enabled = this.mVisible;
			}
		}
		if (this.mVisible)
		{
			if (null == this.mUICam)
			{
				this.mUICam = UICamera.mainCamera;
			}
			this.mPos = this.mUICam.ViewportToWorldPoint(this.mPos);
			this.mPos.z = 0f;
			this.mTrans.position = this.mPos;
		}
	}

	// Token: 0x04005B35 RID: 23349
	public Transform target;

	// Token: 0x04005B36 RID: 23350
	public Vector3 offset;

	// Token: 0x04005B37 RID: 23351
	private Transform mTrans;

	// Token: 0x04005B38 RID: 23352
	private Camera mGameCam;

	// Token: 0x04005B39 RID: 23353
	private Camera mUICam;

	// Token: 0x04005B3A RID: 23354
	private Vector3 mPos;

	// Token: 0x04005B3B RID: 23355
	private bool mVisible = true;
}
