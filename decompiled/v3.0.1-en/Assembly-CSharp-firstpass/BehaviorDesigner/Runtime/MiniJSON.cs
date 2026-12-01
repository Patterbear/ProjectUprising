using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000238 RID: 568
	public static class MiniJSON
	{
		// Token: 0x06000A50 RID: 2640 RVA: 0x00022EA4 File Offset: 0x000210A4
		public static object Deserialize(string json)
		{
			if (json == null)
			{
				return null;
			}
			return MiniJSON.Parser.Parse(json);
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x00022EB4 File Offset: 0x000210B4
		public static string Serialize(object obj)
		{
			return MiniJSON.Serializer.Serialize(obj);
		}

		// Token: 0x02000239 RID: 569
		private sealed class Parser : IDisposable
		{
			// Token: 0x06000A52 RID: 2642 RVA: 0x00022EBC File Offset: 0x000210BC
			private Parser(string jsonString)
			{
				this.json = new StringReader(jsonString);
			}

			// Token: 0x06000A53 RID: 2643 RVA: 0x00022ED0 File Offset: 0x000210D0
			public static bool IsWordBreak(char c)
			{
				return char.IsWhiteSpace(c) || "{}[],:\"".IndexOf(c) != -1;
			}

			// Token: 0x06000A54 RID: 2644 RVA: 0x00022EF4 File Offset: 0x000210F4
			public static object Parse(string jsonString)
			{
				object result;
				using (MiniJSON.Parser parser = new MiniJSON.Parser(jsonString))
				{
					result = parser.ParseValue();
				}
				return result;
			}

			// Token: 0x06000A55 RID: 2645 RVA: 0x00022F44 File Offset: 0x00021144
			public void Dispose()
			{
				this.json.Dispose();
				this.json = null;
			}

			// Token: 0x06000A56 RID: 2646 RVA: 0x00022F58 File Offset: 0x00021158
			private Dictionary<string, object> ParseObject()
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				this.json.Read();
				for (;;)
				{
					MiniJSON.Parser.TOKEN nextToken = this.NextToken;
					switch (nextToken)
					{
					case MiniJSON.Parser.TOKEN.NONE:
						goto IL_37;
					default:
						if (nextToken != MiniJSON.Parser.TOKEN.COMMA)
						{
							string text = this.ParseString();
							if (text == null)
							{
								goto Block_2;
							}
							if (this.NextToken != MiniJSON.Parser.TOKEN.COLON)
							{
								goto Block_3;
							}
							this.json.Read();
							dictionary[text] = this.ParseValue();
						}
						break;
					case MiniJSON.Parser.TOKEN.CURLY_CLOSE:
						return dictionary;
					}
				}
				IL_37:
				return null;
				Block_2:
				return null;
				Block_3:
				return null;
			}

			// Token: 0x06000A57 RID: 2647 RVA: 0x00022FE4 File Offset: 0x000211E4
			private List<object> ParseArray()
			{
				List<object> list = new List<object>();
				this.json.Read();
				bool flag = true;
				while (flag)
				{
					MiniJSON.Parser.TOKEN nextToken = this.NextToken;
					MiniJSON.Parser.TOKEN token = nextToken;
					switch (token)
					{
					case MiniJSON.Parser.TOKEN.SQUARED_CLOSE:
						flag = false;
						break;
					default:
					{
						if (token == MiniJSON.Parser.TOKEN.NONE)
						{
							return null;
						}
						object item = this.ParseByToken(nextToken);
						list.Add(item);
						break;
					}
					case MiniJSON.Parser.TOKEN.COMMA:
						break;
					}
				}
				return list;
			}

			// Token: 0x06000A58 RID: 2648 RVA: 0x00023060 File Offset: 0x00021260
			private object ParseValue()
			{
				MiniJSON.Parser.TOKEN nextToken = this.NextToken;
				return this.ParseByToken(nextToken);
			}

			// Token: 0x06000A59 RID: 2649 RVA: 0x0002307C File Offset: 0x0002127C
			private object ParseByToken(MiniJSON.Parser.TOKEN token)
			{
				switch (token)
				{
				case MiniJSON.Parser.TOKEN.CURLY_OPEN:
					return this.ParseObject();
				case MiniJSON.Parser.TOKEN.SQUARED_OPEN:
					return this.ParseArray();
				case MiniJSON.Parser.TOKEN.STRING:
					return this.ParseString();
				case MiniJSON.Parser.TOKEN.NUMBER:
					return this.ParseNumber();
				case MiniJSON.Parser.TOKEN.TRUE:
					return true;
				case MiniJSON.Parser.TOKEN.FALSE:
					return false;
				case MiniJSON.Parser.TOKEN.NULL:
					return null;
				}
				return null;
			}

			// Token: 0x06000A5A RID: 2650 RVA: 0x000230F4 File Offset: 0x000212F4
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

			// Token: 0x06000A5B RID: 2651 RVA: 0x0002328C File Offset: 0x0002148C
			private object ParseNumber()
			{
				string nextWord = this.NextWord;
				if (nextWord.IndexOf('.') == -1)
				{
					long num;
					long.TryParse(nextWord, NumberStyles.Any, CultureInfo.InvariantCulture, out num);
					return num;
				}
				double num2;
				double.TryParse(nextWord, NumberStyles.Any, CultureInfo.InvariantCulture, out num2);
				return num2;
			}

			// Token: 0x06000A5C RID: 2652 RVA: 0x000232E4 File Offset: 0x000214E4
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

			// Token: 0x17000083 RID: 131
			// (get) Token: 0x06000A5D RID: 2653 RVA: 0x00023320 File Offset: 0x00021520
			private char PeekChar
			{
				get
				{
					return Convert.ToChar(this.json.Peek());
				}
			}

			// Token: 0x17000084 RID: 132
			// (get) Token: 0x06000A5E RID: 2654 RVA: 0x00023334 File Offset: 0x00021534
			private char NextChar
			{
				get
				{
					return Convert.ToChar(this.json.Read());
				}
			}

			// Token: 0x17000085 RID: 133
			// (get) Token: 0x06000A5F RID: 2655 RVA: 0x00023348 File Offset: 0x00021548
			private string NextWord
			{
				get
				{
					StringBuilder stringBuilder = new StringBuilder();
					while (!MiniJSON.Parser.IsWordBreak(this.PeekChar))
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

			// Token: 0x17000086 RID: 134
			// (get) Token: 0x06000A60 RID: 2656 RVA: 0x0002339C File Offset: 0x0002159C
			private MiniJSON.Parser.TOKEN NextToken
			{
				get
				{
					this.EatWhitespace();
					if (this.json.Peek() == -1)
					{
						return MiniJSON.Parser.TOKEN.NONE;
					}
					char peekChar = this.PeekChar;
					switch (peekChar)
					{
					case '"':
						return MiniJSON.Parser.TOKEN.STRING;
					default:
						switch (peekChar)
						{
						case '[':
							return MiniJSON.Parser.TOKEN.SQUARED_OPEN;
						default:
						{
							switch (peekChar)
							{
							case '{':
								return MiniJSON.Parser.TOKEN.CURLY_OPEN;
							case '}':
								this.json.Read();
								return MiniJSON.Parser.TOKEN.CURLY_CLOSE;
							}
							string nextWord = this.NextWord;
							switch (nextWord)
							{
							case "false":
								return MiniJSON.Parser.TOKEN.FALSE;
							case "true":
								return MiniJSON.Parser.TOKEN.TRUE;
							case "null":
								return MiniJSON.Parser.TOKEN.NULL;
							}
							return MiniJSON.Parser.TOKEN.NONE;
						}
						case ']':
							this.json.Read();
							return MiniJSON.Parser.TOKEN.SQUARED_CLOSE;
						}
						break;
					case ',':
						this.json.Read();
						return MiniJSON.Parser.TOKEN.COMMA;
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
						return MiniJSON.Parser.TOKEN.NUMBER;
					case ':':
						return MiniJSON.Parser.TOKEN.COLON;
					}
				}
			}

			// Token: 0x040007A9 RID: 1961
			private const string WORD_BREAK = "{}[],:\"";

			// Token: 0x040007AA RID: 1962
			private StringReader json;

			// Token: 0x0200023A RID: 570
			private enum TOKEN
			{
				// Token: 0x040007AD RID: 1965
				NONE,
				// Token: 0x040007AE RID: 1966
				CURLY_OPEN,
				// Token: 0x040007AF RID: 1967
				CURLY_CLOSE,
				// Token: 0x040007B0 RID: 1968
				SQUARED_OPEN,
				// Token: 0x040007B1 RID: 1969
				SQUARED_CLOSE,
				// Token: 0x040007B2 RID: 1970
				COLON,
				// Token: 0x040007B3 RID: 1971
				COMMA,
				// Token: 0x040007B4 RID: 1972
				STRING,
				// Token: 0x040007B5 RID: 1973
				NUMBER,
				// Token: 0x040007B6 RID: 1974
				TRUE,
				// Token: 0x040007B7 RID: 1975
				FALSE,
				// Token: 0x040007B8 RID: 1976
				NULL
			}
		}

		// Token: 0x0200023B RID: 571
		private sealed class Serializer
		{
			// Token: 0x06000A61 RID: 2657 RVA: 0x00023514 File Offset: 0x00021714
			private Serializer()
			{
				this.builder = new StringBuilder();
			}

			// Token: 0x06000A62 RID: 2658 RVA: 0x00023528 File Offset: 0x00021728
			public static string Serialize(object obj)
			{
				MiniJSON.Serializer serializer = new MiniJSON.Serializer();
				serializer.SerializeValue(obj, 1);
				return serializer.builder.ToString();
			}

			// Token: 0x06000A63 RID: 2659 RVA: 0x00023550 File Offset: 0x00021750
			private void SerializeValue(object value, int indentationLevel)
			{
				string str;
				IList anArray;
				IDictionary obj;
				if (value == null)
				{
					this.builder.Append("null");
				}
				else if ((str = (value as string)) != null)
				{
					this.SerializeString(str);
				}
				else if (value is bool)
				{
					this.builder.Append((!(bool)value) ? "false" : "true");
				}
				else if ((anArray = (value as IList)) != null)
				{
					this.SerializeArray(anArray, indentationLevel);
				}
				else if ((obj = (value as IDictionary)) != null)
				{
					this.SerializeObject(obj, indentationLevel);
				}
				else if (value is char)
				{
					this.SerializeString(new string((char)value, 1));
				}
				else
				{
					this.SerializeOther(value);
				}
			}

			// Token: 0x06000A64 RID: 2660 RVA: 0x00023628 File Offset: 0x00021828
			private void SerializeObject(IDictionary obj, int indentationLevel)
			{
				bool flag = true;
				this.builder.Append('{');
				this.builder.Append('\n');
				for (int i = 0; i < indentationLevel; i++)
				{
					this.builder.Append('\t');
				}
				foreach (object obj2 in obj.Keys)
				{
					if (!flag)
					{
						this.builder.Append(',');
						this.builder.Append('\n');
						for (int j = 0; j < indentationLevel; j++)
						{
							this.builder.Append('\t');
						}
					}
					this.SerializeString(obj2.ToString());
					this.builder.Append(':');
					indentationLevel++;
					this.SerializeValue(obj[obj2], indentationLevel);
					indentationLevel--;
					flag = false;
				}
				this.builder.Append('\n');
				for (int k = 0; k < indentationLevel - 1; k++)
				{
					this.builder.Append('\t');
				}
				this.builder.Append('}');
			}

			// Token: 0x06000A65 RID: 2661 RVA: 0x00023788 File Offset: 0x00021988
			private void SerializeArray(IList anArray, int indentationLevel)
			{
				this.builder.Append('[');
				bool flag = true;
				for (int i = 0; i < anArray.Count; i++)
				{
					object value = anArray[i];
					if (!flag)
					{
						this.builder.Append(',');
					}
					this.SerializeValue(value, indentationLevel);
					flag = false;
				}
				this.builder.Append(']');
			}

			// Token: 0x06000A66 RID: 2662 RVA: 0x000237F0 File Offset: 0x000219F0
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

			// Token: 0x06000A67 RID: 2663 RVA: 0x00023964 File Offset: 0x00021B64
			private void SerializeOther(object value)
			{
				if (value is float)
				{
					this.builder.Append(((float)value).ToString("R", CultureInfo.InvariantCulture));
				}
				else if (value is int || value is uint || value is long || value is sbyte || value is byte || value is short || value is ushort || value is ulong)
				{
					this.builder.Append(value);
				}
				else if (value is double || value is decimal)
				{
					this.builder.Append(Convert.ToDouble(value).ToString("R", CultureInfo.InvariantCulture));
				}
				else if (value is Vector2)
				{
					Vector2 vector = (Vector2)value;
					this.builder.Append(string.Concat(new string[]
					{
						"\"(",
						vector.x.ToString("R", CultureInfo.InvariantCulture),
						",",
						vector.y.ToString("R", CultureInfo.InvariantCulture),
						")\""
					}));
				}
				else if (value is Vector3)
				{
					Vector3 vector2 = (Vector3)value;
					this.builder.Append(string.Concat(new string[]
					{
						"\"(",
						vector2.x.ToString("R", CultureInfo.InvariantCulture),
						",",
						vector2.y.ToString("R", CultureInfo.InvariantCulture),
						",",
						vector2.z.ToString("R", CultureInfo.InvariantCulture),
						")\""
					}));
				}
				else if (value is Vector4)
				{
					Vector4 vector3 = (Vector4)value;
					this.builder.Append(string.Concat(new string[]
					{
						"\"(",
						vector3.x.ToString("R", CultureInfo.InvariantCulture),
						",",
						vector3.y.ToString("R", CultureInfo.InvariantCulture),
						",",
						vector3.z.ToString("R", CultureInfo.InvariantCulture),
						",",
						vector3.w.ToString("R", CultureInfo.InvariantCulture),
						")\""
					}));
				}
				else if (value is Quaternion)
				{
					Quaternion quaternion = (Quaternion)value;
					this.builder.Append(string.Concat(new string[]
					{
						"\"(",
						quaternion.x.ToString("R", CultureInfo.InvariantCulture),
						",",
						quaternion.y.ToString("R", CultureInfo.InvariantCulture),
						",",
						quaternion.z.ToString("R", CultureInfo.InvariantCulture),
						",",
						quaternion.w.ToString("R", CultureInfo.InvariantCulture),
						")\""
					}));
				}
				else
				{
					this.SerializeString(value.ToString());
				}
			}

			// Token: 0x040007B9 RID: 1977
			private StringBuilder builder;
		}
	}
}
