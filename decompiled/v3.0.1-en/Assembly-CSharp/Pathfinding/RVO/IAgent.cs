using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding.RVO
{
	// Token: 0x02000033 RID: 51
	public interface IAgent
	{
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600026D RID: 621
		Vector3 InterpolatedPosition { get; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600026E RID: 622
		// (set) Token: 0x0600026F RID: 623
		Vector3 Position { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000270 RID: 624
		// (set) Token: 0x06000271 RID: 625
		Vector3 DesiredVelocity { get; set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000272 RID: 626
		// (set) Token: 0x06000273 RID: 627
		Vector3 Velocity { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000274 RID: 628
		Vector3 NewVelocity { get; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000275 RID: 629
		// (set) Token: 0x06000276 RID: 630
		bool Locked { get; set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000277 RID: 631
		// (set) Token: 0x06000278 RID: 632
		float Radius { get; set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000279 RID: 633
		// (set) Token: 0x0600027A RID: 634
		float Height { get; set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600027B RID: 635
		// (set) Token: 0x0600027C RID: 636
		float MaxSpeed { get; set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600027D RID: 637
		// (set) Token: 0x0600027E RID: 638
		float NeighbourDist { get; set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600027F RID: 639
		// (set) Token: 0x06000280 RID: 640
		float AgentTimeHorizon { get; set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000281 RID: 641
		// (set) Token: 0x06000282 RID: 642
		float ObstacleTimeHorizon { get; set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000283 RID: 643
		// (set) Token: 0x06000284 RID: 644
		LayerMask AgentsToCollideWith { get; set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000285 RID: 645
		// (set) Token: 0x06000286 RID: 646
		LayerMask AgentCollisionType { get; set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000287 RID: 647
		// (set) Token: 0x06000288 RID: 648
		float RadiusAgainstObstacles { get; set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000289 RID: 649
		// (set) Token: 0x0600028A RID: 650
		bool DebugDraw { get; set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600028B RID: 651
		// (set) Token: 0x0600028C RID: 652
		int MaxNeighbours { get; set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600028D RID: 653
		List<ObstacleVertex> NeighbourObstacles { get; }

		// Token: 0x0600028E RID: 654
		void Teleport(Vector3 pos, bool doResetVelocity = true);
	}
}
