using System;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000032 RID: 50
	public class Asn1StreamParser
	{
		// Token: 0x0600004E RID: 78 RVA: 0x000031A0 File Offset: 0x000013A0
		public Asn1StreamParser(Stream inStream) : this(inStream, Asn1InputStream.FindLimit(inStream))
		{
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000031B0 File Offset: 0x000013B0
		public Asn1StreamParser(Stream inStream, int limit)
		{
			if (!inStream.CanRead)
			{
				throw new ArgumentException("Expected stream to be readable", "inStream");
			}
			this._in = inStream;
			this._limit = limit;
			this.tmpBuffers = new byte[16][];
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000031F0 File Offset: 0x000013F0
		internal IAsn1Convertible ReadIndef(int tagValue)
		{
			int num = tagValue;
			if (num == 16)
			{
				return new BerSequenceParser(this);
			}
			if (num == 17)
			{
				return new BerSetParser(this);
			}
			if (num == 4)
			{
				return new BerOctetStringParser(this);
			}
			if (num != 8)
			{
				throw new Asn1Exception("unknown BER object encountered: 0x" + tagValue.ToString("X"));
			}
			return new DerExternalParser(this);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000325C File Offset: 0x0000145C
		internal Asn1Object ReadTaggedObject(bool constructed, int tag)
		{
			if (!constructed)
			{
				DefiniteLengthInputStream definiteLengthInputStream = (DefiniteLengthInputStream)this._in;
				return new DerTaggedObject(false, tag, new DerOctetString(definiteLengthInputStream.ToArray()));
			}
			Asn1EncodableVector asn1EncodableVector = this.ReadVector();
			if (this._in is IndefiniteLengthInputStream)
			{
				return (asn1EncodableVector.Count != 1) ? new BerTaggedObject(false, tag, BerSequence.FromVector(asn1EncodableVector)) : new BerTaggedObject(true, tag, asn1EncodableVector[0]);
			}
			return (asn1EncodableVector.Count != 1) ? new DerTaggedObject(false, tag, DerSequence.FromVector(asn1EncodableVector)) : new DerTaggedObject(true, tag, asn1EncodableVector[0]);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003300 File Offset: 0x00001500
		public virtual IAsn1Convertible ReadObject()
		{
			int num = this._in.ReadByte();
			if (num == -1)
			{
				return null;
			}
			this.Set00Check(false);
			int num2 = Asn1InputStream.ReadTagNumber(this._in, num);
			bool flag = (num & 32) != 0;
			int num3 = Asn1InputStream.ReadLength(this._in, this._limit);
			if (num3 < 0)
			{
				if (!flag)
				{
					throw new IOException("indefinite length primitive encoding encountered");
				}
				IndefiniteLengthInputStream inStream = new IndefiniteLengthInputStream(this._in, this._limit);
				Asn1StreamParser asn1StreamParser = new Asn1StreamParser(inStream, this._limit);
				if ((num & 64) != 0)
				{
					return new BerApplicationSpecificParser(num2, asn1StreamParser);
				}
				if ((num & 128) != 0)
				{
					return new BerTaggedObjectParser(true, num2, asn1StreamParser);
				}
				return asn1StreamParser.ReadIndef(num2);
			}
			else
			{
				DefiniteLengthInputStream definiteLengthInputStream = new DefiniteLengthInputStream(this._in, num3);
				if ((num & 64) != 0)
				{
					return new DerApplicationSpecific(flag, num2, definiteLengthInputStream.ToArray());
				}
				if ((num & 128) != 0)
				{
					return new BerTaggedObjectParser(flag, num2, new Asn1StreamParser(definiteLengthInputStream));
				}
				if (flag)
				{
					int num4 = num2;
					if (num4 == 16)
					{
						return new DerSequenceParser(new Asn1StreamParser(definiteLengthInputStream));
					}
					if (num4 == 17)
					{
						return new DerSetParser(new Asn1StreamParser(definiteLengthInputStream));
					}
					if (num4 == 4)
					{
						return new BerOctetStringParser(new Asn1StreamParser(definiteLengthInputStream));
					}
					if (num4 != 8)
					{
						throw new IOException("unknown tag " + num2 + " encountered");
					}
					return new DerExternalParser(new Asn1StreamParser(definiteLengthInputStream));
				}
				else
				{
					int num4 = num2;
					if (num4 != 4)
					{
						IAsn1Convertible result;
						try
						{
							result = Asn1InputStream.CreatePrimitiveDerObject(num2, definiteLengthInputStream, this.tmpBuffers);
						}
						catch (ArgumentException exception)
						{
							throw new Asn1Exception("corrupted stream detected", exception);
						}
						return result;
					}
					return new DerOctetStringParser(definiteLengthInputStream);
				}
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000034D8 File Offset: 0x000016D8
		private void Set00Check(bool enabled)
		{
			if (this._in is IndefiniteLengthInputStream)
			{
				((IndefiniteLengthInputStream)this._in).SetEofOn00(enabled);
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000034FC File Offset: 0x000016FC
		internal Asn1EncodableVector ReadVector()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			IAsn1Convertible asn1Convertible;
			while ((asn1Convertible = this.ReadObject()) != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					asn1Convertible.ToAsn1Object()
				});
			}
			return asn1EncodableVector;
		}

		// Token: 0x04000102 RID: 258
		private readonly Stream _in;

		// Token: 0x04000103 RID: 259
		private readonly int _limit;

		// Token: 0x04000104 RID: 260
		private readonly byte[][] tmpBuffers;
	}
}
