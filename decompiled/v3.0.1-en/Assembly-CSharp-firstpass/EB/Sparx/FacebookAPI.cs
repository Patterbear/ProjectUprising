using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000485 RID: 1157
	public class FacebookAPI
	{
		// Token: 0x06001C5B RID: 7259 RVA: 0x000793D4 File Offset: 0x000775D4
		public FacebookAPI(string access_token)
		{
			this._accessToken = access_token;
		}

		// Token: 0x06001C5C RID: 7260 RVA: 0x000793E4 File Offset: 0x000775E4
		public Coroutine Post(string uri, Hashtable parameters, Action<string, object> callback)
		{
			return Coroutines.Run(this._Graph("POST", uri, parameters, callback));
		}

		// Token: 0x06001C5D RID: 7261 RVA: 0x000793FC File Offset: 0x000775FC
		public Coroutine Get(string uri, Hashtable parameters, Action<string, object> callback)
		{
			return Coroutines.Run(this._Graph("GET", uri, parameters, callback));
		}

		// Token: 0x06001C5E RID: 7262 RVA: 0x00079414 File Offset: 0x00077614
		private int GetStatusCode(WWW www)
		{
			string text;
			if (www.responseHeaders.TryGetValue("STATUS", out text))
			{
				string[] array = text.Split(new char[]
				{
					' '
				});
				if (array.Length > 2)
				{
					int result = 0;
					int.TryParse(array[1], out result);
					return result;
				}
			}
			return 0;
		}

		// Token: 0x06001C5F RID: 7263 RVA: 0x00079464 File Offset: 0x00077664
		private static WWWForm BuildForm(Hashtable options)
		{
			WWWForm wwwform = new WWWForm();
			options.Remove("access_token");
			foreach (object obj in options)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				object key = dictionaryEntry.Key;
				object value = dictionaryEntry.Value;
				string value2 = value.ToString();
				if (value is byte[])
				{
					wwwform.AddBinaryData(key.ToString(), (byte[])value);
				}
				else
				{
					if (value is ICollection)
					{
						value2 = JSON.Stringify(value);
					}
					wwwform.AddField(key.ToString(), value2);
				}
			}
			return wwwform;
		}

		// Token: 0x06001C60 RID: 7264 RVA: 0x00079540 File Offset: 0x00077740
		private IEnumerator _Graph(string method, string uri, Hashtable parameters, Action<string, object> callback)
		{
			string url = "https://graph.facebook.com" + uri;
			if (parameters == null)
			{
				parameters = new Hashtable();
			}
			string lastError = string.Empty;
			for (int i = 0; i < 5; i++)
			{
				WWW www = null;
				if (method == "POST")
				{
					WWWForm form = FacebookAPI.BuildForm(parameters);
					www = new WWW(url + "?access_token=" + this._accessToken, form);
				}
				else
				{
					parameters["access_token"] = this._accessToken;
					www = new WWW(url + "?" + QueryString.Stringify(parameters));
				}
				Debug.Log("url: " + www.url, new object[0]);
				yield return www;
				int status = this.GetStatusCode(www);
				if (string.IsNullOrEmpty(www.error))
				{
					string text = www.text;
					try
					{
						Debug.Log("FbResult: " + text, new object[0]);
						object result = JSON.Parse(text);
						callback(null, result);
						www.Dispose();
						yield break;
					}
					catch
					{
					}
				}
				else
				{
					if (status >= 400 && status <= 499)
					{
						lastError = www.error;
						www.Dispose();
						break;
					}
					Debug.Log("Error headers: {0}", new object[]
					{
						www.responseHeaders
					});
					lastError = www.error;
					yield return new WaitForSeconds(0.5f);
				}
				www.Dispose();
			}
			callback(lastError, null);
			yield break;
		}

		// Token: 0x04001310 RID: 4880
		private const int _numRetries = 5;

		// Token: 0x04001311 RID: 4881
		private string _accessToken;
	}
}
