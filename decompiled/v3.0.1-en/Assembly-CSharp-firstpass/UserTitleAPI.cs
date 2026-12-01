using System;
using System.Collections;
using EB;
using EB.Sparx;

// Token: 0x020004CB RID: 1227
public class UserTitleAPI
{
	// Token: 0x06001EE9 RID: 7913 RVA: 0x00081690 File Offset: 0x0007F890
	public UserTitleAPI(EndPoint endpoint)
	{
		this._endPoint = endpoint;
	}

	// Token: 0x06001EEA RID: 7914 RVA: 0x000816A8 File Offset: 0x0007F8A8
	public void SetLocalTitle(string id, EB.Action<string, Hashtable> callback)
	{
		Request request = this._endPoint.Post("/usertitle/settitle");
		request.AddData("api", this.APIVersion);
		request.AddData("titleId", id);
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

	// Token: 0x04001426 RID: 5158
	private readonly int APIVersion = 1;

	// Token: 0x04001427 RID: 5159
	private EndPoint _endPoint;
}
