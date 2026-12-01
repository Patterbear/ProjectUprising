using System;
using System.IO;

namespace Ionic.Zip
{
	// Token: 0x0200029E RID: 670
	internal class ZipCipherStream : Stream
	{
		// Token: 0x06000DA6 RID: 3494 RVA: 0x0002F4A0 File Offset: 0x0002D6A0
		public ZipCipherStream(Stream s, ZipCrypto cipher, CryptoMode mode)
		{
			this._cipher = cipher;
			this._s = s;
			this._mode = mode;
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x0002F4C0 File Offset: 0x0002D6C0
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._mode == CryptoMode.Encrypt)
			{
				throw new NotSupportedException("This stream does not encrypt via Read()");
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			byte[] array = new byte[count];
			int num = this._s.Read(array, 0, count);
			byte[] array2 = this._cipher.DecryptMessage(array, num);
			for (int i = 0; i < num; i++)
			{
				buffer[offset + i] = array2[i];
			}
			return num;
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x0002F534 File Offset: 0x0002D734
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._mode == CryptoMode.Decrypt)
			{
				throw new NotSupportedException("This stream does not Decrypt via Write()");
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count == 0)
			{
				return;
			}
			byte[] array;
			if (offset != 0)
			{
				array = new byte[count];
				for (int i = 0; i < count; i++)
				{
					array[i] = buffer[offset + i];
				}
			}
			else
			{
				array = buffer;
			}
			byte[] array2 = this._cipher.EncryptMessage(array, count);
			this._s.Write(array2, 0, array2.Length);
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000DA9 RID: 3497 RVA: 0x0002F5C0 File Offset: 0x0002D7C0
		public override bool CanRead
		{
			get
			{
				return this._mode == CryptoMode.Decrypt;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000DAA RID: 3498 RVA: 0x0002F5CC File Offset: 0x0002D7CC
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000DAB RID: 3499 RVA: 0x0002F5D0 File Offset: 0x0002D7D0
		public override bool CanWrite
		{
			get
			{
				return this._mode == CryptoMode.Encrypt;
			}
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x0002F5DC File Offset: 0x0002D7DC
		public override void Flush()
		{
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000DAD RID: 3501 RVA: 0x0002F5E0 File Offset: 0x0002D7E0
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000DAE RID: 3502 RVA: 0x0002F5E8 File Offset: 0x0002D7E8
		// (set) Token: 0x06000DAF RID: 3503 RVA: 0x0002F5F0 File Offset: 0x0002D7F0
		public override long Position
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x0002F5F8 File Offset: 0x0002D7F8
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000DB1 RID: 3505 RVA: 0x0002F600 File Offset: 0x0002D800
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04000980 RID: 2432
		private ZipCrypto _cipher;

		// Token: 0x04000981 RID: 2433
		private Stream _s;

		// Token: 0x04000982 RID: 2434
		private CryptoMode _mode;
	}
}
