using System;
using UnityEngine;

namespace EB.Director
{
	// Token: 0x020003BB RID: 955
	public struct QuatPos
	{
		// Token: 0x06001798 RID: 6040 RVA: 0x00063BCC File Offset: 0x00061DCC
		public static QuatPos FromTransformGlobal(Transform t)
		{
			QuatPos result;
			result.quat = t.rotation;
			result.pos = t.position;
			return result;
		}

		// Token: 0x06001799 RID: 6041 RVA: 0x00063BF4 File Offset: 0x00061DF4
		public static QuatPos FromTransformLocal(Transform t)
		{
			QuatPos result;
			result.quat = t.localRotation;
			result.pos = t.localPosition;
			return result;
		}

		// Token: 0x0600179A RID: 6042 RVA: 0x00063C1C File Offset: 0x00061E1C
		public static QuatPos FromTransform(Transform t, SpaceType space)
		{
			if (space == SpaceType.Local)
			{
				return QuatPos.FromTransformLocal(t);
			}
			return QuatPos.FromTransformGlobal(t);
		}

		// Token: 0x0600179B RID: 6043 RVA: 0x00063C34 File Offset: 0x00061E34
		public void Apply(Transform t, SpaceType space)
		{
			if (space == SpaceType.Local)
			{
				t.localPosition = this.pos;
				t.localRotation = this.quat;
			}
			else if (space == SpaceType.World)
			{
				t.position = this.pos;
				t.rotation = this.quat;
			}
		}

		// Token: 0x0600179C RID: 6044 RVA: 0x00063C84 File Offset: 0x00061E84
		public static QuatPos Lerp(QuatPos from, QuatPos to, float t)
		{
			QuatPos result;
			result.quat = Quaternion.Lerp(from.quat, to.quat, t);
			result.pos = Vector3.Lerp(from.pos, to.pos, t);
			return result;
		}

		// Token: 0x0600179D RID: 6045 RVA: 0x00063CC8 File Offset: 0x00061EC8
		public override string ToString()
		{
			return "quat: " + this.quat.ToString() + " pos: " + this.pos.ToString();
		}

		// Token: 0x04000F3E RID: 3902
		public Quaternion quat;

		// Token: 0x04000F3F RID: 3903
		public Vector3 pos;
	}
}
