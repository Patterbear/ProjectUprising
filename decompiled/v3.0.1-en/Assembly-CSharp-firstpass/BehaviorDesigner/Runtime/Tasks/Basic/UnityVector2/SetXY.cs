using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector2
{
	// Token: 0x020001E8 RID: 488
	[TaskDescription("Sets the X and Y values of the Vector2.")]
	[TaskCategory("Basic/Vector2")]
	public class SetXY : Action
	{
		// Token: 0x06000824 RID: 2084 RVA: 0x00018CB8 File Offset: 0x00016EB8
		public override TaskStatus OnUpdate()
		{
			Vector2 value = this.vector2Variable.Value;
			if (!this.xValue.IsNone)
			{
				value.x = this.xValue.Value;
			}
			if (!this.yValue.IsNone)
			{
				value.y = this.yValue.Value;
			}
			this.vector2Variable.Value = value;
			return TaskStatus.Success;
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00018D24 File Offset: 0x00016F24
		public override void OnReset()
		{
			this.vector2Variable = Vector2.zero;
			this.xValue = (this.yValue = 0f);
		}

		// Token: 0x04000692 RID: 1682
		[Tooltip("The Vector2 to set the values of")]
		public SharedVector2 vector2Variable;

		// Token: 0x04000693 RID: 1683
		[Tooltip("The X value. Set to None to have the value ignored")]
		public SharedFloat xValue;

		// Token: 0x04000694 RID: 1684
		[Tooltip("The Y value. Set to None to have the value ignored")]
		public SharedFloat yValue;
	}
}
