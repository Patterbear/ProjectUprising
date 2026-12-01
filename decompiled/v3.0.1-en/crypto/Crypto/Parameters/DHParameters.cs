using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x02000137 RID: 311
	public class DHParameters : ICipherParameters
	{
		// Token: 0x060005FB RID: 1531 RVA: 0x00025AD8 File Offset: 0x00023CD8
		public DHParameters(BigInteger p, BigInteger g) : this(p, g, null, 0)
		{
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x00025AE4 File Offset: 0x00023CE4
		public DHParameters(BigInteger p, BigInteger g, BigInteger q) : this(p, g, q, 0)
		{
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x00025AF0 File Offset: 0x00023CF0
		public DHParameters(BigInteger p, BigInteger g, BigInteger q, int l) : this(p, g, q, DHParameters.GetDefaultMParam(l), l, null, null)
		{
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x00025B14 File Offset: 0x00023D14
		public DHParameters(BigInteger p, BigInteger g, BigInteger q, BigInteger j, DHValidationParameters validation) : this(p, g, q, 160, 0, j, validation)
		{
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x00025B34 File Offset: 0x00023D34
		public DHParameters(BigInteger p, BigInteger g, BigInteger q, int m, int l, BigInteger j, DHValidationParameters validation)
		{
			if (p == null)
			{
				throw new ArgumentNullException("p");
			}
			if (g == null)
			{
				throw new ArgumentNullException("g");
			}
			if (!p.TestBit(0))
			{
				throw new ArgumentException("field must be an odd prime", "p");
			}
			if (g.CompareTo(BigInteger.Two) < 0 || g.CompareTo(p.Subtract(BigInteger.Two)) > 0)
			{
				throw new ArgumentException("generator must in the range [2, p - 2]", "g");
			}
			if (q != null && q.BitLength >= p.BitLength)
			{
				throw new ArgumentException("q too big to be a factor of (p-1)", "q");
			}
			if (m >= p.BitLength)
			{
				throw new ArgumentException("m value must be < bitlength of p", "m");
			}
			if (l != 0)
			{
				if (l >= p.BitLength)
				{
					throw new ArgumentException("when l value specified, it must be less than bitlength(p)", "l");
				}
				if (l < m)
				{
					throw new ArgumentException("when l value specified, it may not be less than m value", "l");
				}
			}
			if (j != null && j.CompareTo(BigInteger.Two) < 0)
			{
				throw new ArgumentException("subgroup factor must be >= 2", "j");
			}
			this.p = p;
			this.g = g;
			this.q = q;
			this.m = m;
			this.l = l;
			this.j = j;
			this.validation = validation;
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x00025C9C File Offset: 0x00023E9C
		private static int GetDefaultMParam(int lParam)
		{
			if (lParam == 0)
			{
				return 160;
			}
			return Math.Min(lParam, 160);
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x00025CB8 File Offset: 0x00023EB8
		public BigInteger P
		{
			get
			{
				return this.p;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x00025CC0 File Offset: 0x00023EC0
		public BigInteger G
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x00025CC8 File Offset: 0x00023EC8
		public BigInteger Q
		{
			get
			{
				return this.q;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x00025CD0 File Offset: 0x00023ED0
		public int M
		{
			get
			{
				return this.m;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x00025CD8 File Offset: 0x00023ED8
		public int L
		{
			get
			{
				return this.l;
			}
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00025CE0 File Offset: 0x00023EE0
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DHParameters dhparameters = obj as DHParameters;
			return dhparameters != null && this.Equals(dhparameters);
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00025D0C File Offset: 0x00023F0C
		protected bool Equals(DHParameters other)
		{
			return this.p.Equals(other.p) && this.g.Equals(other.g) && object.Equals(this.q, other.q);
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00025D5C File Offset: 0x00023F5C
		public override int GetHashCode()
		{
			int num = this.p.GetHashCode() ^ this.g.GetHashCode();
			if (this.q != null)
			{
				num ^= this.q.GetHashCode();
			}
			return num;
		}

		// Token: 0x040005D0 RID: 1488
		private const int DefaultMinimumLength = 160;

		// Token: 0x040005D1 RID: 1489
		private readonly BigInteger p;

		// Token: 0x040005D2 RID: 1490
		private readonly BigInteger g;

		// Token: 0x040005D3 RID: 1491
		private readonly BigInteger q;

		// Token: 0x040005D4 RID: 1492
		private readonly BigInteger j;

		// Token: 0x040005D5 RID: 1493
		private readonly int m;

		// Token: 0x040005D6 RID: 1494
		private readonly int l;

		// Token: 0x040005D7 RID: 1495
		private readonly DHValidationParameters validation;
	}
}
