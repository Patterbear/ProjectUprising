using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020004B2 RID: 1202
	public class MessageAPI
	{
		// Token: 0x06001E2F RID: 7727 RVA: 0x0007ED18 File Offset: 0x0007CF18
		public MessageAPI(MessageConfig config, EndPoint endpoint)
		{
			this.Config = config;
			this.EndPoint = endpoint;
		}

		// Token: 0x06001E31 RID: 7729 RVA: 0x0007ED38 File Offset: 0x0007CF38
		public void OnMessagesData(Hashtable data, Action<string, List<MessengerMessage>, int, int> cb, ArrayList fakeMessages = null)
		{
			string obj = null;
			List<MessengerMessage> list = new List<MessengerMessage>();
			string cdn = Dot.String("cdn", data, string.Empty);
			int obj2 = Dot.Integer("mrpr", data, -1);
			int obj3 = Dot.Integer("mdpr", data, -1);
			ArrayList arrayList = Dot.Array("messages", data, Dot.EmptyArray);
			if (fakeMessages != null)
			{
				arrayList.AddRange(fakeMessages);
			}
			int num = 0;
			foreach (object obj4 in arrayList)
			{
				Hashtable data2 = (Hashtable)obj4;
				MessengerMessage messengerMessage = this.OnMessageData(num++, cdn, data2);
				if (messengerMessage != null && messengerMessage.IsValid)
				{
					list.Add(messengerMessage);
				}
			}
			cb(obj, list, obj2, obj3);
		}

		// Token: 0x06001E32 RID: 7730 RVA: 0x0007EE34 File Offset: 0x0007D034
		public MessengerMessage OnMessageData(int index, string cdn, Hashtable data)
		{
			MessengerMessage result = null;
			string text = Dot.String("mtype", data, string.Empty);
			if (!string.IsNullOrEmpty(text))
			{
				Type typeFromHandle = typeof(EventsEvent);
				this.Config.MessageTypeMapping.TryGetValue(text, out typeFromHandle);
				if (typeFromHandle != null)
				{
					if (typeFromHandle.IsSubclassOf(typeof(MessengerMessage)))
					{
						result = (MessengerMessage)Activator.CreateInstance(typeFromHandle, new object[]
						{
							index,
							cdn,
							data
						});
					}
					else
					{
						Debug.LogError("MessageManager: {0} is using {1}, but it must be subclassed from MessengerMessage", new object[]
						{
							data,
							typeFromHandle
						});
					}
				}
				else
				{
					Debug.LogError("MessageManager: Unknown message type '{0}' for {1}", new object[]
					{
						text,
						data
					});
				}
			}
			return result;
		}

		// Token: 0x06001E33 RID: 7731 RVA: 0x0007EEF8 File Offset: 0x0007D0F8
		public void Read(List<string> msgIDs, int maxReads, Action<string> cb)
		{
			List<string> groups = Util.GroupJoin(msgIDs, maxReads);
			Coroutines.Run(this.DoReads(groups, delegate(string err, List<string> markAsRead)
			{
				cb(err);
			}));
		}

		// Token: 0x06001E34 RID: 7732 RVA: 0x0007EF34 File Offset: 0x0007D134
		private IEnumerator DoReads(List<string> groups, Action<string, List<string>> onComplete)
		{
			string err = null;
			List<string> markAsRead = new List<string>();
			foreach (string group in groups)
			{
				bool done = false;
				Request request = this.EndPoint.Post("/messages/readmulti");
				request.AddData("mids", group);
				request.AddData("api", MessageAPI.MessageAPIVersion);
				this.EndPoint.Service(request, delegate(Response result)
				{
					if (result.sucessful)
					{
						ArrayList arrayList = Dot.Array("reads", result.hashtable, null);
						if (arrayList != null)
						{
							foreach (object obj in arrayList)
							{
								string text = Dot.String("mid", obj, string.Empty);
								if (!string.IsNullOrEmpty(text))
								{
									markAsRead.Add(text);
								}
							}
						}
					}
					else
					{
						err = result.localizedError;
					}
					done = true;
				});
				while (!done)
				{
					yield return null;
				}
				if (!string.IsNullOrEmpty(err))
				{
					break;
				}
			}
			onComplete(err, markAsRead);
			yield break;
		}

		// Token: 0x06001E35 RID: 7733 RVA: 0x0007EF6C File Offset: 0x0007D16C
		public void Delete(List<string> msgIDs, int maxDeletes, Action<string, List<MessageDeleteFailure>> cb)
		{
			List<string> groups = Util.GroupJoin(msgIDs, maxDeletes);
			Coroutines.Run(this.DoDeletes(groups, delegate(string err, List<MessageDeleteFailure> failures)
			{
				cb(err, failures);
			}));
		}

		// Token: 0x06001E36 RID: 7734 RVA: 0x0007EFA8 File Offset: 0x0007D1A8
		private IEnumerator DoDeletes(List<string> groups, Action<string, List<MessageDeleteFailure>> onComplete)
		{
			string err = null;
			List<MessageDeleteFailure> failures = new List<MessageDeleteFailure>();
			foreach (string group in groups)
			{
				bool done = false;
				Request request = this.EndPoint.Post("/messages/deletemulti");
				request.AddData("mids", group);
				request.AddData("api", MessageAPI.MessageAPIVersion);
				this.EndPoint.Service(request, delegate(Response result)
				{
					if (result.sucessful)
					{
						List<MessageDeleteFailure> list = Dot.List<MessageDeleteFailure>("cants", result.hashtable, null, false);
						if (list != null)
						{
							failures.AddRange(list.ToArray());
						}
					}
					else
					{
						err = result.localizedError;
					}
					done = true;
				});
				while (!done)
				{
					yield return null;
				}
				if (!string.IsNullOrEmpty(err))
				{
					break;
				}
			}
			onComplete(err, failures);
			yield break;
		}

		// Token: 0x06001E37 RID: 7735 RVA: 0x0007EFE0 File Offset: 0x0007D1E0
		public void ClaimGift(string url, Action<string, bool> cb)
		{
			Request request = this.EndPoint.Post(url);
			request.AddData("api", MessageAPI.MessageAPIVersion);
			this.EndPoint.Service(request, delegate(Response response)
			{
				if (response.sucessful)
				{
					cb(null, true);
				}
				else
				{
					cb(response.localizedError, false);
				}
			});
		}

		// Token: 0x040013DD RID: 5085
		public static readonly int MessageAPIVersion = 2;

		// Token: 0x040013DE RID: 5086
		private MessageConfig Config;

		// Token: 0x040013DF RID: 5087
		private EndPoint EndPoint;
	}
}
