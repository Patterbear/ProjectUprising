using System;
using System.Collections;
using System.Collections.Generic;
using EB.DeepLinking;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200051B RID: 1307
	public class DeepLinkingManager : SubSystem
	{
		// Token: 0x06002228 RID: 8744 RVA: 0x0008B73C File Offset: 0x0008993C
		public override void Initialize(Config config)
		{
			Config config2 = new Config();
			Config config3 = config2;
			config3.OnDeepLink = (Action<string, bool>)Delegate.Combine(config3.OnDeepLink, new Action<string, bool>(this.OnDeepLink));
			Config config4 = config2;
			config4.OnSetupComplete = (Action<bool>)Delegate.Combine(config4.OnSetupComplete, new Action<bool>(this.OnSetupComplete));
			this._deepLinkingManager = new Manager(config2);
			this.Api = new DeepLinkingAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x06002229 RID: 8745 RVA: 0x0008B7B8 File Offset: 0x000899B8
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
			ArrayList arrayList = this.ConsumePendingReferrers();
			if (arrayList != null)
			{
				Manager.DeepLinkingLog("Connected {0}", new object[]
				{
					arrayList.Count
				});
				if (arrayList.Count > 0)
				{
					this.Api.AddReferrer(arrayList, delegate(string err)
					{
						if (!string.IsNullOrEmpty(err))
						{
						}
					});
				}
			}
		}

		// Token: 0x0600222A RID: 8746 RVA: 0x0008B82C File Offset: 0x00089A2C
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x0600222B RID: 8747 RVA: 0x0008B830 File Offset: 0x00089A30
		public void Setup(Hashtable data, Action<string> cb)
		{
			Manager.DeepLinkingLog("Setup {0}", new object[]
			{
				JSON.Stringify(data)
			});
			float num = 0.2f;
			bool flag = false;
			if (data != null && this._deepLinkingManager != null)
			{
				flag = Dot.Bool("enabled", data, false);
				num = Dot.Single("max_setup", data, num);
				if (flag)
				{
					string text = Dot.String("deferred_fakelink", data, string.Empty);
					Manager.DeepLinkingLog("Setup fakelink: {0}", new object[]
					{
						text
					});
					this._deepLinkingManager.FetchDeferredDeepLinks(text);
				}
			}
			if (flag && !this.SetupComplete)
			{
				this.SetupCompleteCallback = cb;
				base.StartCoroutine(this.CheckMaximumSetupTime(num));
			}
			else
			{
				cb(string.Empty);
			}
		}

		// Token: 0x0600222C RID: 8748 RVA: 0x0008B8F8 File Offset: 0x00089AF8
		private IEnumerator CheckMaximumSetupTime(float maxSetupTime)
		{
			yield return new WaitForSeconds(maxSetupTime);
			if (this.SetupCompleteCallback != null)
			{
				Manager.DeepLinkingLog("Setup Max Time Expired {0}", new object[]
				{
					maxSetupTime
				});
				this.SetupCompleteCallback(string.Empty);
				this.SetupCompleteCallback = null;
			}
			yield break;
		}

		// Token: 0x0600222D RID: 8749 RVA: 0x0008B924 File Offset: 0x00089B24
		public string[] GetPendingDeepLinkRedirects(bool flush = true)
		{
			string[] result = this._PendingRedirects.ToArray();
			if (flush)
			{
				this._PendingRedirects.Clear();
			}
			return result;
		}

		// Token: 0x0600222E RID: 8750 RVA: 0x0008B950 File Offset: 0x00089B50
		private void OnDeepLink(string link, bool deferred)
		{
			Manager.DeepLinkingLog("OnDeepLink {0}:{1}", new object[]
			{
				(!deferred) ? "Regular" : "Deferred",
				link
			});
			Uri uri = new Uri(link);
			Hashtable hashtable = QueryString.Parse(uri.Query);
			string text = (!hashtable.ContainsKey("referrer")) ? string.Empty : hashtable["referrer"].ToString();
			if (!string.IsNullOrEmpty(text))
			{
				if (base.State == SubSystemState.Connected)
				{
					Manager.DeepLinkingLog("OnDeepLink Sending Through Api", new object[0]);
					ArrayList arrayList = new ArrayList();
					Hashtable hashtable2 = new Hashtable();
					hashtable2["referrer"] = text;
					hashtable2["install"] = deferred;
					arrayList.Add(hashtable2);
					this.Api.AddReferrer(arrayList, delegate(string err)
					{
						if (!string.IsNullOrEmpty(err))
						{
						}
					});
				}
				else
				{
					Manager.DeepLinkingLog("OnDeepLink Adding to Pending {0}", new object[]
					{
						base.State
					});
					this._PendingReferrers.Add(new KeyValuePair<string, bool>(text, deferred));
				}
			}
			this._PendingRedirects.Add(link);
		}

		// Token: 0x0600222F RID: 8751 RVA: 0x0008BA90 File Offset: 0x00089C90
		private void OnSetupComplete(bool success)
		{
			Manager.DeepLinkingLog("Setup OnSetupComplete {0}", new object[]
			{
				success
			});
			this.SetupComplete = true;
			if (this.SetupCompleteCallback != null)
			{
				this.SetupCompleteCallback(string.Empty);
				this.SetupCompleteCallback = null;
			}
		}

		// Token: 0x06002230 RID: 8752 RVA: 0x0008BAE0 File Offset: 0x00089CE0
		public ArrayList ConsumePendingReferrers()
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < this._PendingReferrers.Count; i++)
			{
				Hashtable hashtable = new Hashtable();
				hashtable["referrer"] = this._PendingReferrers[i].Key;
				hashtable["install"] = this._PendingReferrers[i].Value;
				arrayList.Add(hashtable);
			}
			this._PendingReferrers.Clear();
			return arrayList;
		}

		// Token: 0x0400159E RID: 5534
		private DeepLinkingAPI Api;

		// Token: 0x0400159F RID: 5535
		private Manager _deepLinkingManager;

		// Token: 0x040015A0 RID: 5536
		private bool SetupComplete;

		// Token: 0x040015A1 RID: 5537
		private List<KeyValuePair<string, bool>> _PendingReferrers = new List<KeyValuePair<string, bool>>();

		// Token: 0x040015A2 RID: 5538
		private List<string> _PendingRedirects = new List<string>();

		// Token: 0x040015A3 RID: 5539
		private Action<string> SetupCompleteCallback;
	}
}
