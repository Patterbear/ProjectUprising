using System;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000167 RID: 359
	public class Chacha20Poly1305 : TlsCipher
	{
		// Token: 0x06000714 RID: 1812 RVA: 0x00028B14 File Offset: 0x00026D14
		public Chacha20Poly1305(TlsContext context)
		{
			if (!TlsUtilities.IsTlsV12(context))
			{
				throw new TlsFatalAlert(80);
			}
			this.context = context;
			byte[] key = TlsUtilities.CalculateKeyBlock(context, 64);
			KeyParameter keyParameter = new KeyParameter(key, 0, 32);
			KeyParameter keyParameter2 = new KeyParameter(key, 32, 32);
			this.encryptCipher = new ChaChaEngine(20);
			this.decryptCipher = new ChaChaEngine(20);
			KeyParameter parameters;
			KeyParameter parameters2;
			if (context.IsServer)
			{
				parameters = keyParameter2;
				parameters2 = keyParameter;
			}
			else
			{
				parameters = keyParameter;
				parameters2 = keyParameter2;
			}
			byte[] iv = new byte[8];
			this.encryptCipher.Init(true, new ParametersWithIV(parameters, iv));
			this.decryptCipher.Init(false, new ParametersWithIV(parameters2, iv));
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x00028BC4 File Offset: 0x00026DC4
		public virtual int GetPlaintextLimit(int ciphertextLimit)
		{
			return ciphertextLimit - 16;
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00028BCC File Offset: 0x00026DCC
		public virtual byte[] EncodePlaintext(long seqNo, byte type, byte[] plaintext, int offset, int len)
		{
			int num = len + 16;
			KeyParameter macKey = this.InitRecordMac(this.encryptCipher, true, seqNo);
			byte[] array = new byte[num];
			this.encryptCipher.ProcessBytes(plaintext, offset, len, array, 0);
			byte[] additionalData = this.GetAdditionalData(seqNo, type, len);
			byte[] array2 = this.CalculateRecordMac(macKey, additionalData, array, 0, len);
			Array.Copy(array2, 0, array, len, array2.Length);
			return array;
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00028C30 File Offset: 0x00026E30
		public virtual byte[] DecodeCiphertext(long seqNo, byte type, byte[] ciphertext, int offset, int len)
		{
			if (this.GetPlaintextLimit(len) < 0)
			{
				throw new TlsFatalAlert(50);
			}
			int num = len - 16;
			byte[] b = Arrays.CopyOfRange(ciphertext, offset + num, offset + len);
			KeyParameter macKey = this.InitRecordMac(this.decryptCipher, false, seqNo);
			byte[] additionalData = this.GetAdditionalData(seqNo, type, num);
			byte[] a = this.CalculateRecordMac(macKey, additionalData, ciphertext, offset, num);
			if (!Arrays.ConstantTimeAreEqual(a, b))
			{
				throw new TlsFatalAlert(20);
			}
			byte[] array = new byte[num];
			this.decryptCipher.ProcessBytes(ciphertext, offset, num, array, 0);
			return array;
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00028CC4 File Offset: 0x00026EC4
		protected virtual KeyParameter InitRecordMac(ChaChaEngine cipher, bool forEncryption, long seqNo)
		{
			byte[] array = new byte[8];
			TlsUtilities.WriteUint64(seqNo, array, 0);
			cipher.Init(forEncryption, new ParametersWithIV(null, array));
			byte[] array2 = new byte[64];
			cipher.ProcessBytes(array2, 0, array2.Length, array2, 0);
			Array.Copy(array2, 0, array2, 32, 16);
			KeyParameter keyParameter = new KeyParameter(array2, 16, 32);
			Poly1305KeyGenerator.Clamp(keyParameter.GetKey());
			return keyParameter;
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00028D28 File Offset: 0x00026F28
		protected virtual byte[] CalculateRecordMac(KeyParameter macKey, byte[] additionalData, byte[] buf, int off, int len)
		{
			IMac mac = new Poly1305();
			mac.Init(macKey);
			this.UpdateRecordMac(mac, additionalData, 0, additionalData.Length);
			this.UpdateRecordMac(mac, buf, off, len);
			return MacUtilities.DoFinal(mac);
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00028D60 File Offset: 0x00026F60
		protected virtual void UpdateRecordMac(IMac mac, byte[] buf, int off, int len)
		{
			mac.BlockUpdate(buf, off, len);
			byte[] array = Pack.UInt64_To_LE((ulong)((long)len));
			mac.BlockUpdate(array, 0, array.Length);
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00028D8C File Offset: 0x00026F8C
		protected virtual byte[] GetAdditionalData(long seqNo, byte type, int len)
		{
			byte[] array = new byte[13];
			TlsUtilities.WriteUint64(seqNo, array, 0);
			TlsUtilities.WriteUint8(type, array, 8);
			TlsUtilities.WriteVersion(this.context.ServerVersion, array, 9);
			TlsUtilities.WriteUint16(len, array, 11);
			return array;
		}

		// Token: 0x0400066C RID: 1644
		protected readonly TlsContext context;

		// Token: 0x0400066D RID: 1645
		protected readonly ChaChaEngine encryptCipher;

		// Token: 0x0400066E RID: 1646
		protected readonly ChaChaEngine decryptCipher;
	}
}
