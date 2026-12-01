using System;
using UnityEngine;

// Token: 0x02000714 RID: 1812
public static class PerFrameShaderCalculations
{
	// Token: 0x06003588 RID: 13704 RVA: 0x0012D690 File Offset: 0x0012B890
	public static void SetWiggleDirection(Vector3 wiggleDir)
	{
		PerFrameShaderCalculations.worldPosWind = wiggleDir;
	}

	// Token: 0x06003589 RID: 13705 RVA: 0x0012D698 File Offset: 0x0012B898
	public static void SetWiggleIntensity(Vector3 wigglePow)
	{
		PerFrameShaderCalculations.sinWorld = wigglePow;
	}

	// Token: 0x0600358A RID: 13706 RVA: 0x0012D6A0 File Offset: 0x0012B8A0
	public static void SetWiggleSpeed(float speed)
	{
		PerFrameShaderCalculations.wiggleSpeed = speed;
	}

	// Token: 0x0600358B RID: 13707 RVA: 0x0012D6A8 File Offset: 0x0012B8A8
	public static void UpdateShaders()
	{
		float num = Time.timeSinceLevelLoad * PerFrameShaderCalculations.wiggleSpeed % 6.2831855f;
		Vector3 b;
		b.x = num;
		b.y = num;
		b.z = -num;
		Vector3 vector = PerFrameShaderCalculations.worldPosWind + b;
		vector.x = PerFrameShaderCalculations.worldPosWind.x * Mathf.Sin(vector.x) * 0.25f;
		vector.y = PerFrameShaderCalculations.worldPosWind.y * Mathf.Sin(vector.y) * 0.25f;
		vector.z = PerFrameShaderCalculations.worldPosWind.z * Mathf.Sin(vector.z) * 0.25f;
		Vector4 vec;
		vec.x = vector.x * (PerFrameShaderCalculations.sinWorld.x * 0.2f);
		vec.y = vector.y * (PerFrameShaderCalculations.sinWorld.y * 0.1f);
		vec.z = vector.z * (PerFrameShaderCalculations.sinWorld.z * 0.2f);
		vec.w = 0f;
		Shader.SetGlobalVector("_Wind", vec);
	}

	// Token: 0x0600358C RID: 13708 RVA: 0x0012D7CC File Offset: 0x0012B9CC
	public static void Cleanup()
	{
		Shader.SetGlobalVector("_Wind", Vector4.zero);
	}

	// Token: 0x04003D96 RID: 15766
	private static Vector3 worldPosWind = new Vector3(0.707107f, 0f, 0.707107f);

	// Token: 0x04003D97 RID: 15767
	private static Vector3 sinWorld = new Vector4(0.05f, 0.01f, 6f);

	// Token: 0x04003D98 RID: 15768
	private static float wiggleSpeed = 0f;
}
