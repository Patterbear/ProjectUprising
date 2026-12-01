using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000592 RID: 1426
	public class RateMyAppManager : SubSystem
	{
		// Token: 0x0600271C RID: 10012 RVA: 0x0009FE80 File Offset: 0x0009E080
		public RateMyAppManager()
		{
			this.Trigger = new RateMyAppTrigger(this.Config.InvalidIfNoRewards, null);
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x0600271D RID: 10013 RVA: 0x0009FEB8 File Offset: 0x0009E0B8
		// (set) Token: 0x0600271E RID: 10014 RVA: 0x0009FEC0 File Offset: 0x0009E0C0
		public RateMyAppTrigger Trigger { get; private set; }

		// Token: 0x0600271F RID: 10015 RVA: 0x0009FECC File Offset: 0x0009E0CC
		public void ResetTrigger()
		{
			this.Trigger = new RateMyAppTrigger(this.Config.InvalidIfNoRewards, null);
		}

		// Token: 0x06002720 RID: 10016 RVA: 0x0009FEE8 File Offset: 0x0009E0E8
		public void SetupDebugTrigger(bool askHappy, RedeemerItem reward)
		{
			List<RedeemerItem> list = new List<RedeemerItem>();
			if (reward != null && reward.IsValid)
			{
				list.Add(reward);
			}
			this.Trigger = new RateMyAppTrigger(this.Config.InvalidIfNoRewards, "test", "test", askHappy, "test", list, "test", list);
		}

		// Token: 0x06002721 RID: 10017 RVA: 0x0009FF48 File Offset: 0x0009E148
		public void SubmitUnHappy(bool submittedEmail, Action<string, List<RedeemerItem>> cb)
		{
			if (this.Trigger.IsValid)
			{
				this.Api.NotHappy(submittedEmail, this.Trigger.Version, this.Trigger.Set, delegate(string err, Hashtable data)
				{
					if (!string.IsNullOrEmpty(err))
					{
						cb(err, new List<RedeemerItem>());
					}
					else
					{
						List<RedeemerItem> obj = Dot.List<RedeemerItem>("awarded", data, new List<RedeemerItem>(), false);
						cb(err, obj);
					}
				});
			}
			else
			{
				cb("tgr_inv", new List<RedeemerItem>());
			}
		}

		// Token: 0x06002722 RID: 10018 RVA: 0x0009FFBC File Offset: 0x0009E1BC
		public void SubmitHappy(Action<string> cb)
		{
			if (this.Trigger.IsValid)
			{
				this.Api.Happy(this.Trigger.Version, this.Trigger.Set, delegate(string err, Hashtable data)
				{
					cb(err);
				});
			}
			else
			{
				cb("tgr_inv");
			}
		}

		// Token: 0x06002723 RID: 10019 RVA: 0x000A0028 File Offset: 0x0009E228
		public void RateLater(Action<string> cb)
		{
			if (this.Trigger.IsValid)
			{
				this.Api.RateLater(this.Trigger.Version, this.Trigger.Set, delegate(string err, Hashtable data)
				{
					cb(err);
				});
			}
			else
			{
				cb("tgr_inv");
			}
		}

		// Token: 0x06002724 RID: 10020 RVA: 0x000A0094 File Offset: 0x0009E294
		public void RateNever(Action<string> cb)
		{
			if (this.Trigger.IsValid)
			{
				this.Api.RateNever(this.Trigger.Version, this.Trigger.Set, delegate(string err, Hashtable data)
				{
					cb(err);
				});
			}
			else
			{
				cb("tgr_inv");
			}
		}

		// Token: 0x06002725 RID: 10021 RVA: 0x000A0100 File Offset: 0x0009E300
		public void RateComplete(Action<string, List<RedeemerItem>> cb)
		{
			if (this.Trigger.IsValid)
			{
				this.Api.RateComplete(this.Trigger.Version, this.Trigger.Set, delegate(string err, Hashtable data)
				{
					if (!string.IsNullOrEmpty(err))
					{
						cb(err, new List<RedeemerItem>());
					}
					else
					{
						List<RedeemerItem> obj = Dot.List<RedeemerItem>("awarded", data, new List<RedeemerItem>(), false);
						cb(err, obj);
					}
				});
			}
			else
			{
				cb("tgr_inv", new List<RedeemerItem>());
			}
		}

		// Token: 0x06002726 RID: 10022 RVA: 0x000A0174 File Offset: 0x0009E374
		public override void Initialize(Config config)
		{
			this.Config = config.RateMyAppConfig;
			this.Api = new RateMyAppAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x06002727 RID: 10023 RVA: 0x000A01A4 File Offset: 0x0009E3A4
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06002728 RID: 10024 RVA: 0x000A01B0 File Offset: 0x0009E3B0
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x06002729 RID: 10025 RVA: 0x000A01B4 File Offset: 0x0009E3B4
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (RateMyAppManager.<>f__switch$map24 == null)
				{
					RateMyAppManager.<>f__switch$map24 = new Dictionary<string, int>(1)
					{
						{
							"trigger",
							0
						}
					};
				}
				int num;
				if (RateMyAppManager.<>f__switch$map24.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						this.Trigger = new RateMyAppTrigger(this.Config.InvalidIfNoRewards, payload as Hashtable);
					}
				}
			}
		}

		// Token: 0x04001820 RID: 6176
		private RateMyAppConfig Config = new RateMyAppConfig();

		// Token: 0x04001821 RID: 6177
		private RateMyAppAPI Api;
	}
}
