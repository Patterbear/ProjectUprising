using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace EB
{
	// Token: 0x0200037E RID: 894
	public static class QueryString
	{
		// Token: 0x06001600 RID: 5632 RVA: 0x0005C3E0 File Offset: 0x0005A5E0
		public static Hashtable Parse(string query)
		{
			Hashtable hashtable = new Hashtable();
			int num = query.IndexOf('?');
			if (num >= 0)
			{
				query = query.Substring(num + 1);
			}
			foreach (string text in query.Split(new char[]
			{
				'&'
			}, StringSplitOptions.RemoveEmptyEntries))
			{
				string[] array2 = text.Split(new char[]
				{
					'='
				});
				string key = WWW.UnEscapeURL(array2[0]);
				if (array2.Length == 1)
				{
					hashtable[key] = string.Empty;
				}
				else if (array2.Length == 2)
				{
					hashtable[key] = WWW.UnEscapeURL(array2[1]);
				}
			}
			return hashtable;
		}

		// Token: 0x06001601 RID: 5633 RVA: 0x0005C494 File Offset: 0x0005A694
		public static string Escape(string str)
		{
			string text = string.Empty;
			foreach (char c in str)
			{
				if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '-' || c == '_' || c == '.' || c == '!' || c == '~' || c == '*' || c == '\'' || c == '(' || c == ')')
				{
					text += c;
				}
				else
				{
					text += string.Format("%{0:X2}", (int)c);
				}
			}
			return text;
		}

		// Token: 0x06001602 RID: 5634 RVA: 0x0005C568 File Offset: 0x0005A768
		public static string Stringify(Hashtable data)
		{
			StringBuilder stringBuilder = StringBuilderPool.Acquire();
			bool flag = true;
			foreach (object obj in data)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string value = QueryString.Escape(dictionaryEntry.Key.ToString()) + '=' + QueryString.Escape(dictionaryEntry.Value.ToString());
				if (!flag)
				{
					stringBuilder.Append('&');
				}
				flag = false;
				stringBuilder.Append(value);
			}
			return StringBuilderPool.ReleaseAndReturn(stringBuilder);
		}

		// Token: 0x06001603 RID: 5635 RVA: 0x0005C628 File Offset: 0x0005A828
		public static string StringifySorted(Hashtable data)
		{
			StringBuilder stringBuilder = StringBuilderPool.Acquire();
			bool flag = true;
			List<string> list = new List<string>(data.Keys.Count);
			foreach (object obj in data.Keys)
			{
				list.Add(obj.ToString());
			}
			list.Sort();
			foreach (string text in list)
			{
				string str = data[text].ToString();
				string value = QueryString.Escape(text) + '=' + QueryString.Escape(str);
				if (!flag)
				{
					stringBuilder.Append('&');
				}
				flag = false;
				stringBuilder.Append(value);
			}
			return StringBuilderPool.ReleaseAndReturn(stringBuilder);
		}
	}
}
