using System;
using UnityEngine;

namespace EB
{
	// Token: 0x02000383 RID: 899
	[Serializable]
	public struct SafeFloat
	{
		// Token: 0x1700024A RID: 586
		// (get) Token: 0x0600162C RID: 5676 RVA: 0x0005CC70 File Offset: 0x0005AE70
		// (set) Token: 0x0600162D RID: 5677 RVA: 0x0005CCA4 File Offset: 0x0005AEA4
		public float Value
		{
			get
			{
				return (this._v == null) ? 0f : BitConverter.ToSingle(this._v.Get(), 0);
			}
			set
			{
				this._v = new SafeValue(BitConverter.GetBytes(value));
			}
		}

		// Token: 0x0600162E RID: 5678 RVA: 0x0005CCB8 File Offset: 0x0005AEB8
		public object Serialize()
		{
			return this.Value;
		}

		// Token: 0x0600162F RID: 5679 RVA: 0x0005CCC8 File Offset: 0x0005AEC8
		private void Deserialize(object src)
		{
			float value = 0f;
			if (float.TryParse(src.ToString(), out value))
			{
				this.Value = value;
			}
		}

		// Token: 0x06001630 RID: 5680 RVA: 0x0005CCF4 File Offset: 0x0005AEF4
		public override bool Equals(object obj)
		{
			if (obj is float)
			{
				return this.Value == (float)obj;
			}
			if (obj is SafeFloat)
			{
				return this.Value == ((SafeFloat)obj).Value;
			}
			return obj.Equals(this.Value);
		}

		// Token: 0x06001631 RID: 5681 RVA: 0x0005CD50 File Offset: 0x0005AF50
		public override int GetHashCode()
		{
			return this.Value.GetHashCode();
		}

		// Token: 0x06001632 RID: 5682 RVA: 0x0005CD6C File Offset: 0x0005AF6C
		public override string ToString()
		{
			return this.Value.ToString();
		}

		// Token: 0x06001633 RID: 5683 RVA: 0x0005CD88 File Offset: 0x0005AF88
		public static implicit operator SafeFloat(float value)
		{
			return new SafeFloat
			{
				Value = value
			};
		}

		// Token: 0x06001634 RID: 5684 RVA: 0x0005CDA8 File Offset: 0x0005AFA8
		public static implicit operator float(SafeFloat rhs)
		{
			return rhs.Value;
		}

		// Token: 0x06001635 RID: 5685 RVA: 0x0005CDB4 File Offset: 0x0005AFB4
		public static SafeFloat operator +(SafeFloat a, SafeFloat b)
		{
			return a.Value + b.Value;
		}

		// Token: 0x06001636 RID: 5686 RVA: 0x0005CDCC File Offset: 0x0005AFCC
		public static SafeFloat operator -(SafeFloat a, SafeFloat b)
		{
			return a.Value - b.Value;
		}

		// Token: 0x06001637 RID: 5687 RVA: 0x0005CDE4 File Offset: 0x0005AFE4
		public static SafeFloat operator --(SafeFloat a)
		{
			return a.Value - 1f;
		}

		// Token: 0x06001638 RID: 5688 RVA: 0x0005CDF8 File Offset: 0x0005AFF8
		public static SafeFloat operator ++(SafeFloat a)
		{
			return a.Value + 1f;
		}

		// Token: 0x04000E81 RID: 3713
		[SerializeField]
		private SafeValue _v;
	}
}
