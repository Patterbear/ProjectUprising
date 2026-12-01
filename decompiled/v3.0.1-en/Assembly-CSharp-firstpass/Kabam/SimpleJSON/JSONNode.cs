using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Kabam.SimpleJSON
{
	// Token: 0x020006C9 RID: 1737
	public class JSONNode
	{
		// Token: 0x06003020 RID: 12320 RVA: 0x000CBF40 File Offset: 0x000CA140
		public virtual void Add(string aKey, JSONNode aItem)
		{
		}

		// Token: 0x170007BF RID: 1983
		public virtual JSONNode this[int aIndex]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x170007C0 RID: 1984
		public virtual JSONNode this[string aKey]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06003025 RID: 12325 RVA: 0x000CBF54 File Offset: 0x000CA154
		// (set) Token: 0x06003026 RID: 12326 RVA: 0x000CBF5C File Offset: 0x000CA15C
		public virtual string Value
		{
			get
			{
				return string.Empty;
			}
			set
			{
			}
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06003027 RID: 12327 RVA: 0x000CBF60 File Offset: 0x000CA160
		public virtual int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06003028 RID: 12328 RVA: 0x000CBF64 File Offset: 0x000CA164
		public virtual void Add(JSONNode aItem)
		{
			this.Add(string.Empty, aItem);
		}

		// Token: 0x06003029 RID: 12329 RVA: 0x000CBF74 File Offset: 0x000CA174
		public virtual JSONNode Remove(string aKey)
		{
			return null;
		}

		// Token: 0x0600302A RID: 12330 RVA: 0x000CBF78 File Offset: 0x000CA178
		public virtual JSONNode Remove(int aIndex)
		{
			return null;
		}

		// Token: 0x0600302B RID: 12331 RVA: 0x000CBF7C File Offset: 0x000CA17C
		public virtual JSONNode Remove(JSONNode aNode)
		{
			return aNode;
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x0600302C RID: 12332 RVA: 0x000CBF80 File Offset: 0x000CA180
		public virtual IEnumerable<JSONNode> Childs
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x0600302D RID: 12333 RVA: 0x000CBF9C File Offset: 0x000CA19C
		public IEnumerable<JSONNode> DeepChilds
		{
			get
			{
				foreach (JSONNode C in this.Childs)
				{
					foreach (JSONNode D in C.DeepChilds)
					{
						yield return D;
					}
				}
				yield break;
			}
		}

		// Token: 0x0600302E RID: 12334 RVA: 0x000CBFC0 File Offset: 0x000CA1C0
		public override string ToString()
		{
			return "JSONNode";
		}

		// Token: 0x0600302F RID: 12335 RVA: 0x000CBFC8 File Offset: 0x000CA1C8
		public virtual string ToString(string aPrefix)
		{
			return "JSONNode";
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06003030 RID: 12336 RVA: 0x000CBFD0 File Offset: 0x000CA1D0
		// (set) Token: 0x06003031 RID: 12337 RVA: 0x000CBFF4 File Offset: 0x000CA1F4
		public virtual int AsInt
		{
			get
			{
				int result = 0;
				if (int.TryParse(this.Value, out result))
				{
					return result;
				}
				return 0;
			}
			set
			{
				this.Value = value.ToString();
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06003032 RID: 12338 RVA: 0x000CC004 File Offset: 0x000CA204
		// (set) Token: 0x06003033 RID: 12339 RVA: 0x000CC02C File Offset: 0x000CA22C
		public virtual long AsLong
		{
			get
			{
				long result = 0L;
				if (long.TryParse(this.Value, out result))
				{
					return result;
				}
				return 0L;
			}
			set
			{
				this.Value = value.ToString();
			}
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06003034 RID: 12340 RVA: 0x000CC03C File Offset: 0x000CA23C
		// (set) Token: 0x06003035 RID: 12341 RVA: 0x000CC068 File Offset: 0x000CA268
		public virtual float AsFloat
		{
			get
			{
				float result = 0f;
				if (float.TryParse(this.Value, out result))
				{
					return result;
				}
				return 0f;
			}
			set
			{
				this.Value = value.ToString();
			}
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06003036 RID: 12342 RVA: 0x000CC078 File Offset: 0x000CA278
		// (set) Token: 0x06003037 RID: 12343 RVA: 0x000CC0AC File Offset: 0x000CA2AC
		public virtual double AsDouble
		{
			get
			{
				double result = 0.0;
				if (double.TryParse(this.Value, out result))
				{
					return result;
				}
				return 0.0;
			}
			set
			{
				this.Value = value.ToString();
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06003038 RID: 12344 RVA: 0x000CC0BC File Offset: 0x000CA2BC
		// (set) Token: 0x06003039 RID: 12345 RVA: 0x000CC0F0 File Offset: 0x000CA2F0
		public virtual bool AsBool
		{
			get
			{
				bool result = false;
				if (bool.TryParse(this.Value, out result))
				{
					return result;
				}
				return !string.IsNullOrEmpty(this.Value);
			}
			set
			{
				this.Value = ((!value) ? "false" : "true");
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x0600303A RID: 12346 RVA: 0x000CC110 File Offset: 0x000CA310
		public virtual JSONArray AsArray
		{
			get
			{
				return this as JSONArray;
			}
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x0600303B RID: 12347 RVA: 0x000CC118 File Offset: 0x000CA318
		public virtual JSONClass AsObject
		{
			get
			{
				return this as JSONClass;
			}
		}

		// Token: 0x0600303C RID: 12348 RVA: 0x000CC120 File Offset: 0x000CA320
		public override bool Equals(object obj)
		{
			return object.ReferenceEquals(this, obj);
		}

		// Token: 0x0600303D RID: 12349 RVA: 0x000CC12C File Offset: 0x000CA32C
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0600303E RID: 12350 RVA: 0x000CC134 File Offset: 0x000CA334
		internal static string Escape(string aText)
		{
			string text = string.Empty;
			foreach (char c in aText)
			{
				char c2 = c;
				switch (c2)
				{
				case '\b':
					text += "\\b";
					break;
				case '\t':
					text += "\\t";
					break;
				case '\n':
					text += "\\n";
					break;
				default:
					if (c2 != '"')
					{
						if (c2 != '\\')
						{
							text += c;
						}
						else
						{
							text += "\\\\";
						}
					}
					else
					{
						text += "\\\"";
					}
					break;
				case '\f':
					text += "\\f";
					break;
				case '\r':
					text += "\\r";
					break;
				}
			}
			return text;
		}

		// Token: 0x0600303F RID: 12351 RVA: 0x000CC230 File Offset: 0x000CA430
		public static JSONNode Parse(string aJSON)
		{
			Stack<JSONNode> stack = new Stack<JSONNode>();
			JSONNode jsonnode = null;
			int i = 0;
			string text = string.Empty;
			string text2 = string.Empty;
			bool flag = false;
			while (i < aJSON.Length)
			{
				char c = aJSON[i];
				switch (c)
				{
				case '\t':
					goto IL_333;
				case '\n':
				case '\r':
					break;
				default:
					switch (c)
					{
					case ' ':
						goto IL_333;
					default:
						switch (c)
						{
						case '[':
							if (flag)
							{
								text += aJSON[i];
								goto IL_467;
							}
							stack.Push(new JSONArray());
							if (jsonnode != null)
							{
								text2 = text2.Trim();
								if (jsonnode is JSONArray)
								{
									jsonnode.Add(stack.Peek());
								}
								else if (text2 != string.Empty)
								{
									jsonnode.Add(text2, stack.Peek());
								}
							}
							text2 = string.Empty;
							text = string.Empty;
							jsonnode = stack.Peek();
							goto IL_467;
						case '\\':
							i++;
							if (flag)
							{
								char c2 = aJSON[i];
								char c3 = c2;
								switch (c3)
								{
								case 'n':
									text += '\n';
									break;
								default:
									if (c3 != 'b')
									{
										if (c3 != 'f')
										{
											text += c2;
										}
										else
										{
											text += '\f';
										}
									}
									else
									{
										text += '\b';
									}
									break;
								case 'r':
									text += '\r';
									break;
								case 't':
									text += '\t';
									break;
								case 'u':
								{
									string s = aJSON.Substring(i + 1, 4);
									text += (char)int.Parse(s, NumberStyles.AllowHexSpecifier);
									i += 4;
									break;
								}
								}
							}
							goto IL_467;
						case ']':
							break;
						default:
							switch (c)
							{
							case '{':
								if (flag)
								{
									text += aJSON[i];
									goto IL_467;
								}
								stack.Push(new JSONClass());
								if (jsonnode != null)
								{
									text2 = text2.Trim();
									if (jsonnode is JSONArray)
									{
										jsonnode.Add(stack.Peek());
									}
									else if (text2 != string.Empty)
									{
										jsonnode.Add(text2, stack.Peek());
									}
								}
								text2 = string.Empty;
								text = string.Empty;
								jsonnode = stack.Peek();
								goto IL_467;
							default:
								if (c != ',')
								{
									if (c != ':')
									{
										text += aJSON[i];
										goto IL_467;
									}
									if (flag)
									{
										text += aJSON[i];
										goto IL_467;
									}
									text2 = text;
									text = string.Empty;
									goto IL_467;
								}
								else
								{
									if (flag)
									{
										text += aJSON[i];
										goto IL_467;
									}
									if (text != string.Empty)
									{
										if (jsonnode is JSONArray)
										{
											jsonnode.Add(text);
										}
										else if (text2 != string.Empty)
										{
											jsonnode.Add(text2, text);
										}
									}
									text2 = string.Empty;
									text = string.Empty;
									goto IL_467;
								}
								break;
							case '}':
								break;
							}
							break;
						}
						if (flag)
						{
							text += aJSON[i];
						}
						else
						{
							if (stack.Count == 0)
							{
								throw new Exception("JSON Parse: Too many closing brackets");
							}
							stack.Pop();
							if (text != string.Empty)
							{
								text2 = text2.Trim();
								if (jsonnode is JSONArray)
								{
									jsonnode.Add(text);
								}
								else if (text2 != string.Empty)
								{
									jsonnode.Add(text2, text);
								}
							}
							text2 = string.Empty;
							text = string.Empty;
							if (stack.Count > 0)
							{
								jsonnode = stack.Peek();
							}
						}
						break;
					case '"':
						flag ^= true;
						break;
					}
					break;
				}
				IL_467:
				i++;
				continue;
				IL_333:
				if (flag)
				{
					text += aJSON[i];
				}
				goto IL_467;
			}
			if (flag)
			{
				throw new Exception("JSON Parse: Quotation marks seems to be messed up.");
			}
			return jsonnode;
		}

		// Token: 0x06003040 RID: 12352 RVA: 0x000CC6C8 File Offset: 0x000CA8C8
		public virtual void Serialize(BinaryWriter aWriter)
		{
		}

		// Token: 0x06003041 RID: 12353 RVA: 0x000CC6CC File Offset: 0x000CA8CC
		public void SaveToStream(Stream aData)
		{
			BinaryWriter aWriter = new BinaryWriter(aData);
			this.Serialize(aWriter);
		}

		// Token: 0x06003042 RID: 12354 RVA: 0x000CC6E8 File Offset: 0x000CA8E8
		public void SaveToCompressedStream(Stream aData)
		{
			throw new Exception("Can't use compressed functions. You need include the SharpZipLib and uncomment the define at the top of SimpleJSON");
		}

		// Token: 0x06003043 RID: 12355 RVA: 0x000CC6F4 File Offset: 0x000CA8F4
		public void SaveToCompressedFile(string aFileName)
		{
			throw new Exception("Can't use compressed functions. You need include the SharpZipLib and uncomment the define at the top of SimpleJSON");
		}

		// Token: 0x06003044 RID: 12356 RVA: 0x000CC700 File Offset: 0x000CA900
		public string SaveToCompressedBase64()
		{
			throw new Exception("Can't use compressed functions. You need include the SharpZipLib and uncomment the define at the top of SimpleJSON");
		}

		// Token: 0x06003045 RID: 12357 RVA: 0x000CC70C File Offset: 0x000CA90C
		public void SaveToFile(string aFileName)
		{
			Directory.CreateDirectory(new FileInfo(aFileName).Directory.FullName);
			using (FileStream fileStream = File.OpenWrite(aFileName))
			{
				this.SaveToStream(fileStream);
			}
		}

		// Token: 0x06003046 RID: 12358 RVA: 0x000CC76C File Offset: 0x000CA96C
		public string SaveToBase64()
		{
			string result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				this.SaveToStream(memoryStream);
				memoryStream.Position = 0L;
				result = Convert.ToBase64String(memoryStream.ToArray());
			}
			return result;
		}

		// Token: 0x06003047 RID: 12359 RVA: 0x000CC7D0 File Offset: 0x000CA9D0
		public static JSONNode Deserialize(BinaryReader aReader)
		{
			JSONBinaryTag jsonbinaryTag = (JSONBinaryTag)aReader.ReadByte();
			switch (jsonbinaryTag)
			{
			case JSONBinaryTag.Array:
			{
				int num = aReader.ReadInt32();
				JSONArray jsonarray = new JSONArray();
				for (int i = 0; i < num; i++)
				{
					jsonarray.Add(JSONNode.Deserialize(aReader));
				}
				return jsonarray;
			}
			case JSONBinaryTag.Class:
			{
				int num2 = aReader.ReadInt32();
				JSONClass jsonclass = new JSONClass();
				for (int j = 0; j < num2; j++)
				{
					string aKey = aReader.ReadString();
					JSONNode aItem = JSONNode.Deserialize(aReader);
					jsonclass.Add(aKey, aItem);
				}
				return jsonclass;
			}
			case JSONBinaryTag.Value:
				return new JSONData(aReader.ReadString());
			case JSONBinaryTag.IntValue:
				return new JSONData(aReader.ReadInt32());
			case JSONBinaryTag.DoubleValue:
				return new JSONData(aReader.ReadDouble());
			case JSONBinaryTag.BoolValue:
				return new JSONData(aReader.ReadBoolean());
			case JSONBinaryTag.FloatValue:
				return new JSONData(aReader.ReadSingle());
			default:
				throw new Exception("Error deserializing JSON. Unknown tag: " + jsonbinaryTag);
			}
		}

		// Token: 0x06003048 RID: 12360 RVA: 0x000CC8D4 File Offset: 0x000CAAD4
		public static JSONNode LoadFromCompressedFile(string aFileName)
		{
			throw new Exception("Can't use compressed functions. You need include the SharpZipLib and uncomment the define at the top of SimpleJSON");
		}

		// Token: 0x06003049 RID: 12361 RVA: 0x000CC8E0 File Offset: 0x000CAAE0
		public static JSONNode LoadFromCompressedStream(Stream aData)
		{
			throw new Exception("Can't use compressed functions. You need include the SharpZipLib and uncomment the define at the top of SimpleJSON");
		}

		// Token: 0x0600304A RID: 12362 RVA: 0x000CC8EC File Offset: 0x000CAAEC
		public static JSONNode LoadFromCompressedBase64(string aBase64)
		{
			throw new Exception("Can't use compressed functions. You need include the SharpZipLib and uncomment the define at the top of SimpleJSON");
		}

		// Token: 0x0600304B RID: 12363 RVA: 0x000CC8F8 File Offset: 0x000CAAF8
		public static JSONNode LoadFromStream(Stream aData)
		{
			JSONNode result;
			using (BinaryReader binaryReader = new BinaryReader(aData))
			{
				result = JSONNode.Deserialize(binaryReader);
			}
			return result;
		}

		// Token: 0x0600304C RID: 12364 RVA: 0x000CC948 File Offset: 0x000CAB48
		public static JSONNode LoadFromFile(string aFileName)
		{
			JSONNode result;
			using (FileStream fileStream = File.OpenRead(aFileName))
			{
				result = JSONNode.LoadFromStream(fileStream);
			}
			return result;
		}

		// Token: 0x0600304D RID: 12365 RVA: 0x000CC998 File Offset: 0x000CAB98
		public static JSONNode LoadFromBase64(string aBase64)
		{
			byte[] buffer = Convert.FromBase64String(aBase64);
			return JSONNode.LoadFromStream(new MemoryStream(buffer)
			{
				Position = 0L
			});
		}

		// Token: 0x0600304E RID: 12366 RVA: 0x000CC9C4 File Offset: 0x000CABC4
		public static implicit operator JSONNode(string s)
		{
			return new JSONData(s);
		}

		// Token: 0x0600304F RID: 12367 RVA: 0x000CC9CC File Offset: 0x000CABCC
		public static implicit operator string(JSONNode d)
		{
			return (!(d == null)) ? d.Value : null;
		}

		// Token: 0x06003050 RID: 12368 RVA: 0x000CC9E8 File Offset: 0x000CABE8
		public static bool operator ==(JSONNode a, object b)
		{
			return (b == null && a is JSONLazyCreator) || object.ReferenceEquals(a, b);
		}

		// Token: 0x06003051 RID: 12369 RVA: 0x000CCA04 File Offset: 0x000CAC04
		public static bool operator !=(JSONNode a, object b)
		{
			return !(a == b);
		}
	}
}
