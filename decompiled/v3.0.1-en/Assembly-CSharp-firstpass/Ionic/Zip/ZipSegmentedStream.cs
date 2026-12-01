using System;
using System.IO;

namespace Ionic.Zip
{
	// Token: 0x020002AE RID: 686
	internal class ZipSegmentedStream : Stream
	{
		// Token: 0x06000F88 RID: 3976 RVA: 0x0003A6EC File Offset: 0x000388EC
		private ZipSegmentedStream()
		{
			this._exceptionPending = false;
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x0003A6FC File Offset: 0x000388FC
		public static ZipSegmentedStream ForReading(string name, uint initialDiskNumber, uint maxDiskNumber)
		{
			ZipSegmentedStream zipSegmentedStream = new ZipSegmentedStream
			{
				rwMode = ZipSegmentedStream.RwMode.ReadOnly,
				CurrentSegment = initialDiskNumber,
				_maxDiskNumber = maxDiskNumber,
				_baseName = name
			};
			zipSegmentedStream._SetReadStream();
			return zipSegmentedStream;
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x0003A734 File Offset: 0x00038934
		public static ZipSegmentedStream ForWriting(string name, int maxSegmentSize)
		{
			ZipSegmentedStream zipSegmentedStream = new ZipSegmentedStream
			{
				rwMode = ZipSegmentedStream.RwMode.Write,
				CurrentSegment = 0U,
				_baseName = name,
				_maxSegmentSize = maxSegmentSize,
				_baseDir = Path.GetDirectoryName(name)
			};
			if (zipSegmentedStream._baseDir == string.Empty)
			{
				zipSegmentedStream._baseDir = ".";
			}
			zipSegmentedStream._SetWriteStream(0U);
			return zipSegmentedStream;
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x0003A79C File Offset: 0x0003899C
		public static Stream ForUpdate(string name, uint diskNumber)
		{
			if (diskNumber >= 99U)
			{
				throw new ArgumentOutOfRangeException("diskNumber");
			}
			string path = string.Format("{0}.z{1:D2}", Path.Combine(Path.GetDirectoryName(name), Path.GetFileNameWithoutExtension(name)), diskNumber + 1U);
			return File.Open(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000F8C RID: 3980 RVA: 0x0003A7EC File Offset: 0x000389EC
		// (set) Token: 0x06000F8D RID: 3981 RVA: 0x0003A7F4 File Offset: 0x000389F4
		public bool ContiguousWrite { get; set; }

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000F8E RID: 3982 RVA: 0x0003A800 File Offset: 0x00038A00
		// (set) Token: 0x06000F8F RID: 3983 RVA: 0x0003A808 File Offset: 0x00038A08
		public uint CurrentSegment
		{
			get
			{
				return this._currentDiskNumber;
			}
			private set
			{
				this._currentDiskNumber = value;
				this._currentName = null;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000F90 RID: 3984 RVA: 0x0003A818 File Offset: 0x00038A18
		public string CurrentName
		{
			get
			{
				if (this._currentName == null)
				{
					this._currentName = this._NameForSegment(this.CurrentSegment);
				}
				return this._currentName;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000F91 RID: 3985 RVA: 0x0003A840 File Offset: 0x00038A40
		public string CurrentTempName
		{
			get
			{
				return this._currentTempName;
			}
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x0003A848 File Offset: 0x00038A48
		private string _NameForSegment(uint diskNumber)
		{
			if (diskNumber >= 99U)
			{
				this._exceptionPending = true;
				throw new OverflowException("The number of zip segments would exceed 99.");
			}
			return string.Format("{0}.z{1:D2}", Path.Combine(Path.GetDirectoryName(this._baseName), Path.GetFileNameWithoutExtension(this._baseName)), diskNumber + 1U);
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x0003A89C File Offset: 0x00038A9C
		public uint ComputeSegment(int length)
		{
			if (this._innerStream.Position + (long)length > (long)this._maxSegmentSize)
			{
				return this.CurrentSegment + 1U;
			}
			return this.CurrentSegment;
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x0003A8C8 File Offset: 0x00038AC8
		public override string ToString()
		{
			return string.Format("{0}[{1}][{2}], pos=0x{3:X})", new object[]
			{
				"ZipSegmentedStream",
				this.CurrentName,
				this.rwMode.ToString(),
				this.Position
			});
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x0003A918 File Offset: 0x00038B18
		private void _SetReadStream()
		{
			if (this._innerStream != null)
			{
				this._innerStream.Dispose();
			}
			if (this.CurrentSegment + 1U == this._maxDiskNumber)
			{
				this._currentName = this._baseName;
			}
			this._innerStream = File.OpenRead(this.CurrentName);
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x0003A96C File Offset: 0x00038B6C
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this.rwMode != ZipSegmentedStream.RwMode.ReadOnly)
			{
				this._exceptionPending = true;
				throw new InvalidOperationException("Stream Error: Cannot Read.");
			}
			int num = this._innerStream.Read(buffer, offset, count);
			int num2 = num;
			while (num2 != count)
			{
				if (this._innerStream.Position != this._innerStream.Length)
				{
					this._exceptionPending = true;
					throw new ZipException(string.Format("Read error in file {0}", this.CurrentName));
				}
				if (this.CurrentSegment + 1U == this._maxDiskNumber)
				{
					return num;
				}
				this.CurrentSegment += 1U;
				this._SetReadStream();
				offset += num2;
				count -= num2;
				num2 = this._innerStream.Read(buffer, offset, count);
				num += num2;
			}
			return num;
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x0003AA34 File Offset: 0x00038C34
		private void _SetWriteStream(uint increment)
		{
			if (this._innerStream != null)
			{
				this._innerStream.Dispose();
				if (File.Exists(this.CurrentName))
				{
					File.Delete(this.CurrentName);
				}
				File.Move(this._currentTempName, this.CurrentName);
			}
			if (increment > 0U)
			{
				this.CurrentSegment += increment;
			}
			SharedUtilities.CreateAndOpenUniqueTempFile(this._baseDir, out this._innerStream, out this._currentTempName);
			if (this.CurrentSegment == 0U)
			{
				this._innerStream.Write(BitConverter.GetBytes(134695760), 0, 4);
			}
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x0003AAD4 File Offset: 0x00038CD4
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this.rwMode != ZipSegmentedStream.RwMode.Write)
			{
				this._exceptionPending = true;
				throw new InvalidOperationException("Stream Error: Cannot Write.");
			}
			if (this.ContiguousWrite)
			{
				if (this._innerStream.Position + (long)count > (long)this._maxSegmentSize)
				{
					this._SetWriteStream(1U);
				}
			}
			else
			{
				while (this._innerStream.Position + (long)count > (long)this._maxSegmentSize)
				{
					int num = this._maxSegmentSize - (int)this._innerStream.Position;
					this._innerStream.Write(buffer, offset, num);
					this._SetWriteStream(1U);
					count -= num;
					offset += num;
				}
			}
			this._innerStream.Write(buffer, offset, count);
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x0003AB90 File Offset: 0x00038D90
		public long TruncateBackward(uint diskNumber, long offset)
		{
			if (diskNumber >= 99U)
			{
				throw new ArgumentOutOfRangeException("diskNumber");
			}
			if (this.rwMode != ZipSegmentedStream.RwMode.Write)
			{
				this._exceptionPending = true;
				throw new ZipException("bad state.");
			}
			if (diskNumber == this.CurrentSegment)
			{
				return this._innerStream.Seek(offset, SeekOrigin.Begin);
			}
			if (this._innerStream != null)
			{
				this._innerStream.Dispose();
				if (File.Exists(this._currentTempName))
				{
					File.Delete(this._currentTempName);
				}
			}
			for (uint num = this.CurrentSegment - 1U; num > diskNumber; num -= 1U)
			{
				string path = this._NameForSegment(num);
				if (File.Exists(path))
				{
					File.Delete(path);
				}
			}
			this.CurrentSegment = diskNumber;
			for (int i = 0; i < 3; i++)
			{
				try
				{
					this._currentTempName = SharedUtilities.InternalGetTempFileName();
					File.Move(this.CurrentName, this._currentTempName);
					break;
				}
				catch (IOException)
				{
					if (i == 2)
					{
						throw;
					}
				}
			}
			this._innerStream = new FileStream(this._currentTempName, FileMode.Open);
			return this._innerStream.Seek(offset, SeekOrigin.Begin);
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000F9A RID: 3994 RVA: 0x0003ACDC File Offset: 0x00038EDC
		public override bool CanRead
		{
			get
			{
				return this.rwMode == ZipSegmentedStream.RwMode.ReadOnly && this._innerStream != null && this._innerStream.CanRead;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000F9B RID: 3995 RVA: 0x0003AD04 File Offset: 0x00038F04
		public override bool CanSeek
		{
			get
			{
				return this._innerStream != null && this._innerStream.CanSeek;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000F9C RID: 3996 RVA: 0x0003AD20 File Offset: 0x00038F20
		public override bool CanWrite
		{
			get
			{
				return this.rwMode == ZipSegmentedStream.RwMode.Write && this._innerStream != null && this._innerStream.CanWrite;
			}
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x0003AD48 File Offset: 0x00038F48
		public override void Flush()
		{
			this._innerStream.Flush();
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000F9E RID: 3998 RVA: 0x0003AD58 File Offset: 0x00038F58
		public override long Length
		{
			get
			{
				return this._innerStream.Length;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000F9F RID: 3999 RVA: 0x0003AD68 File Offset: 0x00038F68
		// (set) Token: 0x06000FA0 RID: 4000 RVA: 0x0003AD78 File Offset: 0x00038F78
		public override long Position
		{
			get
			{
				return this._innerStream.Position;
			}
			set
			{
				this._innerStream.Position = value;
			}
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x0003AD88 File Offset: 0x00038F88
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this._innerStream.Seek(offset, origin);
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x0003ADA4 File Offset: 0x00038FA4
		public override void SetLength(long value)
		{
			if (this.rwMode != ZipSegmentedStream.RwMode.Write)
			{
				this._exceptionPending = true;
				throw new InvalidOperationException();
			}
			this._innerStream.SetLength(value);
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x0003ADCC File Offset: 0x00038FCC
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (this._innerStream != null)
				{
					this._innerStream.Dispose();
					if (this.rwMode != ZipSegmentedStream.RwMode.Write || this._exceptionPending)
					{
					}
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x04000A6A RID: 2666
		private ZipSegmentedStream.RwMode rwMode;

		// Token: 0x04000A6B RID: 2667
		private bool _exceptionPending;

		// Token: 0x04000A6C RID: 2668
		private string _baseName;

		// Token: 0x04000A6D RID: 2669
		private string _baseDir;

		// Token: 0x04000A6E RID: 2670
		private string _currentName;

		// Token: 0x04000A6F RID: 2671
		private string _currentTempName;

		// Token: 0x04000A70 RID: 2672
		private uint _currentDiskNumber;

		// Token: 0x04000A71 RID: 2673
		private uint _maxDiskNumber;

		// Token: 0x04000A72 RID: 2674
		private int _maxSegmentSize;

		// Token: 0x04000A73 RID: 2675
		private Stream _innerStream;

		// Token: 0x020002AF RID: 687
		private enum RwMode
		{
			// Token: 0x04000A76 RID: 2678
			None,
			// Token: 0x04000A77 RID: 2679
			ReadOnly,
			// Token: 0x04000A78 RID: 2680
			Write
		}
	}
}
