using System;
using UnityEngine;

// Token: 0x020002FE RID: 766
public class FootstepController : MonoBehaviour
{
	// Token: 0x0600197B RID: 6523 RVA: 0x000B0620 File Offset: 0x000AE820
	private void Start()
	{
		if (this._controller == null)
		{
			this._controller = base.gameObject.GetComponentInChildren<AnimationController>();
		}
		if (this._animator == null)
		{
			this._animator = base.gameObject.GetComponentInChildren<Animator>();
		}
		if (this._controller == null)
		{
			Debug.LogError("FootstepController: Unable to obtain Animation Controller component!");
			return;
		}
		if (this._animator == null)
		{
			Debug.LogError("FootstepController: Unable to obtain Animator component!");
			return;
		}
		this._controller.OnFootstepEvent += this.PlayFootstep;
		GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(this._footstepAudioSourcePrefab, base.transform.position, base.transform.rotation);
		this._footstepSource = gameObject.GetComponent<AudioSource>();
	}

	// Token: 0x0600197C RID: 6524 RVA: 0x000B06F4 File Offset: 0x000AE8F4
	private void Update()
	{
		if (this._controller != null)
		{
			return;
		}
		if (this._animator.GetFloat("event_footsteps") == 0f)
		{
			this._checkForFootsteps = true;
		}
		if (this._checkForFootsteps && this._animator.GetFloat("event_footsteps") == 1f)
		{
			this.PlayFootstep();
			this._checkForFootsteps = false;
		}
	}

	// Token: 0x0600197D RID: 6525 RVA: 0x000B0768 File Offset: 0x000AE968
	public void PlayFootstep()
	{
		this._footstepSource.pitch = 1f + UnityEngine.Random.Range(-0.06f, 0.03f);
		this._footstepSource.Play();
	}

	// Token: 0x04001476 RID: 5238
	public GameObject _footstepAudioSourcePrefab;

	// Token: 0x04001477 RID: 5239
	private AudioSource _footstepSource;

	// Token: 0x04001478 RID: 5240
	private Animator _animator;

	// Token: 0x04001479 RID: 5241
	private AnimationController _controller;

	// Token: 0x0400147A RID: 5242
	private bool _checkForFootsteps = true;
}
