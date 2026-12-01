using System;

namespace Facebook
{
	// Token: 0x0200031B RID: 795
	public class EditorFacebookLoader : FB.CompiledFacebookLoader
	{
		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600128A RID: 4746 RVA: 0x0004DACC File Offset: 0x0004BCCC
		protected override IFacebook fb
		{
			get
			{
				return FBComponentFactory.GetComponent<EditorFacebook>(IfNotExist.AddNew);
			}
		}
	}
}
