using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020004B3 RID: 1203
	public class NotificationsAPI
	{
		// Token: 0x06001E38 RID: 7736 RVA: 0x0007F038 File Offset: 0x0007D238
		public NotificationsAPI(EndPoint endpoint)
		{
			this.EndPoint = endpoint;
		}

		// Token: 0x06001E39 RID: 7737 RVA: 0x0007F050 File Offset: 0x0007D250
		public void RegisterPushToken(string token, Action<string, bool> cb)
		{
			Request request = this.EndPoint.Post("/notifications/registertoken");
			request.AddData("api", this.NotificationsAPIVersion);
			request.AddData("token", token);
			this.EndPoint.Service(request, delegate(Response response)
			{
				if (response.sucessful)
				{
					bool obj = Dot.Bool("success", response.hashtable, false);
					cb(null, obj);
				}
				else
				{
					cb(response.localizedError, false);
				}
			});
		}

		// Token: 0x06001E3A RID: 7738 RVA: 0x0007F0B8 File Offset: 0x0007D2B8
		public void AdjustNotificationFilters(List<NotificationCategory> categories, Action<string, Hashtable> callback)
		{
			if (categories.Count == 0)
			{
				callback(null, new Hashtable());
				return;
			}
			Request request = this.EndPoint.Post("/notifications/adjust_filters");
			request.AddData("api", this.NotificationsAPIVersion);
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < categories.Count; i++)
			{
				NotificationCategory notificationCategory = categories[i];
				Hashtable hashtable = new Hashtable();
				hashtable["category"] = notificationCategory.Category;
				hashtable["filtered"] = !notificationCategory.Enabled;
				arrayList.Add(hashtable);
			}
			request.AddData("categories", arrayList);
			this.EndPoint.Service(request, delegate(Response response)
			{
				Debug.LogWarning(response.text, new object[0]);
				if (response.sucessful)
				{
					callback(null, response.hashtable);
				}
				else
				{
					callback(response.localizedError, null);
				}
			});
		}

		// Token: 0x040013E0 RID: 5088
		private readonly int NotificationsAPIVersion = 3;

		// Token: 0x040013E1 RID: 5089
		private EndPoint EndPoint;
	}
}
