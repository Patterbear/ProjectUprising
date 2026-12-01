using System;

namespace Facebook
{
	// Token: 0x02000317 RID: 791
	public class AndroidFacebookLoader : FB.CompiledFacebookLoader
	{
		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06001269 RID: 4713 RVA: 0x0004D354 File Offset: 0x0004B554
		protected override IFacebook fb
		{
			get
			{
				return FBComponentFactory.GetComponent<AndroidFacebook>(IfNotExist.AddNew);
			}
		}
	}
}
