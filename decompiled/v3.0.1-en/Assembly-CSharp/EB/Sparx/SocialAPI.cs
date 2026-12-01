using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020007F7 RID: 2039
	public class SocialAPI : SparxAPI
	{
		// Token: 0x06003ABB RID: 15035 RVA: 0x00149B38 File Offset: 0x00147D38
		public SocialAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06003ABC RID: 15036 RVA: 0x00149B48 File Offset: 0x00147D48
		public void FindUidByName(string name, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Post("/social/findUidByName");
			request.AddData("name", name);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
					return;
				}
				callback(SparxAPI.CheckError(result.error.ToString()), null);
			});
		}

		// Token: 0x06003ABD RID: 15037 RVA: 0x00149B98 File Offset: 0x00147D98
		public void GetAdHocPortraitInfo(List<Id> uidList, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get("/social/getAdHocPortraitInfo");
			request.AddData("uidList", uidList);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
					return;
				}
				callback(SparxAPI.CheckError(result.error.ToString()), null);
			});
		}

		// Token: 0x06003ABE RID: 15038 RVA: 0x00149BE8 File Offset: 0x00147DE8
		public void GetFriendsPortraitInfo(Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get("/social/getFriendsPortraitInfo");
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
					return;
				}
				callback(SparxAPI.CheckError(result.error.ToString()), null);
			});
		}

		// Token: 0x06003ABF RID: 15039 RVA: 0x00149C2C File Offset: 0x00147E2C
		public void GetPlayerCurrentCharacter(long otherUid, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._api.Get("/social/playerCurrentCharacter/" + otherUid.ToString());
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
					return;
				}
				callback(SparxAPI.CheckError(result.error.ToString()), null);
			});
		}

		// Token: 0x06003AC0 RID: 15040 RVA: 0x00149C7C File Offset: 0x00147E7C
		public void SetSocialEndpoint(EndPoint social)
		{
			this._social = social;
		}

		// Token: 0x06003AC1 RID: 15041 RVA: 0x00149C88 File Offset: 0x00147E88
		public void UploadPortrait(int characterId, string portraitInBase64, Action<eResponseCode, Hashtable> callback)
		{
			Request request = this._social.Post("/social/uploadPortrait");
			request.AddData("characterId", characterId);
			request.AddData("portrait", portraitInBase64);
			this._social.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
					return;
				}
				callback(SparxAPI.CheckError(result.error.ToString()), null);
			});
		}

		// Token: 0x0400449E RID: 17566
		private EndPoint _social;

		// Token: 0x0400449F RID: 17567
		private EndPoint _api;
	}
}
