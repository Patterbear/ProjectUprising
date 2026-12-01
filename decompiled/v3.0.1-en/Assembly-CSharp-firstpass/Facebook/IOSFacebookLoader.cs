using System;

namespace Facebook
{
	// Token: 0x0200032D RID: 813
	public class IOSFacebookLoader : FB.CompiledFacebookLoader
	{
		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06001315 RID: 4885 RVA: 0x0004EB48 File Offset: 0x0004CD48
		protected override IFacebook fb
		{
			get
			{
				return FBComponentFactory.GetComponent<IOSFacebook>(IfNotExist.AddNew);
			}
		}
	}
}
