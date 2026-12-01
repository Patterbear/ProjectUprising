using System;
using UnityEngine;

namespace EB
{
	// Token: 0x02000381 RID: 897
	[Serializable]
	public struct SafeInt
	{
		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06001612 RID: 5650 RVA: 0x0005C954 File Offset: 0x0005AB54
		// (set) Token: 0x06001613 RID: 5651 RVA: 0x0005C984 File Offset: 0x0005AB84
		public int Value
		{
			get
			{
				return (this._v == null) ? 0 : BitConverter.ToInt32(this._v.Get(), 0);
			}
			set
			{
				this._v = new SafeValue(BitConverter.GetBytes(value));
			}
		}

		// Token: 0x06001614 RID: 5652 RVA: 0x0005C998 File Offset: 0x0005AB98
		public override bool Equals(object obj)
		{
			if (obj is int)
			{
				return this.Value == (int)obj;
			}
			if (obj is SafeInt)
			{
				return this.Value == ((SafeInt)obj).Value;
			}
			return obj.Equals(this.Value);
		}

		// Token: 0x06001615 RID: 5653 RVA: 0x0005C9F4 File Offset: 0x0005ABF4
		public override int GetHashCode()
		{
			return this.Value.GetHashCode();
		}

		// Token: 0x06001616 RID: 5654 RVA: 0x0005CA10 File Offset: 0x0005AC10
		public override string ToString()
		{
			return this.Value.ToString();
		}

		// Token: 0x06001617 RID: 5655 RVA: 0x0005CA2C File Offset: 0x0005AC2C
		public object Serialize()
		{
			return this.Value;
		}

		// Token: 0x06001618 RID: 5656 RVA: 0x0005CA3C File Offset: 0x0005AC3C
		private void Deserialize(object src)
		{
			int value = 0;
			if (int.TryParse(src.ToString(), out value))
			{
				this.Value = value;
			}
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x0005CA64 File Offset: 0x0005AC64
		public static implicit operator SafeInt(int value)
		{
			return new SafeInt
			{
				Value = value
			};
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x0005CA84 File Offset: 0x0005AC84
		public static implicit operator int(SafeInt rhs)
		{
			return rhs.Value;
		}

		// Token: 0x0600161B RID: 5659 RVA: 0x0005CA90 File Offset: 0x0005AC90
		public static SafeInt operator +(SafeInt a, SafeInt b)
		{
			return a.Value + b.Value;
		}

		// Token: 0x0600161C RID: 5660 RVA: 0x0005CAA8 File Offset: 0x0005ACA8
		public static SafeInt operator -(SafeInt a, SafeInt b)
		{
			return a.Value - b.Value;
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x0005CAC0 File Offset: 0x0005ACC0
		public static SafeInt operator --(SafeInt a)
		{
			return a.Value - 1;
		}

		// Token: 0x0600161E RID: 5662 RVA: 0x0005CAD0 File Offset: 0x0005ACD0
		public static SafeInt operator ++(SafeInt a)
		{
			return a.Value + 1;
		}

		// Token: 0x04000E7F RID: 3711
		[SerializeField]
		private SafeValue _v;
	}
}
