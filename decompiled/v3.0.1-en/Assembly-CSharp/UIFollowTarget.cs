using System;
using UnityEngine;

// Token: 0x020000D7 RID: 215
[AddComponentMenu("NGUI/Examples/Follow Target")]
public class UIFollowTarget : MonoBehaviour
{
	// Token: 0x060007A9 RID: 1961 RVA: 0x000468B4 File Offset: 0x00044AB4
	private void Awake()
	{
		this.mTrans = base.transform;
	}

	// Token: 0x060007AA RID: 1962 RVA: 0x000468C4 File Offset: 0x00044AC4
	private void Start()
	{
		if (this.target != null)
		{
			this.mGameCamera = NGUITools.FindCameraForLayer(this.target.gameObject.layer);
			this.mUICamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
			this.SetVisible(false);
			if (this.useHacks)
			{
				this.mTrans.Rotate(0f, 0f, (float)UnityEngine.Random.Range(-15, 15));
			}
		}
	}

	// Token: 0x060007AB RID: 1963 RVA: 0x0004694C File Offset: 0x00044B4C
	private void SetVisible(bool val)
	{
		this.mIsVisible = val;
		int i = 0;
		int childCount = this.mTrans.childCount;
		while (i < childCount)
		{
			NGUITools.SetActive(this.mTrans.GetChild(i).gameObject, val);
			i++;
		}
	}

	// Token: 0x060007AC RID: 1964 RVA: 0x00046998 File Offset: 0x00044B98
	private void FixedUpdate()
	{
		this._yOffset += 0.005f;
	}

	// Token: 0x060007AD RID: 1965 RVA: 0x000469AC File Offset: 0x00044BAC
	private void Update()
	{
		if (this.target == null)
		{
			return;
		}
		Vector3 vector = this.mGameCamera.WorldToViewportPoint(this.target.position);
		if (this.useHacks)
		{
			vector += new Vector3(0f, this._yOffset, 0f);
		}
		bool flag = !this.disableIfInvisible || (vector.x > 0f && vector.y > 0f && vector.x < 1f && vector.y > 0f && vector.y < 1f);
		if (this.mIsVisible != flag)
		{
			this.SetVisible(flag);
		}
		if (flag)
		{
			base.transform.position = this.mUICamera.ViewportToWorldPoint(vector);
			vector = this.mTrans.localPosition;
			vector.x = (float)Mathf.FloorToInt(vector.x);
			vector.y = (float)Mathf.FloorToInt(vector.y + (float)((!this.useHacks) ? 0 : 60));
			vector.z = 0f;
			this.mTrans.localPosition = vector;
		}
	}

	// Token: 0x040005E7 RID: 1511
	public Transform target;

	// Token: 0x040005E8 RID: 1512
	public bool disableIfInvisible = true;

	// Token: 0x040005E9 RID: 1513
	private Transform mTrans;

	// Token: 0x040005EA RID: 1514
	private Camera mGameCamera;

	// Token: 0x040005EB RID: 1515
	private Camera mUICamera;

	// Token: 0x040005EC RID: 1516
	private bool mIsVisible;

	// Token: 0x040005ED RID: 1517
	public bool useHacks;

	// Token: 0x040005EE RID: 1518
	private float _yOffset;
}
