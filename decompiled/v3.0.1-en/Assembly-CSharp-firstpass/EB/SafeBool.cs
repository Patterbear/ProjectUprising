using System;
using UnityEngine;

namespace EB
{
	// Token: 0x02000380 RID: 896
	[Serializable]
	public struct SafeBool
	{
		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06001609 RID: 5641 RVA: 0x0005C820 File Offset: 0x0005AA20
		// (set) Token: 0x0600160A RID: 5642 RVA: 0x0005C850 File Offset: 0x0005AA50
		public bool Value
		{
			get
			{
				return this._v != null && BitConverter.ToBoolean(this._v.Get(), 0);
			}
			set
			{
				this._v = new SafeValue(BitConverter.GetBytes(value));
			}
		}

		// Token: 0x0600160B RID: 5643 RVA: 0x0005C864 File Offset: 0x0005AA64
		public object Serialize()
		{
			return this.Value;
		}

		// Token: 0x0600160C RID: 5644 RVA: 0x0005C874 File Offset: 0x0005AA74
		private void Deserialize(object src)
		{
			bool value = false;
			if (bool.TryParse(src.ToString(), out value))
			{
				this.Value = value;
			}
		}

		// Token: 0x0600160D RID: 5645 RVA: 0x0005C89C File Offset: 0x0005AA9C
		public override bool Equals(object obj)
		{
			if (obj is bool)
			{
				return this.Value == (bool)obj;
			}
			if (obj is SafeBool)
			{
				return this.Value == ((SafeBool)obj).Value;
			}
			return obj.Equals(this.Value);
		}

		// Token: 0x0600160E RID: 5646 RVA: 0x0005C8F8 File Offset: 0x0005AAF8
		public override int GetHashCode()
		{
			return (!this.Value) ? 0 : 1;
		}

		// Token: 0x0600160F RID: 5647 RVA: 0x0005C90C File Offset: 0x0005AB0C
		public override string ToString()
		{
			return this.Value.ToString();
		}

		// Token: 0x06001610 RID: 5648 RVA: 0x0005C928 File Offset: 0x0005AB28
		public static implicit operator SafeBool(bool value)
		{
			return new SafeBool
			{
				Value = value
			};
		}

		// Token: 0x06001611 RID: 5649 RVA: 0x0005C948 File Offset: 0x0005AB48
		public static implicit operator bool(SafeBool rhs)
		{
			return rhs.Value;
		}

		// Token: 0x04000E7E RID: 3710
		[SerializeField]
		private SafeValue _v;
	}
}
