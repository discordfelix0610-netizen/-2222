using System;
using SDG.Unturned;

namespace SystemMetrics
{
    public class SilentOptions
    {
        public bool Silent = false;
        public bool PunchSilentAim = false;
        public bool ExtendMeleeRange = false;
        public bool SilentAimUseFOV = false;
        public bool ShowSilentFOV = true;
        public bool RGBFov = false;
        public float float_0 = 1.5f;
        public bool SafeZone = false;
        public bool Admin = false;
        public bool UseRandomLimb = false;
        public bool Tracers = true;
        public bool ExtraRange = false;
        public int ExtraRangeM = 50;
        public bool TargetInfo = true;
        public float SphereRadius = 25f;
        public bool SpherePrediction = true;
        public bool DrawTargetLock = true;
        public bool TargetLockRGB = true;
        public float TargetLockThickness = 3.5f;
        public float TargetLockSize = 0.8f;
        public bool TargetPlayers = true;
        public bool TargetBeds = false;
        public bool TargetZombies = false;
        public bool TargetAnimal = false;
        public bool TargetGenerators = false;
        public bool TargetClaimFlags = false;
        public bool TargetVehicles = false;
        public bool TargetStorage = false;
        public bool TargetSentries = false;
        public bool TargetTrees = false;
        public bool TargetFarm = false;
        public bool TargetYourSelf = false;
        public int FovMethod = 0;
        public float float_1 = 0.01f;
        public float SilentAimFOV = 360f;
        public ELimb TargetLimb = ELimb.SKULL; // исправлено
    }
}