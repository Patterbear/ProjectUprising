using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000541 RID: 1345
	public class KabamSignupManager : SubSystem
	{
		// Token: 0x060023D3 RID: 9171 RVA: 0x000938AC File Offset: 0x00091AAC
		public void SignupLater(Action<string> cb)
		{
			if (this.KabamSignupData.ShouldPromptSignup())
			{
				this.Api.SignupLater(this.KabamSignupData.Version, this.KabamSignupData.Set, delegate(string err, Hashtable data)
				{
					if (!string.IsNullOrEmpty(err))
					{
						cb(err);
					}
					this.KabamSignupData.UpdateSignupUserData(data);
					cb(err);
				});
			}
			else
			{
				cb("signup_inv");
			}
		}

		// Token: 0x060023D4 RID: 9172 RVA: 0x00093920 File Offset: 0x00091B20
		public void SignupNever(Action<string> cb)
		{
			if (this.KabamSignupData.ShouldPromptSignup())
			{
				this.Api.SignupNever(this.KabamSignupData.Version, this.KabamSignupData.Set, delegate(string err, Hashtable data)
				{
					if (!string.IsNullOrEmpty(err))
					{
						cb(err);
					}
					this.KabamSignupData.UpdateSignupUserData(data);
					cb(err);
				});
			}
			else
			{
				cb("signup_inv");
			}
		}

		// Token: 0x060023D5 RID: 9173 RVA: 0x00093994 File Offset: 0x00091B94
		public void SignupComplete(Action<string, List<RedeemerItem>> cb)
		{
			this.Api.SignupComplete(this.KabamSignupData.Version, this.KabamSignupData.Set, delegate(string err, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err, new List<RedeemerItem>());
				}
				else
				{
					Hashtable hashtable = Dot.Object("user", data, null);
					if (hashtable != null)
					{
						this.KabamSignupData.UpdateSignupUserData(hashtable);
					}
					List<RedeemerItem> obj = Dot.List<RedeemerItem>("awarded", data, new List<RedeemerItem>(), false);
					cb(err, obj);
				}
			});
		}

		// Token: 0x060023D6 RID: 9174 RVA: 0x000939E4 File Offset: 0x00091BE4
		public override void Initialize(Config config)
		{
			this.Api = new KabamSignupAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x060023D7 RID: 9175 RVA: 0x000939FC File Offset: 0x00091BFC
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("kabamsignup", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.KabamSignupData = new KabamSignupData(hashtable);
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x060023D8 RID: 9176 RVA: 0x00093A40 File Offset: 0x00091C40
		public override void Disconnect(bool isLogout)
		{
			this.KabamSignupData = new KabamSignupData(null);
		}

		// Token: 0x060023D9 RID: 9177 RVA: 0x00093A50 File Offset: 0x00091C50
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (KabamSignupManager.<>f__switch$map14 == null)
				{
					KabamSignupManager.<>f__switch$map14 = new Dictionary<string, int>(1)
					{
						{
							"signup",
							0
						}
					};
				}
				int num;
				if (KabamSignupManager.<>f__switch$map14.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						Hashtable hashtable = payload as Hashtable;
						if (hashtable != null)
						{
							this.KabamSignupData.UpdateSignupUserData(hashtable);
							if (this.OnKabamSignupComplete != null)
							{
								this.OnKabamSignupComplete();
							}
						}
					}
				}
			}
		}

		// Token: 0x060023DA RID: 9178 RVA: 0x00093AE4 File Offset: 0x00091CE4
		public List<RedeemerItem> GetSignupAwards()
		{
			return this.KabamSignupData.Awards;
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x00093AF4 File Offset: 0x00091CF4
		public bool ShouldPromptSignup()
		{
			return this.KabamSignupData.ShouldPromptSignup();
		}

		// Token: 0x060023DC RID: 9180 RVA: 0x00093B04 File Offset: 0x00091D04
		public bool ShouldDisplayBadge()
		{
			return this.KabamSignupData.ShouldDisplayBadge();
		}

		// Token: 0x060023DD RID: 9181 RVA: 0x00093B14 File Offset: 0x00091D14
		public bool CanClaimRewards()
		{
			return this.KabamSignupData.CanClaimRewards();
		}

		// Token: 0x0400165D RID: 5725
		private KabamSignupAPI Api;

		// Token: 0x0400165E RID: 5726
		private KabamSignupData KabamSignupData = new KabamSignupData(null);

		// Token: 0x0400165F RID: 5727
		public KabamSignupManager.KabamSignupEventDel OnKabamSignupComplete;

		// Token: 0x0200092A RID: 2346
		// (Invoke) Token: 0x06003C79 RID: 15481
		public delegate void KabamSignupEventDel();
	}
}
