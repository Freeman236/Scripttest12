using System;
using System.Collections.Generic;
using UnityEngine;

namespace SamsaraShift.Gameplay.Squad
{
    public enum ServerRosterMode { SoloCampaign1, PrivateLan32, DedicatedServer150 }

    [Serializable]
    public class RoleSpawnEntry
    {
        public string roleTitle;
        public string branchName;
        public int slotCount;
        public bool isEliteCommandRole;
    }

    public class SpawnTableConfig : MonoBehaviour
    {
        public static SpawnTableConfig Instance { get; private set; }

        [Header("Mode du Serveur & Roster Actif")]
        public ServerRosterMode serverMode = ServerRosterMode.DedicatedServer150;
        public List<RoleSpawnEntry> activeRoleEntries = new List<RoleSpawnEntry>();

        private void Awake()
        {
            Instance = this;
            if (activeRoleEntries.Count == 0)
                ApplyPresetForMode(serverMode);
        }

        public void ApplyPresetForMode(ServerRosterMode mode)
        {
            serverMode = mode;
            activeRoleEntries.Clear();

            if (mode == ServerRosterMode.SoloCampaign1)
            {
                AddEntry("Chef d'Escouade / Pilote (Joueur)", "Commandement", 1, true);
                return;
            }

            if (mode == ServerRosterMode.PrivateLan32)
            {
                AddEntry("Général Commandant", "Commandement", 1, true);
                AddEntry("Commando SEAL (4)", "Forces Spéciales", 4, true);
                AddEntry("Avant-Poste (Colonel + 2 Snipers + 2 Sapeurs)", "Avant-Postes", 5, true);
                AddEntry("Corbillard (Conducteur + Gunner)", "Logistique", 2, false);
                AddEntry("Chasseur Aérien", "Aviation", 1, true);
                AddEntry("Transport Léger (Pilote + Gunner)", "Aviation", 2, true);
                AddEntry("Char Lourd (Pilote + 2 Gunners)", "Blindés", 3, true);
                AddEntry("Mécha de Combat", "Blindés", 2, true);
                AddEntry("Escouades Infanterie (2 x 6)", "Infanterie", 12, false);
                return;
            }

            // Serveur Dédié Complet : 148 postes actifs + 2 tampon = 150 joueurs
            AddEntry("Amiral (Croiseur Orbital)", "Haut Commandement", 1, true);
            AddEntry("Général (QG & VCA)", "Haut Commandement", 1, true);
            AddEntry("Gardes Rapprochés du Général (VCA)", "Haut Commandement", 4, true);
            AddEntry("Commandos SEALs (2 x 4)", "Forces Spéciales", 8, true);
            AddEntry("Avant-Postes (2 x 5 : Colonel, 2 Snipers, 2 Sapeurs)", "Avant-Postes", 10, true);
            AddEntry("Corbillards (2 x 2 : Conducteur + Gunner)", "Logistique", 4, false);
            AddEntry("Chasseurs Aériens (2)", "Aviation", 2, true);
            AddEntry("Bombardier Lourd (1 Pilote + 3 Gunners)", "Aviation", 4, true);
            AddEntry("Transports Aériens Légers (4 x 2)", "Aviation", 8, true);
            AddEntry("Transports Aériens Lourds (2 x 3)", "Aviation", 6, true);
            AddEntry("Chars Lourds (2 x 3)", "Blindés", 6, true);
            AddEntry("Méchas de Combat (4)", "Blindés", 4, true);
            AddEntry("Blindés VBM (2 x 3)", "Blindés", 6, true);
            AddEntry("Infanterie Standard (14 escouades x 6)", "Infanterie", 84, false);
        }

        private void AddEntry(string title, string branch, int count, bool elite)
        {
            activeRoleEntries.Add(new RoleSpawnEntry
            {
                roleTitle = title,
                branchName = branch,
                slotCount = count,
                isEliteCommandRole = elite
            });
        }
    }
}