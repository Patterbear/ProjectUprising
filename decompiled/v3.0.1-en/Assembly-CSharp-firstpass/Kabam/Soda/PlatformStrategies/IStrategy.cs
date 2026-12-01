using System;

namespace Kabam.Soda.PlatformStrategies
{
	// Token: 0x020006D1 RID: 1745
	public interface IStrategy
	{
		// Token: 0x060030AA RID: 12458
		void Init(string gameObjectName, string clientId, string mobileKey, string wskeUrl, string unityVersion, string kabamSodaUnityVersion = "", bool increaseLogging = false);

		// Token: 0x060030AB RID: 12459
		void Login(string playerId, string playerCertificate, string languageCode, string countryCode);

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x060030AC RID: 12460
		string Version { get; }

		// Token: 0x060030AD RID: 12461
		void ShowKabamAccountUI(KabamAccountView view);

		// Token: 0x060030AE RID: 12462
		void SetKabamAccount(string authToken);

		// Token: 0x060030AF RID: 12463
		void Logout();

		// Token: 0x060030B0 RID: 12464
		void KabamAccountLogin(KabamAccountView view);

		// Token: 0x060030B1 RID: 12465
		void KabamAccountLogin();
	}
}
