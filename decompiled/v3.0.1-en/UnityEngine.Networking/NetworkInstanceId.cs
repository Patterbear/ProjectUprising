using System;

namespace UnityEngine.Networking
{
	// Token: 0x0200001F RID: 31
	[Serializable]
	public struct NetworkInstanceId
	{
		// Token: 0x06000180 RID: 384 RVA: 0x00009F44 File Offset: 0x00008144
		public NetworkInstanceId(uint value)
		{
			this.m_Value = value;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00009F68 File Offset: 0x00008168
		public bool IsEmpty()
		{
			return this.m_Value == 0U;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00009F74 File Offset: 0x00008174
		public override int GetHashCode()
		{
			return (int)this.m_Value;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00009F7C File Offset: 0x0000817C
		public override bool Equals(object obj)
		{
			return obj is NetworkInstanceId && this == (NetworkInstanceId)obj;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00009FA0 File Offset: 0x000081A0
		public override string ToString()
		{
			return this.m_Value.ToString();
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00009FBC File Offset: 0x000081BC
		public uint Value
		{
			get
			{
				return this.m_Value;
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00009FC4 File Offset: 0x000081C4
		public static bool operator ==(NetworkInstanceId c1, NetworkInstanceId c2)
		{
			return c1.m_Value == c2.m_Value;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00009FD8 File Offset: 0x000081D8
		public static bool operator !=(NetworkInstanceId c1, NetworkInstanceId c2)
		{
			return c1.m_Value != c2.m_Value;
		}

		// Token: 0x04000100 RID: 256
		[SerializeField]
		private readonly uint m_Value;

		// Token: 0x04000101 RID: 257
		public static NetworkInstanceId Invalid = new NetworkInstanceId(uint.MaxValue);

		// Token: 0x04000102 RID: 258
		internal static NetworkInstanceId Zero = new NetworkInstanceId(0U);
	}
}
