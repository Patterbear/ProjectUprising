using System;

namespace EB.Sparx
{
	// Token: 0x020004D0 RID: 1232
	public interface Authenticator
	{
		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06001F07 RID: 7943
		string Name { get; }

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06001F08 RID: 7944
		bool IsLoggedIn { get; }

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06001F09 RID: 7945
		AuthenticatorQuailty Quailty { get; }

		// Token: 0x06001F0A RID: 7946
		void Init(object initData, Action<string, bool> callback);

		// Token: 0x06001F0B RID: 7947
		void Authenticate(bool silent, Action<string, object> callback);

		// Token: 0x06001F0C RID: 7948
		void Logout();

		// Token: 0x06001F0D RID: 7949
		AuthData GetAuthData(object obj);
	}
}
