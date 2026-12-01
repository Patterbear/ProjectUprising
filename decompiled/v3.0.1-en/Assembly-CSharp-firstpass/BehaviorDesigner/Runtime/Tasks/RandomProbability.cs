using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000223 RID: 547
	[TaskDescription("The random probability task will return success when the random probability is above the succeed probability. It will otherwise return failure.")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=33")]
	public class RandomProbability : Conditional
	{
		// Token: 0x060009D3 RID: 2515 RVA: 0x00020DF0 File Offset: 0x0001EFF0
		public override void OnAwake()
		{
			if (this.useSeed.Value)
			{
				this.random = new Random(this.seed.Value);
			}
			else
			{
				this.random = new Random();
			}
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x00020E34 File Offset: 0x0001F034
		public override TaskStatus OnUpdate()
		{
			float num = (float)this.random.NextDouble();
			if (num < this.successProbability.Value)
			{
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x00020E64 File Offset: 0x0001F064
		public override void OnReset()
		{
			this.successProbability = 0.5f;
			this.seed = 0;
			this.useSeed = false;
		}

		// Token: 0x0400077E RID: 1918
		[Tooltip("The chance that the task will return success")]
		public SharedFloat successProbability = 0.5f;

		// Token: 0x0400077F RID: 1919
		[Tooltip("Seed the random number generator to make things easier to debug")]
		public SharedInt seed;

		// Token: 0x04000780 RID: 1920
		[Tooltip("Do we want to use the seed?")]
		public SharedBool useSeed;

		// Token: 0x04000781 RID: 1921
		private Random random;
	}
}
