using System;
using UnityEngine;

namespace EB
{
	// Token: 0x0200037F RID: 895
	[Serializable]
	public class SafeValue : ISerializationCallbackReceiver
	{
		// Token: 0x06001604 RID: 5636 RVA: 0x0005C754 File Offset: 0x0005A954
		public SafeValue(byte[] v)
		{
			this._v = v;
			this._r = DateTime.Now.Ticks;
			this._h = Hash.FNV64(this._v, this._r);
		}

		// Token: 0x06001606 RID: 5638 RVA: 0x0005C79C File Offset: 0x0005A99C
		public byte[] Get()
		{
			long num = Hash.FNV64(this._v, this._r);
			if (num != this._h)
			{
				SafeValue.Breach = true;
				return new byte[this._v.Length];
			}
			return this._v;
		}

		// Token: 0x06001607 RID: 5639 RVA: 0x0005C7E4 File Offset: 0x0005A9E4
		public void OnBeforeSerialize()
		{
		}

		// Token: 0x06001608 RID: 5640 RVA: 0x0005C7E8 File Offset: 0x0005A9E8
		public void OnAfterDeserialize()
		{
			this._r = DateTime.Now.Ticks;
			this._h = Hash.FNV64(this._v, this._r);
		}

		// Token: 0x04000E7A RID: 3706
		[SerializeField]
		private byte[] _v;

		// Token: 0x04000E7B RID: 3707
		private long _h;

		// Token: 0x04000E7C RID: 3708
		private long _r;

		// Token: 0x04000E7D RID: 3709
		public static bool Breach;
	}
}
