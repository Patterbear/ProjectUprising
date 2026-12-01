using System;
using Org.BouncyCastle.Utilities.Date;

namespace Org.BouncyCastle.Utilities
{
	// Token: 0x0200021D RID: 541
	internal abstract class Enums
	{
		// Token: 0x06000E04 RID: 3588 RVA: 0x0004EF08 File Offset: 0x0004D108
		internal static Enum GetEnumValue(Type enumType, string s)
		{
			if (!enumType.IsEnum)
			{
				throw new ArgumentException("Not an enumeration type", "enumType");
			}
			if (s.Length > 0 && char.IsLetter(s[0]) && s.IndexOf(',') < 0)
			{
				s = s.Replace('-', '_');
				s = s.Replace('/', '_');
				return (Enum)Enum.Parse(enumType, s, false);
			}
			throw new ArgumentException();
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x0004EF88 File Offset: 0x0004D188
		internal static Array GetEnumValues(Type enumType)
		{
			if (!enumType.IsEnum)
			{
				throw new ArgumentException("Not an enumeration type", "enumType");
			}
			return Enum.GetValues(enumType);
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x0004EFAC File Offset: 0x0004D1AC
		internal static Enum GetArbitraryValue(Type enumType)
		{
			Array enumValues = Enums.GetEnumValues(enumType);
			int index = (int)(DateTimeUtilities.CurrentUnixMs() & 2147483647L) % enumValues.Length;
			return (Enum)enumValues.GetValue(index);
		}
	}
}
