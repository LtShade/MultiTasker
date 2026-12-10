
using System;
using System.Collections.Generic;
using MultiTasker.Helper;
using BattleTech.Save;
using TB.ComponentModel;
using System.Linq;
using BattleTech.Data;
using HBS;
using System.Net.Mime;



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
               //
                for (int i = 0; i < Math.Min(Mod.Config.MaxWorkersCount,__instance.MechLabQueue.Count()); i++)
                {
                    string worker_eff = $"{ModConsts.STAT_WORKER_EFF}{i}";
                    string worker_active = $"{ModConsts.STAT_WORKER_ACTIVE}{i}";
                    Mod.Log.Debug.Log($"Review Worker:{worker_eff}");

                    //If worker is supposed to be working
                    if (__instance.CompanyStats.GetValue<int>(worker_active)>0)
                    {
                        float eff = __instance.CompanyStats.GetValue<float>(worker_eff);
                        //TODO: Remove vanilla 
                        //Removing the natural 100% efficiency for worker 0; if set to >1 for whatever reason, apply the remainder to the cost
                        //and let the vanilla method catch the full mechtechskill amount
                        if(i==0)
                        {
                            eff = eff-1;
                            if (eff < 0)
                            {
                                int cost = __instance.MechLabQueue[i].GetCost();
                                __instance.MechLabQueue[i].SetCost(cost + ((int)Math.Ceiling((float)eff * __instance.MechTechSkill * -1)));
                            } 
                            else
                            {
                                __instance.MechLabQueue[i].PayCost((int)Math.Ceiling((float)eff * __instance.MechTechSkill));
                            }
                            
                        }
                        else
                        {
                            __instance.MechLabQueue[i].PayCost((int)Math.Ceiling((float)eff * __instance.MechTechSkill));
                        }
                        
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
            StatsInitHelper.CreateStats(__instance);
        }
    }

    [HarmonyPatch(typeof(SimGameState), "Rehydrate")]
    static class SimGameState_Rehydrate
    {
        static void Postfix(GameInstanceSave gameInstanceSave, SimGameState __instance)
        {
            Mod.Log.Trace?.Log("==== SimGameState_Rehydrate - Checking for Workers.");
            if (!__instance.CompanyStats.ContainsStatistic($"{ModConsts.STAT_WORKER_EFF}{Mod.Config.MaxWorkersCount-1}"))
            {
                Mod.Log.Debug?.Log($"No worker stats, generating, comrade.");
                StatsInitHelper.CreateStats(__instance);
            }
            else
            {
                Mod.Log.Debug?.Log($"Loaded with Worker Stats");
            }

            //Optional manual rehydrate to level-set if needed.
            if (Mod.Config.RehydrateOverride)
            {
                //Find available efficiency upgrades and update efficiency values
                Mod.Log.Debug?.Log($"==== SimGameState_Rehydrate - Override Begins.");
                foreach ( ParallelEfficiencyUpgrades upgrade in Mod.Config.WorkerEfficiencies)
                {
                    if(__instance.shipUpgrades.Any((ShipModuleUpgrade u) => u.Tags.Any((string t) => t.Contains(upgrade.UpgradeID))))
                    {
                        float eff = 0;
                        Mod.Log.Debug?.Log($"==== Setting {ModConsts.STAT_WORKER_EFF}{upgrade.WorkerID} to {Math.Max(eff, upgrade.NewEfficiency)}.");
                        __instance.companyStats.Set<float>($"{ModConsts.STAT_WORKER_EFF}{upgrade.WorkerID}", Math.Max(eff, upgrade.NewEfficiency));
                        Mod.Log.Debug?.Log($"");
                    } 
                }
                Mod.Log.Debug?.Log($"==== SimGameState_Rehydrate - Override Ends.");
            }
        }
    }

    //TODO: Figure out why the hell the game hates MT_WORKER_EFF stats.
    // This shim is 50% debug write outs and 50% catching MT stat updates and manually enforcing them since
    // I can't find why they wont set/update natively.
    [HarmonyPatch(typeof(SimGameState), "SetSimGameStat", MethodType.Normal)]

        static class SimGameState_SetSimGameStat
        {
            static void Prefix(SimGameStat stat, StatCollection statCol)
            {
                
                Mod.Log.Debug?.Log($"==== SetSimGameState Entered ====");
                SimGameState simulation = SceneSingletonBehavior<UnityGameInstance>.Instance.Game.Simulation;
                string name = stat.name;
                bool statSet = stat.set;
                string statVal = stat.value;

                Mod.Log.Debug?.Log($"==== SetSimGameState Values ====");
                Mod.Log.Debug?.Log($"\tName: {name} | statVal: {statVal} | statSet: {statSet}");
                string mTName = name.Remove(name.Length-1);
                Mod.Log.Debug?.Log($"\t{mTName}");
                if(mTName == ModConsts.STAT_WORKER_EFF)
                {
                    Mod.Log.Debug?.Log($"\tMatch. This is a MT Stat");
                    float num2 = stat.ToSingle();
                    if (statCol.ContainsStatistic(name))
                    {
                        if (stat.set)
                        {
                            Mod.Log.Debug?.Log($"\t\tFloat Stat Exist, Set");
                            statCol.ModifyStat("SimGame.Event", 0, name, StatCollection.StatOperation.Set, num2);
                        }
                        else
                        {
                            Mod.Log.Debug?.Log($"\t\tFloat Stat Exist, Add");
                            statCol.ModifyStat("SimGame.Event", 0, name, StatCollection.StatOperation.Float_Add, num2);
                        }
                    }
                    else
                    {
                        Mod.Log.Debug?.Log($"\t\tFloat Stat Missing, Add");
                        statCol.AddStatistic(name, num2);
                    }
                }
                Mod.Log.Debug?.Log($"==== Exit SetSimGameState Values ====");
                }
        }




}



