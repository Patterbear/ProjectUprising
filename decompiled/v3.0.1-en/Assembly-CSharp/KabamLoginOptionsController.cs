using System;
using EB.Sparx;

// Token: 0x02000931 RID: 2353
public class KabamLoginOptionsController : LoginOptionsController
{
	// Token: 0x17000BCF RID: 3023
	// (get) Token: 0x060046EB RID: 18155 RVA: 0x0016E2D0 File Offset: 0x0016C4D0
	protected override string LogoutString
	{
		get
		{
			return "ID_UI_LOGOUT_KABAM";
		}
	}

	// Token: 0x17000BD0 RID: 3024
	// (get) Token: 0x060046EC RID: 18156 RVA: 0x0016E2D8 File Offset: 0x0016C4D8
	protected override string LoginString
	{
		get
		{
			return "ID_UI_KabamLogin";
		}
	}

	// Token: 0x17000BD1 RID: 3025
	// (get) Token: 0x060046ED RID: 18157 RVA: 0x0016E2E0 File Offset: 0x0016C4E0
	public override string AuthenticatorName
	{
		get
		{
			return KabamAuthenticator.AuthName;
		}
	}

	// Token: 0x04004C77 RID: 19575
	private Authenticator _kabamAuth;
}
