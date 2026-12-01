using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000549 RID: 1353
	public class LeaderboardS3Entry : Dot.IDotListItem
	{
		// Token: 0x060023F0 RID: 9200 RVA: 0x000942DC File Offset: 0x000924DC
		public LeaderboardS3Entry(Hashtable data = null)
		{
			this.name = Dot.String("n", data, string.Empty);
			this.tag = Dot.String("t", data, string.Empty);
			this.uid = new Id(Dot.Find("u", data));
			this.rank = Dot.Integer("r", data, -1);
			this.score = Dot.Integer("s", data, -1);
			this.bid = Dot.String("b", data, string.Empty);
			this.factionId = Dot.String("fid", data, string.Empty);
			this.factionTs = Dot.Integer("fts", data, 0);
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x060023F1 RID: 9201 RVA: 0x00094394 File Offset: 0x00092594
		public bool IsValid
		{
			get
			{
				return this.rank > 0 && this.score >= 0 && this.uid != Id.Null;
			}
		}

		// Token: 0x060023F2 RID: 9202 RVA: 0x000943C4 File Offset: 0x000925C4
		public override string ToString()
		{
			return string.Format("[LeaderboardS3Entry: name={0} tag={1} uid={2} rank={3} score={4} bid={5}]", new object[]
			{
				this.name,
				this.tag,
				this.uid,
				this.rank,
				this.score,
				this.bid
			});
		}

		// Token: 0x04001689 RID: 5769
		public string name;

		// Token: 0x0400168A RID: 5770
		public string tag;

		// Token: 0x0400168B RID: 5771
		public Id uid;

		// Token: 0x0400168C RID: 5772
		public int rank;

		// Token: 0x0400168D RID: 5773
		public int score;

		// Token: 0x0400168E RID: 5774
		public string bid;

		// Token: 0x0400168F RID: 5775
		public string factionId;

		// Token: 0x04001690 RID: 5776
		public int factionTs;
	}
}
