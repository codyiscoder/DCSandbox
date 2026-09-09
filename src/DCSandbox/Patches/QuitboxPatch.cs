using GorillaLocomotion;
using GorillaTagScripts;
using HarmonyLib;
using System.Threading.Tasks;
using UnityEngine;

namespace DCSandbox.Patches;

// added this because testers kept blowing themselves out the fucking map ✌

// here the lil dilemma here, see i made a pr for "Teleport Not Quit" in monke mod,
// which is literally just this, but i recoded it (also made a pr for them) and GPT
// said i can use this code in my mod, please reach out to me if im mistaken.
// all love

// fyi, probably shouldnt be a monobehaviour but i dont care enough to change it rn, straight copied and pasted (minor changes tho) 🥰
internal class GorillaQuitBoxPatch : MonoBehaviour
{
    static Vector3 spawnPos;
    static Quaternion spawnRot;
    static bool spawnSet;

    void Awake() => 
        GorillaTagger.OnPlayerSpawned(() =>
        {
            spawnPos = GTPlayer.Instance.transform.position;
            spawnRot = GTPlayer.Instance.transform.rotation;
            spawnSet = true;
        });

    public static async Task OnQuitBox()
    {
        if (NetworkSystem.Instance.InRoom)
        {
            if (FriendshipGroupDetection.Instance.IsInParty)
                FriendshipGroupDetection.Instance.LeaveParty();

            if (NetworkSystem.Instance.InRoom)
                await NetworkSystem.Instance.ReturnToSinglePlayer();
        }

        GTPlayer.Instance.TeleportTo(spawnPos, spawnRot, false, false);
    }

    class THEGorillaQuitBoxPatch
    {
        [HarmonyPatch(typeof(GorillaQuitBox), nameof(GorillaQuitBox.OnBoxTriggered))]
        [HarmonyPrefix]
        static bool Prefix()
        {
            if (!spawnSet)
                return true;

            _ = OnQuitBox();
            return false;
        }
    }
}