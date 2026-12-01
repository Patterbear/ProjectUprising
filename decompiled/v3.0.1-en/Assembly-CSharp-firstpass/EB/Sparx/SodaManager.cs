using System;
using System.Collections;
using System.Collections.Generic;
using Kabam;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020005B3 RID: 1459
	public class SodaManager : SubSystem
	{
		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06002837 RID: 10295 RVA: 0x000A3F78 File Offset: 0x000A2178
		public SparxSODA Plugin
		{
			get
			{
				return this._plugin;
			}
		}

		// Token: 0x06002838 RID: 10296 RVA: 0x000A3F80 File Offset: 0x000A2180
		public override void Initialize(Config config)
		{
			this._api = new SodaAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x06002839 RID: 10297 RVA: 0x000A3F98 File Offset: 0x000A2198
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("wske", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null && this.Init(hashtable))
			{
				this._playerId = Dot.String("playerId", hashtable, string.Empty);
				string playerCertificate = Dot.String("playerCertificate", hashtable, string.Empty);
				this._plugin.SODALogin(this._playerId, playerCertificate, null, null);
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x0600283A RID: 10298 RVA: 0x000A4018 File Offset: 0x000A2218
		public bool Init(object data)
		{
			if (this._plugin == null)
			{
				this._plugin = new GameObject("wske_sdk", new Type[]
				{
					typeof(SparxSODA)
				}).GetComponent<SparxSODA>();
				UnityEngine.Object.DontDestroyOnLoad(this._plugin.gameObject);
				this._plugin.OnCertificateExpired = new KabamSODA.OnCertificateExpiredCallback(this.OnCertificateExpired);
				string text = Dot.String("clientId", data, string.Empty);
				string text2 = Dot.String("mobileKey", data, string.Empty);
				string text3 = Dot.String("wskeUrl", data, string.Empty);
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3))
				{
					this._plugin.Init(text, text2, text3);
				}
			}
			return this._plugin.Valid;
		}

		// Token: 0x0600283B RID: 10299 RVA: 0x000A40F4 File Offset: 0x000A22F4
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x0600283C RID: 10300 RVA: 0x000A40F8 File Offset: 0x000A22F8
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (SodaManager.<>f__switch$map28 == null)
				{
					SodaManager.<>f__switch$map28 = new Dictionary<string, int>(1)
					{
						{
							"regenerateplayercertificate",
							0
						}
					};
				}
				int num;
				if (SodaManager.<>f__switch$map28.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						Hashtable hashtable = payload as Hashtable;
						if (hashtable != null)
						{
							string text2 = Dot.String("playerId", hashtable, string.Empty);
							if (!string.IsNullOrEmpty(text2))
							{
								this.OnCertificateExpired(text2);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600283D RID: 10301 RVA: 0x000A4190 File Offset: 0x000A2390
		private void OnCertificateExpired(string playerId)
		{
			this._api.GenerateCertificate(delegate(string err, string certificate)
			{
				if (!string.IsNullOrEmpty(certificate) && this._plugin != null)
				{
					this._plugin.SODALogin(this._playerId, certificate, null, null);
				}
			});
		}

		// Token: 0x040018C4 RID: 6340
		private SodaAPI _api;

		// Token: 0x040018C5 RID: 6341
		private SparxSODA _plugin;

		// Token: 0x040018C6 RID: 6342
		private string _playerId = string.Empty;

		// Token: 0x020005B4 RID: 1460
		public class RedeemReport
		{
			// Token: 0x0600283F RID: 10303 RVA: 0x000A41EC File Offset: 0x000A23EC
			public RedeemReport(Hashtable data = null)
			{
				this.TransactionID = string.Empty;
				List<RedeemerItem> list = new List<RedeemerItem>();
				if (data != null)
				{
					this.TransactionID = Dot.String("transactionId", data, string.Empty);
					ArrayList arrayList = Dot.Array("rewards", data, Dot.EmptyArray);
					foreach (object obj in arrayList)
					{
						Hashtable hashtable = obj as Hashtable;
						if (hashtable != null)
						{
							RedeemerItem redeemerItem = new RedeemerItem(hashtable);
							if (redeemerItem.IsValid)
							{
								list.Add(redeemerItem);
							}
						}
					}
				}
				this.Rewards = list.ToArray();
			}

			// Token: 0x06002840 RID: 10304 RVA: 0x000A42CC File Offset: 0x000A24CC
			public override string ToString()
			{
				return string.Format("TransactionID:{0} Rewards:{1}", this.TransactionID, this.Rewards.Length);
			}

			// Token: 0x1700067F RID: 1663
			// (get) Token: 0x06002841 RID: 10305 RVA: 0x000A42EC File Offset: 0x000A24EC
			public bool Success
			{
				get
				{
					return !string.IsNullOrEmpty(this.TransactionID);
				}
			}

			// Token: 0x040018C8 RID: 6344
			public readonly string TransactionID;

			// Token: 0x040018C9 RID: 6345
			public readonly RedeemerItem[] Rewards;
		}
	}
}
