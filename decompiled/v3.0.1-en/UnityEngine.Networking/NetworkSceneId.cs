using System;

namespace UnityEngine.Networking
{
	// Token: 0x02000030 RID: 48
	[Serializable]
	public struct NetworkSceneId
	{
		// Token: 0x060002C9 RID: 713 RVA: 0x0000FE48 File Offset: 0x0000E048
		public NetworkSceneId(uint value)
		{
			this.m_Value = value;
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000FE54 File Offset: 0x0000E054
		public bool IsEmpty()
		{
			return this.m_Value == 0U;
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0000FE60 File Offset: 0x0000E060
		public override int GetHashCode()
		{
			return (int)this.m_Value;
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0000FE68 File Offset: 0x0000E068
		public override bool Equals(object obj)
		{
			return obj is NetworkSceneId && this == (NetworkSceneId)obj;
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000FE8C File Offset: 0x0000E08C
		public override string ToString()
		{
			return this.m_Value.ToString();
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060002CE RID: 718 RVA: 0x0000FE9C File Offset: 0x0000E09C
		public uint Value
		{
			get
			{
				return this.m_Value;
			}
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000FEA4 File Offset: 0x0000E0A4
		public static bool operator ==(NetworkSceneId c1, NetworkSceneId c2)
		{
			return c1.m_Value == c2.m_Value;
		}

		// Token: 0x04000176 RID: 374
		[SerializeField]
		private uint m_Value;
	}
}
