using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004A1 RID: 1185
	public class KabamSignupAPI
	{
		// Token: 0x06001DA2 RID: 7586 RVA: 0x0007D3C0 File Offset: 0x0007B5C0
		public KabamSignupAPI(EndPoint endpoint)
		{
			this.EndPoint = endpoint;
		}

		// Token: 0x06001DA4 RID: 7588 RVA: 0x0007D3D8 File Offset: 0x0007B5D8
		public void SignupLater(string version, string set, Action<string, Hashtable> cb)
		{
			Request request = this.EndPoint.Post("/kabamsignup/signup/later");
			request.AddData("api", KabamSignupAPI.KabamSignupAPIVersion);
			request.AddData("hash", version);
			request.AddData("set", set);
			this.EndPoint.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					Debug.Log("SignupLater Error: {0}", new object[]
					{
						result.localizedError
					});
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x06001DA5 RID: 7589 RVA: 0x0007D44C File Offset: 0x0007B64C
		public void SignupNever(string version, string set, Action<string, Hashtable> cb)
		{
			Request request = this.EndPoint.Post("/kabamsignup/signup/never");
			request.AddData("api", KabamSignupAPI.KabamSignupAPIVersion);
			request.AddData("hash", version);
			request.AddData("set", set);
			this.EndPoint.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					Debug.Log("SignupNever Error: {0}", new object[]
					{
						result.localizedError
					});
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x06001DA6 RID: 7590 RVA: 0x0007D4C0 File Offset: 0x0007B6C0
		public void SignupComplete(string version, string set, Action<string, Hashtable> cb)
		{
			Request request = this.EndPoint.Post("/kabamsignup/signup/complete");
			request.AddData("api", KabamSignupAPI.KabamSignupAPIVersion);
			request.AddData("hash", version);
			request.AddData("set", set);
			this.EndPoint.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else
				{
					Debug.Log("SignupComplete Error: {0}", new object[]
					{
						result.localizedError
					});
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x0400139E RID: 5022
		public static readonly int KabamSignupAPIVersion = 1;

		// Token: 0x0400139F RID: 5023
		private EndPoint EndPoint;
	}
}
