using System;
using System.Collections;
using System.IO;
using System.Text;

namespace ChartboostSDK
{
	// Token: 0x02000271 RID: 625
	public static class CBJSON
	{
		// Token: 0x06000BBF RID: 3007 RVA: 0x00026F40 File Offset: 0x00025140
		public static object Deserialize(string json)
		{
			if (json == null)
			{
				return null;
			}
			return CBJSON.Parser.Parse(json);
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x00026F50 File Offset: 0x00025150
		public static string Serialize(object obj)
		{
			return CBJSON.Serializer.Serialize(obj);
		}

		// Token: 0x02000272 RID: 626
		private sealed class Parser : IDisposable
		{
			// Token: 0x06000BC1 RID: 3009 RVA: 0x00026F58 File Offset: 0x00025158
			private Parser(string jsonString)
			{
				this.json = new StringReader(jsonString);
			}

			// Token: 0x06000BC2 RID: 3010 RVA: 0x00026F6C File Offset: 0x0002516C
			public static bool IsWordBreak(char c)
			{
				return char.IsWhiteSpace(c) || "{}[],:\"".IndexOf(c) != -1;
			}

			// Token: 0x06000BC3 RID: 3011 RVA: 0x00026F90 File Offset: 0x00025190
			public static object Parse(string jsonString)
			{
				object result;
				using (CBJSON.Parser parser = new CBJSON.Parser(jsonString))
				{
					result = parser.ParseValue();
				}
				return result;
			}

			// Token: 0x06000BC4 RID: 3012 RVA: 0x00026FE0 File Offset: 0x000251E0
			public void Dispose()
			{
				this.json.Dispose();
				this.json = null;
			}

			// Token: 0x06000BC5 RID: 3013 RVA: 0x00026FF4 File Offset: 0x000251F4
			private Hashtable ParseObject()
			{
				Hashtable hashtable = new Hashtable();
				this.json.Read();
				for (;;)
				{
					CBJSON.Parser.TOKEN nextToken = this.NextToken;
					switch (nextToken)
					{
					case CBJSON.Parser.TOKEN.NONE:
						goto IL_37;
					default:
						if (nextToken != CBJSON.Parser.TOKEN.COMMA)
						{
							string text = this.ParseString();
							if (text == null)
							{
								goto Block_2;
							}
							if (this.NextToken != CBJSON.Parser.TOKEN.COLON)
							{
								goto Block_3;
							}
							this.json.Read();
							hashtable[text] = this.ParseValue();
						}
						break;
					case CBJSON.Parser.TOKEN.CURLY_CLOSE:
						return hashtable;
					}
				}
				IL_37:
				return null;
				Block_2:
				return null;
				Block_3:
				return null;
			}

			// Token: 0x06000BC6 RID: 3014 RVA: 0x00027080 File Offset: 0x00025280
			private ArrayList ParseArray()
			{
				ArrayList arrayList = new ArrayList();
				this.json.Read();
				bool flag = true;
				while (flag)
				{
					CBJSON.Parser.TOKEN nextToken = this.NextToken;
					CBJSON.Parser.TOKEN token = nextToken;
					switch (token)
					{
					case CBJSON.Parser.TOKEN.SQUARED_CLOSE:
						flag = false;
						break;
					default:
					{
						if (token == CBJSON.Parser.TOKEN.NONE)
						{
							return null;
						}
						object value = this.ParseByToken(nextToken);
						arrayList.Add(value);
						break;
					}
					case CBJSON.Parser.TOKEN.COMMA:
						break;
					}
				}
				return arrayList;
			}

			// Token: 0x06000BC7 RID: 3015 RVA: 0x000270FC File Offset: 0x000252FC
			private object ParseValue()
			{
				CBJSON.Parser.TOKEN nextToken = this.NextToken;
				return this.ParseByToken(nextToken);
			}

			// Token: 0x06000BC8 RID: 3016 RVA: 0x00027118 File Offset: 0x00025318
			private object ParseByToken(CBJSON.Parser.TOKEN token)
			{
				switch (token)
				{
				case CBJSON.Parser.TOKEN.CURLY_OPEN:
					return this.ParseObject();
				case CBJSON.Parser.TOKEN.SQUARED_OPEN:
					return this.ParseArray();
				case CBJSON.Parser.TOKEN.STRING:
					return this.ParseString();
				case CBJSON.Parser.TOKEN.NUMBER:
					return this.ParseNumber();
				case CBJSON.Parser.TOKEN.TRUE:
					return true;
				case CBJSON.Parser.TOKEN.FALSE:
					return false;
				case CBJSON.Parser.TOKEN.NULL:
					return null;
				}
				return null;
			}

			// Token: 0x06000BC9 RID: 3017 RVA: 0x00027190 File Offset: 0x00025390
			private string ParseString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				this.json.Read();
				bool flag = true;
				while (flag)
				{
					if (this.json.Peek() == -1)
					{
						break;
					}
					char nextChar = this.NextChar;
					char c = nextChar;
					if (c != '"')
					{
						if (c != '\\')
						{
							stringBuilder.Append(nextChar);
						}
						else if (this.json.Peek() == -1)
						{
							flag = false;
						}
						else
						{
							nextChar = this.NextChar;
							char c2 = nextChar;
							switch (c2)
							{
							case 'n':
								stringBuilder.Append('\n');
								break;
							default:
								if (c2 != '"' && c2 != '/' && c2 != '\\')
								{
									if (c2 != 'b')
									{
										if (c2 == 'f')
										{
											stringBuilder.Append('\f');
										}
									}
									else
									{
										stringBuilder.Append('\b');
									}
								}
								else
								{
									stringBuilder.Append(nextChar);
								}
								break;
							case 'r':
								stringBuilder.Append('\r');
								break;
							case 't':
								stringBuilder.Append('\t');
								break;
							case 'u':
							{
								char[] array = new char[4];
								for (int i = 0; i < 4; i++)
								{
									array[i] = this.NextChar;
								}
								stringBuilder.Append((char)Convert.ToInt32(new string(array), 16));
								break;
							}
							}
						}
					}
					else
					{
						flag = false;
					}
				}
				return stringBuilder.ToString();
			}

			// Token: 0x06000BCA RID: 3018 RVA: 0x00027328 File Offset: 0x00025528
			private object ParseNumber()
			{
				string nextWord = this.NextWord;
				if (nextWord.IndexOf('.') == -1)
				{
					long num;
					long.TryParse(nextWord, out num);
					return num;
				}
				double num2;
				double.TryParse(nextWord, out num2);
				return num2;
			}

			// Token: 0x06000BCB RID: 3019 RVA: 0x0002736C File Offset: 0x0002556C
			private void EatWhitespace()
			{
				while (char.IsWhiteSpace(this.PeekChar))
				{
					this.json.Read();
					if (this.json.Peek() == -1)
					{
						break;
					}
				}
			}

			// Token: 0x170000B0 RID: 176
			// (get) Token: 0x06000BCC RID: 3020 RVA: 0x000273A8 File Offset: 0x000255A8
			private char PeekChar
			{
				get
				{
					return Convert.ToChar(this.json.Peek());
				}
			}

			// Token: 0x170000B1 RID: 177
			// (get) Token: 0x06000BCD RID: 3021 RVA: 0x000273BC File Offset: 0x000255BC
			private char NextChar
			{
				get
				{
					return Convert.ToChar(this.json.Read());
				}
			}

			// Token: 0x170000B2 RID: 178
			// (get) Token: 0x06000BCE RID: 3022 RVA: 0x000273D0 File Offset: 0x000255D0
			private string NextWord
			{
				get
				{
					StringBuilder stringBuilder = new StringBuilder();
					while (!CBJSON.Parser.IsWordBreak(this.PeekChar))
					{
						stringBuilder.Append(this.NextChar);
						if (this.json.Peek() == -1)
						{
							break;
						}
					}
					return stringBuilder.ToString();
				}
			}

			// Token: 0x170000B3 RID: 179
			// (get) Token: 0x06000BCF RID: 3023 RVA: 0x00027424 File Offset: 0x00025624
			private CBJSON.Parser.TOKEN NextToken
			{
				get
				{
					this.EatWhitespace();
					if (this.json.Peek() == -1)
					{
						return CBJSON.Parser.TOKEN.NONE;
					}
					char peekChar = this.PeekChar;
					switch (peekChar)
					{
					case '"':
						return CBJSON.Parser.TOKEN.STRING;
					default:
						switch (peekChar)
						{
						case '[':
							return CBJSON.Parser.TOKEN.SQUARED_OPEN;
						default:
						{
							switch (peekChar)
							{
							case '{':
								return CBJSON.Parser.TOKEN.CURLY_OPEN;
							case '}':
								this.json.Read();
								return CBJSON.Parser.TOKEN.CURLY_CLOSE;
							}
							string nextWord = this.NextWord;
							switch (nextWord)
							{
							case "false":
								return CBJSON.Parser.TOKEN.FALSE;
							case "true":
								return CBJSON.Parser.TOKEN.TRUE;
							case "null":
								return CBJSON.Parser.TOKEN.NULL;
							}
							return CBJSON.Parser.TOKEN.NONE;
						}
						case ']':
							this.json.Read();
							return CBJSON.Parser.TOKEN.SQUARED_CLOSE;
						}
						break;
					case ',':
						this.json.Read();
						return CBJSON.Parser.TOKEN.COMMA;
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
						return CBJSON.Parser.TOKEN.NUMBER;
					case ':':
						return CBJSON.Parser.TOKEN.COLON;
					}
				}
			}

			// Token: 0x0400082A RID: 2090
			private const string WORD_BREAK = "{}[],:\"";

			// Token: 0x0400082B RID: 2091
			private StringReader json;

			// Token: 0x02000273 RID: 627
			private enum TOKEN
			{
				// Token: 0x0400082E RID: 2094
				NONE,
				// Token: 0x0400082F RID: 2095
				CURLY_OPEN,
				// Token: 0x04000830 RID: 2096
				CURLY_CLOSE,
				// Token: 0x04000831 RID: 2097
				SQUARED_OPEN,
				// Token: 0x04000832 RID: 2098
				SQUARED_CLOSE,
				// Token: 0x04000833 RID: 2099
				COLON,
				// Token: 0x04000834 RID: 2100
				COMMA,
				// Token: 0x04000835 RID: 2101
				STRING,
				// Token: 0x04000836 RID: 2102
				NUMBER,
				// Token: 0x04000837 RID: 2103
				TRUE,
				// Token: 0x04000838 RID: 2104
				FALSE,
				// Token: 0x04000839 RID: 2105
				NULL
			}
		}

		// Token: 0x02000274 RID: 628
		private sealed class Serializer
		{
			// Token: 0x06000BD0 RID: 3024 RVA: 0x0002759C File Offset: 0x0002579C
			private Serializer()
			{
				this.builder = new StringBuilder();
			}

			// Token: 0x06000BD1 RID: 3025 RVA: 0x000275B0 File Offset: 0x000257B0
			public static string Serialize(object obj)
			{
				CBJSON.Serializer serializer = new CBJSON.Serializer();
				serializer.SerializeValue(obj);
				return serializer.builder.ToString();
			}

			// Token: 0x06000BD2 RID: 3026 RVA: 0x000275D8 File Offset: 0x000257D8
			private void SerializeValue(object val)
			{
				string str;
				ArrayList anArray;
				Hashtable obj;
				if (val == null)
				{
					this.builder.Append("null");
				}
				else if ((str = (val as string)) != null)
				{
					this.SerializeString(str);
				}
				else if (val is bool)
				{
					this.builder.Append((!(bool)val) ? "false" : "true");
				}
				else if ((anArray = (val as ArrayList)) != null)
				{
					this.SerializeArray(anArray);
				}
				else if ((obj = (val as Hashtable)) != null)
				{
					this.SerializeObject(obj);
				}
				else if (val is char)
				{
					this.SerializeString(new string((char)val, 1));
				}
				else
				{
					this.SerializeOther(val);
				}
			}

			// Token: 0x06000BD3 RID: 3027 RVA: 0x000276AC File Offset: 0x000258AC
			private void SerializeObject(Hashtable obj)
			{
				bool flag = true;
				this.builder.Append('{');
				foreach (object obj2 in obj)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
					if (!flag)
					{
						this.builder.Append(',');
					}
					this.SerializeString(dictionaryEntry.Key.ToString());
					this.builder.Append(':');
					this.SerializeValue(dictionaryEntry.Value);
					flag = false;
				}
				this.builder.Append('}');
			}

			// Token: 0x06000BD4 RID: 3028 RVA: 0x00027770 File Offset: 0x00025970
			private void SerializeArray(ArrayList anArray)
			{
				this.builder.Append('[');
				bool flag = true;
				for (int i = 0; i < anArray.Count; i++)
				{
					object val = anArray[i];
					if (!flag)
					{
						this.builder.Append(',');
					}
					this.SerializeValue(val);
					flag = false;
				}
				this.builder.Append(']');
			}

			// Token: 0x06000BD5 RID: 3029 RVA: 0x000277D8 File Offset: 0x000259D8
			private void SerializeString(string str)
			{
				this.builder.Append('"');
				foreach (char c in str.ToCharArray())
				{
					char c2 = c;
					switch (c2)
					{
					case '\b':
						this.builder.Append("\\b");
						break;
					case '\t':
						this.builder.Append("\\t");
						break;
					case '\n':
						this.builder.Append("\\n");
						break;
					default:
						if (c2 != '"')
						{
							if (c2 != '\\')
							{
								int num = Convert.ToInt32(c);
								if (num >= 32 && num <= 126)
								{
									this.builder.Append(c);
								}
								else
								{
									this.builder.Append("\\u");
									this.builder.Append(num.ToString("x4"));
								}
							}
							else
							{
								this.builder.Append("\\\\");
							}
						}
						else
						{
							this.builder.Append("\\\"");
						}
						break;
					case '\f':
						this.builder.Append("\\f");
						break;
					case '\r':
						this.builder.Append("\\r");
						break;
					}
				}
				this.builder.Append('"');
			}

			// Token: 0x06000BD6 RID: 3030 RVA: 0x0002794C File Offset: 0x00025B4C
			private void SerializeOther(object val)
			{
				if (val is float)
				{
					this.builder.Append(((float)val).ToString("R"));
				}
				else if (val is int || val is uint || val is long || val is sbyte || val is byte || val is short || val is ushort || val is ulong)
				{
					this.builder.Append(val);
				}
				else if (val is double || val is decimal)
				{
					this.builder.Append(Convert.ToDouble(val).ToString("R"));
				}
				else
				{
					this.SerializeString(val.ToString());
				}
			}

			// Token: 0x0400083A RID: 2106
			private StringBuilder builder;
		}
	}
}
