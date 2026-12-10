
using System.Linq;

namespace MultiTasker.Helper
{

    
    public class StatsInitHelper
    {
        public static void CreateStats(SimGameState __instance)
        {
            Mod.Log.Trace?.Log("==== Adding Worker SimGameStats.");
            //Add the first worker stats first as they always need to exist and default differently
            //I AM INCANDESCENT WITH ANGER THAT I CAN'T USE BOOL WITHOUT EXTRA NONSENSE
                __instance.companyStats.AddStatistic<int>($"{ModConsts.STAT_WORKER_PURCH}0", defaultValue: 1);
                __instance.companyStats.AddStatistic<int>($"{ModConsts.STAT_WORKER_ACTIVE}0", defaultValue: 1);
                __instance.companyStats.AddStatistic<float>($"{ModConsts.STAT_WORKER_EFF}0", defaultValue: Mod.Config.InitialWorker0);
            //Fill in remaining until MaxWorker count is reached
            for (int i = 1; i < Mod.Config.MaxWorkersCount; i++)
            {
                __instance.companyStats.AddStatistic<int>($"{ModConsts.STAT_WORKER_PURCH}{i}", defaultValue: 0);
                __instance.companyStats.AddStatistic<int>($"{ModConsts.STAT_WORKER_ACTIVE}{i}", defaultValue: 0);
                __instance.companyStats.AddStatistic<float>($"{ModConsts.STAT_WORKER_EFF}{i}", defaultValue: 0f);
            }
            
        }

    }
}