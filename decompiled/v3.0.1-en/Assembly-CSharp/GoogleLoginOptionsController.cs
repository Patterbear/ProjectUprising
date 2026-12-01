using System;
using EB.Sparx;

// Token: 0x02000930 RID: 2352
public class GoogleLoginOptionsController : LoginOptionsController
{
	// Token: 0x17000BCC RID: 3020
	// (get) Token: 0x060046E7 RID: 18151 RVA: 0x0016E2B0 File Offset: 0x0016C4B0
	protected override string LogoutString
	{
		get
		{
			return "ID_UI_LOGOUT_GOOGLE";
		}
	}

	// Token: 0x17000BCD RID: 3021
	// (get) Token: 0x060046E8 RID: 18152 RVA: 0x0016E2B8 File Offset: 0x0016C4B8
	protected override string LoginString
	{
		get
		{
			return "ID_UI_GooglePlayLogin";
		}
	}

	// Token: 0x17000BCE RID: 3022
	// (get) Token: 0x060046E9 RID: 18153 RVA: 0x0016E2C0 File Offset: 0x0016C4C0
	public override string AuthenticatorName
	{
		get
		{
			return GoogleAuthenticator.AuthName;
		}
	}
}
