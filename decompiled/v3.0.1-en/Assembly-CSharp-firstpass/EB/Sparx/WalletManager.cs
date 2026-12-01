using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020005D4 RID: 1492
	public class WalletManager : SubSystem
	{
		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06002948 RID: 10568 RVA: 0x000A7EB8 File Offset: 0x000A60B8
		public int Balance
		{
			get
			{
				return this._balance;
			}
		}

		// Token: 0x06002949 RID: 10569 RVA: 0x000A7EC8 File Offset: 0x000A60C8
		public override void Initialize(Config config)
		{
			this._balance = 0;
			this._walletApiEnabled = true;
			this._api = new WalletAPI(base.Hub.ApiEndPoint);
			this._config = config.WalletConfig;
		}

		// Token: 0x0600294A RID: 10570 RVA: 0x000A7F00 File Offset: 0x000A6100
		public override void Connect()
		{
			base.State = SubSystemState.Connecting;
			Hashtable hashtable = Dot.Object("wallet", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this._walletApiEnabled = Dot.Bool("enabled", hashtable, true);
				if (!this._walletApiEnabled)
				{
					Debug.LogError("SparxWalletManager disabled by server!", new object[0]);
				}
				this.OnFetch(null, hashtable);
			}
			else
			{
				this.Fetch();
			}
		}

		// Token: 0x0600294B RID: 10571 RVA: 0x000A7F78 File Offset: 0x000A6178
		public override void OnEnteredForeground()
		{
			base.OnEnteredForeground();
			if (this._fetchBalance)
			{
				this._fetchBalance = false;
				this.Fetch();
			}
		}

		// Token: 0x0600294C RID: 10572 RVA: 0x000A7F98 File Offset: 0x000A6198
		public override void Disconnect(bool isLogout)
		{
			this._balance = 0;
		}

		// Token: 0x0600294D RID: 10573 RVA: 0x000A7FA8 File Offset: 0x000A61A8
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (WalletManager.<>f__switch$map2F == null)
				{
					WalletManager.<>f__switch$map2F = new Dictionary<string, int>(1)
					{
						{
							"sync",
							0
						}
					};
				}
				int num;
				if (WalletManager.<>f__switch$map2F.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						this.Fetch();
					}
				}
			}
		}

		// Token: 0x0600294E RID: 10574 RVA: 0x000A8010 File Offset: 0x000A6210
		public void Fetch()
		{
			if (this._walletApiEnabled)
			{
				Debug.Log("SparxWalletManager > Fetch > Async Calling Fetch", new object[0]);
				this._api.Fetch(new Action<string, Hashtable>(this.OnFetch));
			}
		}

		// Token: 0x0600294F RID: 10575 RVA: 0x000A8050 File Offset: 0x000A6250
		public int Credit(int value, string reason)
		{
			if (!this._walletApiEnabled)
			{
				return 0;
			}
			return this._api.Credit(value, reason, new Action<int, string, Hashtable>(this.OnCredit));
		}

		// Token: 0x06002950 RID: 10576 RVA: 0x000A8084 File Offset: 0x000A6284
		public int Debit(int value, string reason)
		{
			if (!this._walletApiEnabled)
			{
				return 0;
			}
			return this._api.Debit(value, reason, new Action<int, string, Hashtable>(this.OnDebit));
		}

		// Token: 0x06002951 RID: 10577 RVA: 0x000A80B8 File Offset: 0x000A62B8
		private void OnCredit(int id, string error, Hashtable data)
		{
			if (!string.IsNullOrEmpty(error))
			{
				base.FatalError(error);
				return;
			}
			this.StoreBalance(data);
			this._config.Listener.OnCreditSuceeded(id);
		}

		// Token: 0x06002952 RID: 10578 RVA: 0x000A80E8 File Offset: 0x000A62E8
		private void OnDebit(int id, string error, Hashtable data)
		{
			if (!string.IsNullOrEmpty(error))
			{
				this._config.Listener.OnDebitFailed(id);
				return;
			}
			this.StoreBalance(data);
			this._config.Listener.OnDebitSuceeded(id);
		}

		// Token: 0x06002953 RID: 10579 RVA: 0x000A8120 File Offset: 0x000A6320
		public void StoreBalance(Hashtable data)
		{
			if (!this._walletApiEnabled)
			{
				return;
			}
			Debug.Log("SparxWalletManager > StoreBalance > data = " + JSON.Stringify(data), new object[0]);
			this._balance = Dot.Integer("balance", data, this.Balance);
			this._config.Listener.OnBalanceUpdated(this.Balance);
		}

		// Token: 0x06002954 RID: 10580 RVA: 0x000A8188 File Offset: 0x000A6388
		private void OnFetch(string error, Hashtable data)
		{
			if (!string.IsNullOrEmpty(error))
			{
				if (!(error == "walletDisabled"))
				{
					base.FatalError(error);
					return;
				}
				Debug.Log("SparxWalletManager disabled by server!", new object[0]);
				this._walletApiEnabled = false;
			}
			this.StoreBalance(data);
			if (base.State == SubSystemState.Connecting)
			{
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x0400193B RID: 6459
		private bool _walletApiEnabled;

		// Token: 0x0400193C RID: 6460
		private WalletConfig _config;

		// Token: 0x0400193D RID: 6461
		private WalletAPI _api;

		// Token: 0x0400193E RID: 6462
		private SafeInt _balance;

		// Token: 0x0400193F RID: 6463
		private bool _fetchBalance;
	}
}
