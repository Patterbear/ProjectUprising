using System;
using EB.Director.Serialization;

namespace EB.Director.Runtime
{
	// Token: 0x020003C9 RID: 969
	public class EventTrackInstance : TrackInstance
	{
		// Token: 0x060017D5 RID: 6101 RVA: 0x00065550 File Offset: 0x00063750
		public override void Update(float frameTime)
		{
			int num = (int)frameTime;
			while (this._lastFrame <= num)
			{
				for (int i = this._lastIndex; i < this._track.frames.Count; i++)
				{
					KeyFrame keyFrame = this._track.frames[i];
					if (keyFrame.frame == this._lastFrame)
					{
						this._parent.FireEvent(keyFrame.StringValue);
						this._lastIndex = i + 1;
					}
					else if (keyFrame.frame > this._lastFrame)
					{
						break;
					}
				}
				this._lastFrame++;
			}
		}

		// Token: 0x04000F70 RID: 3952
		private int _lastFrame;

		// Token: 0x04000F71 RID: 3953
		private int _lastIndex;
	}
}
