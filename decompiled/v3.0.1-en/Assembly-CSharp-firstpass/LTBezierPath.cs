using System;
using UnityEngine;

// Token: 0x020006D7 RID: 1751
public class LTBezierPath
{
	// Token: 0x060030C7 RID: 12487 RVA: 0x000CE1D4 File Offset: 0x000CC3D4
	public LTBezierPath(Vector3[] pts_)
	{
		this.pts = pts_;
		int num = 0;
		this.beziers = new LTBezier[this.pts.Length / 4];
		this.lengthRatio = new float[this.beziers.Length];
		for (int i = 0; i < this.pts.Length; i += 4)
		{
			this.beziers[num] = new LTBezier(this.pts[i], this.pts[i + 2], this.pts[i + 1], this.pts[i + 3], 0.05f);
			this.length += this.beziers[num].length;
			num++;
		}
		for (int i = 0; i < this.beziers.Length; i++)
		{
			this.lengthRatio[i] = this.beziers[i].length / this.length;
		}
	}

	// Token: 0x060030C8 RID: 12488 RVA: 0x000CE2E0 File Offset: 0x000CC4E0
	public Vector3 point(float ratio)
	{
		float num = 0f;
		for (int i = 0; i < this.lengthRatio.Length; i++)
		{
			num += this.lengthRatio[i];
			if (num >= ratio)
			{
				return this.beziers[i].point((ratio - (num - this.lengthRatio[i])) / this.lengthRatio[i]);
			}
		}
		return this.beziers[this.lengthRatio.Length - 1].point(1f);
	}

	// Token: 0x060030C9 RID: 12489 RVA: 0x000CE35C File Offset: 0x000CC55C
	public void place(Transform transform, float ratio)
	{
		this.place(transform, ratio, Vector3.up);
	}

	// Token: 0x060030CA RID: 12490 RVA: 0x000CE36C File Offset: 0x000CC56C
	public void place(Transform transform, float ratio, Vector3 worldUp)
	{
		transform.position = this.point(ratio);
		ratio += 0.001f;
		if (ratio <= 1f)
		{
			transform.LookAt(this.point(ratio), worldUp);
		}
	}

	// Token: 0x060030CB RID: 12491 RVA: 0x000CE3A8 File Offset: 0x000CC5A8
	public void placeLocal(Transform transform, float ratio)
	{
		this.placeLocal(transform, ratio, Vector3.up);
	}

	// Token: 0x060030CC RID: 12492 RVA: 0x000CE3B8 File Offset: 0x000CC5B8
	public void placeLocal(Transform transform, float ratio, Vector3 worldUp)
	{
		transform.localPosition = this.point(ratio);
		ratio += 0.001f;
		if (ratio <= 1f)
		{
			transform.LookAt(transform.parent.TransformPoint(this.point(ratio)), worldUp);
		}
	}

	// Token: 0x04001F10 RID: 7952
	public Vector3[] pts;

	// Token: 0x04001F11 RID: 7953
	public float length;

	// Token: 0x04001F12 RID: 7954
	public bool orientToPath;

	// Token: 0x04001F13 RID: 7955
	private LTBezier[] beziers;

	// Token: 0x04001F14 RID: 7956
	private float[] lengthRatio;
}
