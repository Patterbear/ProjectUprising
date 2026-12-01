using System;
using System.Collections;

namespace EB
{
	// Token: 0x02000363 RID: 867
	internal class ByteArray
	{
		// Token: 0x06001551 RID: 5457 RVA: 0x00057614 File Offset: 0x00055814
		public ByteArray()
		{
			this._bytes = new ArrayList(40960);
		}

		// Token: 0x06001552 RID: 5458 RVA: 0x0005762C File Offset: 0x0005582C
		public void writeByte(byte value)
		{
			this._bytes.Add(value);
		}

		// Token: 0x06001553 RID: 5459 RVA: 0x00057640 File Offset: 0x00055840
		public byte[] GetAllBytes()
		{
			byte[] array = new byte[this._bytes.Count];
			for (int i = 0; i < this._bytes.Count; i++)
			{
				array[i] = (byte)this._bytes[i];
			}
			return array;
		}

		// Token: 0x04000DCA RID: 3530
		private ArrayList _bytes;
	}
}
