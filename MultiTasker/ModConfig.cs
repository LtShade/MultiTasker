
using InControl;
using MultiTasker;
using System.Collections.Generic;


namespace MultiTasker
{

    //Define structure of JSON from settings
    //These are fallback definitions for rehydrate.
        public record ParallelEfficiencyUpgrades
        {
            public int WorkerID;
            public string UpgradeID;
            public float NewEfficiency;
        }

    public class ModConfig
    {

        public int MaxWorkersCount;
        public float InitialWorker0;
        // If true, many logs will be printed
        public bool Debug;
        // If true, all logs will be printed
        public bool Trace;

        public bool RehydrateOverride;


        public List<ParallelEfficiencyUpgrades> WorkerEfficiencies = new List<ParallelEfficiencyUpgrades>();


        public void LogConfig()
        {
            Mod.Log.Info?.Log("=== MOD CONFIG BEGIN ===");
            Mod.Log.Info?.Log($"  DEBUG:{this.Debug} Trace:{this.Trace}");
            Mod.Log.Debug?.Log("---Configurations---");
            Mod.Log.Debug.Log($"Max Workers Count: {this.MaxWorkersCount}");
            Mod.Log.Debug.Log($"Debug: {this.Debug}");
            Mod.Log.Debug.Log($"Trace: {this.Trace}");
            Mod.Log.Info?.Log("=== MOD CONFIG END ===");
        }

        public void Init()
        {
            Mod.Log.Debug?.Log(" == Initializing Configuration");
            Mod.Log.Debug?.Log(" == Configuration Initialized");
        }
    }
}
