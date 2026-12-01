using System;
using UnityEngine;

namespace Kabam.Soda.PlatformStrategies
{
	// Token: 0x020006D0 RID: 1744
	public class Editor : IStrategy
	{
		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x060030A2 RID: 12450 RVA: 0x000CDB1C File Offset: 0x000CBD1C
		public string Version
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060030A3 RID: 12451 RVA: 0x000CDB20 File Offset: 0x000CBD20
		public void Init(string gameObjectName, string clientId, string mobileKey, string wskeUrl, string unityVersion, string kabamSodaUnityVersion = "", bool increaseLogging = false)
		{
			Debug.Log(string.Format("SODA Configure:\n\tgameObjectName: {0}\n\tclientId: {1}\n\tmobileKey: {2}\n\twskeUrl: {3}\n\tunityVersion: {4}\n\tkabamSodaUnityVersion: {5}\n\tincreaseLogging: {6}", new object[]
			{
				gameObjectName,
				clientId,
				mobileKey,
				wskeUrl,
				unityVersion,
				kabamSodaUnityVersion,
				increaseLogging
			}));
		}

		// Token: 0x060030A4 RID: 12452 RVA: 0x000CDB68 File Offset: 0x000CBD68
		public void Login(string playerId, string playerCertificate, string languageCode, string countryCode)
		{
			Debug.Log(string.Format("SODA Login:\n\tplayerId: {0}\n\tplayerCertificate: {1}\n\tlanguageCode: {2}\n\tcountryCode: {3}", new object[]
			{
				playerId,
				playerCertificate,
				languageCode,
				countryCode
			}));
		}

		// Token: 0x060030A5 RID: 12453 RVA: 0x000CDB9C File Offset: 0x000CBD9C
		public void ShowKabamAccountUI(KabamAccountView view)
		{
			Debug.Log("PlatformStrategies.Editor.ShowKabamAccountUI(" + view + ")");
		}

		// Token: 0x060030A6 RID: 12454 RVA: 0x000CDBB8 File Offset: 0x000CBDB8
		public void SetKabamAccount(string authToken)
		{
			Debug.Log("PlatformStrategies.Editor.SetKabamAccount(" + authToken + ")");
		}

		// Token: 0x060030A7 RID: 12455 RVA: 0x000CDBD0 File Offset: 0x000CBDD0
		public void Logout()
		{
			Debug.Log("PlatformStrategies.Editor.Logout()");
		}

		// Token: 0x060030A8 RID: 12456 RVA: 0x000CDBDC File Offset: 0x000CBDDC
		public void KabamAccountLogin(KabamAccountView view)
		{
			Debug.Log("PlatformStrategies.Editor.KabamAccountLogin(" + view + ")");
		}

		// Token: 0x060030A9 RID: 12457 RVA: 0x000CDBF8 File Offset: 0x000CBDF8
		public void KabamAccountLogin()
		{
			Debug.Log("PlatformStrategies.Editor.KabamAccountLogin()");
		}
	}
}
