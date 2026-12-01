using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020005C2 RID: 1474
	public class TosManager : SubSystem
	{
		// Token: 0x060028A1 RID: 10401 RVA: 0x000A5848 File Offset: 0x000A3A48
		public override void Initialize(Config config)
		{
			this._loginListener = config.LoginConfig.Listener;
		}

		// Token: 0x060028A2 RID: 10402 RVA: 0x000A585C File Offset: 0x000A3A5C
		public override void Connect()
		{
			this._data = Dot.Object("tos", base.Hub.LoginManager.LoginData, null);
			if (this._data != null)
			{
				this._loginListener.OnTermsOfService(this._data);
			}
			else
			{
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x060028A3 RID: 10403 RVA: 0x000A58B4 File Offset: 0x000A3AB4
		public void GetToS(Action<string, object> cb)
		{
			Request request = base.Hub.ApiEndPoint.Get("/tos");
			base.Hub.ApiEndPoint.Service(request, delegate(Response obj)
			{
				if (obj.sucessful)
				{
					cb(null, obj.result);
				}
				else
				{
					cb(obj.localizedError, null);
				}
			});
		}

		// Token: 0x060028A4 RID: 10404 RVA: 0x000A5904 File Offset: 0x000A3B04
		public void Accept()
		{
			Request request = base.Hub.ApiEndPoint.Post("/tos/accept");
			request.AddData("version", Dot.Integer("version", this._data, 0));
			base.Hub.ApiEndPoint.Service(request, delegate(Response obj)
			{
				if (obj.sucessful)
				{
					base.State = SubSystemState.Connected;
				}
				else
				{
					base.FatalError(obj.localizedError);
				}
			});
		}

		// Token: 0x060028A5 RID: 10405 RVA: 0x000A5968 File Offset: 0x000A3B68
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x040018F4 RID: 6388
		private LoginListener _loginListener;

		// Token: 0x040018F5 RID: 6389
		private Hashtable _data;
	}
}
