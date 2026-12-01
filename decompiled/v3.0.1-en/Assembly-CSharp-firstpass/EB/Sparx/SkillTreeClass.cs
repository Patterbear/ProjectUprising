using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020005AB RID: 1451
	public class SkillTreeClass
	{
		// Token: 0x0600280A RID: 10250 RVA: 0x000A3108 File Offset: 0x000A1308
		public SkillTreeClass(Hashtable data = null)
		{
			if (data == null)
			{
				return;
			}
			this.id = Dot.String("id", data, string.Empty);
			this.localizedName = Dot.Loc("name", data, string.Empty);
			this.localizedDescription = Dot.Loc("description", data, string.Empty);
			this.status = Dot.Enum<SkillTreeClass.Status>("status", data, SkillTreeClass.Status.Unknown);
		}

		// Token: 0x0400189E RID: 6302
		public string id;

		// Token: 0x0400189F RID: 6303
		public string localizedName;

		// Token: 0x040018A0 RID: 6304
		public string localizedDescription;

		// Token: 0x040018A1 RID: 6305
		public SkillTreeClass.Status status;

		// Token: 0x020005AC RID: 1452
		public enum Status
		{
			// Token: 0x040018A3 RID: 6307
			Unknown,
			// Token: 0x040018A4 RID: 6308
			Enabled,
			// Token: 0x040018A5 RID: 6309
			Disabled,
			// Token: 0x040018A6 RID: 6310
			ComingSoon
		}
	}
}
