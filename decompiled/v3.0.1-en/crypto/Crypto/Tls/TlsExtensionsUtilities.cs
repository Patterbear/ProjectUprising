using System;
using System.Collections;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000198 RID: 408
	public abstract class TlsExtensionsUtilities
	{
		// Token: 0x06000858 RID: 2136 RVA: 0x0002E448 File Offset: 0x0002C648
		public static IDictionary EnsureExtensionsInitialised(IDictionary extensions)
		{
			IDictionary result;
			if (extensions == null)
			{
				IDictionary dictionary = Platform.CreateHashtable();
				result = dictionary;
			}
			else
			{
				result = extensions;
			}
			return result;
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x0002E468 File Offset: 0x0002C668
		public static short GetMaxFragmentLengthExtension(IDictionary extensions)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 1);
			return (extensionData != null) ? TlsExtensionsUtilities.ReadMaxFragmentLengthExtension(extensionData) : -1;
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x0002E490 File Offset: 0x0002C690
		public static bool HasEncryptThenMacExtension(IDictionary extensions)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 22);
			return extensionData != null && TlsExtensionsUtilities.ReadEncryptThenMacExtension(extensionData);
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x0002E4B8 File Offset: 0x0002C6B8
		public static bool HasExtendedMasterSecretExtension(IDictionary extensions)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 23);
			return extensionData != null && TlsExtensionsUtilities.ReadExtendedMasterSecretExtension(extensionData);
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x0002E4E0 File Offset: 0x0002C6E0
		public static bool HasTruncatedHMacExtension(IDictionary extensions)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 4);
			return extensionData != null && TlsExtensionsUtilities.ReadTruncatedHMacExtension(extensionData);
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x0002E508 File Offset: 0x0002C708
		private static bool ReadEmptyExtensionData(byte[] extensionData)
		{
			if (extensionData == null)
			{
				throw new ArgumentNullException("extensionData");
			}
			if (extensionData.Length != 0)
			{
				throw new TlsFatalAlert(47);
			}
			return true;
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x0002E52C File Offset: 0x0002C72C
		public static bool ReadEncryptThenMacExtension(byte[] extensionData)
		{
			return TlsExtensionsUtilities.ReadEmptyExtensionData(extensionData);
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x0002E534 File Offset: 0x0002C734
		public static bool ReadExtendedMasterSecretExtension(byte[] extensionData)
		{
			return TlsExtensionsUtilities.ReadEmptyExtensionData(extensionData);
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x0002E53C File Offset: 0x0002C73C
		public static short ReadMaxFragmentLengthExtension(byte[] extensionData)
		{
			if (extensionData == null)
			{
				throw new ArgumentNullException("extensionData");
			}
			if (extensionData.Length != 1)
			{
				throw new TlsFatalAlert(50);
			}
			return (short)extensionData[0];
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x0002E564 File Offset: 0x0002C764
		public static bool ReadTruncatedHMacExtension(byte[] extensionData)
		{
			return TlsExtensionsUtilities.ReadEmptyExtensionData(extensionData);
		}
	}
}
