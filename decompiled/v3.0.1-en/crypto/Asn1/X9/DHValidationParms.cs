using System;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x020000C1 RID: 193
	public class DHValidationParms : Asn1Encodable
	{
		// Token: 0x060002AE RID: 686 RVA: 0x0000DC40 File Offset: 0x0000BE40
		private DHValidationParms(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.seed = DerBitString.GetInstance(seq[0]);
			this.pgenCounter = DerInteger.GetInstance(seq[1]);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000DCA4 File Offset: 0x0000BEA4
		public static DHValidationParms GetInstance(object obj)
		{
			if (obj == null || obj is DHDomainParameters)
			{
				return (DHValidationParms)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new DHValidationParms((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid DHValidationParms: " + obj.GetType().FullName, "obj");
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x0000DD00 File Offset: 0x0000BF00
		public DerBitString Seed
		{
			get
			{
				return this.seed;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x0000DD08 File Offset: 0x0000BF08
		public DerInteger PgenCounter
		{
			get
			{
				return this.pgenCounter;
			}
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000DD10 File Offset: 0x0000BF10
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[]
			{
				this.seed,
				this.pgenCounter
			});
		}

		// Token: 0x04000398 RID: 920
		private readonly DerBitString seed;

		// Token: 0x04000399 RID: 921
		private readonly DerInteger pgenCounter;
	}
}
