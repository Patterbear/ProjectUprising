using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200017E RID: 382
	public class SupplementalDataEntry
	{
		// Token: 0x060007C5 RID: 1989 RVA: 0x0002B3E4 File Offset: 0x000295E4
		public SupplementalDataEntry(int dataType, byte[] data)
		{
			this.mDataType = dataType;
			this.mData = data;
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x0002B3FC File Offset: 0x000295FC
		public virtual int DataType
		{
			get
			{
				return this.mDataType;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x0002B404 File Offset: 0x00029604
		public virtual byte[] Data
		{
			get
			{
				return this.mData;
			}
		}

		// Token: 0x040007F4 RID: 2036
		protected readonly int mDataType;

		// Token: 0x040007F5 RID: 2037
		protected readonly byte[] mData;
	}
}
