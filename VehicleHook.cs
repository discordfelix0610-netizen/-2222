using System;
using System.Reflection;
using SDG.Unturned;
using Steamworks;
using UnityEngine;

// Token: 0x020000C6 RID: 198
public class VehicleHook : MonoBehaviour
{
	// Token: 0x060003CD RID: 973 RVA: 0x00034064 File Offset: 0x00032264
	[OnConnected]
	private static void DOmyNCogaMqsn2aIC0gbNNA9j()
	{
		Provider.onClientConnected = (Provider.ClientConnected)Delegate.Combine(Provider.onClientConnected, new Provider.ClientConnected(VehicleHook.Dq6YNB6lWMqUZSQQ6BVYLxgwc));
		Provider.onServerConnected = (Provider.ServerConnected)Delegate.Combine(Provider.onServerConnected, new Provider.ServerConnected(delegate(CSteamID steamid)
		{
			VehicleHook.Dq6YNB6lWMqUZSQQ6BVYLxgwc();
		}));
		Provider.onClientDisconnected = (Provider.ClientDisconnected)Delegate.Combine(Provider.onClientDisconnected, new Provider.ClientDisconnected(VehicleHook.DZOF2el829KNnJJQhwn1jRVAQ));
		bool flag = CheatMain.DE7ah0rRow6dcsB0lKT473UR0 && Provider.isConnected;
		if (flag)
		{
			VehicleHook.Dq6YNB6lWMqUZSQQ6BVYLxgwc();
		}
	}

	// Token: 0x060003CE RID: 974 RVA: 0x00005EF5 File Offset: 0x000040F5
	private static void Dq6YNB6lWMqUZSQQ6BVYLxgwc()
	{
		VehicleHook.DBe4zifYej06XYwXwyC2ccXdC = CheatMain.DlP8uRZ0KvXVqDwE9uvJsE3KY.AddComponent<VehicleHook>();
	}

	// Token: 0x060003CF RID: 975 RVA: 0x00005F06 File Offset: 0x00004106
	private static void DZOF2el829KNnJJQhwn1jRVAQ()
	{
		Object.Destroy(VehicleHook.DBe4zifYej06XYwXwyC2ccXdC);
	}

	// Token: 0x060003D0 RID: 976 RVA: 0x00034100 File Offset: 0x00032300
	public static void DyWlD0uXiwoxyYzomC73k5xin()
	{
		bool flag = VehicleHook.DBe4zifYej06XYwXwyC2ccXdC != null && VehicleHook.DBe4zifYej06XYwXwyC2ccXdC.DJU7tdCxxjZ4zA47lomVQOFC0 != null;
		if (flag)
		{
			VehicleHook.DSjwLd8SL09DSgOzaMI7QypH6.applyTo(VehicleHook.DBe4zifYej06XYwXwyC2ccXdC.DJU7tdCxxjZ4zA47lomVQOFC0);
			DGniMVCrTEzsxwx1s0xbKwSDy.DfTeQfcqUTdmuM9lkjqlmYIfk(typeof(VehicleAsset), "_steerMax", VehicleHook.DBe4zifYej06XYwXwyC2ccXdC.DJU7tdCxxjZ4zA47lomVQOFC0.asset, VehicleHook.Dpzl0egERKnfaHG49o0UnFJav);
			DGniMVCrTEzsxwx1s0xbKwSDy.DfTeQfcqUTdmuM9lkjqlmYIfk(typeof(VehicleAsset), "_steerMin", VehicleHook.DBe4zifYej06XYwXwyC2ccXdC.DJU7tdCxxjZ4zA47lomVQOFC0.asset, VehicleHook.DhjZOYjEtgKK0M7iYM0ut6pRR);
		}
	}

	// Token: 0x060003D1 RID: 977 RVA: 0x000341A8 File Offset: 0x000323A8
	public static void DjqF0vORtoAnkcdR0splKLc3a(InteractableVehicle vehicle)
	{
		VehicleHook.Dpzl0egERKnfaHG49o0UnFJav = vehicle.asset.steerMax;
		VehicleHook.DhjZOYjEtgKK0M7iYM0ut6pRR = vehicle.asset.steerMin;
		bool flag = VehicleHook.DFjQiGnGA4rPEF5N6sFcdPAly == null;
		if (flag)
		{
			VehicleHook.DSjwLd8SL09DSgOzaMI7QypH6 = VehicleHook.DjlFSOYgFiGnHLQ0PkFKoKWen(vehicle.GetComponent<Rigidbody>(), vehicle);
			VehicleHook.DFjQiGnGA4rPEF5N6sFcdPAly = VehicleHook.DjlFSOYgFiGnHLQ0PkFKoKWen(vehicle.GetComponent<Rigidbody>(), vehicle);
		}
		bool flag2 = MiscOptions.customVehicleBehaviour && !MiscOptions.vehicleNoclip;
		if (flag2)
		{
			DGniMVCrTEzsxwx1s0xbKwSDy.DfTeQfcqUTdmuM9lkjqlmYIfk(typeof(VehicleAsset), "_steerMax", vehicle.asset, VehicleHook.DMO8cl6FS0SmmNsYFUcjOerUG);
			DGniMVCrTEzsxwx1s0xbKwSDy.DfTeQfcqUTdmuM9lkjqlmYIfk(typeof(VehicleAsset), "_steerMin", vehicle.asset, VehicleHook.DXEtg7VvgIamXNqLSLHR6Cz6L);
			VehicleHook.DFjQiGnGA4rPEF5N6sFcdPAly.applyTo(vehicle);
		}
	}

	// Token: 0x060003D2 RID: 978 RVA: 0x00034274 File Offset: 0x00032474
	public static VehiclePhysicsProfileAsset DjlFSOYgFiGnHLQ0PkFKoKWen(Rigidbody rigid, InteractableVehicle vehicle)
	{
		VehiclePhysicsProfileAsset vehiclePhysicsProfileAsset = new VehiclePhysicsProfileAsset();
		Type typeFromHandle = typeof(VehiclePhysicsProfileAsset);
		typeFromHandle.GetProperty("rootMassOverride").SetValue(vehiclePhysicsProfileAsset, rigid.mass);
		typeFromHandle.GetProperty("rootMassMultiplier").SetValue(vehiclePhysicsProfileAsset, 1f);
		typeFromHandle.GetProperty("rootDragMultiplier").SetValue(vehiclePhysicsProfileAsset, 1f);
		typeFromHandle.GetProperty("rootAngularDragMultiplier").SetValue(vehiclePhysicsProfileAsset, 1f);
		typeFromHandle.GetProperty("wheelStiffnessTractionMultiplier").SetValue(vehiclePhysicsProfileAsset, vehicle.tires[0].stiffnessTractionMultiplier);
		typeFromHandle.GetProperty("wheelDampingRate").SetValue(vehiclePhysicsProfileAsset, vehicle.tires[0].wheel.wheelDampingRate);
		typeFromHandle.GetProperty("wheelSuspensionForce").SetValue(vehiclePhysicsProfileAsset, vehicle.tires[0].wheel.suspensionSpring.spring);
		typeFromHandle.GetProperty("wheelSuspensionDamper").SetValue(vehiclePhysicsProfileAsset, vehicle.tires[0].wheel.suspensionSpring.damper);
		typeFromHandle.GetProperty("wheelMassOverride").SetValue(vehiclePhysicsProfileAsset, vehicle.tires[0].wheel.mass);
		typeFromHandle.GetProperty("wheelMassMultiplier").SetValue(vehiclePhysicsProfileAsset, 1f);
		typeFromHandle.GetProperty("motorTorqueMultiplier").SetValue(vehiclePhysicsProfileAsset, vehicle.tires[0].motorTorqueMultiplier);
		typeFromHandle.GetProperty("motorTorqueClampMultiplier").SetValue(vehiclePhysicsProfileAsset, vehicle.tires[0].motorTorqueClampMultiplier);
		typeFromHandle.GetProperty("brakeTorqueMultiplier").SetValue(vehiclePhysicsProfileAsset, vehicle.tires[0].brakeTorqueMultiplier);
		typeFromHandle.GetProperty("brakeTorqueTractionMultiplier").SetValue(vehiclePhysicsProfileAsset, vehicle.tires[0].brakeTorqueTractionMultiplier);
		typeFromHandle.GetProperty("carjackForceMultiplier").SetValue(vehiclePhysicsProfileAsset, 1f);
		PropertyInfo property = typeFromHandle.GetProperty("sidewaysFriction");
		object obj = vehiclePhysicsProfileAsset;
		VehiclePhysicsProfileAsset.Friction friction = default(VehiclePhysicsProfileAsset.Friction);
		friction.stiffness = vehicle.tires[0].stiffnessSideways;
		friction.asymptoteSlip = vehicle.tires[0].wheel.sidewaysFriction.asymptoteSlip;
		friction.asymptoteValue = vehicle.tires[0].wheel.sidewaysFriction.asymptoteValue;
		friction.extremumSlip = vehicle.tires[0].wheel.sidewaysFriction.extremumSlip;
		friction.extremumValue = vehicle.tires[0].wheel.sidewaysFriction.extremumValue;
		property.SetValue(obj, friction);
		PropertyInfo property2 = typeFromHandle.GetProperty("forwardFriction");
		object obj2 = vehiclePhysicsProfileAsset;
		friction = default(VehiclePhysicsProfileAsset.Friction);
		friction.stiffness = vehicle.tires[0].stiffnessForward;
		friction.asymptoteSlip = vehicle.tires[0].wheel.forwardFriction.asymptoteSlip;
		friction.asymptoteValue = vehicle.tires[0].wheel.forwardFriction.asymptoteValue;
		friction.extremumSlip = vehicle.tires[0].wheel.forwardFriction.extremumSlip;
		friction.extremumValue = vehicle.tires[0].wheel.forwardFriction.extremumValue;
		property2.SetValue(obj2, friction);
		return vehiclePhysicsProfileAsset;
	}

	// Token: 0x060003D3 RID: 979 RVA: 0x00034618 File Offset: 0x00032818
	public static VehiclePhysicsProfileAsset DVUSNAUcG1koUQGT5Z5qjXVKw(VehiclePhysicsProfileAsset asset)
	{
		VehiclePhysicsProfileAsset vehiclePhysicsProfileAsset = new VehiclePhysicsProfileAsset();
		Type typeFromHandle = typeof(VehiclePhysicsProfileAsset);
		typeFromHandle.GetProperty("rootMassOverride").SetValue(vehiclePhysicsProfileAsset, asset.rootMassOverride);
		typeFromHandle.GetProperty("rootMassMultiplier").SetValue(vehiclePhysicsProfileAsset, asset.rootMassMultiplier);
		typeFromHandle.GetProperty("rootDragMultiplier").SetValue(vehiclePhysicsProfileAsset, asset.rootDragMultiplier);
		typeFromHandle.GetProperty("rootAngularDragMultiplier").SetValue(vehiclePhysicsProfileAsset, asset.rootAngularDragMultiplier);
		typeFromHandle.GetProperty("wheelStiffnessTractionMultiplier").SetValue(vehiclePhysicsProfileAsset, asset.wheelStiffnessTractionMultiplier);
		typeFromHandle.GetProperty("wheelDampingRate").SetValue(vehiclePhysicsProfileAsset, asset.wheelDampingRate);
		typeFromHandle.GetProperty("wheelSuspensionForce").SetValue(vehiclePhysicsProfileAsset, asset.wheelSuspensionForce);
		typeFromHandle.GetProperty("wheelSuspensionDamper").SetValue(vehiclePhysicsProfileAsset, asset.wheelSuspensionDamper);
		typeFromHandle.GetProperty("wheelMassOverride").SetValue(vehiclePhysicsProfileAsset, asset.wheelMassOverride);
		typeFromHandle.GetProperty("wheelMassMultiplier").SetValue(vehiclePhysicsProfileAsset, asset.wheelMassMultiplier);
		typeFromHandle.GetProperty("motorTorqueMultiplier").SetValue(vehiclePhysicsProfileAsset, asset.motorTorqueMultiplier);
		typeFromHandle.GetProperty("motorTorqueClampMultiplier").SetValue(vehiclePhysicsProfileAsset, asset.motorTorqueClampMultiplier);
		typeFromHandle.GetProperty("brakeTorqueMultiplier").SetValue(vehiclePhysicsProfileAsset, asset.brakeTorqueMultiplier);
		typeFromHandle.GetProperty("brakeTorqueTractionMultiplier").SetValue(vehiclePhysicsProfileAsset, asset.brakeTorqueTractionMultiplier);
		typeFromHandle.GetProperty("carjackForceMultiplier").SetValue(vehiclePhysicsProfileAsset, asset.carjackForceMultiplier);
		PropertyInfo property = typeFromHandle.GetProperty("sidewaysFriction");
		object obj = vehiclePhysicsProfileAsset;
		VehiclePhysicsProfileAsset.Friction friction = default(VehiclePhysicsProfileAsset.Friction);
		friction.stiffness = asset.forwardFriction.Value.stiffness;
		friction.asymptoteSlip = asset.forwardFriction.Value.asymptoteSlip;
		friction.asymptoteValue = asset.forwardFriction.Value.asymptoteValue;
		friction.extremumSlip = asset.forwardFriction.Value.extremumSlip;
		friction.extremumValue = asset.forwardFriction.Value.extremumValue;
		property.SetValue(obj, friction);
		PropertyInfo property2 = typeFromHandle.GetProperty("forwardFriction");
		object obj2 = vehiclePhysicsProfileAsset;
		friction = default(VehiclePhysicsProfileAsset.Friction);
		friction.stiffness = asset.forwardFriction.Value.stiffness;
		friction.asymptoteSlip = asset.forwardFriction.Value.asymptoteSlip;
		friction.asymptoteValue = asset.forwardFriction.Value.asymptoteValue;
		friction.extremumSlip = asset.forwardFriction.Value.extremumSlip;
		friction.extremumValue = asset.forwardFriction.Value.extremumValue;
		property2.SetValue(obj2, friction);
		return vehiclePhysicsProfileAsset;
	}

	// Token: 0x060003D4 RID: 980 RVA: 0x00034938 File Offset: 0x00032B38
	private void FixedUpdate()
	{
		bool flag = Player.player == null || Player.player.movement == null;
		if (!flag)
		{
			bool flag2 = !MiscOptions.customVehicleBehaviour || !MiscOptions.vehicleNoclip;
			if (!flag2)
			{
				this.DJU7tdCxxjZ4zA47lomVQOFC0 = Player.player.movement.getVehicle();
				bool flag3 = this.DJU7tdCxxjZ4zA47lomVQOFC0 == null;
				if (!flag3)
				{
					this.D4tP5rb9Dlq2dpdBLJNgo8bKq = this.DJU7tdCxxjZ4zA47lomVQOFC0.GetComponent<Rigidbody>();
					bool flag4 = this.D4tP5rb9Dlq2dpdBLJNgo8bKq == null;
					if (!flag4)
					{
						try
						{
							this.D4tP5rb9Dlq2dpdBLJNgo8bKq.constraints = 0;
							this.D4tP5rb9Dlq2dpdBLJNgo8bKq.freezeRotation = false;
							this.D4tP5rb9Dlq2dpdBLJNgo8bKq.useGravity = false;
							this.D4tP5rb9Dlq2dpdBLJNgo8bKq.isKinematic = true;
							Transform transform = this.D4tP5rb9Dlq2dpdBLJNgo8bKq.transform;
							Vector3 vector = Vector3.zero;
							bool key = InputEx.GetKey(ControlsSettings.up);
							if (key)
							{
								bool useVehiclePhysics = MiscOptions.useVehiclePhysics;
								if (useVehiclePhysics)
								{
									this.D4tP5rb9Dlq2dpdBLJNgo8bKq.MovePosition(transform.position + transform.forward * (this.DJU7tdCxxjZ4zA47lomVQOFC0.asset.speedMax * MiscOptions.vehicleSpeed * Time.fixedDeltaTime));
								}
								else
								{
									vector += transform.forward * (this.DJU7tdCxxjZ4zA47lomVQOFC0.asset.speedMax * MiscOptions.vehicleSpeed * Time.fixedDeltaTime);
								}
							}
							else
							{
								bool key2 = InputEx.GetKey(ControlsSettings.down);
								if (key2)
								{
									bool useVehiclePhysics2 = MiscOptions.useVehiclePhysics;
									if (useVehiclePhysics2)
									{
										this.D4tP5rb9Dlq2dpdBLJNgo8bKq.MovePosition(transform.position - transform.forward * (this.DJU7tdCxxjZ4zA47lomVQOFC0.asset.speedMax * MiscOptions.vehicleSpeed * Time.fixedDeltaTime));
									}
									else
									{
										vector -= transform.forward * (this.DJU7tdCxxjZ4zA47lomVQOFC0.asset.speedMax * MiscOptions.vehicleSpeed * Time.fixedDeltaTime);
									}
								}
							}
							Vector3 vector2 = Vector3.zero;
							Vector3 zero = Vector3.zero;
							bool key3 = Input.GetKey(ControlsSettings.left);
							if (key3)
							{
								zero.y -= 2f;
							}
							bool key4 = Input.GetKey(ControlsSettings.right);
							if (key4)
							{
								zero.y += 2f;
							}
							bool key5 = Input.GetKey(ControlsSettings.leanLeft);
							if (key5)
							{
								zero.x -= 1.5f;
							}
							bool key6 = Input.GetKey(ControlsSettings.leanRight);
							if (key6)
							{
								zero.x += 1.5f;
							}
							bool key7 = Input.GetKey(273);
							if (key7)
							{
								zero.x -= 1.5f;
							}
							bool key8 = Input.GetKey(274);
							if (key8)
							{
								zero.x += 1.5f;
							}
							bool key9 = Input.GetKey(276);
							if (key9)
							{
								zero.z += 1.5f;
							}
							bool key10 = Input.GetKey(275);
							if (key10)
							{
								zero.z -= 1.5f;
							}
							bool key11 = Input.GetKey(ControlsSettings.jump);
							if (key11)
							{
								vector2 += new Vector3(0f, 0.2f, 0f) * MiscOptions.vehicleSpeed;
							}
							else
							{
								bool key12 = Input.GetKey(ControlsSettings.crouch);
								if (key12)
								{
									vector2 -= new Vector3(0f, 0.2f, 0f) * MiscOptions.vehicleSpeed;
								}
							}
							bool flag5 = zero != Vector3.zero;
							if (flag5)
							{
								transform.Rotate(zero);
							}
							bool flag6 = vector2 != Vector3.zero;
							if (flag6)
							{
								transform.position += vector2;
							}
							bool flag7 = vector != Vector3.zero;
							if (flag7)
							{
								transform.position += vector;
							}
						}
						catch
						{
						}
					}
				}
			}
		}
	}

	// Token: 0x040003CE RID: 974
	public static VehicleHook DBe4zifYej06XYwXwyC2ccXdC;

	// Token: 0x040003CF RID: 975
	public Rigidbody D4tP5rb9Dlq2dpdBLJNgo8bKq;

	// Token: 0x040003D0 RID: 976
	public InteractableVehicle DJU7tdCxxjZ4zA47lomVQOFC0;

	// Token: 0x040003D1 RID: 977
	public static VehiclePhysicsProfileAsset DFjQiGnGA4rPEF5N6sFcdPAly;

	// Token: 0x040003D2 RID: 978
	public static VehiclePhysicsProfileAsset DSjwLd8SL09DSgOzaMI7QypH6;

	// Token: 0x040003D3 RID: 979
	public static float Dpzl0egERKnfaHG49o0UnFJav;

	// Token: 0x040003D4 RID: 980
	public static float DhjZOYjEtgKK0M7iYM0ut6pRR;

	// Token: 0x040003D5 RID: 981
	public static float DMO8cl6FS0SmmNsYFUcjOerUG;

	// Token: 0x040003D6 RID: 982
	public static float DXEtg7VvgIamXNqLSLHR6Cz6L;
}
