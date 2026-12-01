using System;

namespace EB.Replication
{
	// Token: 0x02000426 RID: 1062
	public struct ViewId : ISerializable
	{
		// Token: 0x06001A32 RID: 6706 RVA: 0x00070648 File Offset: 0x0006E848
		public override bool Equals(object other)
		{
			if (other is ViewId)
			{
				ViewId viewId = (ViewId)other;
				return viewId.p == this.p && viewId.n == this.n;
			}
			return false;
		}

		// Token: 0x06001A33 RID: 6707 RVA: 0x00070690 File Offset: 0x0006E890
		public int CompareTo(ViewId other)
		{
			if (this.p == other.p)
			{
				return this.n.CompareTo(other.n);
			}
			return this.p.CompareTo(other.p);
		}

		// Token: 0x06001A34 RID: 6708 RVA: 0x000706CC File Offset: 0x0006E8CC
		public override int GetHashCode()
		{
			return (int)(this.p ^ this.n);
		}

		// Token: 0x06001A35 RID: 6709 RVA: 0x000706DC File Offset: 0x0006E8DC
		public override string ToString()
		{
			return string.Format("[ViewId] p:{0}, n:{1}", this.p, this.n);
		}

		// Token: 0x06001A36 RID: 6710 RVA: 0x0007070C File Offset: 0x0006E90C
		public void Serialize(BitStream bs)
		{
			bs.Serialize(ref this.p);
			bs.SerializeUInt24(ref this.n);
		}

		// Token: 0x06001A37 RID: 6711 RVA: 0x00070728 File Offset: 0x0006E928
		public static bool operator ==(ViewId a, ViewId b)
		{
			return a.p == b.p && a.n == b.n;
		}

		// Token: 0x06001A38 RID: 6712 RVA: 0x0007075C File Offset: 0x0006E95C
		public static bool operator !=(ViewId a, ViewId b)
		{
			return a.p != b.p || a.n != b.n;
		}

		// Token: 0x0400119D RID: 4509
		public uint p;

		// Token: 0x0400119E RID: 4510
		public uint n;

		// Token: 0x0400119F RID: 4511
		public bool s;
	}
}
