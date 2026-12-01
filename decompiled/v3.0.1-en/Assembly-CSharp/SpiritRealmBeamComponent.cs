using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A72 RID: 2674
public class SpiritRealmBeamComponent : MonoBehaviour
{
	// Token: 0x17000D1C RID: 3356
	// (get) Token: 0x0600521F RID: 21023 RVA: 0x001A7320 File Offset: 0x001A5520
	// (set) Token: 0x06005220 RID: 21024 RVA: 0x001A7328 File Offset: 0x001A5528
	public SpiritRealmNodeUIComponent StartNode
	{
		get
		{
			return this._startNode;
		}
		set
		{
			this._startNode = value;
			this._start = ((!(value != null)) ? null : value.transform);
		}
	}

	// Token: 0x17000D1D RID: 3357
	// (get) Token: 0x06005221 RID: 21025 RVA: 0x001A7350 File Offset: 0x001A5550
	// (set) Token: 0x06005222 RID: 21026 RVA: 0x001A7358 File Offset: 0x001A5558
	public SpiritRealmNodeUIComponent EndNode
	{
		get
		{
			return this._endNode;
		}
		set
		{
			this._endNode = value;
			this._end = ((!(value != null)) ? null : value.transform);
		}
	}

	// Token: 0x17000D1E RID: 3358
	// (get) Token: 0x06005223 RID: 21027 RVA: 0x001A7380 File Offset: 0x001A5580
	// (set) Token: 0x06005224 RID: 21028 RVA: 0x001A7388 File Offset: 0x001A5588
	public Transform End
	{
		get
		{
			return this._end;
		}
		set
		{
			this._end = value;
		}
	}

	// Token: 0x17000D1F RID: 3359
	// (get) Token: 0x06005225 RID: 21029 RVA: 0x001A7394 File Offset: 0x001A5594
	// (set) Token: 0x06005226 RID: 21030 RVA: 0x001A739C File Offset: 0x001A559C
	public bool ShowVFX
	{
		get
		{
			return this._showVFX;
		}
		set
		{
			this._showVFX = value;
			if (this.beamFX != null)
			{
				this.beamFX.gameObject.SetActive(this._showVFX);
			}
		}
	}

	// Token: 0x06005227 RID: 21031 RVA: 0x001A73D8 File Offset: 0x001A55D8
	public void Awake()
	{
		if (this.beamFX != null)
		{
			this.beamFX.gameObject.SetActive(false);
			if (this.beamTrailVFXPrefab != null)
			{
				this._beamTrail = this.beamTrailVFXPrefab.LoadAsChild(this.beamFX);
				this._beamTrail.SetActive(false);
			}
		}
	}

	// Token: 0x06005228 RID: 21032 RVA: 0x001A7438 File Offset: 0x001A5638
	public void Start()
	{
		this.Recalculate();
	}

	// Token: 0x06005229 RID: 21033 RVA: 0x001A7440 File Offset: 0x001A5640
	public void SetNodes(SpiritRealmNodeUIComponent startNode, SpiritRealmNodeUIComponent endNode)
	{
		this.StartNode = startNode;
		this.EndNode = endNode;
	}

	// Token: 0x0600522A RID: 21034 RVA: 0x001A7450 File Offset: 0x001A5650
	public void UnlockFlash()
	{
		if (this.unlockFlash != null)
		{
			this.unlockFlash.SetActive(true);
		}
	}

	// Token: 0x0600522B RID: 21035 RVA: 0x001A7470 File Offset: 0x001A5670
	public void BeamTrailFlash()
	{
		if (this.DoesBeamEndWithActiveNode())
		{
			base.StartCoroutine(this.BeamTrailFlashCoroutine());
		}
	}

	// Token: 0x0600522C RID: 21036 RVA: 0x001A748C File Offset: 0x001A568C
	private IEnumerator BeamTrailFlashCoroutine()
	{
		if (this._beamTrail != null && this.StartNode != null && this.EndNode != null)
		{
			this._beamTrail.SetActive(true);
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_SpiritRealm_IdleBeamComet, true);
			ParticleSystem systemToMonitor = null;
			foreach (ParticleSystem system in this._beamTrail.GetComponentsInChildren<ParticleSystem>())
			{
				float distance = (this._end.position - this._start.position).magnitude - this.shortenBy;
				system.startRotation = -(base.transform.eulerAngles.z * 0.017453292f);
				system.Play();
				system.startSpeed = 1.2f * distance / system.startLifetime;
				systemToMonitor = system;
			}
			if (systemToMonitor != null)
			{
				while (systemToMonitor.IsAlive())
				{
					yield return null;
				}
				yield return this.EndNode.StartCoroutine(this.EndNode.IdleFlash(false));
				this._beamTrail.SetActive(false);
				if (this.EndNode.Beams != null)
				{
					foreach (SpiritRealmBeamComponent beam in this.EndNode.Beams)
					{
						beam.BeamTrailFlash();
					}
				}
			}
		}
		yield break;
	}

	// Token: 0x0600522D RID: 21037 RVA: 0x001A74A8 File Offset: 0x001A56A8
	public bool DoesBeamEndWithActiveNode()
	{
		if (this.EndNode == null)
		{
			return false;
		}
		if (this.EndNode.IsActive)
		{
			return true;
		}
		if (this.EndNode.Beams != null)
		{
			foreach (SpiritRealmBeamComponent spiritRealmBeamComponent in this.EndNode.Beams)
			{
				if (spiritRealmBeamComponent.DoesBeamEndWithActiveNode())
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	// Token: 0x0600522E RID: 21038 RVA: 0x001A7558 File Offset: 0x001A5758
	public Vector3 GetShortenedStartPosition()
	{
		if (this._start != null && this._end != null)
		{
			Vector3 position = this._start.position;
			Vector3 position2 = this._end.position;
			return position + (position2 - position).normalized * (this.shortenBy / 2f);
		}
		return Vector3.zero;
	}

	// Token: 0x0600522F RID: 21039 RVA: 0x001A75D0 File Offset: 0x001A57D0
	public void Recalculate()
	{
		if (this.beam != null && this._start != null && this._end != null)
		{
			Vector3 vector = this._start.position;
			Vector3 a = this._end.position;
			Vector3 to = a - vector;
			vector += to.normalized * (this.shortenBy / 2f);
			a -= to.normalized * (this.shortenBy / 2f);
			float num = to.magnitude - this.shortenBy;
			base.transform.position = (a + vector) / 2f;
			this.beam.width = Mathf.FloorToInt(num / base.transform.lossyScale.x);
			if (a.y >= vector.y)
			{
				base.transform.rotation = Quaternion.Euler(0f, 0f, Vector3.Angle(new Vector3(1f, 0f, 0f), to));
			}
			else
			{
				base.transform.rotation = Quaternion.Euler(0f, 0f, -Vector3.Angle(new Vector3(1f, 0f, 0f), to));
			}
			if (this.beamFX != null && this._showVFX)
			{
				this.beamFX.gameObject.SetActive(true);
				this.beamFX.transform.position = new Vector3(vector.x, vector.y, this.beamFX.transform.position.z);
				ParticleSystem[] componentsInChildren = this.beamFX.GetComponentsInChildren<ParticleSystem>();
				foreach (ParticleSystem particleSystem in componentsInChildren)
				{
					particleSystem.startRotation = -base.transform.eulerAngles.z * 0.017453292f;
				}
				if (this.particleSystemsToScaleSpeed != null)
				{
					foreach (ParticleSystem particleSystem2 in this.particleSystemsToScaleSpeed)
					{
						particleSystem2.startLifetime = num / particleSystem2.startSpeed * 1.2f;
					}
				}
			}
		}
	}

	// Token: 0x04005691 RID: 22161
	public GameObject beamFX;

	// Token: 0x04005692 RID: 22162
	public List<ParticleSystem> particleSystemsToScaleSpeed;

	// Token: 0x04005693 RID: 22163
	public float shortenBy;

	// Token: 0x04005694 RID: 22164
	public UITextureAsync beam;

	// Token: 0x04005695 RID: 22165
	public GameObject unlockFlash;

	// Token: 0x04005696 RID: 22166
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference beamTrailVFXPrefab;

	// Token: 0x04005697 RID: 22167
	private Transform _start;

	// Token: 0x04005698 RID: 22168
	private Transform _end;

	// Token: 0x04005699 RID: 22169
	private bool _showVFX = true;

	// Token: 0x0400569A RID: 22170
	private SpiritRealmNodeUIComponent _startNode;

	// Token: 0x0400569B RID: 22171
	private SpiritRealmNodeUIComponent _endNode;

	// Token: 0x0400569C RID: 22172
	private GameObject _beamTrail;
}
