using System;

namespace EB.Sparx
{
	// Token: 0x020004CD RID: 1229
	public abstract class AuthData
	{
		// Token: 0x06001EF4 RID: 7924 RVA: 0x00081924 File Offset: 0x0007FB24
		public AuthData(Authenticator auth, object obj)
		{
			this.Authenticator = auth;
			this.Id = Dot.String("id", obj, string.Empty);
			this.Data = Dot.Object("data", obj, null);
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06001EF5 RID: 7925 RVA: 0x00081968 File Offset: 0x0007FB68
		// (set) Token: 0x06001EF6 RID: 7926 RVA: 0x00081970 File Offset: 0x0007FB70
		public Authenticator Authenticator { get; private set; }

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06001EF7 RID: 7927 RVA: 0x0008197C File Offset: 0x0007FB7C
		// (set) Token: 0x06001EF8 RID: 7928 RVA: 0x00081984 File Offset: 0x0007FB84
		public string Id { get; private set; }

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06001EF9 RID: 7929 RVA: 0x00081990 File Offset: 0x0007FB90
		// (set) Token: 0x06001EFA RID: 7930 RVA: 0x00081998 File Offset: 0x0007FB98
		public object Data { get; private set; }

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06001EFB RID: 7931
		public abstract string Name { get; }

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06001EFC RID: 7932
		public abstract string Email { get; }

		// Token: 0x06001EFD RID: 7933 RVA: 0x000819A4 File Offset: 0x0007FBA4
		public override string ToString()
		{
			return string.Format("[AuthData: Authenticator={0}, LoggedIn={1}, Id={2}, Name={3}, Email={4}]", new object[]
			{
				this.Authenticator.Name,
				this.Authenticator.IsLoggedIn,
				this.Id,
				this.Name,
				this.Email
			});
		}

		// Token: 0x06001EFE RID: 7934 RVA: 0x00081A00 File Offset: 0x0007FC00
		public override bool Equals(object obj)
		{
			if (obj is AuthData)
			{
				AuthData authData = (AuthData)obj;
				return authData.Authenticator == this.Authenticator && authData.Id == this.Id;
			}
			return false;
		}

		// Token: 0x06001EFF RID: 7935 RVA: 0x00081A48 File Offset: 0x0007FC48
		public override int GetHashCode()
		{
			return this.Authenticator.GetHashCode() ^ this.Id.GetHashCode();
		}
	}
}
