using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000163 RID: 355
	public class ByteQueue
	{
		// Token: 0x060006FC RID: 1788 RVA: 0x00028550 File Offset: 0x00026750
		public ByteQueue() : this(1024)
		{
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00028560 File Offset: 0x00026760
		public ByteQueue(int capacity)
		{
			this.databuf = new byte[capacity];
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00028584 File Offset: 0x00026784
		public static int NextTwoPow(int i)
		{
			i |= i >> 1;
			i |= i >> 2;
			i |= i >> 4;
			i |= i >> 8;
			i |= i >> 16;
			return i + 1;
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x000285B0 File Offset: 0x000267B0
		public void Read(byte[] buf, int offset, int len, int skip)
		{
			if (buf.Length - offset < len)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Buffer size of ",
					buf.Length,
					" is too small for a read of ",
					len,
					" bytes"
				}));
			}
			if (this.available - skip < len)
			{
				throw new InvalidOperationException("Not enough data to read");
			}
			Array.Copy(this.databuf, this.skipped + skip, buf, offset, len);
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00028638 File Offset: 0x00026838
		public void AddData(byte[] data, int offset, int len)
		{
			if (this.skipped + this.available + len > this.databuf.Length)
			{
				int num = ByteQueue.NextTwoPow(this.available + len);
				if (num > this.databuf.Length)
				{
					byte[] destinationArray = new byte[num];
					Array.Copy(this.databuf, this.skipped, destinationArray, 0, this.available);
					this.databuf = destinationArray;
				}
				else
				{
					Array.Copy(this.databuf, this.skipped, this.databuf, 0, this.available);
				}
				this.skipped = 0;
			}
			Array.Copy(data, offset, this.databuf, this.skipped + this.available, len);
			this.available += len;
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x000286F8 File Offset: 0x000268F8
		public void RemoveData(int i)
		{
			if (i > this.available)
			{
				throw new InvalidOperationException(string.Concat(new object[]
				{
					"Cannot remove ",
					i,
					" bytes, only got ",
					this.available
				}));
			}
			this.available -= i;
			this.skipped += i;
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00028768 File Offset: 0x00026968
		public void RemoveData(byte[] buf, int off, int len, int skip)
		{
			this.Read(buf, off, len, skip);
			this.RemoveData(skip + len);
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x00028780 File Offset: 0x00026980
		public byte[] RemoveData(int len, int skip)
		{
			byte[] array = new byte[len];
			this.RemoveData(array, 0, len, skip);
			return array;
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x000287A0 File Offset: 0x000269A0
		public int Available
		{
			get
			{
				return this.available;
			}
		}

		// Token: 0x04000661 RID: 1633
		private const int DefaultCapacity = 1024;

		// Token: 0x04000662 RID: 1634
		private byte[] databuf;

		// Token: 0x04000663 RID: 1635
		private int skipped = 0;

		// Token: 0x04000664 RID: 1636
		private int available = 0;
	}
}
