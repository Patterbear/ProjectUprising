using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020008B2 RID: 2226
	public class FusionMessageManager : Manager
	{
		// Token: 0x0600420B RID: 16907 RVA: 0x0015B660 File Offset: 0x00159860
		public override void Initialize(Config config)
		{
			this._api = new FusionMessageAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x0600420C RID: 16908 RVA: 0x0015B678 File Offset: 0x00159878
		public override void Async(string message, object payload)
		{
			if (message != null)
			{
				if (FusionMessageManager.<>f__switch$map23 == null)
				{
					FusionMessageManager.<>f__switch$map23 = new Dictionary<string, int>(1)
					{
						{
							"1",
							0
						}
					};
				}
				int num;
				if (FusionMessageManager.<>f__switch$map23.TryGetValue(message, out num))
				{
					if (num == 0)
					{
						this.OnReceiveMessageNewMessage();
					}
				}
			}
		}

		// Token: 0x0600420D RID: 16909 RVA: 0x0015B6D8 File Offset: 0x001598D8
		public void Delete(string messageId, bool isMassMessage, Action<eResponseCode> callback)
		{
			this._api.Delete(messageId, isMassMessage, delegate(eResponseCode response, Hashtable result)
			{
				if (callback != null)
				{
					callback(response);
				}
			});
		}

		// Token: 0x0600420E RID: 16910 RVA: 0x0015B70C File Offset: 0x0015990C
		public void GetMessageHeaders(int skip, int limit, Action<eResponseCode, MessageHeadersData> callback = null)
		{
			this._api.List(skip, limit, delegate(eResponseCode response, Hashtable result)
			{
				if (response != eResponseCode.Success)
				{
					if (callback != null)
					{
						callback(response, null);
					}
					return;
				}
				MessageHeadersData obj = new MessageHeadersData(result);
				if (callback != null)
				{
					callback(response, obj);
				}
			});
		}

		// Token: 0x0600420F RID: 16911 RVA: 0x0015B740 File Offset: 0x00159940
		public void Read(string messageId, bool isMassMessage, bool isMarkRead, Action<eResponseCode, MessageData> callback = null)
		{
			this._api.Read(messageId, isMassMessage, isMarkRead, delegate(eResponseCode response, Hashtable result)
			{
				if (response != eResponseCode.Success)
				{
					if (callback != null)
					{
						callback(response, null);
					}
					return;
				}
				MessageData messageData = new MessageData(result);
				messageData.IsMassMessage = isMassMessage;
				if (callback != null)
				{
					callback(response, messageData);
				}
			});
		}

		// Token: 0x06004210 RID: 16912 RVA: 0x0015B784 File Offset: 0x00159984
		protected void OnReceiveMessageNewMessage()
		{
			if (this.OnNewMessage == null)
			{
				return;
			}
			this.OnNewMessage();
		}

		// Token: 0x040048F2 RID: 18674
		private const string kNotificationMessageNewMessage = "1";

		// Token: 0x040048F3 RID: 18675
		public Action OnNewMessage;

		// Token: 0x040048F4 RID: 18676
		private FusionMessageAPI _api;
	}
}
