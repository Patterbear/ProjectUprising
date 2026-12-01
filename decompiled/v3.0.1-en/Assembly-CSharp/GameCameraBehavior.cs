using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002A0 RID: 672
public class GameCameraBehavior : BaseCameraBehavior
{
	// Token: 0x060015CA RID: 5578 RVA: 0x0009EA68 File Offset: 0x0009CC68
	public GameCameraBehavior()
	{
		this.SetParamsOrUseDefault(null);
	}

	// Token: 0x060015CB RID: 5579 RVA: 0x0009EAC4 File Offset: 0x0009CCC4
	public GameCameraBehavior(ref List<GameObject> targets, GameCameraParams newParams, PlayerCameraComponent playerCamera)
	{
		this._targets = targets;
		this.SetParamsOrUseDefault(newParams);
		this.SetGameCameraPositionAndRotation(this.CalculateTargetPosition(), playerCamera);
	}

	// Token: 0x060015CC RID: 5580 RVA: 0x0009EB34 File Offset: 0x0009CD34
	public override bool IsEqualTo(BaseCameraBehavior rhs)
	{
		GameCameraBehavior gameCameraBehavior = rhs as GameCameraBehavior;
		return this == gameCameraBehavior || (this != null && gameCameraBehavior != null && !(this._params != gameCameraBehavior._params) && GameCameraBehavior.AreInputTargetListsEquivalent(this, gameCameraBehavior));
	}

	// Token: 0x060015CD RID: 5581 RVA: 0x0009EB80 File Offset: 0x0009CD80
	public void SetTargets(ref List<GameObject> targets)
	{
		this._targets = targets;
	}

	// Token: 0x060015CE RID: 5582 RVA: 0x0009EB8C File Offset: 0x0009CD8C
	public override void Update(PlayerCameraComponent playerCamera)
	{
		this.LerpGameCameraToPositionAndRotation(this.CalculateTargetPosition(), playerCamera);
	}

	// Token: 0x060015CF RID: 5583 RVA: 0x0009EB9C File Offset: 0x0009CD9C
	public override void GetLookAt(ref Vector3 lookAt)
	{
		lookAt = this._gameCameraLookAt;
	}

	// Token: 0x060015D0 RID: 5584 RVA: 0x0009EBAC File Offset: 0x0009CDAC
	public override float GetDistFromLookAt()
	{
		return this._gameCameraDistanceFromLookat;
	}

	// Token: 0x060015D1 RID: 5585 RVA: 0x0009EBB4 File Offset: 0x0009CDB4
	public override void GetPosition(ref Vector3 position)
	{
		position = this._gameCameraLookAt - GameUtils.CalculateForwardVector(this._gameCameraRotation) * this._gameCameraDistanceFromLookat;
	}

	// Token: 0x060015D2 RID: 5586 RVA: 0x0009EBE0 File Offset: 0x0009CDE0
	public override void GetRotation(ref Quaternion rotation)
	{
		rotation = this._gameCameraRotation;
	}

	// Token: 0x060015D3 RID: 5587 RVA: 0x0009EBF0 File Offset: 0x0009CDF0
	public override float GetFieldOfView()
	{
		return this._params.fieldOfView.GetFieldOfView();
	}

	// Token: 0x060015D4 RID: 5588 RVA: 0x0009EC04 File Offset: 0x0009CE04
	public void SetPosition(Vector3 position)
	{
		this._gameCameraLookAt = position + GameUtils.CalculateForwardVector(this._gameCameraRotation) * this._gameCameraDistanceFromLookat;
	}

	// Token: 0x060015D5 RID: 5589 RVA: 0x0009EC34 File Offset: 0x0009CE34
	public void SetRotation(Quaternion rotation)
	{
		this._gameCameraRotation = rotation;
	}

	// Token: 0x060015D6 RID: 5590 RVA: 0x0009EC40 File Offset: 0x0009CE40
	public void LerpGameCameraToPositionAndRotation(Vector3 targetPosition, PlayerCameraComponent playerCamera)
	{
		float num;
		Quaternion to;
		Vector3 a;
		this.CalculatePerfectPositionAndRotation(targetPosition, playerCamera.GetZoomDistance(), playerCamera, out num, out to, out a);
		Vector3 a2 = a - this._gameCameraLookAt;
		float num2 = Mathf.Min(8f * Time.deltaTime, 1f);
		this._gameCameraLookAt = GameUtils.SanitizeNaNs(this._gameCameraLookAt + num2 * a2);
		this._gameCameraRotation = GameUtils.SanitizeNaNs(Quaternion.RotateTowards(this._gameCameraRotation, to, 45f * Time.deltaTime));
		this._gameCameraDistanceFromLookat += (num - this._gameCameraDistanceFromLookat) * num2;
	}

	// Token: 0x060015D7 RID: 5591 RVA: 0x0009ECE0 File Offset: 0x0009CEE0
	public void SetGameCameraPositionAndRotation(Vector3 targetPosition, PlayerCameraComponent playerCamera)
	{
		float gameCameraDistanceFromLookat;
		Quaternion gameCameraRotation;
		Vector3 gameCameraLookAt;
		this.CalculatePerfectPositionAndRotation(targetPosition, playerCamera.GetZoomDistance(), playerCamera, out gameCameraDistanceFromLookat, out gameCameraRotation, out gameCameraLookAt);
		this._gameCameraLookAt = gameCameraLookAt;
		this._gameCameraRotation = gameCameraRotation;
		this._gameCameraDistanceFromLookat = gameCameraDistanceFromLookat;
	}

	// Token: 0x060015D8 RID: 5592 RVA: 0x0009ED18 File Offset: 0x0009CF18
	public bool IsGameCamera()
	{
		return this._params.gameCamera;
	}

	// Token: 0x060015D9 RID: 5593 RVA: 0x0009ED28 File Offset: 0x0009CF28
	public bool HasSingleTarget(GameObject target)
	{
		return (null == target && (this._targets == null || this._targets.Count == 0 || null == this._targets[0])) || (this._targets != null && this._targets.Count == 1 && this._targets[0] == target);
	}

	// Token: 0x060015DA RID: 5594 RVA: 0x0009EDA8 File Offset: 0x0009CFA8
	public Vector3 CalculateLookAt(Vector3 targetPosition, Vector3 camPos, Quaternion camRotation)
	{
		float d = 1f;
		Vector3 vector = GameUtils.CalculateForwardVector(camRotation);
		Vector3 inNormal = targetPosition - camPos;
		if (GameUtils.NormalizeXZ(ref inNormal))
		{
			this._plane.SetNormalAndPosition(inNormal, targetPosition);
			this._ray.origin = camPos;
			this._ray.direction = vector;
			float num = 0f;
			if (this._plane.Raycast(this._ray, out num))
			{
				d = num;
			}
		}
		return camPos + vector * d;
	}

	// Token: 0x060015DB RID: 5595 RVA: 0x0009EE28 File Offset: 0x0009D028
	private void CalculateOffsets(float zoom, PlayerCameraComponent playerCamera, ref float PosVertical, ref float PosDist, ref float pitchDegrees)
	{
		float num = Mathf.Lerp(zoom, Mathf.Pow(1f - Mathf.Sin((1f - zoom) * 1.57f), 1.6f), 0f);
		num = Mathf.Clamp01(num);
		if (!this.IsGameCamera())
		{
			PosVertical = GlobalCameraData.Instance.gameCameraFarVertical;
			PosDist = GlobalCameraData.Instance.gameCameraFarDist;
			pitchDegrees = 0f;
		}
		else if (GameStateManager.Instance != null && GameStateManager.Instance.State == eGameState.Overworld)
		{
			PosVertical = Mathf.Lerp(GlobalCameraData.Instance.gameCameraCloseVertical, GlobalCameraData.Instance.gameCameraFarVerticalOverworld, num);
			PosDist = Mathf.Lerp(GlobalCameraData.Instance.gameCameraCloseDist, GlobalCameraData.Instance.gameCameraFarDistOverworld, zoom);
			pitchDegrees = Mathf.Lerp(GlobalCameraData.Instance.gameCameraClosePitch, GlobalCameraData.Instance.gameCameraFarPitchOverworld, num);
		}
		else
		{
			PosVertical = Mathf.Lerp(GlobalCameraData.Instance.gameCameraCloseVertical, GlobalCameraData.Instance.gameCameraFarVertical, num);
			PosDist = Mathf.Lerp(GlobalCameraData.Instance.gameCameraCloseDist, GlobalCameraData.Instance.gameCameraFarDist, zoom);
			pitchDegrees = Mathf.Lerp(GlobalCameraData.Instance.gameCameraClosePitch, GlobalCameraData.Instance.gameCameraFarPitch, num);
		}
	}

	// Token: 0x060015DC RID: 5596 RVA: 0x0009EF6C File Offset: 0x0009D16C
	private Vector3 CalculatePerfectNormalizedGroundPlaneOffset()
	{
		float yawOffset = this._params.yawOffset;
		float num = (!this._params.isYawOffsetTargetRelative) ? GlobalCameraData.Instance.gameCameraAngleDegrees : 0f;
		float f = 0.017453292f * ((num + yawOffset) % 360f);
		Vector3 vector = new Vector3(Mathf.Sin(f), 0f, Mathf.Cos(f));
		if (this._params.isYawOffsetTargetRelative)
		{
			return GameUtils.RemovePitchAndRoll(this.GetTargetRotation()) * vector;
		}
		return vector;
	}

	// Token: 0x060015DD RID: 5597 RVA: 0x0009EFF8 File Offset: 0x0009D1F8
	private Quaternion CalculatePerfectGroundPlaneRotation(Vector3 normalizedLook)
	{
		return Quaternion.LookRotation(Vector3.Normalize(normalizedLook));
	}

	// Token: 0x060015DE RID: 5598 RVA: 0x0009F008 File Offset: 0x0009D208
	private void CalculatePerfectPositionAndRotation(Vector3 targetPosition, float zoom, PlayerCameraComponent playerCamera, out float newCamDistFromLookAt, out Quaternion newCamRotation, out Vector3 newCamLookAt)
	{
		float y = 0f;
		float d = 0f;
		float angle = 0f;
		this.CalculateOffsets(zoom, playerCamera, ref y, ref d, ref angle);
		Vector3 vector = this.CalculatePerfectNormalizedGroundPlaneOffset();
		newCamRotation = this.CalculatePerfectGroundPlaneRotation(-vector);
		vector *= d;
		vector.y = y;
		Vector3 vector2 = targetPosition + vector;
		this.RestrictCameraDistance(targetPosition, ref vector2);
		if (this.IsGameCamera())
		{
			newCamRotation *= Quaternion.AngleAxis(angle, Vector3.right);
			newCamLookAt = this.CalculateLookAt(targetPosition, vector2, newCamRotation);
		}
		else
		{
			vector2 += Vector3.up * this._params.heightOffset;
			float num = this.CalculatePitchDegrees((targetPosition - vector2).normalized);
			num = this.AddPitchOffset(num);
			newCamRotation *= Quaternion.AngleAxis(num, Vector3.right);
			if (GameUtils.IsVeryCloseToZero(this._params.postRoll))
			{
				vector2 = this.AddCameraSpacePostNudgeUp(vector2, newCamRotation);
			}
			newCamLookAt = this.CalculateLookAt(targetPosition, vector2, newCamRotation);
			if (!GameUtils.IsVeryCloseToZero(this._params.postRoll))
			{
				newCamRotation *= Quaternion.AngleAxis(this._params.postRoll, Vector3.forward);
				vector2 = this.AddCameraSpacePostNudgeUp(vector2, newCamRotation);
				newCamLookAt = this.AddCameraSpacePostNudgeUp(newCamLookAt, newCamRotation);
			}
			Vector3 b = vector2;
			vector2 = this.AddCameraSpacePostNudgeSide(vector2, newCamRotation);
			vector2 = this.AddCameraSpacePostNudgeForward(vector2, newCamRotation);
			newCamLookAt += vector2 - b;
			if (!Mathf.Approximately(this._params.postNudgeCamForwardWorldSpace, 0f))
			{
				vector2 += Vector3.forward * this._params.postNudgeCamForwardWorldSpace;
				newCamLookAt += Vector3.forward * this._params.postNudgeCamForwardWorldSpace;
			}
			if (!Mathf.Approximately(this._params.postNudgeCamSideWorldSpace, 0f))
			{
				vector2 += Vector3.right * this._params.postNudgeCamSideWorldSpace;
				newCamLookAt += Vector3.right * this._params.postNudgeCamSideWorldSpace;
			}
			if (!Mathf.Approximately(this._params.postNudgeCamUpWorldSpace, 0f))
			{
				vector2 += Vector3.up * this._params.postNudgeCamUpWorldSpace;
				newCamLookAt += Vector3.up * this._params.postNudgeCamUpWorldSpace;
			}
		}
		newCamDistFromLookAt = (vector2 - newCamLookAt).magnitude;
	}

	// Token: 0x060015DF RID: 5599 RVA: 0x0009F338 File Offset: 0x0009D538
	private float CalculatePitchDegrees(Vector3 dir)
	{
		float f = Vector3.Dot(dir, -Vector3.up);
		float num = 1.5707964f - Mathf.Acos(f);
		return num * 57.29578f;
	}

	// Token: 0x060015E0 RID: 5600 RVA: 0x0009F36C File Offset: 0x0009D56C
	private float AddPitchOffset(float pitchDegrees)
	{
		return Mathf.Clamp(pitchDegrees + this._params.pitch, -90f, 90f);
	}

	// Token: 0x060015E1 RID: 5601 RVA: 0x0009F398 File Offset: 0x0009D598
	private Vector3 AddCameraSpacePostNudgeUp(Vector3 pos, Quaternion camRotation)
	{
		if (!Mathf.Approximately(this._params.postNudgeCamUp, 0f))
		{
			Matrix4x4 transformMat = Matrix4x4.TRS(Vector3.zero, camRotation, Vector3.one);
			return pos + this._params.postNudgeCamUp * GameUtils.GetUpVector(transformMat);
		}
		return pos;
	}

	// Token: 0x060015E2 RID: 5602 RVA: 0x0009F3F0 File Offset: 0x0009D5F0
	private Vector3 AddCameraSpacePostNudgeSide(Vector3 camPos, Quaternion camRotation)
	{
		if (!Mathf.Approximately(this._params.postNudgeCamSide, 0f))
		{
			Matrix4x4 transformMat = Matrix4x4.TRS(Vector3.zero, camRotation, Vector3.one);
			return camPos + this._params.postNudgeCamSide * GameUtils.GetSideVector(transformMat);
		}
		return camPos;
	}

	// Token: 0x060015E3 RID: 5603 RVA: 0x0009F448 File Offset: 0x0009D648
	private Vector3 AddCameraSpacePostNudgeForward(Vector3 camPos, Quaternion camRotation)
	{
		if (!Mathf.Approximately(this._params.postNudgeCamForward, 0f))
		{
			Matrix4x4 transformMat = Matrix4x4.TRS(Vector3.zero, camRotation, Vector3.one);
			return camPos + this._params.postNudgeCamForward * GameUtils.GetForwardVector(transformMat);
		}
		return camPos;
	}

	// Token: 0x060015E4 RID: 5604 RVA: 0x0009F4A0 File Offset: 0x0009D6A0
	private void RestrictCameraDistance(Vector3 targetPos, ref Vector3 camPos)
	{
		if (!this.IsGameCamera())
		{
			camPos = targetPos + Vector3.Normalize(camPos - targetPos) * Mathf.Max(0.01f, this._params.distance);
		}
	}

	// Token: 0x060015E5 RID: 5605 RVA: 0x0009F4F0 File Offset: 0x0009D6F0
	private Vector3 CalculateTargetPosition()
	{
		if (this._targets == null || this._targets.Count == 0)
		{
			return Vector3.zero;
		}
		return GameUtils.CalculateBounds(this._targets).center;
	}

	// Token: 0x060015E6 RID: 5606 RVA: 0x0009F534 File Offset: 0x0009D734
	private Quaternion GetTargetRotation()
	{
		if (this._targets == null || this._targets.Count == 0)
		{
			return Quaternion.identity;
		}
		return this._targets[0].transform.rotation;
	}

	// Token: 0x060015E7 RID: 5607 RVA: 0x0009F578 File Offset: 0x0009D778
	private void SetParamsOrUseDefault(GameCameraParams newParams)
	{
		this._params = (newParams ?? GameCameraBehavior.GetDefaultGameCameraParams());
	}

	// Token: 0x060015E8 RID: 5608 RVA: 0x0009F590 File Offset: 0x0009D790
	private static GameCameraParams GetDefaultGameCameraParams()
	{
		return GlobalCameraData.Instance.FindGameCameraByName("game cam default");
	}

	// Token: 0x060015E9 RID: 5609 RVA: 0x0009F5A4 File Offset: 0x0009D7A4
	private static bool AreInputTargetListsEquivalent(GameCameraBehavior behaviorOne, GameCameraBehavior behaviorTwo)
	{
		if (behaviorOne._targets == behaviorTwo._targets)
		{
			return true;
		}
		if (behaviorOne._targets != null && behaviorTwo._targets != null && behaviorOne._targets.Count == behaviorTwo._targets.Count)
		{
			for (int i = 0; i < behaviorOne._targets.Count; i++)
			{
				if (!behaviorTwo._targets.Contains(behaviorOne._targets[i]))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x0400121F RID: 4639
	private const string DefaultGameCameraParams = "game cam default";

	// Token: 0x04001220 RID: 4640
	private Vector3 _gameCameraLookAt = Vector3.zero;

	// Token: 0x04001221 RID: 4641
	private Quaternion _gameCameraRotation = Quaternion.identity;

	// Token: 0x04001222 RID: 4642
	private float _gameCameraDistanceFromLookat = 1f;

	// Token: 0x04001223 RID: 4643
	private List<GameObject> _targets;

	// Token: 0x04001224 RID: 4644
	private GameCameraParams _params;

	// Token: 0x04001225 RID: 4645
	private Plane _plane = default(Plane);

	// Token: 0x04001226 RID: 4646
	private Ray _ray = default(Ray);
}
