using System;

namespace Kabam.Soda.PlatformStrategies
{
	// Token: 0x020006D2 RID: 1746
	public class Null : IStrategy
	{
		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x060030B3 RID: 12467 RVA: 0x000CDC0C File Offset: 0x000CBE0C
		public string Version
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060030B4 RID: 12468 RVA: 0x000CDC10 File Offset: 0x000CBE10
		public void Init(string gameObjectName, string clientId, string mobileKey, string wskeUrl, string unityVersion, string kabamSodaUnityVersion = "", bool increaseLogging = false)
		{
		}

		// Token: 0x060030B5 RID: 12469 RVA: 0x000CDC14 File Offset: 0x000CBE14
		public void Login(string playerId, string playerCertificate, string languageCode, string countryCode)
		{
		}

		// Token: 0x060030B6 RID: 12470 RVA: 0x000CDC18 File Offset: 0x000CBE18
		public void ShowKabamAccountUI(KabamAccountView view)
		{
		}

		// Token: 0x060030B7 RID: 12471 RVA: 0x000CDC1C File Offset: 0x000CBE1C
		public void SetKabamAccount(string authToken)
		{
		}

		// Token: 0x060030B8 RID: 12472 RVA: 0x000CDC20 File Offset: 0x000CBE20
		public void Logout()
		{
		}

		// Token: 0x060030B9 RID: 12473 RVA: 0x000CDC24 File Offset: 0x000CBE24
		public void KabamAccountLogin(KabamAccountView view)
		{
		}

		// Token: 0x060030BA RID: 12474 RVA: 0x000CDC28 File Offset: 0x000CBE28
		public void KabamAccountLogin()
		{
		}
	}
}
