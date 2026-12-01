using System;

namespace EB.Sparx
{
	// Token: 0x02000555 RID: 1365
	public class LoginConfig
	{
		// Token: 0x040016C0 RID: 5824
		public LoginListener Listener = new DefaultLoginListener();

		// Token: 0x040016C1 RID: 5825
		public Type[] Authenticators = new Type[]
		{
			typeof(DeviceAuthenticator),
			typeof(GameCenterAuthenticator),
			typeof(FacebookAuthenticator),
			typeof(KabamAuthenticator),
			typeof(GoogleAuthenticator)
		};
	}
}
