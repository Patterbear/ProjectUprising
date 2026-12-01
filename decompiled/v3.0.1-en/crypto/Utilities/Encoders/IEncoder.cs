using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.Encoders
{
	// Token: 0x0200021C RID: 540
	public interface IEncoder
	{
		// Token: 0x06000E02 RID: 3586
		int Encode(byte[] data, int off, int length, Stream outStream);

		// Token: 0x06000E03 RID: 3587
		int DecodeString(string data, Stream outStream);
	}
}
