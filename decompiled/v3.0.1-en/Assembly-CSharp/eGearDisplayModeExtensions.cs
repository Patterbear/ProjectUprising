using System;

// Token: 0x020009CE RID: 2510
public static class eGearDisplayModeExtensions
{
	// Token: 0x06004C65 RID: 19557 RVA: 0x00189878 File Offset: 0x00187A78
	public static bool IsListScreen(this eGearDisplayMode mode)
	{
		return mode == eGearDisplayMode.EquipSpiritsListScreen || mode == eGearDisplayMode.InventoryListScreen || mode == eGearDisplayMode.ManageSpiritsListScreen || mode == eGearDisplayMode.SellGearScreen || mode == eGearDisplayMode.SalvageGearScreen || mode == eGearDisplayMode.SpiritMissionListScreen || mode == eGearDisplayMode.SpiritMissionViewScreen;
	}
}
