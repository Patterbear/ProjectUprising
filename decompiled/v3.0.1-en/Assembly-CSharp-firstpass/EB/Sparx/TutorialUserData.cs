using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020005C7 RID: 1479
	public class TutorialUserData
	{
		// Token: 0x060028B9 RID: 10425 RVA: 0x000A60F8 File Offset: 0x000A42F8
		public TutorialUserData(string tutorialId, Hashtable data = null)
		{
			this.TutorialId = tutorialId;
			this.Branches = new TutorialBranchDict();
			if (data != null)
			{
				this.CurrentBranchID = Dot.String("current_bid", data, string.Empty);
				this.State = Util.GetEnumValueFromString<TutorialState>(Dot.String("s", data, TutorialState.not_started.ToString()));
				Hashtable hashtable = Dot.Object("branches", data, null);
				if (hashtable != null)
				{
					foreach (object obj in hashtable)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						this.Branches[dictionaryEntry.Key.ToString()] = new TutorialBranchData(dictionaryEntry.Key.ToString(), hashtable);
					}
				}
			}
			else
			{
				this.CurrentBranchID = string.Empty;
				this.State = TutorialState.not_started;
			}
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x060028BA RID: 10426 RVA: 0x000A6204 File Offset: 0x000A4404
		// (set) Token: 0x060028BB RID: 10427 RVA: 0x000A620C File Offset: 0x000A440C
		public string TutorialId { get; private set; }

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x060028BC RID: 10428 RVA: 0x000A6218 File Offset: 0x000A4418
		// (set) Token: 0x060028BD RID: 10429 RVA: 0x000A6220 File Offset: 0x000A4420
		public string CurrentBranchID { get; private set; }

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x060028BE RID: 10430 RVA: 0x000A622C File Offset: 0x000A442C
		// (set) Token: 0x060028BF RID: 10431 RVA: 0x000A6234 File Offset: 0x000A4434
		public TutorialState State { get; private set; }

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x060028C0 RID: 10432 RVA: 0x000A6240 File Offset: 0x000A4440
		// (set) Token: 0x060028C1 RID: 10433 RVA: 0x000A6248 File Offset: 0x000A4448
		public TutorialBranchDict Branches { get; private set; }
	}
}
