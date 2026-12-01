using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x020000B7 RID: 183
	public class FleePath : RandomPath
	{
		// Token: 0x060006CC RID: 1740 RVA: 0x00040718 File Offset: 0x0003E918
		[Obsolete("Please use the Construct method instead")]
		public FleePath(Vector3 start, Vector3 avoid, int length, OnPathDelegate callbackDelegate = null) : base(start, length, callbackDelegate)
		{
			throw new Exception("Please use the Construct method instead");
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00040730 File Offset: 0x0003E930
		public FleePath()
		{
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00040738 File Offset: 0x0003E938
		public static FleePath Construct(Vector3 start, Vector3 avoid, int searchLength, OnPathDelegate callback = null)
		{
			FleePath path = PathPool<FleePath>.GetPath();
			path.Setup(start, avoid, searchLength, callback);
			return path;
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00040758 File Offset: 0x0003E958
		protected void Setup(Vector3 start, Vector3 avoid, int searchLength, OnPathDelegate callback)
		{
			base.Setup(start, searchLength, callback);
			this.aim = avoid - start;
			this.aim *= 10f;
			this.aim = start - this.aim;
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x000407A8 File Offset: 0x0003E9A8
		protected override void Recycle()
		{
			PathPool<FleePath>.Recycle(this);
		}
	}
}
