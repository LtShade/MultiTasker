
using System;
using System.Collections.Generic;
using MultiTasker.Helper;
using BattleTech.Save;
using TB.ComponentModel;
using System.Linq;



namespace MultiTasker.Patches
{
    [HarmonyPatch(typeof(SimGameState), "UpdateMechLabWorkQueue", MethodType.Normal)]

    static class SimGameState_UpdateMechLabWorkQueue
    {
        static void Prefix(SimGameState __instance, bool passDay)
        {
            Mod.Log.Debug.Log($"Pass Day Check");
            if(!passDay){return;};
            Mod.Log.Debug.Log($"Passing Day Working Loop | Queue Count:{__instance.MechLabQueue.Count()}");
            if (__instance.MechLabQueue.Count() > 0)
            {
                for (int i = 0; i < Math.Min(Mod.Config.MaxWorkersCount,__instance.MechLabQueue.Count()); i++)
                {
                    string worker = $"{ModConsts.STAT_WORKER}{i}";
                    Mod.Log.Debug.Log($"Review Worker:{worker}");
                    //If worker is supposed to be working
                    if (__instance.CompanyStats.GetValue<float>(worker) >= 0)
                    {
                        float eff = __instance.CompanyStats.GetValue<float>(worker);
                        //Removing the natural 100% efficiency for worker 0
                        if(i==0)
                        {
                            eff = eff-1 < 0 ? 0 : eff-1;
                        }

                        __instance.MechLabQueue[i].PayCost((int)Math.Ceiling((float)eff * __instance.MechTechSkill));
                        Mod.Log.Debug.Log($"Queue {i} | Paid {(int)Math.Ceiling((float)eff * __instance.MechTechSkill)}");
                    }
                    else
                    {
                        Mod.Log.Debug.Log($"NO WORKER STAT FOR {i} DETECTED");
                    }
                }
            }
            
        }
    }

    [HarmonyPatch(typeof(SimGameState), "InitCompanyStats")]
    static class SimGameState_InitCompanyStats
    {
        static void Postfix(SimGameState __instance)
        {
            Mod.Log.Trace?.Log("==== SimGameState_Init - Adding Worker SimGameStats.");
            for (int i = 0; i < Mod.Config.MaxWorkersCount; i++)
            {
                __instance.companyStats.AddStatistic<float>($"{ModConsts.STAT_WORKER}{i}",i==0? Mod.Config.InitialWorker0 : -1);
            }

        }
    }

    [HarmonyPatch(typeof(SimGameState), "Rehydrate")]
    static class SimGameState_Rehydrate
    {
        static void Postfix(GameInstanceSave gameInstanceSave, SimGameState __instance)
        {

            Mod.Log.Trace?.Log("==== SimGameState_Rehydrate - Checking for Workers.");
            if (!__instance.CompanyStats.ContainsStatistic($"{ModConsts.STAT_WORKER}{Mod.Config.MaxWorkersCount}"))
            {
                Mod.Log.Debug?.Log($"No worker stats, generating, comrade.");
                for (int i = 0; i < Mod.Config.MaxWorkersCount; i++)
                {
                    __instance.companyStats.AddStatistic<float>($"{ModConsts.STAT_WORKER}{i}", i==0? Mod.Config.InitialWorker0 : -1);
                    __instance.companyStats.Set<float>($"{ModConsts.STAT_WORKER}{i}", -1);
                }

            }
            else
            {
                Mod.Log.Debug?.Log($"Loaded with Worker Stats");
            }


            //Optional manual rehydrate to level-set if needed.
            if (Mod.Config.RehydrateOverride)
            {
                //Find available efficiency upgrades and update efficiency values
                foreach ( ParallelEfficiencyUpgrades upgrade in Mod.Config.WorkerEfficiencies)
                {
                    if(__instance.shipUpgrades.Any((ShipModuleUpgrade u) => u.Tags.Any((string t) => t.Contains(upgrade.UpgradeID))))
                    {
                        float eff = 0;
                        __instance.companyStats.Set<float>($"{ModConsts.STAT_WORKER}{upgrade.WorkerID}", Math.Max(eff, upgrade.NewEfficiency));
                    } 
                }
            }

        }
    }


}



