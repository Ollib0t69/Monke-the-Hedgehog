using BepInEx;
using GorillaLocomotion;
using System;
using UnityEngine;
using Utilla;
using Utilla.Attributes;

namespace Monke.the.Hedgehog
{
    [BepInPlugin("Ollib0t.Monke.the.Hedgehog", "Monke the Hedgehog", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private float speedMult = 1;
        private bool menuOpen, inModded = false;

        void OnGUI()
        {
            if (!menuOpen || !inModded)  return; 

            GUI.Box(new Rect(5, 5, 150, 65), "Monke the Hedgehog");
            speedMult = GUI.HorizontalSlider(new Rect(10, 30, 140, 15), speedMult, 1f, 100f);
            if (GUI.Button(new Rect(10, 45, 140, 20), "Reset")) speedMult = 1f;
        }

        // i did not steal this from the utilla github page
        [ModdedGamemodeJoin]
        private void RoomJoined(string gamemode) { inModded = false; }

        [ModdedGamemodeLeave]
        private void RoomLeft(string gamemode) { inModded = false; }

        void Update()
        {
            if (!inModded) return;

            GTPlayer.Instance.maxJumpSpeed = GTPlayer.Instance.maxJumpSpeed * speedMult;
            GTPlayer.Instance.jumpMultiplier = GTPlayer.Instance.jumpMultiplier * speedMult;

            if (Input.GetKeyDown(KeyCode.F5)) menuOpen = !menuOpen;
        }
    }
}
