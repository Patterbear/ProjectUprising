using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008D6 RID: 2262
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Detect collisions with objects that have RigidBody components. \nNOTE: The system events, TRIGGER ENTER, TRIGGER STAY, and TRIGGER EXIT are sent when any object collides with the trigger. Use this action to filter collisions by Tag.")]
	public class TriggerEvent : FsmStateAction
	{
		// Token: 0x06003A25 RID: 14885 RVA: 0x000F49C8 File Offset: 0x000F2BC8
		public override void Reset()
		{
			this.trigger = TriggerType.OnTriggerEnter;
			this.collideTag = "Untagged";
			this.sendEvent = null;
			this.storeCollider = null;
		}

		// Token: 0x06003A26 RID: 14886 RVA: 0x000F49F0 File Offset: 0x000F2BF0
		public override void Awake()
		{
			switch (this.trigger)
			{
			case TriggerType.OnTriggerEnter:
				base.Fsm.HandleTriggerEnter = true;
				break;
			case TriggerType.OnTriggerStay:
				base.Fsm.HandleTriggerStay = true;
				break;
			case TriggerType.OnTriggerExit:
				base.Fsm.HandleTriggerExit = true;
				break;
			}
		}

		// Token: 0x06003A27 RID: 14887 RVA: 0x000F4A50 File Offset: 0x000F2C50
		private void StoreCollisionInfo(Collider collisionInfo)
		{
			this.storeCollider.Value = collisionInfo.gameObject;
		}

		// Token: 0x06003A28 RID: 14888 RVA: 0x000F4A64 File Offset: 0x000F2C64
		public override void DoTriggerEnter(Collider other)
		{
			if (this.trigger == TriggerType.OnTriggerEnter && other.gameObject.tag == this.collideTag.Value)
			{
				this.StoreCollisionInfo(other);
				base.Fsm.Event(this.sendEvent);
			}
		}

		// Token: 0x06003A29 RID: 14889 RVA: 0x000F4AB4 File Offset: 0x000F2CB4
		public override void DoTriggerStay(Collider other)
		{
			if (this.trigger == TriggerType.OnTriggerStay && other.gameObject.tag == this.collideTag.Value)
			{
				this.StoreCollisionInfo(other);
				base.Fsm.Event(this.sendEvent);
			}
		}

		// Token: 0x06003A2A RID: 14890 RVA: 0x000F4B08 File Offset: 0x000F2D08
		public override void DoTriggerExit(Collider other)
		{
			if (this.trigger == TriggerType.OnTriggerExit && other.gameObject.tag == this.collideTag.Value)
			{
				this.StoreCollisionInfo(other);
				base.Fsm.Event(this.sendEvent);
			}
		}

		// Token: 0x06003A2B RID: 14891 RVA: 0x000F4B5C File Offset: 0x000F2D5C
		public override string ErrorCheck()
		{
			return ActionHelpers.CheckOwnerPhysicsSetup(base.Owner);
		}

		// Token: 0x040028BF RID: 10431
		public TriggerType trigger;

		// Token: 0x040028C0 RID: 10432
		[UIHint(UIHint.Tag)]
		public FsmString collideTag;

		// Token: 0x040028C1 RID: 10433
		public FsmEvent sendEvent;

		// Token: 0x040028C2 RID: 10434
		[UIHint(UIHint.Variable)]
		public FsmGameObject storeCollider;
	}
}
