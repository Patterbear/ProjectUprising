using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

// Token: 0x0200000A RID: 10
[AddComponentMenu("Pathfinding/Seeker")]
public class Seeker : MonoBehaviour
{
	// Token: 0x06000041 RID: 65 RVA: 0x000051E0 File Offset: 0x000033E0
	public Path GetCurrentPath()
	{
		return this.path;
	}

	// Token: 0x06000042 RID: 66 RVA: 0x000051E8 File Offset: 0x000033E8
	public void Awake()
	{
		this.onPathDelegate = new OnPathDelegate(this.OnPathComplete);
		this.onPartialPathDelegate = new OnPathDelegate(this.OnPartialPathComplete);
		this.startEndModifier.Awake(this);
	}

	// Token: 0x06000043 RID: 67 RVA: 0x00005228 File Offset: 0x00003428
	public void OnDestroy()
	{
		this.ReleaseClaimedPath();
		this.startEndModifier.OnDestroy(this);
	}

	// Token: 0x06000044 RID: 68 RVA: 0x0000523C File Offset: 0x0000343C
	public void ReleaseClaimedPath()
	{
		if (this.prevPath != null)
		{
			this.prevPath.ReleaseSilent(this);
			this.prevPath = null;
		}
	}

	// Token: 0x06000045 RID: 69 RVA: 0x0000525C File Offset: 0x0000345C
	public void RegisterModifier(IPathModifier mod)
	{
		if (this.modifiers == null)
		{
			this.modifiers = new List<IPathModifier>(1);
		}
		this.modifiers.Add(mod);
	}

	// Token: 0x06000046 RID: 70 RVA: 0x00005284 File Offset: 0x00003484
	public void DeregisterModifier(IPathModifier mod)
	{
		if (this.modifiers == null)
		{
			return;
		}
		this.modifiers.Remove(mod);
	}

	// Token: 0x06000047 RID: 71 RVA: 0x000052A0 File Offset: 0x000034A0
	public void PostProcess(Path p)
	{
		this.RunModifiers(Seeker.ModifierPass.PostProcess, p);
	}

	// Token: 0x06000048 RID: 72 RVA: 0x000052AC File Offset: 0x000034AC
	public void RunModifiers(Seeker.ModifierPass pass, Path p)
	{
		bool flag = true;
		while (flag)
		{
			flag = false;
			for (int i = 0; i < this.modifiers.Count - 1; i++)
			{
				if (this.modifiers[i].Priority < this.modifiers[i + 1].Priority)
				{
					IPathModifier value = this.modifiers[i];
					this.modifiers[i] = this.modifiers[i + 1];
					this.modifiers[i + 1] = value;
					flag = true;
				}
			}
		}
		switch (pass)
		{
		case Seeker.ModifierPass.PreProcess:
			if (this.preProcessPath != null)
			{
				this.preProcessPath(p);
			}
			break;
		case Seeker.ModifierPass.PostProcessOriginal:
			if (this.postProcessOriginalPath != null)
			{
				this.postProcessOriginalPath(p);
			}
			break;
		case Seeker.ModifierPass.PostProcess:
			if (this.postProcessPath != null)
			{
				this.postProcessPath(p);
			}
			break;
		}
		if (this.modifiers.Count == 0)
		{
			return;
		}
		ModifierData modifierData = ModifierData.All;
		IPathModifier pathModifier = this.modifiers[0];
		for (int j = 0; j < this.modifiers.Count; j++)
		{
			MonoModifier monoModifier = this.modifiers[j] as MonoModifier;
			if (!(monoModifier != null) || monoModifier.enabled)
			{
				switch (pass)
				{
				case Seeker.ModifierPass.PreProcess:
					this.modifiers[j].PreProcess(p);
					break;
				case Seeker.ModifierPass.PostProcessOriginal:
					this.modifiers[j].ApplyOriginal(p);
					break;
				case Seeker.ModifierPass.PostProcess:
				{
					ModifierData modifierData2 = ModifierConverter.Convert(p, modifierData, this.modifiers[j].input);
					if (modifierData2 != ModifierData.None)
					{
						this.modifiers[j].Apply(p, modifierData2);
						modifierData = this.modifiers[j].output;
					}
					else
					{
						Debug.Log(string.Concat(new string[]
						{
							"Error converting ",
							(j <= 0) ? "original" : pathModifier.GetType().Name,
							"'s output to ",
							this.modifiers[j].GetType().Name,
							"'s input.\nTry rearranging the modifier priorities on the Seeker."
						}));
						modifierData = ModifierData.None;
					}
					pathModifier = this.modifiers[j];
					break;
				}
				}
				if (modifierData == ModifierData.None)
				{
					break;
				}
			}
		}
	}

	// Token: 0x06000049 RID: 73 RVA: 0x00005548 File Offset: 0x00003748
	public bool IsDone()
	{
		return this.path == null || this.path.GetState() >= PathState.Returned;
	}

	// Token: 0x0600004A RID: 74 RVA: 0x0000556C File Offset: 0x0000376C
	public void OnPathComplete(Path p)
	{
		this.OnPathComplete(p, true, true);
	}

	// Token: 0x0600004B RID: 75 RVA: 0x00005578 File Offset: 0x00003778
	public void OnPathComplete(Path p, bool runModifiers, bool sendCallbacks)
	{
		if (p != null && p != this.path && sendCallbacks)
		{
			return;
		}
		if (this == null || p == null || p != this.path)
		{
			return;
		}
		if (!this.path.error && runModifiers)
		{
			this.RunModifiers(Seeker.ModifierPass.PostProcessOriginal, this.path);
			this.RunModifiers(Seeker.ModifierPass.PostProcess, this.path);
		}
		if (sendCallbacks)
		{
			p.Claim(this);
			this.lastCompletedNodePath = p.path;
			this.lastCompletedVectorPath = p.vectorPath;
			if (this.tmpPathCallback != null)
			{
				this.tmpPathCallback(p);
			}
			if (this.pathCallback != null)
			{
				this.pathCallback(p);
			}
			if (this.prevPath != null)
			{
				this.prevPath.ReleaseSilent(this);
			}
			this.prevPath = p;
			if (!this.drawGizmos)
			{
				this.ReleaseClaimedPath();
			}
		}
	}

	// Token: 0x0600004C RID: 76 RVA: 0x00005670 File Offset: 0x00003870
	public void OnPartialPathComplete(Path p)
	{
		this.OnPathComplete(p, true, false);
	}

	// Token: 0x0600004D RID: 77 RVA: 0x0000567C File Offset: 0x0000387C
	public void OnMultiPathComplete(Path p)
	{
		this.OnPathComplete(p, false, true);
	}

	// Token: 0x0600004E RID: 78 RVA: 0x00005688 File Offset: 0x00003888
	public ABPath GetNewPath(Vector3 start, Vector3 end)
	{
		return ABPath.Construct(start, end, null);
	}

	// Token: 0x0600004F RID: 79 RVA: 0x000056A0 File Offset: 0x000038A0
	public Path StartPath(Vector3 start, Vector3 end)
	{
		return this.StartPath(start, end, null, -1);
	}

	// Token: 0x06000050 RID: 80 RVA: 0x000056AC File Offset: 0x000038AC
	public Path StartPath(Vector3 start, Vector3 end, OnPathDelegate callback)
	{
		return this.StartPath(start, end, callback, -1);
	}

	// Token: 0x06000051 RID: 81 RVA: 0x000056B8 File Offset: 0x000038B8
	public Path StartPath(Vector3 start, Vector3 end, OnPathDelegate callback, int graphMask)
	{
		Path newPath = this.GetNewPath(start, end);
		return this.StartPath(newPath, callback, graphMask);
	}

	// Token: 0x06000052 RID: 82 RVA: 0x000056D8 File Offset: 0x000038D8
	public Path StartPath(Path p, OnPathDelegate callback = null, int graphMask = -1)
	{
		p.enabledTags = this.traversableTags.tagsChange;
		p.tagPenalties = this.tagPenalties;
		if (this.path != null && this.path.GetState() <= PathState.Processing && this.lastPathID == (uint)this.path.pathID)
		{
			this.path.Error();
			this.path.LogError("Canceled path because a new one was requested.\nThis happens when a new path is requested from the seeker when one was already being calculated.\nFor example if a unit got a new order, you might request a new path directly instead of waiting for the now invalid path to be calculated. Which is probably what you want.\nIf you are getting this a lot, you might want to consider how you are scheduling path requests.");
		}
		this.path = p;
		Path path = this.path;
		path.callback = (OnPathDelegate)Delegate.Combine(path.callback, this.onPathDelegate);
		this.path.nnConstraint.graphMask = graphMask;
		this.tmpPathCallback = callback;
		this.lastPathID = (uint)this.path.pathID;
		this.RunModifiers(Seeker.ModifierPass.PreProcess, this.path);
		AstarPath.StartPath(this.path, false);
		return this.path;
	}

	// Token: 0x06000053 RID: 83 RVA: 0x000057C0 File Offset: 0x000039C0
	public MultiTargetPath StartMultiTargetPath(Vector3 start, Vector3[] endPoints, bool pathsForAll, OnPathDelegate callback = null, int graphMask = -1)
	{
		MultiTargetPath multiTargetPath = MultiTargetPath.Construct(start, endPoints, null, null);
		multiTargetPath.pathsForAll = pathsForAll;
		return this.StartMultiTargetPath(multiTargetPath, callback, graphMask);
	}

	// Token: 0x06000054 RID: 84 RVA: 0x000057EC File Offset: 0x000039EC
	public MultiTargetPath StartMultiTargetPath(Vector3[] startPoints, Vector3 end, bool pathsForAll, OnPathDelegate callback = null, int graphMask = -1)
	{
		MultiTargetPath multiTargetPath = MultiTargetPath.Construct(startPoints, end, null, null);
		multiTargetPath.pathsForAll = pathsForAll;
		return this.StartMultiTargetPath(multiTargetPath, callback, graphMask);
	}

	// Token: 0x06000055 RID: 85 RVA: 0x00005818 File Offset: 0x00003A18
	public MultiTargetPath StartMultiTargetPath(MultiTargetPath p, OnPathDelegate callback = null, int graphMask = -1)
	{
		if (this.path != null && this.path.GetState() <= PathState.Processing && this.lastPathID == (uint)this.path.pathID)
		{
			this.path.ForceLogError("Canceled path because a new one was requested");
		}
		OnPathDelegate[] array = new OnPathDelegate[p.targetPoints.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = this.onPartialPathDelegate;
		}
		p.callbacks = array;
		p.callback = (OnPathDelegate)Delegate.Combine(p.callback, new OnPathDelegate(this.OnMultiPathComplete));
		p.nnConstraint.graphMask = graphMask;
		this.path = p;
		this.tmpPathCallback = callback;
		this.lastPathID = (uint)this.path.pathID;
		this.RunModifiers(Seeker.ModifierPass.PreProcess, this.path);
		AstarPath.StartPath(this.path, false);
		return p;
	}

	// Token: 0x06000056 RID: 86 RVA: 0x00005900 File Offset: 0x00003B00
	public IEnumerator DelayPathStart(Path p)
	{
		yield return null;
		this.RunModifiers(Seeker.ModifierPass.PreProcess, p);
		AstarPath.StartPath(p, false);
		yield break;
	}

	// Token: 0x06000057 RID: 87 RVA: 0x0000592C File Offset: 0x00003B2C
	public void OnDrawGizmos()
	{
		if (this.lastCompletedNodePath == null || !this.drawGizmos)
		{
			return;
		}
		if (this.detailedGizmos)
		{
			Gizmos.color = new Color(0.7f, 0.5f, 0.1f, 0.5f);
			if (this.lastCompletedNodePath != null)
			{
				for (int i = 0; i < this.lastCompletedNodePath.Count - 1; i++)
				{
					Gizmos.DrawLine((Vector3)this.lastCompletedNodePath[i].position, (Vector3)this.lastCompletedNodePath[i + 1].position);
				}
			}
		}
		Gizmos.color = new Color(0f, 1f, 0f, 1f);
		if (this.lastCompletedVectorPath != null)
		{
			for (int j = 0; j < this.lastCompletedVectorPath.Count - 1; j++)
			{
				Gizmos.DrawLine(this.lastCompletedVectorPath[j], this.lastCompletedVectorPath[j + 1]);
			}
		}
	}

	// Token: 0x0400005D RID: 93
	public bool drawGizmos = true;

	// Token: 0x0400005E RID: 94
	public bool detailedGizmos;

	// Token: 0x0400005F RID: 95
	[HideInInspector]
	public bool saveGetNearestHints = true;

	// Token: 0x04000060 RID: 96
	public StartEndModifier startEndModifier = new StartEndModifier();

	// Token: 0x04000061 RID: 97
	[HideInInspector]
	public TagMask traversableTags = new TagMask(-1, -1);

	// Token: 0x04000062 RID: 98
	[HideInInspector]
	public int[] tagPenalties = new int[32];

	// Token: 0x04000063 RID: 99
	public OnPathDelegate pathCallback;

	// Token: 0x04000064 RID: 100
	public OnPathDelegate preProcessPath;

	// Token: 0x04000065 RID: 101
	public OnPathDelegate postProcessOriginalPath;

	// Token: 0x04000066 RID: 102
	public OnPathDelegate postProcessPath;

	// Token: 0x04000067 RID: 103
	[NonSerialized]
	public List<Vector3> lastCompletedVectorPath;

	// Token: 0x04000068 RID: 104
	[NonSerialized]
	public List<GraphNode> lastCompletedNodePath;

	// Token: 0x04000069 RID: 105
	[NonSerialized]
	protected Path path;

	// Token: 0x0400006A RID: 106
	private Path prevPath;

	// Token: 0x0400006B RID: 107
	private GraphNode startHint;

	// Token: 0x0400006C RID: 108
	private GraphNode endHint;

	// Token: 0x0400006D RID: 109
	private OnPathDelegate onPathDelegate;

	// Token: 0x0400006E RID: 110
	private OnPathDelegate onPartialPathDelegate;

	// Token: 0x0400006F RID: 111
	private OnPathDelegate tmpPathCallback;

	// Token: 0x04000070 RID: 112
	protected uint lastPathID;

	// Token: 0x04000071 RID: 113
	private List<IPathModifier> modifiers = new List<IPathModifier>();

	// Token: 0x0200000B RID: 11
	public enum ModifierPass
	{
		// Token: 0x04000073 RID: 115
		PreProcess,
		// Token: 0x04000074 RID: 116
		PostProcessOriginal,
		// Token: 0x04000075 RID: 117
		PostProcess
	}
}
