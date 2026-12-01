using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020004D1 RID: 1233
	public class DeviceAuthenticator : Authenticator
	{
		// Token: 0x06001F10 RID: 7952 RVA: 0x00081C58 File Offset: 0x0007FE58
		public void Init(object initData, Action<string, bool> callback)
		{
			callback(null, true);
		}

		// Token: 0x06001F11 RID: 7953 RVA: 0x00081C64 File Offset: 0x0007FE64
		public void Authenticate(bool silent, Action<string, object> callback)
		{
			Hashtable hashtable = new Hashtable();
			hashtable["udid"] = Device.UniqueIdentifier;
			hashtable["deviceModel"] = SystemInfo.deviceModel;
			hashtable["deviceName"] = SystemInfo.deviceName;
			callback(null, hashtable);
		}

		// Token: 0x06001F12 RID: 7954 RVA: 0x00081CB0 File Offset: 0x0007FEB0
		public AuthData GetAuthData(object obj)
		{
			return new DeviceAuthenticator.DefaultAuthData(this, obj);
		}

		// Token: 0x06001F13 RID: 7955 RVA: 0x00081CBC File Offset: 0x0007FEBC
		public void Logout()
		{
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06001F14 RID: 7956 RVA: 0x00081CC0 File Offset: 0x0007FEC0
		public string Name
		{
			get
			{
				return DeviceAuthenticator.AuthName;
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06001F15 RID: 7957 RVA: 0x00081CC8 File Offset: 0x0007FEC8
		public bool IsLoggedIn
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06001F16 RID: 7958 RVA: 0x00081CCC File Offset: 0x0007FECC
		public AuthenticatorQuailty Quailty
		{
			get
			{
				return AuthenticatorQuailty.Low;
			}
		}

		// Token: 0x04001434 RID: 5172
		public static string AuthName = "device";

		// Token: 0x020004D2 RID: 1234
		private class DefaultAuthData : AuthData
		{
			// Token: 0x06001F17 RID: 7959 RVA: 0x00081CD0 File Offset: 0x0007FED0
			public DefaultAuthData(Authenticator auth, object data) : base(auth, data)
			{
			}

			// Token: 0x1700044E RID: 1102
			// (get) Token: 0x06001F18 RID: 7960 RVA: 0x00081CDC File Offset: 0x0007FEDC
			public override string Name
			{
				get
				{
					return Localizer.GetString("ID_SPARX_GUEST_ACCOUNT_NAME");
				}
			}

			// Token: 0x1700044F RID: 1103
			// (get) Token: 0x06001F19 RID: 7961 RVA: 0x00081CE8 File Offset: 0x0007FEE8
			public override string Email
			{
				get
				{
					return string.Empty;
				}
			}
		}
	}
}
