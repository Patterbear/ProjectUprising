using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200032B RID: 811
public class ParallelToNavmesh : MonoBehaviour
{
	// Token: 0x06001B9D RID: 7069 RVA: 0x000BA3E4 File Offset: 0x000B85E4
	private void Start()
	{
		this.Reset();
	}

	// Token: 0x06001B9E RID: 7070 RVA: 0x000BA3EC File Offset: 0x000B85EC
	private void OnEnable()
	{
		this.Reset();
	}

	// Token: 0x06001B9F RID: 7071 RVA: 0x000BA3F4 File Offset: 0x000B85F4
	private void Update()
	{
		if (this._frameCounter >= this._refreshFrame)
		{
			this.UpdateObjectEulerAngle();
			this._frameCounter = 0;
		}
		this._frameCounter++;
	}

	// Token: 0x06001BA0 RID: 7072 RVA: 0x000BA430 File Offset: 0x000B8630
	private void Reset()
	{
		this._frameCounter = this._refreshFrame;
		this._sampleDistance = this._length / (this._samplesCount - 1f);
		this._parentTransform = base.transform.parent;
	}

	// Token: 0x06001BA1 RID: 7073 RVA: 0x000BA474 File Offset: 0x000B8674
	private void UpdateObjectEulerAngle()
	{
		List<Vector3> list = new List<Vector3>();
		List<float> list2 = new List<float>();
		this.isIncline = false;
		int num = 0;
		while ((float)num < this._samplesCount)
		{
			Vector3 point = this._parentTransform.position + this._parentTransform.forward * this._sampleDistance * (float)num;
			Vector3 vector = AStarPathfindingUtils.CalculateProjectedPointOnNavMesh(point, null);
			if (!(vector != Vector3.zero))
			{
				break;
			}
			list.Add(vector);
			num++;
		}
		if (list.Count <= 1)
		{
			return;
		}
		for (int i = 1; i < list.Count; i++)
		{
			float num2 = list[i].y - list[0].y;
			float item = Mathf.Atan2(num2, this._sampleDistance * (float)i) * 57.29578f;
			list2.Add(item);
			this.isIncline = (this.isIncline || num2 > 0f);
		}
		float num3 = (!this.isIncline) ? float.MinValue : 0f;
		foreach (float num4 in list2)
		{
			float a = num4;
			num3 = Mathf.Max(a, num3);
		}
		num3 = Mathf.Clamp(num3, -45f, 45f);
		Vector3 eulerAngles = new Vector3(-num3, base.transform.eulerAngles.y, base.transform.eulerAngles.z);
		base.transform.eulerAngles = eulerAngles;
	}

	// Token: 0x040015D0 RID: 5584
	[SerializeField]
	private float _length = 10f;

	// Token: 0x040015D1 RID: 5585
	[SerializeField]
	private float _samplesCount = 5f;

	// Token: 0x040015D2 RID: 5586
	[SerializeField]
	private int _refreshFrame = 5;

	// Token: 0x040015D3 RID: 5587
	private float _sampleDistance;

	// Token: 0x040015D4 RID: 5588
	private Transform _parentTransform;

	// Token: 0x040015D5 RID: 5589
	private int _frameCounter;

	// Token: 0x040015D6 RID: 5590
	private bool isIncline;
}
