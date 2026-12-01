using System;
using System.Collections;
using System.Globalization;
using System.Security;

namespace Org.BouncyCastle.Utilities
{
	// Token: 0x02000226 RID: 550
	internal abstract class Platform
	{
		// Token: 0x06000E32 RID: 3634 RVA: 0x0004F32C File Offset: 0x0004D52C
		private static string GetNewLine()
		{
			return Environment.NewLine;
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x0004F334 File Offset: 0x0004D534
		internal static string GetEnvironmentVariable(string variable)
		{
			string result;
			try
			{
				result = Environment.GetEnvironmentVariable(variable);
			}
			catch (SecurityException)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x0004F370 File Offset: 0x0004D570
		internal static Exception CreateNotImplementedException(string message)
		{
			return new NotImplementedException(message);
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x0004F378 File Offset: 0x0004D578
		internal static IList CreateArrayList()
		{
			return new ArrayList();
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x0004F380 File Offset: 0x0004D580
		internal static IList CreateArrayList(int capacity)
		{
			return new ArrayList(capacity);
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x0004F388 File Offset: 0x0004D588
		internal static IDictionary CreateHashtable()
		{
			return new Hashtable();
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x0004F390 File Offset: 0x0004D590
		internal static IDictionary CreateHashtable(int capacity)
		{
			return new Hashtable(capacity);
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x0004F398 File Offset: 0x0004D598
		internal static string ToLowerInvariant(string s)
		{
			return s.ToLower(CultureInfo.InvariantCulture);
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x0004F3A8 File Offset: 0x0004D5A8
		internal static string ToUpperInvariant(string s)
		{
			return s.ToUpper(CultureInfo.InvariantCulture);
		}

		// Token: 0x04000989 RID: 2441
		internal static readonly string NewLine = Platform.GetNewLine();
	}
}
