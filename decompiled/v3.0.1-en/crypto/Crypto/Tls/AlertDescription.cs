using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000162 RID: 354
	public abstract class AlertDescription
	{
		// Token: 0x060006FA RID: 1786 RVA: 0x00028370 File Offset: 0x00026570
		public static string GetName(byte alertDescription)
		{
			switch (alertDescription)
			{
			case 40:
				return "handshake_failure";
			case 41:
				return "no_certificate";
			case 42:
				return "bad_certificate";
			case 43:
				return "unsupported_certificate";
			case 44:
				return "certificate_revoked";
			case 45:
				return "certificate_expired";
			case 46:
				return "certificate_unknown";
			case 47:
				return "illegal_parameter";
			case 48:
				return "unknown_ca";
			case 49:
				return "access_denied";
			case 50:
				return "decode_error";
			case 51:
				return "decrypt_error";
			default:
				switch (alertDescription)
				{
				case 110:
					return "unsupported_extension";
				case 111:
					return "certificate_unobtainable";
				case 112:
					return "unrecognized_name";
				case 113:
					return "bad_certificate_status_response";
				case 114:
					return "bad_certificate_hash_value";
				case 115:
					return "unknown_psk_identity";
				default:
					switch (alertDescription)
					{
					case 20:
						return "bad_record_mac";
					case 21:
						return "decryption_failed";
					case 22:
						return "record_overflow";
					default:
						if (alertDescription == 70)
						{
							return "protocol_version";
						}
						if (alertDescription == 71)
						{
							return "insufficient_security";
						}
						if (alertDescription == 0)
						{
							return "close_notify";
						}
						if (alertDescription == 10)
						{
							return "unexpected_message";
						}
						if (alertDescription == 30)
						{
							return "decompression_failure";
						}
						if (alertDescription == 80)
						{
							return "internal_error";
						}
						if (alertDescription == 86)
						{
							return "inappropriate_fallback";
						}
						if (alertDescription == 90)
						{
							return "user_canceled";
						}
						if (alertDescription != 100)
						{
							return "UNKNOWN";
						}
						return "no_renegotiation";
					}
					break;
				}
				break;
			case 60:
				return "export_restriction";
			}
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00028520 File Offset: 0x00026720
		public static string GetText(byte alertDescription)
		{
			return string.Concat(new object[]
			{
				AlertDescription.GetName(alertDescription),
				"(",
				alertDescription,
				")"
			});
		}

		// Token: 0x04000642 RID: 1602
		public const byte close_notify = 0;

		// Token: 0x04000643 RID: 1603
		public const byte unexpected_message = 10;

		// Token: 0x04000644 RID: 1604
		public const byte bad_record_mac = 20;

		// Token: 0x04000645 RID: 1605
		public const byte decryption_failed = 21;

		// Token: 0x04000646 RID: 1606
		public const byte record_overflow = 22;

		// Token: 0x04000647 RID: 1607
		public const byte decompression_failure = 30;

		// Token: 0x04000648 RID: 1608
		public const byte handshake_failure = 40;

		// Token: 0x04000649 RID: 1609
		public const byte no_certificate = 41;

		// Token: 0x0400064A RID: 1610
		public const byte bad_certificate = 42;

		// Token: 0x0400064B RID: 1611
		public const byte unsupported_certificate = 43;

		// Token: 0x0400064C RID: 1612
		public const byte certificate_revoked = 44;

		// Token: 0x0400064D RID: 1613
		public const byte certificate_expired = 45;

		// Token: 0x0400064E RID: 1614
		public const byte certificate_unknown = 46;

		// Token: 0x0400064F RID: 1615
		public const byte illegal_parameter = 47;

		// Token: 0x04000650 RID: 1616
		public const byte unknown_ca = 48;

		// Token: 0x04000651 RID: 1617
		public const byte access_denied = 49;

		// Token: 0x04000652 RID: 1618
		public const byte decode_error = 50;

		// Token: 0x04000653 RID: 1619
		public const byte decrypt_error = 51;

		// Token: 0x04000654 RID: 1620
		public const byte export_restriction = 60;

		// Token: 0x04000655 RID: 1621
		public const byte protocol_version = 70;

		// Token: 0x04000656 RID: 1622
		public const byte insufficient_security = 71;

		// Token: 0x04000657 RID: 1623
		public const byte internal_error = 80;

		// Token: 0x04000658 RID: 1624
		public const byte user_canceled = 90;

		// Token: 0x04000659 RID: 1625
		public const byte no_renegotiation = 100;

		// Token: 0x0400065A RID: 1626
		public const byte unsupported_extension = 110;

		// Token: 0x0400065B RID: 1627
		public const byte certificate_unobtainable = 111;

		// Token: 0x0400065C RID: 1628
		public const byte unrecognized_name = 112;

		// Token: 0x0400065D RID: 1629
		public const byte bad_certificate_status_response = 113;

		// Token: 0x0400065E RID: 1630
		public const byte bad_certificate_hash_value = 114;

		// Token: 0x0400065F RID: 1631
		public const byte unknown_psk_identity = 115;

		// Token: 0x04000660 RID: 1632
		public const byte inappropriate_fallback = 86;
	}
}
