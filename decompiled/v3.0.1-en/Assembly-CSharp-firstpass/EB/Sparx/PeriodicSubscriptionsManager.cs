using System;
using System.Collections;
using System.Collections.Generic;
using EB.IAP;

namespace EB.Sparx
{
	// Token: 0x02000587 RID: 1415
	public class PeriodicSubscriptionsManager : SubSystem, PaymentsManager.IExternalPayoutSource
	{
		// Token: 0x060026A6 RID: 9894 RVA: 0x0009E018 File Offset: 0x0009C218
		public override void Initialize(Config config)
		{
			this.Api = new PeriodicSubscriptionsAPI(base.Hub.ApiEndPoint);
			this.Config = config.PeriodicSubscriptionsConfig;
			if (this.Config.Enabled)
			{
				base.Hub.PaymentsManager.AddExternalPayoutSource(this);
			}
			base.Hub.URLManager.Register("/periodic_subscriptions/view", delegate(URLRequest req)
			{
				if (this.Config.JumpToSubscription != null)
				{
					this.Config.JumpToSubscription(null);
				}
			}, null);
			base.Hub.URLManager.Register("/periodic_subscriptions/view/:subscription", delegate(URLRequest req)
			{
				string @string = req.GetString("subscription", string.Empty);
				PeriodicSubscription subscription = this.GetSubscription(@string);
				if (this.Config.JumpToSubscription != null)
				{
					this.Config.JumpToSubscription(subscription);
				}
			}, null);
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x060026A7 RID: 9895 RVA: 0x0009E0AC File Offset: 0x0009C2AC
		public PeriodicSubscription[] Subscriptions
		{
			get
			{
				return this._Subscriptions.ToArray();
			}
		}

		// Token: 0x060026A8 RID: 9896 RVA: 0x0009E0BC File Offset: 0x0009C2BC
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
		}

		// Token: 0x060026A9 RID: 9897 RVA: 0x0009E0C8 File Offset: 0x0009C2C8
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x060026AA RID: 9898 RVA: 0x0009E0CC File Offset: 0x0009C2CC
		public PeriodicSubscription GetSubscription(string id)
		{
			if (!string.IsNullOrEmpty(id))
			{
				for (int i = 0; i < this._Subscriptions.Count; i++)
				{
					PeriodicSubscription periodicSubscription = this._Subscriptions[i];
					if (periodicSubscription.Name == id)
					{
						return periodicSubscription;
					}
				}
			}
			return null;
		}

		// Token: 0x060026AB RID: 9899 RVA: 0x0009E124 File Offset: 0x0009C324
		public void OnPayouts(List<Item> payouts)
		{
			this._Subscriptions.Clear();
			for (int i = 0; i < payouts.Count; i++)
			{
				Item item = payouts[i];
				Hashtable hashtable = item.source["periodic_subscription"] as Hashtable;
				if (hashtable != null)
				{
					PeriodicSubscription periodicSubscription = new PeriodicSubscription(item, hashtable);
					if (periodicSubscription.IsValid)
					{
						this._Subscriptions.Add(periodicSubscription);
					}
					else
					{
						Debug.LogError("Invalid Subscription: {0}", new object[]
						{
							periodicSubscription
						});
					}
				}
			}
		}

		// Token: 0x060026AC RID: 9900 RVA: 0x0009E1B0 File Offset: 0x0009C3B0
		public void ClaimSubscription(string subscription, int period, Action<string, List<RedeemerItem>> cb)
		{
			this.Api.ClaimSubscription(subscription, period, delegate(string err, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err, RedeemerItem.EmptyList);
					return;
				}
				List<RedeemerItem> obj = Dot.List<RedeemerItem>("items", data, RedeemerItem.EmptyList, false);
				cb(null, obj);
			});
		}

		// Token: 0x060026AD RID: 9901 RVA: 0x0009E1E4 File Offset: 0x0009C3E4
		public void ClaimAllSubscriptions(Action<string, List<KeyValuePair<string, List<RedeemerItem>>>> cb)
		{
			this.Api.ClaimAll(delegate(string err, Hashtable data)
			{
				List<KeyValuePair<string, List<RedeemerItem>>> list = new List<KeyValuePair<string, List<RedeemerItem>>>();
				ArrayList arrayList = Dot.Array("claimed", data, null);
				if (!string.IsNullOrEmpty(err) && arrayList == null)
				{
					cb(err, list);
					return;
				}
				for (int i = 0; i < arrayList.Count; i++)
				{
					object obj = arrayList[i];
					string text = Dot.String("name", obj, string.Empty);
					Hashtable hashtable = Dot.Object("result", obj, null);
					if (!string.IsNullOrEmpty(text) && hashtable != null)
					{
						List<RedeemerItem> value = Dot.List<RedeemerItem>("claimed_items", obj, RedeemerItem.EmptyList, false);
						list.Add(new KeyValuePair<string, List<RedeemerItem>>(text, value));
					}
				}
				cb(null, list);
			});
		}

		// Token: 0x060026AE RID: 9902 RVA: 0x0009E218 File Offset: 0x0009C418
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (PeriodicSubscriptionsManager.<>f__switch$map21 == null)
				{
					PeriodicSubscriptionsManager.<>f__switch$map21 = new Dictionary<string, int>(2)
					{
						{
							"claimstatus",
							0
						},
						{
							"update_sub",
							1
						}
					};
				}
				int num;
				if (PeriodicSubscriptionsManager.<>f__switch$map21.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						Hashtable hashtable = payload as Hashtable;
						if (hashtable != null)
						{
							Hashtable hashtable2 = Dot.Object("status", hashtable, null);
							if (hashtable2 != null)
							{
								string subscriptionName = Dot.String("sub", hashtable2, string.Empty);
								int offset = Dot.Integer("offset", hashtable2, -1);
								if (!string.IsNullOrEmpty(subscriptionName) && offset >= 0)
								{
									PeriodicSubscription periodicSubscription = this._Subscriptions.Find((PeriodicSubscription candidate) => candidate.Name == subscriptionName);
									if (periodicSubscription != null)
									{
										PeriodicSubscription.PeriodClaimStatus periodClaimStatus = periodicSubscription.ClaimStates.Find((PeriodicSubscription.PeriodClaimStatus s) => s.Offset == offset);
										if (periodClaimStatus != null)
										{
											string text2 = Dot.String("title", hashtable2, string.Empty);
											if (!string.IsNullOrEmpty(text2))
											{
												periodClaimStatus.Title = text2;
											}
											int num2 = Dot.Integer("start", hashtable2, -1);
											if (num2 >= 0)
											{
												periodClaimStatus.Start = num2;
											}
											int num3 = Dot.Integer("expiry", hashtable2, -1);
											if (num3 >= 0)
											{
												periodClaimStatus.Start = num3;
											}
											int num4 = Dot.Integer("claimed", hashtable2, -2);
											if (num4 >= -1)
											{
												periodClaimStatus.Claimed = num4;
											}
										}
									}
								}
							}
						}
						return;
					}
					if (num == 1)
					{
						Hashtable hashtable3 = payload as Hashtable;
						if (hashtable3 != null)
						{
							Hashtable hashtable4 = Dot.Object("sub", hashtable3, null);
							if (hashtable4 != null)
							{
								string subscriptionName = Dot.String("name", hashtable4, string.Empty);
								Hashtable hashtable5 = Dot.Object("data", hashtable4, null);
								if (!string.IsNullOrEmpty(subscriptionName) && hashtable5 != null)
								{
									PeriodicSubscription periodicSubscription2 = this._Subscriptions.Find((PeriodicSubscription candidate) => candidate.Name == subscriptionName);
									if (periodicSubscription2 != null)
									{
										this._Subscriptions.Remove(periodicSubscription2);
										PeriodicSubscription item = new PeriodicSubscription(periodicSubscription2.Payout, hashtable5);
										this._Subscriptions.Add(item);
									}
								}
							}
						}
						return;
					}
				}
			}
			base.Async(message, payload);
		}

		// Token: 0x040017EA RID: 6122
		private PeriodicSubscriptionsAPI Api;

		// Token: 0x040017EB RID: 6123
		private PeriodicSubscriptionsConfig Config;

		// Token: 0x040017EC RID: 6124
		private List<PeriodicSubscription> _Subscriptions = new List<PeriodicSubscription>();
	}
}
