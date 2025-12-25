using HarmonyLib;
using Photon.Pun;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Zorro.Core;

namespace PvPEAK.UnlitDynamite.Patches
{
    internal class DebugSpawnPatch
    {
        [HarmonyPatch(typeof(Campfire), "Awake")]
        [HarmonyPostfix]
        public static void Postfix(Campfire __instance)
        {
            if (PhotonNetwork.IsMasterClient && __instance.gameObject.transform.parent.gameObject.name.ToLower().Contains("wings"))
            {
                SpawnBeachItems(__instance);
            }
        }

        public static void SpawnBeachItems(Campfire campfire)
        {
            Item testItem = Plugin.prefab.GetComponent<Item>();
            Item dynamite = SingletonAsset<ItemDatabase>.Instance.itemLookup[106];
            //Debug
            //testItem = SingletonAsset<ItemDatabase>.Instance.itemLookup[30];

            // Starting fire
            BotSpawner botSpawner = GameObject.Find("BotSpawner").GetComponent<BotSpawner>();

            //16 Spawn a magic bugle for testing
            if (testItem != null)
            {
                foreach (Vector3 position in Utility.GetEvenlySpacedPointsAroundCampfire(4, 4f, 4f,
                         campfire.gameObject.transform.position, campfire.gameObject.transform.eulerAngles,
                         campfire.advanceToSegment))
                {
                    Vector3 finalPosition = position + new Vector3(0, 10f, 0f);
                    Quaternion rotation = Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);
                    Item bp = Utility.Add(dynamite, finalPosition, rotation);
                    Utility.Add(testItem, finalPosition, rotation);
                    //bp.transform.parent = __instance.gameObject.transform;
                    //botSpawner.SpawnBot(position);
                }
            }


        }

        public static List<Vector3> GetEvenlySpacedPointsAroundCampfire(int numPoints, float innerRadius, float outerRadius, Vector3 campfirePosition, Vector3 campfireAngles, Segment advanceToSegment)
        {
            List<Vector3> points = new List<Vector3>();
            Quaternion campfireRotation = Quaternion.Euler(campfireAngles);

            for (int i = 0; i < numPoints; i++)
            {
                float radius = outerRadius;
                if (i % 2 == 0)
                {
                    radius = innerRadius;
                }

                float angle = i * Mathf.PI * 2f / numPoints;
                float x = radius * Mathf.Cos(angle);
                float z = radius * Mathf.Sin(angle);

                Vector3 localPos = new Vector3(x, 0f, z);
                Vector3 rotatedOffset = campfireRotation * localPos;
                Vector3 worldPos = campfirePosition + rotatedOffset;
                worldPos.y += -0.05f;

                //Fixes edge cases where SetToGround places marshmallows below the floor
                Vector3 worldPosGrounded = SetToGround(worldPos);
                if (Vector3.Distance(worldPos, worldPosGrounded) <= 1f)
                {
                    worldPos = worldPosGrounded;
                }

                points.Add(worldPos);
            }

            return points;
        }

        private static Vector3 SetToGround(Vector3 vector)
        {
            return HelperFunctions.GetGroundPos(vector, HelperFunctions.LayerType.TerrainMap);
        }

        public static Item Add(Item item, Vector3 position, Quaternion rotation)
        {
            Plugin.Logger.LogInfo($"Spawn item: {item.name} at {position}");
            if (!PhotonNetwork.IsConnected)
                return null;

            return PhotonNetwork.InstantiateItemRoom(item.name, position, rotation).GetComponent<Item>();
        }
    }
}
