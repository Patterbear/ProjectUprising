using System;

namespace GooglePlayGames.BasicApi
{
	// Token: 0x02000692 RID: 1682
	public class Achievement
	{
		// Token: 0x06002E59 RID: 11865 RVA: 0x000C53AC File Offset: 0x000C35AC
		public override string ToString()
		{
			return string.Format("[Achievement] id={0}, name={1}, desc={2}, type={3},  revealed={4}, unlocked={5}, steps={6}/{7}", new object[]
			{
				this.Id,
				this.Name,
				this.Description,
				(!this.IsIncremental) ? "STANDARD" : "INCREMENTAL",
				this.IsRevealed,
				this.IsUnlocked,
				this.CurrentSteps,
				this.TotalSteps
			});
		}

		// Token: 0x04001DBD RID: 7613
		public string Id = string.Empty;

		// Token: 0x04001DBE RID: 7614
		public bool IsIncremental;

		// Token: 0x04001DBF RID: 7615
		public bool IsRevealed;

		// Token: 0x04001DC0 RID: 7616
		public bool IsUnlocked;

		// Token: 0x04001DC1 RID: 7617
		public int CurrentSteps;

		// Token: 0x04001DC2 RID: 7618
		public int TotalSteps;

		// Token: 0x04001DC3 RID: 7619
		public string Description = string.Empty;

		// Token: 0x04001DC4 RID: 7620
		public string Name = string.Empty;
	}
}
