using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000566 RID: 1382
	public class MessageManager : AutoRefreshingManager
	{
		// Token: 0x06002513 RID: 9491 RVA: 0x00098378 File Offset: 0x00096578
		public MessageManager() : base("message", MessageAPI.MessageAPIVersion)
		{
			this.Error = string.Empty;
			this.Messages = new List<MessengerMessage>();
			this.MaxReadsPerRequest = 8;
			this.MaxDeletesPerRequest = 8;
		}

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x06002514 RID: 9492 RVA: 0x000983BC File Offset: 0x000965BC
		// (remove) Token: 0x06002515 RID: 9493 RVA: 0x000983D8 File Offset: 0x000965D8
		public event Action<List<MessageReadUpdate>> ReadsChanged;

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06002516 RID: 9494 RVA: 0x000983F4 File Offset: 0x000965F4
		// (set) Token: 0x06002517 RID: 9495 RVA: 0x000983FC File Offset: 0x000965FC
		public string Error { get; private set; }

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06002518 RID: 9496 RVA: 0x00098408 File Offset: 0x00096608
		// (set) Token: 0x06002519 RID: 9497 RVA: 0x00098410 File Offset: 0x00096610
		public List<MessengerMessage> Messages { get; private set; }

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x0600251A RID: 9498 RVA: 0x0009841C File Offset: 0x0009661C
		// (set) Token: 0x0600251B RID: 9499 RVA: 0x00098424 File Offset: 0x00096624
		public string GlobalCDN { get; private set; }

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x0600251C RID: 9500 RVA: 0x00098430 File Offset: 0x00096630
		// (set) Token: 0x0600251D RID: 9501 RVA: 0x00098438 File Offset: 0x00096638
		public int MaxReadsPerRequest { get; private set; }

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x0600251E RID: 9502 RVA: 0x00098444 File Offset: 0x00096644
		// (set) Token: 0x0600251F RID: 9503 RVA: 0x0009844C File Offset: 0x0009664C
		public int MaxDeletesPerRequest { get; private set; }

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06002520 RID: 9504 RVA: 0x00098458 File Offset: 0x00096658
		public int NumUnread
		{
			get
			{
				int num = 0;
				foreach (MessengerMessage messengerMessage in this.Messages)
				{
					if (!messengerMessage.Read)
					{
						num++;
					}
				}
				return num;
			}
		}

		// Token: 0x06002521 RID: 9505 RVA: 0x000984CC File Offset: 0x000966CC
		public override void OnData(Hashtable data, Action<bool> cb)
		{
			this.GlobalCDN = Dot.String("cdn", data, string.Empty);
			this._api.OnMessagesData(data, delegate(string err, List<MessengerMessage> messages, int maxReads, int maxDeletes)
			{
				if (err != null)
				{
					this.Error = err;
				}
				else
				{
					messages.Sort();
					this.Messages = messages;
					if (maxReads > 0)
					{
						this.MaxReadsPerRequest = maxReads;
					}
					if (maxDeletes > 0)
					{
						this.MaxDeletesPerRequest = maxDeletes;
					}
				}
				cb(true);
			}, this._config.FakeMessages);
		}

		// Token: 0x06002522 RID: 9506 RVA: 0x00098528 File Offset: 0x00096728
		public List<T> GetAllMessages<T>(Predicate<MessengerMessage> filter = null) where T : MessengerMessage
		{
			List<T> list = new List<T>();
			List<MessengerMessage> list2 = (filter == null) ? this.Messages : this.Messages.FindAll(filter);
			foreach (MessengerMessage messengerMessage in list2)
			{
				T t = messengerMessage as T;
				if (t != null)
				{
					list.Add(t);
				}
			}
			return list;
		}

		// Token: 0x06002523 RID: 9507 RVA: 0x000985C8 File Offset: 0x000967C8
		public override string ToString()
		{
			string text = string.Empty;
			string text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"Messages: ",
				this.Messages.Count,
				"\n"
			});
			foreach (MessengerMessage messengerMessage in this.Messages)
			{
				text2 = text;
				text = string.Concat(new object[]
				{
					text2,
					"\t",
					messengerMessage,
					"\n"
				});
			}
			text += base.ToString();
			return text;
		}

		// Token: 0x06002524 RID: 9508 RVA: 0x00098698 File Offset: 0x00096898
		public void Read(MessengerMessage msg, Action<string> cb)
		{
			List<MessengerMessage> list = new List<MessengerMessage>();
			if (msg != null)
			{
				list.Add(msg);
			}
			this.Read(list, cb);
		}

		// Token: 0x06002525 RID: 9509 RVA: 0x000986C0 File Offset: 0x000968C0
		public void Read(List<MessengerMessage> msgs, Action<string> cb)
		{
			List<string> list = new List<string>();
			foreach (MessengerMessage messengerMessage in msgs)
			{
				if (messengerMessage != null && messengerMessage.IsValid)
				{
					list.Add(messengerMessage.MessageID);
				}
			}
			this.Read(list, cb);
		}

		// Token: 0x06002526 RID: 9510 RVA: 0x00098748 File Offset: 0x00096948
		public void Read(List<string> msgIDs, Action<string> cb)
		{
			if (msgIDs == null || msgIDs.Count == 0)
			{
				cb("nomessage");
			}
			this._api.Read(msgIDs, this.MaxReadsPerRequest, delegate(string err)
			{
				cb(err);
			});
		}

		// Token: 0x06002527 RID: 9511 RVA: 0x000987A4 File Offset: 0x000969A4
		public void Delete(MessengerMessage msg, Action<string, List<MessageDeleteFailure>> cb)
		{
			List<MessengerMessage> list = new List<MessengerMessage>();
			if (msg != null)
			{
				list.Add(msg);
			}
			this.Delete(list, cb);
		}

		// Token: 0x06002528 RID: 9512 RVA: 0x000987CC File Offset: 0x000969CC
		public void Delete(List<MessengerMessage> msgs, Action<string, List<MessageDeleteFailure>> cb)
		{
			List<string> list = new List<string>();
			foreach (MessengerMessage messengerMessage in msgs)
			{
				if (messengerMessage != null && messengerMessage.IsValid)
				{
					list.Add(messengerMessage.MessageID);
				}
			}
			this.Delete(list, cb);
		}

		// Token: 0x06002529 RID: 9513 RVA: 0x00098854 File Offset: 0x00096A54
		public void Delete(List<string> msgIDs, Action<string, List<MessageDeleteFailure>> cb)
		{
			if (msgIDs == null || msgIDs.Count == 0)
			{
				cb("nomessage", new List<MessageDeleteFailure>());
			}
			this._api.Delete(msgIDs, this.MaxDeletesPerRequest, cb);
		}

		// Token: 0x0600252A RID: 9514 RVA: 0x00098898 File Offset: 0x00096A98
		public void ClaimGift(MessengerMessage.MessageGift gift, Action<bool> cb)
		{
			if (gift != null && !string.IsNullOrEmpty(gift.ClaimUrl))
			{
				this._api.ClaimGift(gift.ClaimUrl, delegate(string err, bool success)
				{
					if (!string.IsNullOrEmpty(err))
					{
						Debug.LogError("Problem claiming {0}->{1}", new object[]
						{
							gift,
							err
						});
					}
					if (cb != null)
					{
						cb(success);
					}
				});
			}
		}

		// Token: 0x0600252B RID: 9515 RVA: 0x000988FC File Offset: 0x00096AFC
		public override void Initialize(Config config)
		{
			base.Initialize(config);
			this._config = config.MessageConfig;
			this._api = new MessageAPI(this._config, base.Hub.ApiEndPoint);
		}

		// Token: 0x0600252C RID: 9516 RVA: 0x00098938 File Offset: 0x00096B38
		private void OnReads(List<MessageReadUpdate> reads)
		{
			if (reads != null)
			{
				List<MessageReadUpdate> list = new List<MessageReadUpdate>();
				MessageReadUpdate read;
				foreach (MessageReadUpdate read2 in reads)
				{
					read = read2;
					MessengerMessage messengerMessage = this.Messages.Find((MessengerMessage candidate) => candidate.MessageID == read.MessageID);
					if (messengerMessage != null)
					{
						messengerMessage.ReadTime = read.ReadTime;
						list.Add(read);
					}
				}
				if (list.Count > 0 && this.ReadsChanged != null)
				{
					this.ReadsChanged(list);
				}
			}
		}

		// Token: 0x0600252D RID: 9517 RVA: 0x00098A08 File Offset: 0x00096C08
		private void OnClaims(List<MessageClaimUpdate> claims)
		{
			if (claims != null)
			{
				MessageClaimUpdate claim;
				foreach (MessageClaimUpdate claim2 in claims)
				{
					claim = claim2;
					MessengerMessage messengerMessage = this.Messages.Find((MessengerMessage candidate) => candidate.MessageID == claim.MessageID);
					if (messengerMessage != null && messengerMessage.Gift.IsValid)
					{
						messengerMessage.Gift.Claimed = claim.Claimed;
					}
				}
			}
		}

		// Token: 0x0600252E RID: 9518 RVA: 0x00098AB8 File Offset: 0x00096CB8
		private void OnDeletes(List<string> deletes)
		{
			if (deletes != null)
			{
				bool flag = false;
				string del;
				foreach (string del2 in deletes)
				{
					del = del2;
					MessengerMessage messengerMessage = this.Messages.Find((MessengerMessage candidate) => candidate.MessageID == del);
					if (messengerMessage != null)
					{
						this.Messages.Remove(messengerMessage);
						flag = true;
					}
				}
				if (flag)
				{
					base.TriggerDataChanged();
				}
			}
		}

		// Token: 0x0600252F RID: 9519 RVA: 0x00098B60 File Offset: 0x00096D60
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (MessageManager.<>f__switch$map19 == null)
				{
					MessageManager.<>f__switch$map19 = new Dictionary<string, int>(2)
					{
						{
							"update",
							0
						},
						{
							"new_message",
							1
						}
					};
				}
				int num;
				if (MessageManager.<>f__switch$map19.TryGetValue(text, out num))
				{
					if (num != 0)
					{
						if (num == 1)
						{
							Hashtable hashtable = payload as Hashtable;
							if (hashtable != null && this.Messages != null)
							{
								MessengerMessage messengerMessage = this._api.OnMessageData(0, this.GlobalCDN, hashtable);
								if (messengerMessage != null && messengerMessage.IsValid)
								{
									this.Messages.Add(messengerMessage);
								}
								base.TriggerDataChanged();
							}
						}
					}
					else
					{
						Hashtable hashtable2 = payload as Hashtable;
						if (hashtable2 != null)
						{
							List<MessageReadUpdate> reads = Dot.List<MessageReadUpdate>("reads", hashtable2, null, false);
							this.OnReads(reads);
							List<MessageClaimUpdate> claims = Dot.List<MessageClaimUpdate>("claims", hashtable2, null, false);
							this.OnClaims(claims);
							List<string> deletes = Dot.StringList("deletes", hashtable2, null);
							this.OnDeletes(deletes);
						}
					}
				}
			}
		}

		// Token: 0x0400170D RID: 5901
		private MessageConfig _config;

		// Token: 0x0400170E RID: 5902
		private MessageAPI _api;
	}
}
