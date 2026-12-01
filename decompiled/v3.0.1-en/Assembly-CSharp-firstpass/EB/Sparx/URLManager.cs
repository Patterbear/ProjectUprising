using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020005CB RID: 1483
	public class URLManager : Manager
	{
		// Token: 0x060028D9 RID: 10457 RVA: 0x000A665C File Offset: 0x000A485C
		private string _GetString(Match match, int index, string def)
		{
			if (match.Length > index)
			{
				return match.Groups[index].ToString();
			}
			return def;
		}

		// Token: 0x060028DA RID: 10458 RVA: 0x000A6688 File Offset: 0x000A4888
		private URLManager.Rule GenRule(string path)
		{
			URLManager.Rule rule = new URLManager.Rule();
			rule.path = path;
			path += "/?";
			path = Regex.Replace(path, "(\\/)?(\\.)?:(\\w+)(?:(\\(.*?\\)))?(\\?)?", delegate(Match match)
			{
				string text = this._GetString(match, 1, string.Empty);
				string text2 = this._GetString(match, 2, string.Empty);
				string item = this._GetString(match, 3, string.Empty);
				string text3 = this._GetString(match, 4, string.Empty);
				string text4 = this._GetString(match, 5, string.Empty);
				rule.keys.Add(item);
				return string.Concat(new string[]
				{
					string.Empty,
					(text4.Length <= 0) ? text : string.Empty,
					"(?:",
					(text4.Length <= 0) ? string.Empty : text,
					text2,
					(text3.Length <= 0) ? "([^/]+?)" : text3,
					")",
					text4
				});
			});
			rule.regex = new Regex("^" + path + "$", RegexOptions.IgnoreCase);
			return rule;
		}

		// Token: 0x060028DB RID: 10459 RVA: 0x000A6708 File Offset: 0x000A4908
		public override void Initialize(Config config)
		{
			this._otherProtocols.isValid = ((URLRequest req) => true);
			this._otherProtocols.callback = delegate(URLRequest req)
			{
				Application.OpenURL(req.url);
			};
		}

		// Token: 0x060028DC RID: 10460 RVA: 0x000A6768 File Offset: 0x000A4968
		public void Register(string path, Action<URLRequest> callback, Function<bool, URLRequest> isValid = null)
		{
			URLManager.Rule rule = this.GenRule(path);
			rule.callback = callback;
			rule.isValid = isValid;
			this._rules.Add(rule);
		}

		// Token: 0x060028DD RID: 10461 RVA: 0x000A6798 File Offset: 0x000A4998
		public List<string> GetValidRulesUrls()
		{
			List<string> list = new List<string>();
			foreach (URLManager.Rule rule in this._rules)
			{
				list.Add(rule.path);
			}
			return list;
		}

		// Token: 0x060028DE RID: 10462 RVA: 0x000A680C File Offset: 0x000A4A0C
		private URLManager.Rule GetRuleFromURL(string url, out URLRequest req)
		{
			Uri uri = new Uri();
			req = null;
			if (!uri.Parse(url))
			{
				Debug.Log("URLManager failed to parse: " + url, new object[0]);
				return null;
			}
			string scheme = uri.Scheme;
			if (scheme != null)
			{
				if (URLManager.<>f__switch$map2B == null)
				{
					URLManager.<>f__switch$map2B = new Dictionary<string, int>(9)
					{
						{
							"http",
							0
						},
						{
							"https",
							0
						},
						{
							"ws",
							0
						},
						{
							"wss",
							0
						},
						{
							"file",
							0
						},
						{
							"itms-apps",
							0
						},
						{
							"itms",
							0
						},
						{
							"market",
							0
						},
						{
							"mailto",
							0
						}
					};
				}
				int num;
				if (URLManager.<>f__switch$map2B.TryGetValue(scheme, out num))
				{
					if (num == 0)
					{
						req = new URLRequest
						{
							url = url,
							uri = uri,
							data = QueryString.Parse(uri.Query)
						};
						return this._otherProtocols;
					}
				}
			}
			foreach (URLManager.Rule rule in this._rules)
			{
				MatchCollection matchCollection = rule.regex.Matches(uri.Path);
				if (matchCollection.Count > 0)
				{
					URLRequest urlrequest = new URLRequest();
					urlrequest.url = url;
					urlrequest.uri = uri;
					urlrequest.data = QueryString.Parse(uri.Query);
					Match match = matchCollection[0];
					for (int i = 0; i < rule.keys.Count; i++)
					{
						int num2 = i + 1;
						if (num2 >= match.Length)
						{
							break;
						}
						urlrequest.data[rule.keys[i]] = match.Groups[num2].ToString();
					}
					req = urlrequest;
					return rule;
				}
			}
			return null;
		}

		// Token: 0x060028DF RID: 10463 RVA: 0x000A6A54 File Offset: 0x000A4C54
		public bool IsValid(string url)
		{
			URLRequest a = null;
			URLManager.Rule ruleFromURL = this.GetRuleFromURL(url, out a);
			if (ruleFromURL == null)
			{
				return false;
			}
			bool result = true;
			if (ruleFromURL.isValid != null)
			{
				result = ruleFromURL.isValid(a);
			}
			return result;
		}

		// Token: 0x060028E0 RID: 10464 RVA: 0x000A6A90 File Offset: 0x000A4C90
		public bool HandleUrl(string url)
		{
			URLRequest urlrequest = null;
			URLManager.Rule ruleFromURL = this.GetRuleFromURL(url, out urlrequest);
			if (ruleFromURL != null)
			{
				bool flag = true;
				if (ruleFromURL.isValid != null)
				{
					flag = ruleFromURL.isValid(urlrequest);
				}
				if (flag)
				{
					ruleFromURL.callback(urlrequest);
				}
				return true;
			}
			if (url.StartsWith("mailto:"))
			{
				Application.OpenURL(url);
				return true;
			}
			return false;
		}

		// Token: 0x04001908 RID: 6408
		private List<URLManager.Rule> _rules = new List<URLManager.Rule>();

		// Token: 0x04001909 RID: 6409
		private URLManager.Rule _otherProtocols = new URLManager.Rule();

		// Token: 0x020005CC RID: 1484
		private class Rule
		{
			// Token: 0x0400190D RID: 6413
			public string path;

			// Token: 0x0400190E RID: 6414
			public Regex regex;

			// Token: 0x0400190F RID: 6415
			public List<string> keys = new List<string>();

			// Token: 0x04001910 RID: 6416
			public Action<URLRequest> callback;

			// Token: 0x04001911 RID: 6417
			public Function<bool, URLRequest> isValid;
		}
	}
}
