using System;
using System.Globalization;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000061 RID: 97
	public class DerUtcTime : Asn1Object
	{
		// Token: 0x0600014E RID: 334 RVA: 0x00006ACC File Offset: 0x00004CCC
		internal DerUtcTime(byte[] bytes)
		{
			this.time = Strings.FromAsciiByteArray(bytes);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00006AE0 File Offset: 0x00004CE0
		public DateTime ToAdjustedDateTime()
		{
			return this.ParseDateString(this.AdjustedTimeString, "yyyyMMddHHmmss'GMT'zzz");
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00006AF4 File Offset: 0x00004CF4
		private DateTime ParseDateString(string dateStr, string formatStr)
		{
			return DateTime.ParseExact(dateStr, formatStr, DateTimeFormatInfo.InvariantInfo).ToUniversalTime();
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00006B18 File Offset: 0x00004D18
		public string TimeString
		{
			get
			{
				if (this.time.IndexOf('-') < 0 && this.time.IndexOf('+') < 0)
				{
					if (this.time.Length == 11)
					{
						return this.time.Substring(0, 10) + "00GMT+00:00";
					}
					return this.time.Substring(0, 12) + "GMT+00:00";
				}
				else
				{
					int num = this.time.IndexOf('-');
					if (num < 0)
					{
						num = this.time.IndexOf('+');
					}
					string text = this.time;
					if (num == this.time.Length - 3)
					{
						text += "00";
					}
					if (num == 10)
					{
						return string.Concat(new string[]
						{
							text.Substring(0, 10),
							"00GMT",
							text.Substring(10, 3),
							":",
							text.Substring(13, 2)
						});
					}
					return string.Concat(new string[]
					{
						text.Substring(0, 12),
						"GMT",
						text.Substring(12, 3),
						":",
						text.Substring(15, 2)
					});
				}
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000152 RID: 338 RVA: 0x00006C60 File Offset: 0x00004E60
		public string AdjustedTimeString
		{
			get
			{
				string timeString = this.TimeString;
				string str = (timeString[0] >= '5') ? "19" : "20";
				return str + timeString;
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00006C9C File Offset: 0x00004E9C
		private byte[] GetOctets()
		{
			return Strings.ToAsciiByteArray(this.time);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00006CAC File Offset: 0x00004EAC
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(23, this.GetOctets());
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00006CBC File Offset: 0x00004EBC
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerUtcTime derUtcTime = asn1Object as DerUtcTime;
			return derUtcTime != null && this.time.Equals(derUtcTime.time);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00006CEC File Offset: 0x00004EEC
		protected override int Asn1GetHashCode()
		{
			return this.time.GetHashCode();
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00006CFC File Offset: 0x00004EFC
		public override string ToString()
		{
			return this.time;
		}

		// Token: 0x04000167 RID: 359
		private readonly string time;
	}
}
