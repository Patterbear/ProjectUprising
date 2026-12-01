using System;
using UnityEngine;

// Token: 0x0200014F RID: 335
public class UIGeometry
{
	// Token: 0x1700014B RID: 331
	// (get) Token: 0x06000BF2 RID: 3058 RVA: 0x0006A7B8 File Offset: 0x000689B8
	public bool hasVertices
	{
		get
		{
			return this.verts.size > 0;
		}
	}

	// Token: 0x1700014C RID: 332
	// (get) Token: 0x06000BF3 RID: 3059 RVA: 0x0006A7C8 File Offset: 0x000689C8
	public bool hasTransformed
	{
		get
		{
			return this.mRtpVerts != null && this.mRtpVerts.size > 0 && this.mRtpVerts.size == this.verts.size;
		}
	}

	// Token: 0x06000BF4 RID: 3060 RVA: 0x0006A804 File Offset: 0x00068A04
	public void Clear()
	{
		this.verts.Clear();
		this.uvs.Clear();
		this.cols.Clear();
		this.mRtpVerts.Clear();
	}

	// Token: 0x06000BF5 RID: 3061 RVA: 0x0006A840 File Offset: 0x00068A40
	public void ApplyTransform(Matrix4x4 widgetToPanel)
	{
		if (this.verts.size > 0)
		{
			this.mRtpVerts.Clear();
			int i = 0;
			int size = this.verts.size;
			while (i < size)
			{
				this.mRtpVerts.Add(widgetToPanel.MultiplyPoint3x4(this.verts[i]));
				i++;
			}
			this.mRtpNormal = widgetToPanel.MultiplyVector(Vector3.back).normalized;
			Vector3 normalized = widgetToPanel.MultiplyVector(Vector3.right).normalized;
			this.mRtpTan = new Vector4(normalized.x, normalized.y, normalized.z, -1f);
		}
		else
		{
			this.mRtpVerts.Clear();
		}
	}

	// Token: 0x06000BF6 RID: 3062 RVA: 0x0006A90C File Offset: 0x00068B0C
	public void WriteToBuffers(BetterList<Vector3> v, BetterList<Vector2> u, BetterList<Color32> c, BetterList<Vector3> n, BetterList<Vector4> t)
	{
		if (this.mRtpVerts != null && this.mRtpVerts.size > 0)
		{
			if (n == null)
			{
				for (int i = 0; i < this.mRtpVerts.size; i++)
				{
					v.Add(this.mRtpVerts.buffer[i]);
					u.Add(this.uvs.buffer[i]);
					c.Add(this.cols.buffer[i]);
				}
			}
			else
			{
				for (int j = 0; j < this.mRtpVerts.size; j++)
				{
					v.Add(this.mRtpVerts.buffer[j]);
					u.Add(this.uvs.buffer[j]);
					c.Add(this.cols.buffer[j]);
					n.Add(this.mRtpNormal);
					t.Add(this.mRtpTan);
				}
			}
		}
	}

	// Token: 0x04000989 RID: 2441
	public BetterList<Vector3> verts = new BetterList<Vector3>();

	// Token: 0x0400098A RID: 2442
	public BetterList<Vector2> uvs = new BetterList<Vector2>();

	// Token: 0x0400098B RID: 2443
	public BetterList<Color32> cols = new BetterList<Color32>();

	// Token: 0x0400098C RID: 2444
	private BetterList<Vector3> mRtpVerts = new BetterList<Vector3>();

	// Token: 0x0400098D RID: 2445
	private Vector3 mRtpNormal;

	// Token: 0x0400098E RID: 2446
	private Vector4 mRtpTan;
}
