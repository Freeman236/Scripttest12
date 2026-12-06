using System.Collections.Generic;
using UnityEngine;
using SamsaraShift.Gameplay.Swarm;

namespace SamsaraShift.Gameplay.Squad
{
    public enum HumanUnitBranch { StandardSquad6, SealCommando4, ColonelGarrison5, GeneralCommand5 }

    public class HumanForceManager : MonoBehaviour
    {
        public static HumanForceManager Instance { get; private set; }

        [Header("Mode Solo & Effectifs Standard")]
        public bool isSoloCampaignMode = false;
        public int standardSquadSize = 6; // 1 Sergent + 1 Medic + 2 Fusiliers + 1 Mitrailleur + 1 Antichar
        public int sealSquadSize = 4;     // 1 Chef + 1 Sniper + 1 Éclaireur/Soin + 1 Sapeur
        public int maxSealSquads = 2;
        public float colonelPerimeterRadius = 500f;

        [Header("File d'Attente au Croiseur (Visible Général & Amiral)")]
        public int cruiserWaitingReinforcementsCount = 0;

        [Header("État Commandement & Gardes du Général")]
        public bool isGeneralAlive = true;
        public bool generalBodyguardsBerserkActive = false;

        public readonly List<SoldierSquadAgent> ActiveHumanUnits = new List<SoldierSquadAgent>();
        public readonly List<SoldierSquadAgent> GeneralBodyguards = new List<SoldierSquadAgent>();

        private void Awake() { Instance = this; }

        public void RegisterHumanUnit(SoldierSquadAgent unit)
        {
            if (unit != null && !ActiveHumanUnits.Contains(unit))
                ActiveHumanUnits.Add(unit);
        }

        public void UnregisterHumanUnit(SoldierSquadAgent unit)
        {
            ActiveHumanUnits.Remove(unit);
            GeneralBodyguards.Remove(unit);
        }

        // Appelé lorsqu'un mort est rapatrié (Corbillard/Base) et prêt au Croiseur
        public void EnqueueReinforcementAtCruiser(int count = 1)
        {
            cruiserWaitingReinforcementsCount += Mathf.Max(1, count);
        }

        // L'Amiral ordonne un largage : Transport Léger (<= 8) ou Transport Lourd (> 8)
        public int DispatchCruiserReinforcements(out bool useHeavyTransport)
        {
            useHeavyTransport = cruiserWaitingReinforcementsCount > 8;
            int capacity = useHeavyTransport ? 24 : 8;
            int deployed = Mathf.Min(cruiserWaitingReinforcementsCount, capacity);
            cruiserWaitingReinforcementsCount -= deployed;
            return deployed;
        }

        public void NotifyGeneralDied()
        {
            isGeneralAlive = false;
            generalBodyguardsBerserkActive = true;
            Debug.Log("[COMMANDEMENT] Général tombé ! Ses 4 Gardes passent en mode BERSERK jusqu'à la mort !");
        }

        public void NotifyGeneralRespawned()
        {
            isGeneralAlive = true;
            generalBodyguardsBerserkActive = false;
        }

        public int GetAliveHumanCount()
        {
            ActiveHumanUnits.RemoveAll(u => u == null);
            return ActiveHumanUnits.Count;
        }
    }
}