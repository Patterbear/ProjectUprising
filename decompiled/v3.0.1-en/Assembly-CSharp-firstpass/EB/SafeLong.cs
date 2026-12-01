using System;
using UnityEngine;

namespace EB
{
	// Token: 0x02000382 RID: 898
	[Serializable]
	public struct SafeLong
	{
		// Token: 0x17000249 RID: 585
		// (get) Token: 0x0600161F RID: 5663 RVA: 0x0005CAE0 File Offset: 0x0005ACE0
		// (set) Token: 0x06001620 RID: 5664 RVA: 0x0005CB08 File Offset: 0x0005AD08
		public long Value
		{
			get
			{
				return (this._v == null) ? 0L : BitConverter.ToInt64(this._v.Get(), 0);
			}
			set
			{
				this._v = new SafeValue(BitConverter.GetBytes(value));
			}
		}

		// Token: 0x06001621 RID: 5665 RVA: 0x0005CB1C File Offset: 0x0005AD1C
		public override bool Equals(object obj)
		{
			if (obj is long)
			{
				return this.Value == (long)((int)obj);
			}
			if (obj is SafeLong)
			{
				return this.Value == ((SafeLong)obj).Value;
			}
			return obj.Equals(this.Value);
		}

		// Token: 0x06001622 RID: 5666 RVA: 0x0005CB78 File Offset: 0x0005AD78
		public override int GetHashCode()
		{
			return this.Value.GetHashCode();
		}

		// Token: 0x06001623 RID: 5667 RVA: 0x0005CB94 File Offset: 0x0005AD94
		public override string ToString()
		{
			return this.Value.ToString();
		}

		// Token: 0x06001624 RID: 5668 RVA: 0x0005CBB0 File Offset: 0x0005ADB0
		public object Serialize()
		{
			return this.Value;
		}

		// Token: 0x06001625 RID: 5669 RVA: 0x0005CBC0 File Offset: 0x0005ADC0
		private void Deserialize(object src)
		{
			long value = 0L;
			if (long.TryParse(src.ToString(), out value))
			{
				this.Value = value;
			}
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x0005CBEC File Offset: 0x0005ADEC
		public static implicit operator SafeLong(long value)
		{
			return new SafeLong
			{
				Value = value
			};
		}

		// Token: 0x06001627 RID: 5671 RVA: 0x0005CC0C File Offset: 0x0005AE0C
		public static implicit operator long(SafeLong rhs)
		{
			return rhs.Value;
		}

		// Token: 0x06001628 RID: 5672 RVA: 0x0005CC18 File Offset: 0x0005AE18
		public static SafeLong operator +(SafeLong a, SafeLong b)
		{
			return a.Value + b.Value;
		}

		// Token: 0x06001629 RID: 5673 RVA: 0x0005CC30 File Offset: 0x0005AE30
		public static SafeLong operator -(SafeLong a, SafeLong b)
		{
			return a.Value - b.Value;
		}

		// Token: 0x0600162A RID: 5674 RVA: 0x0005CC48 File Offset: 0x0005AE48
		public static SafeLong operator --(SafeLong a)
		{
			return a.Value - 1L;
		}

		// Token: 0x0600162B RID: 5675 RVA: 0x0005CC5C File Offset: 0x0005AE5C
		public static SafeLong operator ++(SafeLong a)
		{
			return a.Value + 1L;
		}

		// Token: 0x04000E80 RID: 3712
		[SerializeField]
		private SafeValue _v;
	}
}
