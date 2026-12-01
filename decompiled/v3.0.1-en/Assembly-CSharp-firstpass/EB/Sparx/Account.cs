using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020004CE RID: 1230
	public class Account
	{
		// Token: 0x06001F00 RID: 7936 RVA: 0x00081A6C File Offset: 0x0007FC6C
		public Account(object obj)
		{
			Hashtable hashtable = Dot.Object("user", obj, null);
			if (hashtable != null)
			{
				this.User = Hub.Instance.UserManager.GetUser(hashtable);
			}
			Hashtable hashtable2 = Dot.Object("auth", obj, null);
			if (hashtable2 != null)
			{
				List<AuthData> list = new List<AuthData>();
				foreach (object obj2 in hashtable2)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
					Authenticator authenticator = Hub.Instance.LoginManager.GetAuthenticator(dictionaryEntry.Key.ToString());
					if (authenticator != null)
					{
						AuthData authData = authenticator.GetAuthData(dictionaryEntry.Value);
						list.Add(authData);
					}
				}
				this.Authenticators = list.ToArray();
			}
			else
			{
				this.Authenticators = new AuthData[0];
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06001F01 RID: 7937 RVA: 0x00081B78 File Offset: 0x0007FD78
		// (set) Token: 0x06001F02 RID: 7938 RVA: 0x00081B80 File Offset: 0x0007FD80
		public User User { get; private set; }

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06001F03 RID: 7939 RVA: 0x00081B8C File Offset: 0x0007FD8C
		// (set) Token: 0x06001F04 RID: 7940 RVA: 0x00081B94 File Offset: 0x0007FD94
		public AuthData[] Authenticators { get; private set; }

		// Token: 0x06001F05 RID: 7941 RVA: 0x00081BA0 File Offset: 0x0007FDA0
		public AuthData GetAuthData(string name)
		{
			foreach (AuthData authData in this.Authenticators)
			{
				if (authData.Authenticator.Name == name)
				{
					return authData;
				}
			}
			return null;
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x00081BE8 File Offset: 0x0007FDE8
		public override string ToString()
		{
			string text = string.Empty;
			foreach (AuthData authData in this.Authenticators)
			{
				text = text + authData.ToString() + ", ";
			}
			return string.Format("[Account: User={0}, Authenticators={1}]", this.User.Naid, text);
		}
	}
}
