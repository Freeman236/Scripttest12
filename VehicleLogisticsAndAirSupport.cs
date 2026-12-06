using System;
using UnityEngine;

namespace SamsaraShift.Vehicles
{
    public class VehicleAmmoLogistics : MonoBehaviour
    {
        [Header("Munitions Véhicule / Mécha")]
        public string vehicleId = "Tank_01";
        public int maxAmmo = 40;
        public int currentAmmo = 40;
        public bool isResupplyRequested;

        public event Action<VehicleAmmoLogistics> OnResupplyRequested;
        public event Action<VehicleAmmoLogistics> OnResupplyCompleted;

        public void ConsumeAmmo(int amount = 1)
        {
            currentAmmo = Mathf.Max(0, currentAmmo - amount);
            if (currentAmmo <= Mathf.CeilToInt(maxAmmo * 0.25f) && !isResupplyRequested)
                RequestResupply();
        }

        public void RequestResupply()
        {
            if (isResupplyRequested || currentAmmo >= maxAmmo) return;
            isResupplyRequested = true;
            OnResupplyRequested?.Invoke(this);
        }

        public void DeliverAmmoCrate(int crateAmount, out int karmaDebtReduction)
        {
            currentAmmo = Mathf.Min(maxAmmo, currentAmmo + crateAmount);
            isResupplyRequested = false;
            karmaDebtReduction = 15;
            OnResupplyCompleted?.Invoke(this);
        }

        public void OutpostFixedResupply(bool isOutpostActive)
        {
            if (!isOutpostActive) return;
            currentAmmo = maxAmmo;
            isResupplyRequested = false;
            OnResupplyCompleted?.Invoke(this);
        }
    }
}