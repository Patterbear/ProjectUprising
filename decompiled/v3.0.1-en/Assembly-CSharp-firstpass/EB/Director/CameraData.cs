using System;
using UnityEngine;

namespace EB.Director
{
	// Token: 0x020003BC RID: 956
	public struct CameraData
	{
		// Token: 0x0600179E RID: 6046 RVA: 0x00063CFC File Offset: 0x00061EFC
		public CameraData(Camera cam)
		{
			this.position = cam.transform.position;
			this.rotation = cam.transform.rotation;
			this.orthographic = cam.orthographic;
			this.orthographicSize = cam.orthographicSize;
			if (cam.orthographic)
			{
				this.projection = cam.projectionMatrix;
			}
			else
			{
				this.projection = Matrix4x4.Perspective(cam.fieldOfView, cam.aspect, cam.nearClipPlane, cam.farClipPlane);
			}
		}

		// Token: 0x0600179F RID: 6047 RVA: 0x00063D84 File Offset: 0x00061F84
		public static Matrix4x4 Lerp(Matrix4x4 a, Matrix4x4 b, float t)
		{
			Matrix4x4 result = default(Matrix4x4);
			result.SetRow(0, Vector4.Lerp(a.GetRow(0), b.GetRow(0), t));
			result.SetRow(1, Vector4.Lerp(a.GetRow(1), b.GetRow(1), t));
			result.SetRow(2, Vector4.Lerp(a.GetRow(2), b.GetRow(2), t));
			result.SetRow(3, Vector4.Lerp(a.GetRow(3), b.GetRow(3), t));
			return result;
		}

		// Token: 0x060017A0 RID: 6048 RVA: 0x00063E14 File Offset: 0x00062014
		public static CameraData Lerp(CameraData from, CameraData to, float t)
		{
			CameraData result;
			result.projection = CameraData.Lerp(from.projection, to.projection, t);
			result.position = Vector3.Lerp(from.position, to.position, t);
			result.rotation = Quaternion.Lerp(from.rotation, to.rotation, t);
			result.orthographic = to.orthographic;
			result.orthographicSize = Mathf.Lerp(from.orthographicSize, to.orthographicSize, t);
			return result;
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x00063E9C File Offset: 0x0006209C
		public void Apply(Camera camera)
		{
			camera.orthographic = this.orthographic;
			camera.orthographicSize = this.orthographicSize;
			camera.projectionMatrix = this.projection;
			camera.transform.position = this.position;
			camera.transform.rotation = this.rotation;
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x00063EF0 File Offset: 0x000620F0
		public static implicit operator CameraData(Camera cam)
		{
			CameraData result = new CameraData(cam);
			return result;
		}

		// Token: 0x04000F40 RID: 3904
		public Matrix4x4 projection;

		// Token: 0x04000F41 RID: 3905
		public Vector3 position;

		// Token: 0x04000F42 RID: 3906
		public Quaternion rotation;

		// Token: 0x04000F43 RID: 3907
		public bool orthographic;

		// Token: 0x04000F44 RID: 3908
		public float orthographicSize;
	}
}
