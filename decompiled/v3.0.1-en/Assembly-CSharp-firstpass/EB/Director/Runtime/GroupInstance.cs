using System;
using System.Collections.Generic;
using EB.Director.Serialization;
using EB.Sequence.Runtime;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020003C1 RID: 961
	public class GroupInstance
	{
		// Token: 0x060017AF RID: 6063 RVA: 0x000641AC File Offset: 0x000623AC
		public GroupInstance(Component parent, Group group, Variable variable)
		{
			this._group = group;
			GroupType type = this._group.type;
			if (type != GroupType.ImageEffect)
			{
				object value = variable.Value;
				if (value != null && value is GameObject)
				{
					this._target = (GameObject)value;
				}
				else
				{
					this._target = GameObject.Find(group.targetName);
					if (this._target == null)
					{
						Debug.Log("GroupInstance Cant find " + group.targetName, new object[0]);
					}
				}
			}
			else
			{
				this._target = parent.DirectorCamera;
				if (Application.platform == RuntimePlatform.OSXWebPlayer)
				{
					return;
				}
			}
			foreach (Track track in this._group.tracks)
			{
				TrackInstance trackInstance = null;
				switch (track.type)
				{
				case TrackType.Transform:
					trackInstance = new TransformTrackInstance();
					break;
				case TrackType.FOV:
					trackInstance = new FOVTrackInstance();
					break;
				case TrackType.Event:
					trackInstance = new EventTrackInstance();
					break;
				case TrackType.Director:
					trackInstance = new DirectorTrackInstance();
					break;
				case TrackType.TimeScale:
					trackInstance = new TimeScaleTrackInstance();
					break;
				case TrackType.EnableComponent:
					trackInstance = new EnableComponentTrackInstance();
					break;
				case TrackType.Variable:
					trackInstance = new ComponentVariableTrackInstance();
					break;
				case TrackType.OrthographicSize:
					trackInstance = new OrthographicSizeTrackInstance();
					break;
				case TrackType.CameraShake:
					trackInstance = new CameraShakeInstance();
					break;
				}
				if (trackInstance != null)
				{
					trackInstance._track = track;
					trackInstance._group = this._group;
					trackInstance._target = this._target;
					trackInstance._parent = parent;
					trackInstance.SaveState();
					this._tracks.Add(trackInstance);
				}
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x060017B0 RID: 6064 RVA: 0x000643AC File Offset: 0x000625AC
		public List<TrackInstance> Tracks
		{
			get
			{
				return this._tracks;
			}
		}

		// Token: 0x060017B1 RID: 6065 RVA: 0x000643B4 File Offset: 0x000625B4
		public void Update(float frameTime)
		{
			foreach (TrackInstance trackInstance in this._tracks)
			{
				trackInstance.Update(frameTime);
			}
		}

		// Token: 0x060017B2 RID: 6066 RVA: 0x0006441C File Offset: 0x0006261C
		public void Restore()
		{
			foreach (TrackInstance trackInstance in this._tracks)
			{
				if (trackInstance._track.restoreState || !Application.isPlaying)
				{
					trackInstance.RestoreState();
				}
			}
		}

		// Token: 0x04000F5C RID: 3932
		public readonly Group _group;

		// Token: 0x04000F5D RID: 3933
		public readonly GameObject _target;

		// Token: 0x04000F5E RID: 3934
		private List<TrackInstance> _tracks = new List<TrackInstance>();
	}
}
