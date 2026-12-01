using System;

namespace UnityEngine.Networking
{
	// Token: 0x0200001C RID: 28
	[Serializable]
	public struct NetworkHash128
	{
		// Token: 0x06000140 RID: 320 RVA: 0x00008608 File Offset: 0x00006808
		public bool IsValid()
		{
			return (this.i0 | this.i1 | this.i2 | this.i3 | this.i4 | this.i5 | this.i6 | this.i7 | this.i8 | this.i9 | this.i10 | this.i11 | this.i12 | this.i13 | this.i14 | this.i15) != 0;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0000868C File Offset: 0x0000688C
		public override string ToString()
		{
			return string.Format("{0:x2}{1:x2}{2:x2}{3:x2}{4:x2}{5:x2}{6:x2}{7:x2}{8:x2}{9:x2}{10:x2}{11:x2}{12:x2}{13:x2}{14:x2}{15:x2}", new object[]
			{
				this.i0,
				this.i1,
				this.i2,
				this.i3,
				this.i4,
				this.i5,
				this.i6,
				this.i7,
				this.i8,
				this.i9,
				this.i10,
				this.i11,
				this.i12,
				this.i13,
				this.i14,
				this.i15
			});
		}

		// Token: 0x040000DD RID: 221
		public byte i0;

		// Token: 0x040000DE RID: 222
		public byte i1;

		// Token: 0x040000DF RID: 223
		public byte i2;

		// Token: 0x040000E0 RID: 224
		public byte i3;

		// Token: 0x040000E1 RID: 225
		public byte i4;

		// Token: 0x040000E2 RID: 226
		public byte i5;

		// Token: 0x040000E3 RID: 227
		public byte i6;

		// Token: 0x040000E4 RID: 228
		public byte i7;

		// Token: 0x040000E5 RID: 229
		public byte i8;

		// Token: 0x040000E6 RID: 230
		public byte i9;

		// Token: 0x040000E7 RID: 231
		public byte i10;

		// Token: 0x040000E8 RID: 232
		public byte i11;

		// Token: 0x040000E9 RID: 233
		public byte i12;

		// Token: 0x040000EA RID: 234
		public byte i13;

		// Token: 0x040000EB RID: 235
		public byte i14;

		// Token: 0x040000EC RID: 236
		public byte i15;
	}
}
