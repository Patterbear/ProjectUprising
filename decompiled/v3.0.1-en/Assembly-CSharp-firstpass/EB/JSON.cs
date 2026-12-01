using System;
using System.Collections;
using System.Text;

namespace EB
{
	// Token: 0x02000367 RID: 871
	public static class JSON
	{
		// Token: 0x0600156D RID: 5485 RVA: 0x00058850 File Offset: 0x00056A50
		public static object Parse(string json)
		{
			if (json != null)
			{
				JSON.ParseContext parseContext = new JSON.ParseContext();
				parseContext.json = json;
				parseContext.len = parseContext.json.Length;
				parseContext.index = 0;
				parseContext.sb = StringBuilderPool.Acquire();
				object obj = JSON.ParseValue(parseContext);
				StringBuilderPool.Release(parseContext.sb);
				return (!parseContext.success) ? null : obj;
			}
			return null;
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x000588BC File Offset: 0x00056ABC
		public static string Stringify(object json)
		{
			StringBuilder stringBuilder = StringBuilderPool.Acquire();
			if (!JSON.SerializeValue(json, stringBuilder))
			{
				StringBuilderPool.Release(stringBuilder);
				return null;
			}
			return StringBuilderPool.ReleaseAndReturn(stringBuilder);
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x000588EC File Offset: 0x00056AEC
		private static Hashtable ParseObject(JSON.ParseContext context)
		{
			Hashtable hashtable = new Hashtable();
			JSON.NextToken(context);
			bool flag = false;
			while (!flag)
			{
				JSON.Token token = JSON.LookAhead(context);
				JSON.Token token2 = token;
				if (token2 == JSON.Token.None)
				{
					return null;
				}
				if (token == JSON.Token.None)
				{
					return null;
				}
				if (token == JSON.Token.Comma)
				{
					JSON.NextToken(context);
				}
				else
				{
					if (token == JSON.Token.CurlyClose)
					{
						JSON.NextToken(context);
						return hashtable;
					}
					string text = JSON.ParseString(context);
					if (text == null)
					{
						return null;
					}
					token = JSON.NextToken(context);
					if (token != JSON.Token.Colon)
					{
						return null;
					}
					bool flag2 = true;
					object value = JSON.ParseValue(context);
					if (!flag2)
					{
						return null;
					}
					hashtable[text] = value;
				}
			}
			return hashtable;
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x00058994 File Offset: 0x00056B94
		private static ArrayList ParseArray(JSON.ParseContext context)
		{
			ArrayList arrayList = new ArrayList();
			JSON.NextToken(context);
			bool flag = false;
			while (!flag)
			{
				JSON.Token token = JSON.LookAhead(context);
				if (token == JSON.Token.None)
				{
					return null;
				}
				if (token == JSON.Token.Comma)
				{
					JSON.NextToken(context);
				}
				else
				{
					if (token == JSON.Token.SquaredClose)
					{
						JSON.NextToken(context);
						break;
					}
					context.success = true;
					object value = JSON.ParseValue(context);
					if (!context.success)
					{
						return null;
					}
					arrayList.Add(value);
				}
			}
			return arrayList;
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x00058A14 File Offset: 0x00056C14
		private static object ParseValue(JSON.ParseContext context)
		{
			switch (JSON.LookAhead(context))
			{
			case JSON.Token.CurlyOpen:
				return JSON.ParseObject(context);
			case JSON.Token.SquaredOpen:
				return JSON.ParseArray(context);
			case JSON.Token.String:
				return JSON.ParseString(context);
			case JSON.Token.Number:
				return JSON.ParseNumber(context);
			case JSON.Token.True:
				JSON.NextToken(context);
				return JSON.kTrue;
			case JSON.Token.False:
				JSON.NextToken(context);
				return JSON.kFalse;
			case JSON.Token.Null:
				JSON.NextToken(context);
				return null;
			}
			context.success = false;
			return null;
		}

		// Token: 0x06001572 RID: 5490 RVA: 0x00058AB4 File Offset: 0x00056CB4
		private static string ParseString(JSON.ParseContext context)
		{
			JSON.EatWhitespace(context);
			char c = context.json[context.index];
			context.index++;
			context.sb.Length = 0;
			int num = 0;
			bool flag = false;
			while (!flag)
			{
				if (context.index == context.len)
				{
					break;
				}
				c = context.json[context.index];
				context.index++;
				if (c == '"')
				{
					flag = true;
					break;
				}
				if (c == '\\')
				{
					if (context.index == context.len)
					{
						break;
					}
					c = context.json[context.index];
					context.index++;
					if (c == '"')
					{
						context.sb.Append('"');
					}
					else if (c == '\\')
					{
						context.sb.Append('\\');
					}
					else if (c == '/')
					{
						context.sb.Append('/');
					}
					else if (c == 'b')
					{
						context.sb.Append('\b');
					}
					else if (c == 'f')
					{
						context.sb.Append('\f');
					}
					else if (c == 'n')
					{
						context.sb.Append('\n');
					}
					else if (c == 'r')
					{
						context.sb.Append('\r');
					}
					else if (c == 't')
					{
						context.sb.Append('\t');
					}
					else if (c == 'u')
					{
						int num2 = context.len - context.index;
						if (num2 < 4)
						{
							break;
						}
						int num3 = 0;
						for (int i = 0; i < 4; i++)
						{
							num3 *= 16;
							char c2 = context.json[context.index + i];
							if (c2 >= 'A' && c2 <= 'F')
							{
								num3 += (int)('\n' + (c2 - 'A'));
							}
							else if (c2 >= 'a' && c2 <= 'f')
							{
								num3 += (int)('\n' + (c2 - 'a'));
							}
							else if (c2 >= '0' && c2 <= '9')
							{
								num3 += (int)(c2 - '0');
							}
						}
						if (num3 < 55295 || num3 >= 57344)
						{
							context.sb.Append((char)num3);
							num = 0;
						}
						else if (num != 0 && char.IsLowSurrogate((char)num3))
						{
							context.sb.Append((char)num);
							context.sb.Append((char)num3);
							num = 0;
						}
						else if (char.IsHighSurrogate((char)num3))
						{
							num = num3;
						}
						else
						{
							num = 0;
						}
						context.index += 4;
					}
				}
				else
				{
					context.sb.Append(c);
				}
			}
			if (!flag)
			{
				return null;
			}
			return context.sb.ToString();
		}

		// Token: 0x06001573 RID: 5491 RVA: 0x00058DCC File Offset: 0x00056FCC
		private static bool IgnoreChar(char c)
		{
			return c < '!';
		}

		// Token: 0x06001574 RID: 5492 RVA: 0x00058DD4 File Offset: 0x00056FD4
		private static bool TryParseDoubleFastStream(string s, int begin, int end, out double result)
		{
			result = 0.0;
			char c = s[begin];
			int num = begin;
			int num2;
			if (c == '-')
			{
				num2 = -1;
				num = begin + 1;
			}
			else if (c > '9' || c < '0')
			{
				if (!JSON.IgnoreChar(c))
				{
					result = 0.0;
					return false;
				}
				do
				{
					num++;
				}
				while (num < end && JSON.IgnoreChar(c = s[num]));
				if (num >= end)
				{
					return false;
				}
				if (c == '-')
				{
					num2 = -1;
					num++;
				}
				else
				{
					num2 = 1;
				}
			}
			else
			{
				num = begin + 1;
				result = 10.0 * result + (double)(c - '0');
				num2 = 1;
			}
			int i = num;
			while (i < end)
			{
				c = s[i];
				if (c > '9' || c < '0')
				{
					if (c == '.')
					{
						i++;
						long num3 = 0L;
						int num4 = i;
						double num5 = 0.0;
						while (i < end)
						{
							c = s[i];
							if (c > '9' || c < '0')
							{
								if (!JSON.IgnoreChar(c))
								{
									if (c != 'e' && c != 'E')
									{
										result = 0.0;
										return false;
									}
									num4 = i - num4;
									int num6 = 1;
									int num7 = 0;
									for (i++; i < end; i++)
									{
										c = s[i];
										if ((c > '9' || c < '0') && c == '-')
										{
											num6 = -1;
										}
										else
										{
											num7 = 10 * num7 + (int)(c - '0');
										}
									}
									num5 = JSON._doubleExpLookup[num7] * (double)num6;
								}
								else
								{
									num4 = i - num4;
								}
								IL_1A3:
								double num8 = (double)num3;
								if (num4 < JSON._powLookup.Length)
								{
									num8 /= (double)JSON._powLookup[num4];
								}
								else
								{
									num8 /= (double)JSON._powLookup[JSON._powLookup.Length - 1];
								}
								result += num8;
								result *= (double)num2;
								if (num5 > 0.0)
								{
									result *= num5;
								}
								else if (num5 < 0.0)
								{
									result /= -num5;
								}
								return true;
							}
							num3 = 10L * num3 + (long)(c - '0');
							i++;
						}
						num4 = i - num4;
						goto IL_1A3;
					}
					result = 0.0;
					return false;
				}
				else
				{
					result = 10.0 * result + (double)(c - '0');
					i++;
				}
			}
			result *= (double)num2;
			return true;
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x00059064 File Offset: 0x00057264
		private static double[] GetDoubleExponents()
		{
			int num = 309;
			double[] array = new double[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = Math.Pow(10.0, (double)i);
			}
			return array;
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x000590A4 File Offset: 0x000572A4
		private static double ParseNumber(JSON.ParseContext context)
		{
			JSON.EatWhitespace(context);
			int lastIndexOfNumber = JSON.GetLastIndexOfNumber(context);
			int index = context.index;
			context.index = lastIndexOfNumber + 1;
			double result = 0.0;
			context.success = JSON.TryParseDoubleFastStream(context.json, index, lastIndexOfNumber + 1, out result);
			return result;
		}

		// Token: 0x06001577 RID: 5495 RVA: 0x000590F0 File Offset: 0x000572F0
		private static int GetLastIndexOfNumber(JSON.ParseContext context)
		{
			int i;
			for (i = context.index; i < context.len; i++)
			{
				if ("0123456789+-.eE".IndexOf(context.json[i]) == -1)
				{
					break;
				}
			}
			return i - 1;
		}

		// Token: 0x06001578 RID: 5496 RVA: 0x00059140 File Offset: 0x00057340
		private static void EatWhitespace(JSON.ParseContext context)
		{
			while (context.index < context.len)
			{
				if (" \t\n\r".IndexOf(context.json[context.index]) == -1)
				{
					break;
				}
				context.index++;
			}
		}

		// Token: 0x06001579 RID: 5497 RVA: 0x00059198 File Offset: 0x00057398
		private static JSON.Token LookAhead(JSON.ParseContext context)
		{
			int index = context.index;
			JSON.Token result = JSON.NextToken(context);
			context.index = index;
			return result;
		}

		// Token: 0x0600157A RID: 5498 RVA: 0x000591BC File Offset: 0x000573BC
		private static JSON.Token NextToken(JSON.ParseContext context)
		{
			JSON.EatWhitespace(context);
			if (context.index == context.len)
			{
				return JSON.Token.None;
			}
			char c = context.json[context.index];
			context.index++;
			char c2 = c;
			switch (c2)
			{
			case '"':
				return JSON.Token.String;
			default:
				switch (c2)
				{
				case '[':
					return JSON.Token.SquaredOpen;
				default:
				{
					switch (c2)
					{
					case '{':
						return JSON.Token.CurlyOpen;
					case '}':
						return JSON.Token.CurlyClose;
					}
					context.index--;
					int num = context.len - context.index;
					if (num >= 5 && context.json[context.index] == 'f' && context.json[context.index + 1] == 'a' && context.json[context.index + 2] == 'l' && context.json[context.index + 3] == 's' && context.json[context.index + 4] == 'e')
					{
						context.index += 5;
						return JSON.Token.False;
					}
					if (num >= 4 && context.json[context.index] == 't' && context.json[context.index + 1] == 'r' && context.json[context.index + 2] == 'u' && context.json[context.index + 3] == 'e')
					{
						context.index += 4;
						return JSON.Token.True;
					}
					if (num >= 4 && context.json[context.index] == 'n' && context.json[context.index + 1] == 'u' && context.json[context.index + 2] == 'l' && context.json[context.index + 3] == 'l')
					{
						context.index += 4;
						return JSON.Token.Null;
					}
					return JSON.Token.None;
				}
				case ']':
					return JSON.Token.SquaredClose;
				}
				break;
			case ',':
				return JSON.Token.Comma;
			case '-':
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
				return JSON.Token.Number;
			case ':':
				return JSON.Token.Colon;
			}
		}

		// Token: 0x0600157B RID: 5499 RVA: 0x00059464 File Offset: 0x00057664
		private static bool SerializeObject(object obj, StringBuilder builder)
		{
			IDictionaryEnumerator dictionaryEnumerator = AOT.GetDictionaryEnumerator(obj);
			if (dictionaryEnumerator == null)
			{
				Debug.LogError("Object does not implement IDictionaryEnumerator interface: " + obj.GetType(), new object[0]);
				return false;
			}
			builder.Append("{");
			bool flag = true;
			bool result = true;
			while (dictionaryEnumerator.MoveNext())
			{
				string aString = dictionaryEnumerator.Key.ToString();
				object value = dictionaryEnumerator.Value;
				if (!flag)
				{
					builder.Append(",");
				}
				JSON.SerializeString(aString, builder);
				builder.Append(":");
				if (!JSON.SerializeValue(value, builder))
				{
					builder.Append("null");
					result = false;
				}
				flag = false;
			}
			if (dictionaryEnumerator is IDisposable)
			{
				IDisposable disposable = (IDisposable)dictionaryEnumerator;
				disposable.Dispose();
			}
			builder.Append("}");
			return result;
		}

		// Token: 0x0600157C RID: 5500 RVA: 0x00059538 File Offset: 0x00057738
		private static bool SerializeArray(object arr, StringBuilder builder)
		{
			IEnumerator enumerator = AOT.GetEnumerator(arr);
			if (enumerator == null)
			{
				Debug.LogError("Object does not implement IEnumerable interface: " + arr.GetType(), new object[0]);
				return false;
			}
			builder.Append("[");
			bool result = true;
			bool flag = true;
			while (enumerator.MoveNext())
			{
				object value = enumerator.Current;
				if (!flag)
				{
					builder.Append(",");
				}
				if (!JSON.SerializeValue(value, builder))
				{
					builder.Append("null");
					result = false;
				}
				flag = false;
			}
			if (enumerator is IDisposable)
			{
				IDisposable disposable = (IDisposable)enumerator;
				disposable.Dispose();
			}
			builder.Append("]");
			return result;
		}

		// Token: 0x0600157D RID: 5501 RVA: 0x000595EC File Offset: 0x000577EC
		private static bool SerializeValue(object value, StringBuilder builder)
		{
			if (value == null)
			{
				builder.Append("null");
				return true;
			}
			if (value is JSON.Fragment)
			{
				JSON.Fragment fragment = (JSON.Fragment)value;
				builder.Append(fragment.JsonString);
				return true;
			}
			if (value is string)
			{
				JSON.SerializeString((string)value, builder);
				return true;
			}
			if (value is IDictionary)
			{
				return JSON.SerializeObject(value, builder);
			}
			if (value is ICollection)
			{
				return JSON.SerializeArray(value, builder);
			}
			if (value is Enum)
			{
				object obj = Convert.ChangeType(value, typeof(int));
				JSON.SerializeNumber(obj.ToString(), builder);
				return true;
			}
			if (value is bool)
			{
				bool flag = (bool)value;
				builder.Append((!flag) ? "false" : "true");
				return true;
			}
			if (JSON.IsNumeric(value))
			{
				JSON.SerializeNumber(value.ToString(), builder);
				return true;
			}
			Debug.LogError("Failed to serialize type: " + value.GetType(), new object[0]);
			return false;
		}

		// Token: 0x0600157E RID: 5502 RVA: 0x000596FC File Offset: 0x000578FC
		private static void SerializeString(string aString, StringBuilder builder)
		{
			builder.Append("\"");
			foreach (char c in aString.ToCharArray())
			{
				if (c == '"')
				{
					builder.Append("\\\"");
				}
				else if (c == '\\')
				{
					builder.Append("\\\\");
				}
				else if (c == '\b')
				{
					builder.Append("\\b");
				}
				else if (c == '\f')
				{
					builder.Append("\\f");
				}
				else if (c == '\n')
				{
					builder.Append("\\n");
				}
				else if (c == '\r')
				{
					builder.Append("\\r");
				}
				else if (c == '\t')
				{
					builder.Append("\\t");
				}
				else
				{
					int num = (int)c;
					if (num >= 32 && num <= 126)
					{
						builder.Append(c);
					}
					else
					{
						builder.AppendFormat("\\u{0:X4}", num);
					}
				}
			}
			builder.Append("\"");
		}

		// Token: 0x0600157F RID: 5503 RVA: 0x00059820 File Offset: 0x00057A20
		private static void SerializeNumber(string number, StringBuilder builder)
		{
			builder.Append(number);
		}

		// Token: 0x06001580 RID: 5504 RVA: 0x0005982C File Offset: 0x00057A2C
		private static bool IsNumeric(object o)
		{
			double num;
			return o != null && double.TryParse(o.ToString(), out num);
		}

		// Token: 0x04000DF0 RID: 3568
		private const string kNumbers = "0123456789+-.eE";

		// Token: 0x04000DF1 RID: 3569
		private static object kTrue = true;

		// Token: 0x04000DF2 RID: 3570
		private static object kFalse = false;

		// Token: 0x04000DF3 RID: 3571
		private static readonly long[] _powLookup = new long[]
		{
			1L,
			10L,
			100L,
			1000L,
			10000L,
			100000L,
			1000000L,
			10000000L,
			100000000L,
			1000000000L,
			10000000000L,
			100000000000L,
			1000000000000L,
			10000000000000L,
			100000000000000L,
			1000000000000000L,
			10000000000000000L,
			100000000000000000L,
			1000000000000000000L
		};

		// Token: 0x04000DF4 RID: 3572
		private static readonly double[] _doubleExpLookup = JSON.GetDoubleExponents();

		// Token: 0x02000368 RID: 872
		public class Fragment
		{
			// Token: 0x06001581 RID: 5505 RVA: 0x00059850 File Offset: 0x00057A50
			public Fragment(string json)
			{
				this.JsonString = json;
			}

			// Token: 0x1700023E RID: 574
			// (get) Token: 0x06001582 RID: 5506 RVA: 0x00059860 File Offset: 0x00057A60
			// (set) Token: 0x06001583 RID: 5507 RVA: 0x00059868 File Offset: 0x00057A68
			public string JsonString { get; private set; }
		}

		// Token: 0x02000369 RID: 873
		private enum Token
		{
			// Token: 0x04000DF7 RID: 3575
			None,
			// Token: 0x04000DF8 RID: 3576
			CurlyOpen,
			// Token: 0x04000DF9 RID: 3577
			CurlyClose,
			// Token: 0x04000DFA RID: 3578
			SquaredOpen,
			// Token: 0x04000DFB RID: 3579
			SquaredClose,
			// Token: 0x04000DFC RID: 3580
			Colon,
			// Token: 0x04000DFD RID: 3581
			Comma,
			// Token: 0x04000DFE RID: 3582
			String,
			// Token: 0x04000DFF RID: 3583
			Number,
			// Token: 0x04000E00 RID: 3584
			True,
			// Token: 0x04000E01 RID: 3585
			False,
			// Token: 0x04000E02 RID: 3586
			Null
		}

		// Token: 0x0200036A RID: 874
		private class ParseContext
		{
			// Token: 0x04000E03 RID: 3587
			public string json;

			// Token: 0x04000E04 RID: 3588
			public int index;

			// Token: 0x04000E05 RID: 3589
			public int len;

			// Token: 0x04000E06 RID: 3590
			public bool success = true;

			// Token: 0x04000E07 RID: 3591
			public StringBuilder sb;
		}
	}
}
