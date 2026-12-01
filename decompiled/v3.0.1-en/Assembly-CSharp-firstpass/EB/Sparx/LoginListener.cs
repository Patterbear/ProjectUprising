using System;

namespace EB.Sparx
{
	// Token: 0x020004EB RID: 1259
	public interface LoginListener
	{
		// Token: 0x0600203B RID: 8251
		void OnLoginStateChanged(LoginState state);

		// Token: 0x0600203C RID: 8252
		void OnEnumerate(Account[] accounts);

		// Token: 0x0600203D RID: 8253
		void OnLoggedIn();

		// Token: 0x0600203E RID: 8254
		void OnLoginFailed(string error);

		// Token: 0x0600203F RID: 8255
		void OnLoginFailed(string error, Response response);

		// Token: 0x06002040 RID: 8256
		void OnLinkFailed(string authenticatorName, string error);

		// Token: 0x06002041 RID: 8257
		void OnLinkAlreadyLinked(string authenticatorName);

		// Token: 0x06002042 RID: 8258
		void OnLinkSuccess(string authenticatorName);

		// Token: 0x06002043 RID: 8259
		void OnDisconnected(string error);

		// Token: 0x06002044 RID: 8260
		void OnDisconnected(string error, Response response);

		// Token: 0x06002045 RID: 8261
		void OnUpdateRequired(string storeUrl);

		// Token: 0x06002046 RID: 8262
		void OnLoginSupportUrl(string error, string url);

		// Token: 0x06002047 RID: 8263
		void OnTermsOfService(object data);

		// Token: 0x06002048 RID: 8264
		void OnAuthenticatorAttempt(string authenticatorName);
	}
}
