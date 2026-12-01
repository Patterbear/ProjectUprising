using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000553 RID: 1363
	public class LocalizationManager : SubSystem
	{
		// Token: 0x06002440 RID: 9280 RVA: 0x00095A04 File Offset: 0x00093C04
		public override void Connect()
		{
			ArrayList arrayList = Dot.Array("loc", base.Hub.LoginManager.LoginData, null);
			if (arrayList != null)
			{
				foreach (object obj in arrayList)
				{
					string text = Dot.String("k", obj, string.Empty);
					string text2 = Dot.Loc("v", obj, string.Empty);
					if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
					{
						Debug.Log("Updating Localization String: {0}=>{1}", new object[]
						{
							text,
							text2
						});
						Localizer.Strings[text] = text2;
					}
				}
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06002441 RID: 9281 RVA: 0x00095AF0 File Offset: 0x00093CF0
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x06002442 RID: 9282 RVA: 0x00095AF4 File Offset: 0x00093CF4
		public override void Initialize(Config config)
		{
		}
	}
}
