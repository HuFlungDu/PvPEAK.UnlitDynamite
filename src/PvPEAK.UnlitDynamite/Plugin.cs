using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Logging;
using HarmonyLib;
using PEAKLib.Core;
using PEAKLib.Items.UnityEditor;
using PvPEAK.UnlitDynamite.Patches;
using pworld.Scripts.Extensions;
using SCPE;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using Zorro.Core;
using static BepInEx.BepInDependency;

namespace PvPEAK.UnlitDynamite;

// This BepInAutoPlugin attribute comes from the Hamunii.BepInEx.AutoPlugin
// NuGet package, and it will generate the BepInPlugin attribute for you!
// For more info, see https://github.com/Hamunii/BepInEx.AutoPlugin
[BepInDependency(SoftDependencyFix.Plugin.Id)]
[BepInDependency(PvPEAK.Plugin.Id, DependencyFlags.SoftDependency)]
[BepInDependency(PEAKLib.Items.ItemsPlugin.Id)]
[BepInDependency(PEAKLib.Core.CorePlugin.Id)]
[BepInAutoPlugin]
public partial class Plugin : BaseUnityPlugin
{
    internal new static ManualLogSource Logger;
    private readonly Harmony _harmony = new(Id);
    public static GameObject? prefab;
    public static PeakBundle? item_bundle;

    private void Awake()
    {
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {Id} is loaded!");
        //_harmony.PatchAll(typeof(DebugSpawnPatch));
        this.LoadBundleWithName("pvpeak-unlitdynamite.peakbundle", peakBundle =>
        {
            item_bundle = peakBundle;
            var content = peakBundle.LoadAsset<UnityItemContent>("UnlitDynamite");
            prefab = content.ItemPrefab;
            prefab.AddComponent<GameObjects.UnlitDynamite>();

            ParticleSystemRenderer[] renderers = prefab.GetComponentsInChildren<ParticleSystemRenderer>(true);
            foreach (var psRenderer in renderers)
            {
                if (psRenderer.sharedMaterial != null)
                {
                    string shader_name;
                    if (psRenderer.gameObject.name.ToLower().Contains("photosensitive"))
                    {
                        shader_name = "Particle_Transparent";
                    }
                    else if(psRenderer.gameObject.name.ToLower().Contains("sparks"))
                    {
                        shader_name = "GD/FireParticle";
                    }
                    else
                    {
                        continue;
                        shader_name = "SmokeParticle";
                    }
                    Shader newShader = Shader.Find(shader_name);
                    Material updatedMat = new Material(psRenderer.sharedMaterial);
                    updatedMat.shader = newShader;
                    psRenderer.material = updatedMat;
                }
            }
            Dynamite dynamite = SingletonAsset<ItemDatabase>.Instance.itemLookup[106].GetComponent<Dynamite>();
            prefab.GetComponent<Dynamite>().explosionPrefab = prefab.GetComponent<ItemCooking>().explosionPrefab = dynamite.explosionPrefab;
            prefab.GetComponent<Dynamite>().smokeVFXPrefab = dynamite.smokeVFXPrefab;

            peakBundle.Mod.RegisterContent();
        });

    }
}
