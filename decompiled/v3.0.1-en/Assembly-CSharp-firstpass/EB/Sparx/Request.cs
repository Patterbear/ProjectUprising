using System;
using System.Collections;
using System.Collections.Generic;
using EB.Net;
using Newtonsoft.Json;

namespace EB.Sparx
{
	// Token: 0x020005FD RID: 1533
	public class Request
	{
		// Token: 0x06002A93 RID: 10899 RVA: 0x000ABDB8 File Offset: 0x000A9FB8
		public Request(string url, bool isPost, Dictionary<string, Request.ParseJSONDelegate> doParseJSON)
		{
			this._url = new Uri(url);
			this._isPost = isPost;
			this.parseJSON = doParseJSON;
			this.numRetries = 5;
			this._query = QueryString.Parse(this._url.Query);
			if (isPost)
			{
				this._data = new Hashtable();
			}
			else
			{
				this._data = this._query;
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06002A94 RID: 10900 RVA: 0x000ABE24 File Offset: 0x000AA024
		// (set) Token: 0x06002A95 RID: 10901 RVA: 0x000ABE2C File Offset: 0x000AA02C
		public object userData { get; set; }

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x06002A96 RID: 10902 RVA: 0x000ABE38 File Offset: 0x000AA038
		// (set) Token: 0x06002A97 RID: 10903 RVA: 0x000ABE40 File Offset: 0x000AA040
		public int id { get; set; }

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06002A98 RID: 10904 RVA: 0x000ABE4C File Offset: 0x000AA04C
		// (set) Token: 0x06002A99 RID: 10905 RVA: 0x000ABE54 File Offset: 0x000AA054
		public Action<byte[]> dataCallback { get; set; }

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06002A9A RID: 10906 RVA: 0x000ABE60 File Offset: 0x000AA060
		// (set) Token: 0x06002A9B RID: 10907 RVA: 0x000ABE68 File Offset: 0x000AA068
		public Action<WebRequest> headersCallback { get; set; }

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06002A9C RID: 10908 RVA: 0x000ABE74 File Offset: 0x000AA074
		public Hashtable query
		{
			get
			{
				return this._query;
			}
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06002A9D RID: 10909 RVA: 0x000ABE7C File Offset: 0x000AA07C
		public Hashtable data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06002A9E RID: 10910 RVA: 0x000ABE84 File Offset: 0x000AA084
		public bool isPost
		{
			get
			{
				return this._isPost;
			}
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06002A9F RID: 10911 RVA: 0x000ABE8C File Offset: 0x000AA08C
		public Uri uri
		{
			get
			{
				return this._url;
			}
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06002AA0 RID: 10912 RVA: 0x000ABE94 File Offset: 0x000AA094
		// (set) Token: 0x06002AA1 RID: 10913 RVA: 0x000ABE9C File Offset: 0x000AA09C
		public int numRetries { get; set; }

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x06002AA2 RID: 10914 RVA: 0x000ABEA8 File Offset: 0x000AA0A8
		// (set) Token: 0x06002AA3 RID: 10915 RVA: 0x000ABEB0 File Offset: 0x000AA0B0
		public bool retryNoNetwork { get; set; }

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x06002AA4 RID: 10916 RVA: 0x000ABEBC File Offset: 0x000AA0BC
		public string url
		{
			get
			{
				return string.Concat(new string[]
				{
					this._url.Scheme,
					"://",
					this._url.HostAndPort,
					this._url.Path,
					"?",
					QueryString.Stringify(Dot.Flatten(this._query))
				});
			}
		}

		// Token: 0x06002AA5 RID: 10917 RVA: 0x000ABF24 File Offset: 0x000AA124
		public void AddQuery(string key, object value)
		{
			this._query[key] = value;
		}

		// Token: 0x06002AA6 RID: 10918 RVA: 0x000ABF34 File Offset: 0x000AA134
		public void AddData(string key, object value)
		{
			this._data[key] = value;
		}

		// Token: 0x06002AA7 RID: 10919 RVA: 0x000ABF44 File Offset: 0x000AA144
		public void AddData(Hashtable data)
		{
			foreach (object obj in data)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this.AddData(dictionaryEntry.Key.ToString(), dictionaryEntry.Value);
			}
		}

		// Token: 0x040019D1 RID: 6609
		private Hashtable _data;

		// Token: 0x040019D2 RID: 6610
		private Hashtable _query;

		// Token: 0x040019D3 RID: 6611
		private Uri _url;

		// Token: 0x040019D4 RID: 6612
		private bool _isPost;

		// Token: 0x040019D5 RID: 6613
		public Dictionary<string, Request.ParseJSONDelegate> parseJSON;

		// Token: 0x02000931 RID: 2353
		// (Invoke) Token: 0x06003C95 RID: 15509
		public delegate void ParseJSONDelegate(JsonTextReader jtr);
	}
}
