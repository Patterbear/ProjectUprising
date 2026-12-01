using System;
using UnityEngine;

// Token: 0x02000B29 RID: 2857
[RequireComponent(typeof(UIWidget))]
public class UIWaveFX : MonoBehaviour
{
	// Token: 0x06005773 RID: 22387 RVA: 0x001C2814 File Offset: 0x001C0A14
	private void Start()
	{
		this._currCamera = UICamera.mainCamera;
		Animation component = base.gameObject.GetComponent<Animation>();
		foreach (object obj in component)
		{
			AnimationState animationState = (AnimationState)obj;
			animationState.speed = this.animSpeed;
		}
		this._tex = base.GetComponent<UITexture>();
		if (this.backgroundWave != null)
		{
			this._bgTex = this.backgroundWave.GetComponent<UITexture>();
			this._bgWaveStartingPos = this.backgroundWave.transform.localPosition;
		}
		if (this.lineEndSpritePrefab != null)
		{
			if (this.leftEnd != null)
			{
				this._leftSpriteRef = this.CreateSprite("leftWaveEnd", UIWidget.Pivot.Right);
			}
			if (this.rightEnd != null)
			{
				this._rightSpriteRef = this.CreateSprite("rightWaveEnd", UIWidget.Pivot.Left);
			}
		}
		this._lerpBGTotalTime = UnityEngine.Random.Range(6f, 12f);
	}

	// Token: 0x06005774 RID: 22388 RVA: 0x001C294C File Offset: 0x001C0B4C
	public UISprite CreateSprite(string name, UIWidget.Pivot spritePivot)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.lineEndSpritePrefab);
		gameObject.transform.parent = this.parentWavesGO.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		gameObject.name = name;
		gameObject.GetComponent<UISprite>().pivot = spritePivot;
		return gameObject.GetComponent<UISprite>();
	}

	// Token: 0x06005775 RID: 22389 RVA: 0x001C29B4 File Offset: 0x001C0BB4
	private void Update()
	{
		if (this._tex != null)
		{
			Rect uvRect = this._tex.uvRect;
			uvRect.x = this.currentScrollPosition;
			this._tex.uvRect = uvRect;
		}
		if (this._bgTex != null)
		{
			Rect uvRect2 = this._bgTex.uvRect;
			uvRect2.x += this.bg_animSpeed;
			this._bgTex.uvRect = uvRect2;
			this._bgFirstPos = this._bgWaveStartingPos + new Vector3(0f, 25f, 0f);
			this._bgLastPos = this._bgWaveStartingPos + new Vector3(0f, 0f, 0f);
			float t = Mathf.PingPong(Time.time, this._lerpBGTotalTime) / this._lerpBGTotalTime;
			this.backgroundWave.transform.localPosition = Vector3.Lerp(this._bgFirstPos, this._bgLastPos, t);
		}
		if (this._leftSpriteRef != null && this.leftEnd != null)
		{
			this.UpdateLineEndPos(this._leftSpriteRef, this.leftEnd, 180f);
		}
		if (this._rightSpriteRef != null && this.rightEnd != null)
		{
			this.UpdateLineEndPos(this._rightSpriteRef, this.rightEnd, 0f);
		}
	}

	// Token: 0x06005776 RID: 22390 RVA: 0x001C2B2C File Offset: 0x001C0D2C
	public float FindDistance(UISprite source, Vector3 targetPos)
	{
		targetPos = source.gameObject.transform.InverseTransformPoint(targetPos);
		float f = Vector3.Distance(source.transform.position, targetPos);
		return Mathf.Abs(f);
	}

	// Token: 0x06005777 RID: 22391 RVA: 0x001C2B64 File Offset: 0x001C0D64
	public void RotateSpriteTowards(Transform sourceT, Vector3 targetT, float adjustAngle = 0f)
	{
		Vector3 vector = targetT - sourceT.position;
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		sourceT.rotation = Quaternion.AngleAxis(num - adjustAngle, Vector3.forward);
	}

	// Token: 0x06005778 RID: 22392 RVA: 0x001C2BAC File Offset: 0x001C0DAC
	public void UpdateLineEndPos(UISprite source, Transform target, float adjustAngle = 0f)
	{
		if (this._currCamera == null)
		{
			return;
		}
		source.transform.position = this.lineFollowAnimGO.transform.position;
		if (source.pivot == UIWidget.Pivot.Left)
		{
			source.transform.localPosition = new Vector3(source.transform.localPosition.x + ((float)this._tex.width - this._offsetAmount), source.transform.localPosition.y, source.transform.localPosition.z);
		}
		else
		{
			source.transform.localPosition = new Vector3(source.transform.localPosition.x, source.transform.localPosition.y, source.transform.localPosition.z);
		}
		Vector3 position = target.position;
		float num = this.FindDistance(source, position);
		this.RotateSpriteTowards(source.transform, position, adjustAngle);
		int w = Mathf.RoundToInt(num + this._scalePaddingAmount);
		source.SetDimensions(w, source.height);
	}

	// Token: 0x04005BF3 RID: 23539
	private UITexture _tex;

	// Token: 0x04005BF4 RID: 23540
	private UITexture _bgTex;

	// Token: 0x04005BF5 RID: 23541
	public float animSpeed;

	// Token: 0x04005BF6 RID: 23542
	public float bg_animSpeed;

	// Token: 0x04005BF7 RID: 23543
	public GameObject backgroundWave;

	// Token: 0x04005BF8 RID: 23544
	private Vector3 _bgWaveStartingPos;

	// Token: 0x04005BF9 RID: 23545
	private Vector3 _bgFirstPos;

	// Token: 0x04005BFA RID: 23546
	private Vector3 _bgLastPos;

	// Token: 0x04005BFB RID: 23547
	public Transform leftEnd;

	// Token: 0x04005BFC RID: 23548
	public Transform rightEnd;

	// Token: 0x04005BFD RID: 23549
	public GameObject lineEndSpritePrefab;

	// Token: 0x04005BFE RID: 23550
	public GameObject lineFollowAnimGO;

	// Token: 0x04005BFF RID: 23551
	private UISprite _leftSpriteRef;

	// Token: 0x04005C00 RID: 23552
	private UISprite _rightSpriteRef;

	// Token: 0x04005C01 RID: 23553
	public GameObject parentWavesGO;

	// Token: 0x04005C02 RID: 23554
	private Camera _currCamera;

	// Token: 0x04005C03 RID: 23555
	public float currentScrollPosition;

	// Token: 0x04005C04 RID: 23556
	private float _offsetAmount = 24f;

	// Token: 0x04005C05 RID: 23557
	private float _scalePaddingAmount = 8f;

	// Token: 0x04005C06 RID: 23558
	private float _lerpBGTotalTime = 10f;
}
