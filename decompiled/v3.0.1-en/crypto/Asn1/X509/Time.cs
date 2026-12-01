using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x020000B8 RID: 184
	public class Time : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x06000278 RID: 632 RVA: 0x0000C2C8 File Offset: 0x0000A4C8
		public Time(Asn1Object time)
		{
			if (time == null)
			{
				throw new ArgumentNullException("time");
			}
			if (!(time is DerUtcTime) && !(time is DerGeneralizedTime))
			{
				throw new ArgumentException("unknown object passed to Time");
			}
			this.time = time;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000C314 File Offset: 0x0000A514
		public static Time GetInstance(object obj)
		{
			if (obj == null || obj is Time)
			{
				return (Time)obj;
			}
			if (obj is DerUtcTime)
			{
				return new Time((DerUtcTime)obj);
			}
			if (obj is DerGeneralizedTime)
			{
				return new Time((DerGeneralizedTime)obj);
			}
			throw new ArgumentException("unknown object in factory: " + obj.GetType().Name, "obj");
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000C388 File Offset: 0x0000A588
		public string GetTime()
		{
			if (this.time is DerUtcTime)
			{
				return ((DerUtcTime)this.time).AdjustedTimeString;
			}
			return ((DerGeneralizedTime)this.time).GetTime();
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000C3BC File Offset: 0x0000A5BC
		public DateTime ToDateTime()
		{
			DateTime result;
			try
			{
				if (this.time is DerUtcTime)
				{
					result = ((DerUtcTime)this.time).ToAdjustedDateTime();
				}
				else
				{
					result = ((DerGeneralizedTime)this.time).ToDateTime();
				}
			}
			catch (FormatException ex)
			{
				throw new InvalidOperationException("invalid date string: " + ex.Message);
			}
			return result;
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000C438 File Offset: 0x0000A638
		public override Asn1Object ToAsn1Object()
		{
			return this.time;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000C440 File Offset: 0x0000A640
		public override string ToString()
		{
			return this.GetTime();
		}

		// Token: 0x0400032B RID: 811
		internal Asn1Object time;
	}
}
