using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020004A4 RID: 1188
	public class LoginAPI
	{
		// Token: 0x06001DB1 RID: 7601 RVA: 0x0007D764 File Offset: 0x0007B964
		public LoginAPI(EndPoint endpoint)
		{
			this._endPoint = endpoint;
			this._deviceInfo = Version.GetDeviceInfo();
			this._deviceInfo["udid"] = Device.UniqueIdentifier;
			this._benchmarkInfo = BenchmarkManager.GetDeviceBenchmarks();
		}

		// Token: 0x06001DB3 RID: 7603 RVA: 0x0007D7B8 File Offset: 0x0007B9B8
		private void AddData(Request request)
		{
			request.AddData("platform", Device.MobilePlatform);
			request.AddData("device", this._deviceInfo);
			request.AddData("benchmark", this._benchmarkInfo);
			request.AddData("version", Version.GetVersion());
			request.AddData("locale", Version.GetLocale());
			request.AddData("lang", Localizer.GetSparxLanguageCode(Hub.Instance.Config.Locale));
			request.AddData("cellular", (Application.internetReachability != NetworkReachability.ReachableViaCarrierDataNetwork) ? 0 : 1);
			request.AddData("tz", Version.GetTimeZoneOffset());
			request.AddData("lsurl", true);
		}

		// Token: 0x06001DB4 RID: 7604 RVA: 0x0007D880 File Offset: 0x0007BA80
		private Request Post(string path)
		{
			Request request = this._endPoint.Post(path);
			this.AddData(request);
			return request;
		}

		// Token: 0x06001DB5 RID: 7605 RVA: 0x0007D8A4 File Offset: 0x0007BAA4
		public void Init(Action<string, object> callback)
		{
			Request request = this.Post("/auth/init");
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null, res.result);
				}
				else
				{
					callback(res.localizedError, null);
				}
			});
		}

		// Token: 0x06001DB6 RID: 7606 RVA: 0x0007D8E4 File Offset: 0x0007BAE4
		public void Enumerate(object authData, Action<string, ArrayList> callback)
		{
			Request request = this.Post("/auth/enumerate");
			request.AddData("auth", authData);
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null, res.arrayList);
				}
				else
				{
					callback(res.localizedError, null);
				}
			});
		}

		// Token: 0x06001DB7 RID: 7607 RVA: 0x0007D930 File Offset: 0x0007BB30
		public void PreLogin(string sha1, Action<string, object> callback)
		{
			Request request = this.Post("/auth/prelogin");
			request.AddData("_v", 4);
			request.AddData("sha1", sha1);
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null, res.result);
				}
				else
				{
					callback(res.localizedError, res.result);
				}
			});
		}

		// Token: 0x06001DB8 RID: 7608 RVA: 0x0007D98C File Offset: 0x0007BB8C
		public void Login(string authenticator, object credentials, Hashtable addData, Action<string, object> callback)
		{
			Request request = this.Post("/auth/login");
			request.AddData("authenticator", authenticator);
			request.AddData("credentials", credentials);
			request.AddData("_v", 4);
			if (addData != null)
			{
				request.AddData(addData);
			}
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					string value = Dot.String("stoken", res.hashtable, null);
					if (!string.IsNullOrEmpty(value))
					{
						this._endPoint.AddData(string.Empty, "stoken", value);
						BugReport.AddData("stoken", value);
					}
					callback(null, res.hashtable);
				}
				else
				{
					callback(res.localizedError, res.result);
				}
			});
		}

		// Token: 0x06001DB9 RID: 7609 RVA: 0x0007DA0C File Offset: 0x0007BC0C
		public void GetLinkedAccounts(Action<string, ArrayList> callback)
		{
			Request request = this._endPoint.Get("/account");
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null, res.arrayList);
				}
				else
				{
					callback(res.localizedError, null);
				}
			});
		}

		// Token: 0x06001DBA RID: 7610 RVA: 0x0007DA50 File Offset: 0x0007BC50
		public void Unlink(string authenticator, string aid, Action<string> callback)
		{
			Request request = this._endPoint.Post("/account/unlink");
			request.AddData("authenticator", authenticator);
			request.AddData("aid", aid);
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null);
				}
				else
				{
					callback(res.localizedError);
				}
			});
		}

		// Token: 0x06001DBB RID: 7611 RVA: 0x0007DAAC File Offset: 0x0007BCAC
		public void Link(string authenticator, object credentials, Action<string, object> callback)
		{
			Request request = this.Post("/account/link");
			request.AddData("authenticator", authenticator);
			request.AddData("credentials", credentials);
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					string value = Dot.String("stoken", res.hashtable, null);
					if (!string.IsNullOrEmpty(value))
					{
						this._endPoint.AddData(string.Empty, "stoken", value);
						BugReport.AddData("stoken", value);
					}
					callback(null, res.hashtable);
				}
				else
				{
					callback(res.localizedError, res.result);
				}
			});
		}

		// Token: 0x06001DBC RID: 7612 RVA: 0x0007DB0C File Offset: 0x0007BD0C
		public void LoginData(Action<string, Hashtable> callback)
		{
			Request request = this._endPoint.Get("/account/data", LoginAPI.LoginDataDelegate);
			Hashtable hashtable = new Hashtable();
			foreach (Manager manager in Hub.Instance.Managers)
			{
				if (manager.Version > 1)
				{
					hashtable[manager.Name] = manager.Version;
				}
			}
			request.AddData("apiversions", hashtable);
			NotificationParams prioritizedLocalNotification = Hub.Instance.NotificationsManager.PrioritizedLocalNotification;
			if (prioritizedLocalNotification != null)
			{
				request.AddData("nid", prioritizedLocalNotification.Id);
				request.AddData("ncat", prioritizedLocalNotification.Category);
				string callToAction = prioritizedLocalNotification.CallToAction;
				if (!string.IsNullOrEmpty(callToAction))
				{
					request.AddData("ncta", callToAction);
				}
			}
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null, res.hashtable);
				}
				else
				{
					callback(res.localizedError, null);
				}
			});
		}

		// Token: 0x06001DBD RID: 7613 RVA: 0x0007DC14 File Offset: 0x0007BE14
		public void CheckName(string name, Action<string> callback)
		{
			Request request = this._endPoint.Post("/account/check-name");
			request.AddData("name", name);
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null);
				}
				else
				{
					callback(res.localizedError);
				}
			});
		}

		// Token: 0x06001DBE RID: 7614 RVA: 0x0007DC64 File Offset: 0x0007BE64
		public void SetName(string name, bool assignUnique, Action<string, string, object> callback)
		{
			Request request = this._endPoint.Post("/account/name");
			request.AddData("name", name);
			request.AddData("assignUnique", assignUnique);
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null, null, res.hashtable);
				}
				else
				{
					callback(res.localizedError, res.error.ToString().Replace("Error: ", string.Empty), null);
				}
			});
		}

		// Token: 0x06001DBF RID: 7615 RVA: 0x0007DCC8 File Offset: 0x0007BEC8
		public void ChangeName(string name, bool assignUnique, Action<string, string, object> callback)
		{
			Request request = this._endPoint.Post("/fusionaccount/changeName");
			request.AddData("name", name);
			request.AddData("assignUnique", assignUnique);
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null, null, res.hashtable);
				}
				else
				{
					callback(res.localizedError, res.error.ToString().Replace("Error: ", string.Empty), null);
				}
			});
		}

		// Token: 0x06001DC0 RID: 7616 RVA: 0x0007DD2C File Offset: 0x0007BF2C
		public void GetNameChangeCost(Action<string, object> callback)
		{
			Request request = this._endPoint.Get("/fusionaccount/getNameChangeCost");
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null, res.hashtable);
				}
				else
				{
					callback(res.error.ToString(), null);
				}
			});
		}

		// Token: 0x06001DC1 RID: 7617 RVA: 0x0007DD70 File Offset: 0x0007BF70
		public void GetSupportUrl(Action<string, object> callback)
		{
			Request request = this._endPoint.Get("/account/support");
			this._endPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null, res.hashtable);
				}
				else
				{
					callback(res.localizedError, null);
				}
			});
		}

		// Token: 0x040013A4 RID: 5028
		public const string LoginDataUri = "/account/data";

		// Token: 0x040013A5 RID: 5029
		private EndPoint _endPoint;

		// Token: 0x040013A6 RID: 5030
		private Hashtable _deviceInfo;

		// Token: 0x040013A7 RID: 5031
		private Hashtable _benchmarkInfo;

		// Token: 0x040013A8 RID: 5032
		public static Dictionary<string, Request.ParseJSONDelegate> LoginDataDelegate = new Dictionary<string, Request.ParseJSONDelegate>();
	}
}
