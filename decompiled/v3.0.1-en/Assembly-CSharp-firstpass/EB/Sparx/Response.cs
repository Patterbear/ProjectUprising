using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using EB.Net;
using Newtonsoft.Json;

namespace EB.Sparx
{
	// Token: 0x020005FE RID: 1534
	public class Response
	{
		// Token: 0x06002AA8 RID: 10920 RVA: 0x000ABFC0 File Offset: 0x000AA1C0
		public Response(Request r)
		{
			this.request = r;
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x06002AAA RID: 10922 RVA: 0x000ABFD4 File Offset: 0x000AA1D4
		// (set) Token: 0x06002AAB RID: 10923 RVA: 0x000ABFDC File Offset: 0x000AA1DC
		public Request request { get; private set; }

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06002AAC RID: 10924 RVA: 0x000ABFE8 File Offset: 0x000AA1E8
		// (set) Token: 0x06002AAD RID: 10925 RVA: 0x000ABFF0 File Offset: 0x000AA1F0
		public bool sucessful { get; private set; }

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06002AAE RID: 10926 RVA: 0x000ABFFC File Offset: 0x000AA1FC
		// (set) Token: 0x06002AAF RID: 10927 RVA: 0x000AC004 File Offset: 0x000AA204
		public int timeTaken { get; private set; }

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06002AB0 RID: 10928 RVA: 0x000AC010 File Offset: 0x000AA210
		// (set) Token: 0x06002AB1 RID: 10929 RVA: 0x000AC018 File Offset: 0x000AA218
		public string text { get; private set; }

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06002AB2 RID: 10930 RVA: 0x000AC024 File Offset: 0x000AA224
		// (set) Token: 0x06002AB3 RID: 10931 RVA: 0x000AC02C File Offset: 0x000AA22C
		public int ts { get; private set; }

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06002AB4 RID: 10932 RVA: 0x000AC038 File Offset: 0x000AA238
		// (set) Token: 0x06002AB5 RID: 10933 RVA: 0x000AC040 File Offset: 0x000AA240
		public object result { get; private set; }

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06002AB6 RID: 10934 RVA: 0x000AC04C File Offset: 0x000AA24C
		// (set) Token: 0x06002AB7 RID: 10935 RVA: 0x000AC054 File Offset: 0x000AA254
		public ArrayList async { get; private set; }

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06002AB8 RID: 10936 RVA: 0x000AC060 File Offset: 0x000AA260
		// (set) Token: 0x06002AB9 RID: 10937 RVA: 0x000AC068 File Offset: 0x000AA268
		public object error { get; set; }

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06002ABA RID: 10938 RVA: 0x000AC074 File Offset: 0x000AA274
		// (set) Token: 0x06002ABB RID: 10939 RVA: 0x000AC07C File Offset: 0x000AA27C
		public bool fatal { get; set; }

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06002ABC RID: 10940 RVA: 0x000AC088 File Offset: 0x000AA288
		// (set) Token: 0x06002ABD RID: 10941 RVA: 0x000AC090 File Offset: 0x000AA290
		public bool retry { get; private set; }

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06002ABE RID: 10942 RVA: 0x000AC09C File Offset: 0x000AA29C
		// (set) Token: 0x06002ABF RID: 10943 RVA: 0x000AC0A4 File Offset: 0x000AA2A4
		public bool sessionError { get; private set; }

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06002AC0 RID: 10944 RVA: 0x000AC0B0 File Offset: 0x000AA2B0
		// (set) Token: 0x06002AC1 RID: 10945 RVA: 0x000AC0B8 File Offset: 0x000AA2B8
		public float qos { get; private set; }

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06002AC2 RID: 10946 RVA: 0x000AC0C4 File Offset: 0x000AA2C4
		public Hashtable hashtable
		{
			get
			{
				if (this.result is Hashtable)
				{
					return (Hashtable)this.result;
				}
				return null;
			}
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x06002AC3 RID: 10947 RVA: 0x000AC0E4 File Offset: 0x000AA2E4
		public ArrayList arrayList
		{
			get
			{
				if (this.result is ArrayList)
				{
					return (ArrayList)this.result;
				}
				return null;
			}
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06002AC4 RID: 10948 RVA: 0x000AC104 File Offset: 0x000AA304
		public double number
		{
			get
			{
				if (this.result is double)
				{
					return (double)this.result;
				}
				return 0.0;
			}
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x06002AC5 RID: 10949 RVA: 0x000AC12C File Offset: 0x000AA32C
		public string str
		{
			get
			{
				if (this.result is string)
				{
					return (string)this.result;
				}
				return null;
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06002AC6 RID: 10950 RVA: 0x000AC14C File Offset: 0x000AA34C
		public string errorStr
		{
			get
			{
				if (this.error != null)
				{
					return this.error.ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06002AC7 RID: 10951 RVA: 0x000AC16C File Offset: 0x000AA36C
		public string localizedError
		{
			get
			{
				if (this.error == null)
				{
					return string.Empty;
				}
				string text = this.error.ToString();
				string empty = string.Empty;
				text = text.Replace("Error: ", string.Empty);
				if (Localizer.GetString(text, out empty))
				{
					ArrayList arrayList = Dot.Array("errArgs", this.result, null);
					if (arrayList != null && arrayList.Count > 0)
					{
						return Localizer.Format(text, arrayList.ToArray());
					}
					return empty;
				}
				else
				{
					if (text.StartsWith("^"))
					{
						return text;
					}
					Debug.LogError("Unknown error: " + text + " for " + this.url, new object[0]);
					return Localizer.GetString("ID_SPARX_ERROR_UNKNOWN");
				}
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06002AC8 RID: 10952 RVA: 0x000AC22C File Offset: 0x000AA42C
		public bool isLocalized
		{
			get
			{
				if (this.error != null)
				{
					string text = this.error.ToString();
					string empty = string.Empty;
					if (Localizer.GetString(text, out empty))
					{
						return true;
					}
					if (text.StartsWith("^"))
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06002AC9 RID: 10953 RVA: 0x000AC278 File Offset: 0x000AA478
		public int id
		{
			get
			{
				return this.request.id;
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x06002ACA RID: 10954 RVA: 0x000AC288 File Offset: 0x000AA488
		public string url
		{
			get
			{
				return this.request.url;
			}
		}

		// Token: 0x06002ACB RID: 10955 RVA: 0x000AC298 File Offset: 0x000AA498
		public void Parse(WebRequest www)
		{
			if (www == null)
			{
				this.error = "unknown";
				this.fatal = true;
				this.retry = false;
				return;
			}
			if (!string.IsNullOrEmpty(www.error))
			{
				this.error = (www.error ?? "unknown");
				this.fatal = true;
				this.retry = true;
				if (www.statusCode >= 400 && www.statusCode <= 499)
				{
					this.retry = false;
				}
				return;
			}
			this.timeTaken = www.responseTime;
			using (StreamReader streamReader = new StreamReader(www.stream))
			{
				using (JsonTextReader jsonTextReader = new JsonTextReader(streamReader))
				{
					jsonTextReader.FloatParseHandling = FloatParseHandling.Double;
					try
					{
						Hashtable hashtable = null;
						Stack<Response.ParserStackElement> stack = new Stack<Response.ParserStackElement>();
						string text = null;
						bool flag = false;
						bool flag2 = false;
						while (jsonTextReader.Read())
						{
							switch (jsonTextReader.TokenType)
							{
							case JsonToken.StartObject:
								if (hashtable == null)
								{
									hashtable = new Hashtable();
									stack.Push(new Response.ParserStackElement(null, hashtable, null));
								}
								else
								{
									if (this.TryParseSpecialJsonTable(jsonTextReader, text, ref flag2))
									{
										break;
									}
									stack.Push(new Response.ParserStackElement(text, new Hashtable(), null));
								}
								Response.containerCount++;
								break;
							case JsonToken.StartArray:
								if (!this.TryParseSpecialJsonTable(jsonTextReader, text, ref flag2))
								{
									stack.Push(new Response.ParserStackElement(text, null, new ArrayList()));
									Response.containerCount++;
								}
								break;
							case JsonToken.PropertyName:
								text = jsonTextReader.Value.ToString();
								flag = Response.ShouldSkipProperty(text);
								break;
							case JsonToken.Integer:
							case JsonToken.Float:
							case JsonToken.String:
							case JsonToken.Boolean:
							case JsonToken.Null:
								if (!flag)
								{
									Response.ParserStackElement parserStackElement = stack.Peek();
									if (parserStackElement.hashtable != null)
									{
										parserStackElement.hashtable.Add(text, jsonTextReader.Value);
									}
									else
									{
										parserStackElement.arrayList.Add(jsonTextReader.Value);
									}
									Response.objectCount++;
								}
								break;
							case JsonToken.EndObject:
							case JsonToken.EndArray:
							{
								Response.ParserStackElement parserStackElement2 = stack.Pop();
								if (stack.Count > 0)
								{
									object value = (parserStackElement2.hashtable == null) ? parserStackElement2.arrayList : parserStackElement2.hashtable;
									Response.ParserStackElement parserStackElement3 = stack.Peek();
									if (parserStackElement3.hashtable != null)
									{
										parserStackElement3.hashtable.Add(parserStackElement2.name, value);
									}
									else
									{
										parserStackElement3.arrayList.Add(value);
									}
								}
								break;
							}
							case JsonToken.Date:
							{
								Response.ParserStackElement parserStackElement4 = stack.Peek();
								if (parserStackElement4.hashtable != null)
								{
									parserStackElement4.hashtable.Add(text, jsonTextReader.Value.ToString());
								}
								else
								{
									parserStackElement4.arrayList.Add(jsonTextReader.Value.ToString());
								}
								Response.objectCount++;
								break;
							}
							}
						}
						if (stack.Count > 0)
						{
							Debug.LogError("Error parsing the response. htStack is not empty", new object[0]);
							hashtable = null;
						}
						Debug.Log(string.Concat(new object[]
						{
							"After request ",
							this.request.id,
							". objectCount = ",
							Response.objectCount,
							". containerCount = ",
							Response.containerCount,
							" mem=",
							FusionMemory.Memory()
						}), new object[0]);
						if (hashtable != null)
						{
							this.result = hashtable["result"];
							this.async = (ArrayList)hashtable["async"];
							this.error = hashtable["err"];
							this.ts = Dot.Integer("ts", hashtable, 0);
							this.qos = Dot.Single("qos", hashtable, -1f);
							Hashtable hashtable2 = Dot.Object("overrides", hashtable, null);
							if (hashtable2 != null)
							{
								if (this.result == null)
								{
									this.result = new Hashtable();
								}
								foreach (object obj in hashtable2)
								{
									DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
									Dot.Set(dictionaryEntry.Key.ToString(), this.result, dictionaryEntry.Value);
								}
							}
						}
						else
						{
							this.error = www.text;
						}
					}
					catch (Exception ex)
					{
						Debug.LogWarning("failed to decode www " + ex, new object[0]);
						this.error = ex;
					}
					if (this.error == null)
					{
						this.sucessful = true;
						this.fatal = false;
						this.sessionError = false;
					}
					else
					{
						this.fatal = Dot.Bool("fatal", this.hashtable, true);
						this.sessionError = Dot.Bool("invalid_session", this.hashtable, false);
						this.retry = Dot.Bool("retry", this.hashtable, true);
					}
				}
			}
		}

		// Token: 0x06002ACC RID: 10956 RVA: 0x000AC884 File Offset: 0x000AAA84
		private static bool ShouldSkipProperty(string propertyName)
		{
			bool result = false;
			if (propertyName.Length == 2 || propertyName.Length == 5)
			{
				bool flag = Symbols.LanguageCode.ContainsKey(propertyName);
				result = (flag && propertyName != Localizer.GetLanguageCode(Localizer.Current));
			}
			return result;
		}

		// Token: 0x06002ACD RID: 10957 RVA: 0x000AC8D4 File Offset: 0x000AAAD4
		public static Hashtable ParseHashtable(JsonTextReader jsonTextReader)
		{
			jsonTextReader.FloatParseHandling = FloatParseHandling.Double;
			try
			{
				Stack<Response.ParserStackElement> stack = new Stack<Response.ParserStackElement>();
				Hashtable hashtable = new Hashtable();
				stack.Push(new Response.ParserStackElement(null, hashtable, null));
				string text = null;
				bool flag = false;
				bool flag2 = false;
				while (!flag2 && jsonTextReader.Read())
				{
					switch (jsonTextReader.TokenType)
					{
					case JsonToken.StartObject:
						stack.Push(new Response.ParserStackElement(text, new Hashtable(), null));
						break;
					case JsonToken.StartArray:
						stack.Push(new Response.ParserStackElement(text, null, new ArrayList()));
						break;
					case JsonToken.PropertyName:
						text = jsonTextReader.Value.ToString();
						flag = Response.ShouldSkipProperty(text);
						break;
					case JsonToken.Integer:
					case JsonToken.Float:
					case JsonToken.String:
					case JsonToken.Boolean:
					case JsonToken.Null:
						if (!flag)
						{
							Response.ParserStackElement parserStackElement = stack.Peek();
							if (parserStackElement.hashtable != null)
							{
								parserStackElement.hashtable.Add(text, jsonTextReader.Value);
							}
							else
							{
								parserStackElement.arrayList.Add(jsonTextReader.Value);
							}
						}
						break;
					case JsonToken.EndObject:
					case JsonToken.EndArray:
					{
						Response.ParserStackElement parserStackElement2 = stack.Pop();
						if (stack.Count > 0)
						{
							object value = (parserStackElement2.hashtable == null) ? parserStackElement2.arrayList : parserStackElement2.hashtable;
							Response.ParserStackElement parserStackElement3 = stack.Peek();
							if (parserStackElement3.hashtable != null)
							{
								parserStackElement3.hashtable.Add(parserStackElement2.name, value);
							}
							else
							{
								parserStackElement3.arrayList.Add(value);
							}
						}
						else
						{
							flag2 = true;
						}
						break;
					}
					case JsonToken.Date:
					{
						Response.ParserStackElement parserStackElement4 = stack.Peek();
						if (parserStackElement4.hashtable != null)
						{
							parserStackElement4.hashtable.Add(text, jsonTextReader.Value.ToString());
						}
						else
						{
							parserStackElement4.arrayList.Add(jsonTextReader.Value.ToString());
						}
						break;
					}
					}
				}
				if (stack.Count > 0)
				{
					Debug.LogError("Error parsing the response. htStack is not empty", new object[0]);
				}
				return hashtable;
			}
			catch (Exception arg)
			{
				Debug.LogWarning("failed to parse quest data " + arg, new object[0]);
			}
			return null;
		}

		// Token: 0x06002ACE RID: 10958 RVA: 0x000ACB6C File Offset: 0x000AAD6C
		public bool TryParseSpecialJsonTable(JsonTextReader jsonTextReader, string propertyName, ref bool isSpecialTable)
		{
			if (this.request.parseJSON != null && this.request.parseJSON.ContainsKey(propertyName))
			{
				if (propertyName == "LootListCatalog-noweights")
				{
					isSpecialTable = true;
					this.request.parseJSON[propertyName](jsonTextReader);
					return true;
				}
				if (isSpecialTable)
				{
					this.request.parseJSON[propertyName](jsonTextReader);
					isSpecialTable = false;
					return true;
				}
				isSpecialTable = true;
			}
			return false;
		}

		// Token: 0x040019DC RID: 6620
		private static int objectCount;

		// Token: 0x040019DD RID: 6621
		private static int containerCount;

		// Token: 0x020005FF RID: 1535
		private struct ParserStackElement
		{
			// Token: 0x06002ACF RID: 10959 RVA: 0x000ACBF8 File Offset: 0x000AADF8
			public ParserStackElement(string n, Hashtable ht, ArrayList al)
			{
				this.name = n;
				this.hashtable = ht;
				this.arrayList = al;
			}

			// Token: 0x040019EA RID: 6634
			public string name;

			// Token: 0x040019EB RID: 6635
			public Hashtable hashtable;

			// Token: 0x040019EC RID: 6636
			public ArrayList arrayList;
		}

		// Token: 0x02000932 RID: 2354
		// (Invoke) Token: 0x06003C99 RID: 15513
		public delegate void ParseJSONDelegate(JsonTextReader jtr);
	}
}
