using System;
using UnityEngine;

// Token: 0x020005E5 RID: 1509
[ExecuteInEditMode]
[RequireComponent(typeof(ZoneDescriptor))]
public class ZoneHelper : MonoBehaviour
{
	// Token: 0x170006D6 RID: 1750
	// (get) Token: 0x06002F95 RID: 12181 RVA: 0x00111DC0 File Offset: 0x0010FFC0
	// (set) Token: 0x06002F96 RID: 12182 RVA: 0x00111DC8 File Offset: 0x0010FFC8
	public Transform ActiveInteractionSet
	{
		get
		{
			return this._activeInteractionSet;
		}
		set
		{
			if (value == null || (this._activeInteractionSet != null && value.GetInstanceID() == this._activeInteractionSet.GetInstanceID()))
			{
				return;
			}
			Transform activeInteractionSet = this._activeInteractionSet;
			if (activeInteractionSet != null)
			{
				activeInteractionSet.gameObject.name = this._activeInteractionSet.GetComponent<InteractionSetComponent>().BaseName;
			}
			this._activeInteractionSet = value;
			if (this._activeInteractionSet != null)
			{
				this._activeInteractionSet.gameObject.name = this._activeInteractionSet.GetComponent<InteractionSetComponent>().BaseName + " (Active)";
			}
		}
	}

	// Token: 0x170006D7 RID: 1751
	// (get) Token: 0x06002F97 RID: 12183 RVA: 0x00111E7C File Offset: 0x0011007C
	public static string ZonesRootName
	{
		get
		{
			return "Zones";
		}
	}

	// Token: 0x06002F98 RID: 12184 RVA: 0x00111E84 File Offset: 0x00110084
	private void Awake()
	{
		this._zoneDescriptor = base.gameObject.GetComponent<ZoneDescriptor>();
		this._helper = base.transform.root.gameObject.GetComponent<GridHelper>();
	}

	// Token: 0x06002F99 RID: 12185 RVA: 0x00111EC0 File Offset: 0x001100C0
	private void OnDrawGizmos()
	{
		if (this._helper == null)
		{
			return;
		}
		this._exitColorInner = this._helper.exitColor * 0.75f;
		if (this.showGrid && this._helper != null)
		{
			this.RenderGrid(true);
			this.RenderGrid(false);
		}
		if (this._helper.showExits && this._zoneDescriptor.zoneExits != (ZoneDescriptor.eZoneExit)0)
		{
			Gizmos.color = this._helper.exitColor;
			if ((this._zoneDescriptor.zoneExits & ZoneDescriptor.eZoneExit.North) != (ZoneDescriptor.eZoneExit)0)
			{
				float x = (float)(EditorVars.GridSize / 2) + base.transform.position.x;
				float z = (float)EditorVars.GridSize + base.transform.position.z;
				Gizmos.color = this._helper.exitColor;
				Gizmos.DrawCube(new Vector3(x, 0.01f, z), new Vector3((float)(EditorVars.GridSize / 8), 0.01f, 2f));
				Gizmos.color = this._exitColorInner;
				Gizmos.DrawCube(new Vector3(x, 0.011f, z), new Vector3((float)(EditorVars.GridSize / 8), 0.011f, 2f) * 0.75f);
			}
			if ((this._zoneDescriptor.zoneExits & ZoneDescriptor.eZoneExit.South) != (ZoneDescriptor.eZoneExit)0)
			{
				float x = (float)(EditorVars.GridSize / 2) + base.transform.position.x;
				float z = base.transform.position.z;
				Gizmos.color = this._helper.exitColor;
				Gizmos.DrawCube(new Vector3(x, 0.01f, z), new Vector3((float)(EditorVars.GridSize / 8), 0.01f, 2f));
				Gizmos.color = this._exitColorInner;
				Gizmos.DrawCube(new Vector3(x, 0.011f, z), new Vector3((float)(EditorVars.GridSize / 8), 0.011f, 2f) * 0.75f);
			}
			if ((this._zoneDescriptor.zoneExits & ZoneDescriptor.eZoneExit.West) != (ZoneDescriptor.eZoneExit)0)
			{
				float x = base.transform.position.x;
				float z = (float)(EditorVars.GridSize / 2) + base.transform.position.z;
				Gizmos.color = this._helper.exitColor;
				Gizmos.DrawCube(new Vector3(x, 0.01f, z), new Vector3(2f, 0.01f, (float)(EditorVars.GridSize / 8)));
				Gizmos.color = this._exitColorInner;
				Gizmos.DrawCube(new Vector3(x, 0.011f, z), new Vector3(2f, 0.011f, (float)(EditorVars.GridSize / 8)) * 0.75f);
			}
			if ((this._zoneDescriptor.zoneExits & ZoneDescriptor.eZoneExit.East) != (ZoneDescriptor.eZoneExit)0)
			{
				float x = (float)EditorVars.GridSize + base.transform.position.x;
				float z = (float)(EditorVars.GridSize / 2) + base.transform.position.z;
				Gizmos.color = this._helper.exitColor;
				Gizmos.DrawCube(new Vector3(x, 0.01f, z), new Vector3(2f, 0.01f, (float)(EditorVars.GridSize / 8)));
				Gizmos.color = this._exitColorInner;
				Gizmos.DrawCube(new Vector3(x, 0.011f, z), new Vector3(2f, 0.011f, (float)(EditorVars.GridSize / 8)) * 0.75f);
			}
		}
	}

	// Token: 0x06002F9A RID: 12186 RVA: 0x00112254 File Offset: 0x00110454
	private void RenderGrid(bool isHorizontal = true)
	{
		Vector3 position = base.transform.position;
		Color col = Color.white;
		for (int i = 0; i < EditorVars.GridSize + 1; i++)
		{
			Vector3 vector = new Vector3((!isHorizontal) ? (position.x + (float)i) : position.x, position.y, (!isHorizontal) ? position.z : (position.z + (float)i));
			Vector3 dest = vector + new Vector3((!isHorizontal) ? 0f : ((float)EditorVars.GridSize), 0f, (!isHorizontal) ? ((float)EditorVars.GridSize) : 0f);
			if (i == 0 || i == EditorVars.GridSize)
			{
				if (base.transform == EnvironmentHelper.ActiveZone)
				{
					col = this._helper.activeGridColor;
					this.DrawGridLine(vector, dest, col, isHorizontal, !isHorizontal);
				}
				else
				{
					this.DrawGridLine(vector, dest, this._helper.gridBorderColor, false, false);
				}
			}
			else
			{
				if (base.transform == EnvironmentHelper.ActiveZone)
				{
					col = this._helper.gridColor;
				}
				else
				{
					Color gridColor = this._helper.gridColor;
					col = gridColor * 0.55f;
				}
				this.DrawGridLine(vector, dest, col, false, false);
			}
		}
	}

	// Token: 0x06002F9B RID: 12187 RVA: 0x001123BC File Offset: 0x001105BC
	private void DrawGridLine(Vector3 src, Vector3 dest, Color col, bool isThickHoriz = false, bool isThickVert = false)
	{
		Gizmos.color = col;
		if (!isThickHoriz && !isThickVert)
		{
			Gizmos.DrawLine(src, dest);
			return;
		}
		if (isThickHoriz)
		{
			Gizmos.DrawCube(new Vector3(src.x + (float)(EditorVars.GridSize / 2), 0.01f, src.z), new Vector3((float)EditorVars.GridSize, 0.01f, this._helper.activeGridThickness));
		}
		else
		{
			Gizmos.DrawCube(new Vector3(src.x, 0.01f, src.z + (float)(EditorVars.GridSize / 2)), new Vector3(this._helper.activeGridThickness, 0.01f, (float)EditorVars.GridSize));
		}
	}

	// Token: 0x0400388D RID: 14477
	public bool showGrid = true;

	// Token: 0x0400388E RID: 14478
	public bool useGridSnapping = true;

	// Token: 0x0400388F RID: 14479
	public float snapUnitsX = 64f;

	// Token: 0x04003890 RID: 14480
	public float snapUnitsY = 1f;

	// Token: 0x04003891 RID: 14481
	public float snapUnitsZ = 64f;

	// Token: 0x04003892 RID: 14482
	public float rotateUnits = 90f;

	// Token: 0x04003893 RID: 14483
	public bool rotateParent = true;

	// Token: 0x04003894 RID: 14484
	public bool rotateAroundCenter;

	// Token: 0x04003895 RID: 14485
	public bool allowRegenerationOfNavMesh = true;

	// Token: 0x04003896 RID: 14486
	[HideInInspector]
	public int LightmapSizeOverride;

	// Token: 0x04003897 RID: 14487
	private ZoneDescriptor _zoneDescriptor;

	// Token: 0x04003898 RID: 14488
	private GridHelper _helper;

	// Token: 0x04003899 RID: 14489
	private Vector3 _previousPosition;

	// Token: 0x0400389A RID: 14490
	private float _activeGridThickness;

	// Token: 0x0400389B RID: 14491
	private Color _exitColorInner;

	// Token: 0x0400389C RID: 14492
	private Transform _activeInteractionSet;
}
