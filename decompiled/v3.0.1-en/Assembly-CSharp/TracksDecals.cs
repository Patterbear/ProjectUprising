using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020002C5 RID: 709
public class TracksDecals : MonoBehaviour
{
	// Token: 0x060017D2 RID: 6098 RVA: 0x000A6DD8 File Offset: 0x000A4FD8
	private void Start()
	{
		this._navmeshagent = base.gameObject.GetComponentInChildren<NavMeshAgent>();
		this._navmeshagent.updateRotation = true;
		if (this._animator == null)
		{
			this._animator = base.gameObject.GetComponentInChildren<Animator>();
		}
		if (this._animator == null)
		{
			UnityEngine.Debug.LogError("TracksDecals: Unable to obtain Animator component!");
			return;
		}
		this.decalMaterial = FusionLoader.Load<Material>("Materials/Decals/footprint", eFileExtension.MAT);
		if (this.decalMaterial == null)
		{
			UnityEngine.Debug.LogError("Failed to load decal material");
		}
		if (GameObject.Find("DecalContainer"))
		{
			this.goDecals = GameObject.Find("DecalContainer");
		}
		else
		{
			this.goDecals = new GameObject("DecalContainer");
		}
		this.decalMesh = this.createQuad();
	}

	// Token: 0x060017D3 RID: 6099 RVA: 0x000A6EB4 File Offset: 0x000A50B4
	private void OnDestroy()
	{
		Assets.Unload(this.decalMaterial);
	}

	// Token: 0x060017D4 RID: 6100 RVA: 0x000A6EC4 File Offset: 0x000A50C4
	private void Update()
	{
		if (((this._animator.GetCurrentAnimatorStateInfo(0).fullPathHash == Animator.StringToHash("Base Layer.Locomotion") && this._navmeshagent.remainingDistance > 1f) || this._animator.GetAnimatorTransitionInfo(0).IsName("Base Layer.Idle -> Base Layer.Locomotion")) && !this.setDecalsRunning)
		{
			base.StartCoroutine(this.SetDecals());
		}
	}

	// Token: 0x060017D5 RID: 6101 RVA: 0x000A6F40 File Offset: 0x000A5140
	private IEnumerator SetDecals()
	{
		this.setDecalsRunning = true;
		GameObject goDecal = new GameObject("FootPrintDecals");
		goDecal.transform.forward = base.transform.forward;
		Vector3 decalPosition = base.transform.position;
		if (!this.lR)
		{
			decalPosition += goDecal.transform.right * 0.15f;
			this.lR = true;
		}
		else
		{
			decalPosition -= goDecal.transform.right * 0.15f;
			this.lR = false;
		}
		goDecal.transform.position = decalPosition;
		goDecal.transform.forward = base.transform.forward;
		goDecal.AddComponent(Type.GetType("MeshFilter"));
		goDecal.AddComponent(Type.GetType("MeshRenderer"));
		goDecal.transform.GetComponent<MeshFilter>().mesh = this.decalMesh;
		goDecal.GetComponent<Renderer>().material = this.decalMaterial;
		goDecal.AddComponent(Type.GetType("DecalDestroy"));
		goDecal.transform.parent = this.goDecals.transform;
		yield return new WaitForSeconds(this.waitSeconds);
		this.setDecalsRunning = false;
		yield break;
	}

	// Token: 0x060017D6 RID: 6102 RVA: 0x000A6F5C File Offset: 0x000A515C
	public Mesh createQuad()
	{
		float num = 0.2f;
		Mesh mesh = new Mesh();
		mesh.Clear();
		Vector3[] vertices = new Vector3[]
		{
			new Vector3(num, 0f, num),
			new Vector3(num, 0f, -num),
			new Vector3(-num, 0f, num),
			new Vector3(-num, 0f, -num)
		};
		mesh.vertices = vertices;
		mesh.uv = new Vector2[]
		{
			new Vector2(1f, 1f),
			new Vector2(1f, 0f),
			new Vector2(0f, 1f),
			new Vector2(0f, 0f)
		};
		mesh.triangles = new int[]
		{
			0,
			1,
			2,
			2,
			1,
			3
		};
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		mesh.Optimize();
		return mesh;
	}

	// Token: 0x04001327 RID: 4903
	private GameObject goDecals;

	// Token: 0x04001328 RID: 4904
	private Material decalMaterial;

	// Token: 0x04001329 RID: 4905
	private Mesh decalMesh;

	// Token: 0x0400132A RID: 4906
	private float waitSeconds = 0.08f;

	// Token: 0x0400132B RID: 4907
	private Animator _animator;

	// Token: 0x0400132C RID: 4908
	private NavMeshAgent _navmeshagent;

	// Token: 0x0400132D RID: 4909
	private bool setDecalsRunning;

	// Token: 0x0400132E RID: 4910
	private bool lR;
}
