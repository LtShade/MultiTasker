
using System;
using System.Collections.Generic;
using System.Linq;
using BattleTech.UI;
using MultiTasker.Helper;

namespace MultiTasker.Helper
{
    
    public class TaskTimelineHelper
    {
        
        public static Dictionary<int, float> BuildEfficiencies(SimGameState ___Sim)
        {
           	//Get Efficiencies 
			//I **think** setting this once will be faster than pulling efficiencies as needed
			Dictionary<int,float> efficiencies = new Dictionary<int, float>();
			for (int i = 0; i < Mod.Config.MaxWorkersCount; i++)
			{
				Mod.Log.Debug.Log($"Checking {ModConsts.STAT_WORKER_EFF}{i}");
				if(___Sim.CompanyStats.ContainsStatistic($"{ModConsts.STAT_WORKER_EFF}{i}"))
				{
					Mod.Log.Debug.Log($"{ModConsts.STAT_WORKER_EFF}{i} Exists");
                    Mod.Log.Debug.Log($"\tPurchased: {___Sim.CompanyStats.GetValue<int>($"{ModConsts.STAT_WORKER_PURCH}{i}")}");
                    Mod.Log.Debug.Log($"\tActive: {___Sim.CompanyStats.GetValue<int>($"{ModConsts.STAT_WORKER_ACTIVE}{i}")}");
					Mod.Log.Debug.Log($"\tEff: {___Sim.CompanyStats.GetValue<float>($"{ModConsts.STAT_WORKER_EFF}{i}")}");
				}
                //If worker is active, add efficiency
				if(___Sim.CompanyStats.GetValue<int>($"{ModConsts.STAT_WORKER_ACTIVE}{i}")>0)
				{
					Mod.Log.Debug.Log($"\tADDING EFF FOR: {ModConsts.STAT_WORKER_ACTIVE}{i}");
					efficiencies.Add(i,___Sim.CompanyStats.GetValue<float>($"{ModConsts.STAT_WORKER_EFF}{i}"));
				}
			}
			Mod.Log.Debug.Log("==Efficiencies==");
            foreach (var item in efficiencies)
            {
                Mod.Log.Debug.Log($"\tWorker: {item.Key} | Eff: {item.Value}");
            }

            return efficiencies;
        }

        public static List<SimWorkOrder> BuildSimQueue(TaskTimelineWidget __instance, SimGameState ___Sim)
        {
			List<SimWorkOrder> simQueue = new List<SimWorkOrder>();
            TaskManagementElement tme = null;
            //Build sim queue
			foreach (WorkOrderEntry workOrder in ___Sim.MechLabQueue)
			{
				if(__instance.ActiveItems.TryGetValue(workOrder, out tme) && ___Sim.WorkOrderIsMechTech(workOrder.Type) && workOrder.GetRemainingCost() != 0)
				{
					SimWorkOrder simWorkOrder = new SimWorkOrder
					{
						//For some reason, GUIDs don't ALWAYS exist so we're going with the hash which is better, I guess but WHY HAVE THE GUID THEN?
						hash = $"{workOrder.GetHashCode()}",
						elapsedDays =  0,
						remainingCost = workOrder.GetRemainingCost(),
						mechOrder = workOrder.Description,
						origIndex = ___Sim.MechLabQueue.IndexOf(workOrder)
					};
					simQueue.Add(simWorkOrder);
				}
			}

            return simQueue;
        }

        public static List<SimWorkOrder> RunWorkQueueSim(TaskTimelineWidget __instance, SimGameState ___Sim, List<SimWorkOrder> simQueue, Dictionary<int, float> efficiencies, List<ParallelWorker> workerQueue)
        {
            /* 
                This simulates how a queue of Mech work orders (WO) are completed by n number of parallel workers in ascending priority order.
                Each worker works a WO at a pace set by MechTechSkill multiplied by a float that represents general efficiency for that specific worker.
                e.g. Worker0 = 1, Worker1 = 0.75, Worker2 = 0.5 and each worker could be disabled via a company stat at-will
                When one WO is complete, "in-progress" work orders are shuffled "up" to the next higher active and available worker, if possible, 
                to allow the last active worker to take the next fresh WO.
                All of this to allow the timeline widget to accurately reflect how the queue gets worked.
                "Eh, you're a better man than me" - IceRaptor c. 2026-12-08
            */

			Mod.Log.Debug.Log("== Simulation Begins ==");

            List<SimWorkOrder> simOutput = new List<SimWorkOrder>();
			//Simulation Loop.
			bool hasWork = simQueue.Count > 0;
			int parallelWorkers = workerQueue.Count;
			int simElapsedDays = 0;
			int nextIndex = parallelWorkers;
			int totalTasks = simQueue.Count;
			int mechTech = ___Sim.MechTechSkill;
			while (hasWork)
			{	

				//Find the lowest effective cost so we don't have to iterate day-to-day, we can jump ahead.
				int lowestEffCost = workerQueue.Min((ParallelWorker pW) => (int)Math.Ceiling(pW.remainingCost / efficiencies[workerQueue.IndexOf(pW)]));
				int lowestDays = (int)Math.Ceiling((double)lowestEffCost / mechTech);
				
				//Remove cost from active tasks
				//timeElapsed check to remove double elapsed accounting during loop
				bool timeElapsed = false;
				foreach (var task in workerQueue)
				{
					
					double workerEfficiency = efficiencies[workerQueue.IndexOf(task)];
					//Remember that paid cost is always some multiple of MechTech skill, thus lowestEffCost is not reliable as
					//There are some remaining costs that are larger than lowestEffCost but still expired in the same number of days
					int effectiveSpend = (int)Math.Ceiling(lowestDays*workerEfficiency*mechTech);
					Mod.Log.Debug.Log($"\tWQ Loop: {task.mechOrder} | remain: {task.remainingCost} | low: {lowestEffCost} | mechtech {mechTech} | lowDays: {lowestDays} | eff: {workerEfficiency} | Hash: {task.activeHash}");
					if(task.remainingCost <= effectiveSpend)
					{
						simElapsedDays = timeElapsed ? simElapsedDays : simElapsedDays + lowestDays;
						timeElapsed = true;
						SimWorkOrder finishedTask = simQueue.Find((SimWorkOrder sWO)=> sWO.hash == task.activeHash);
						finishedTask.elapsedDays = simElapsedDays;
						finishedTask.origIndex = task.origIndex;
						Mod.Log.Debug.Log($"\tPrep for Add:  {finishedTask.mechOrder} | Elapsed: {finishedTask.elapsedDays} | oIndex: {finishedTask.origIndex} | Hash: {finishedTask.hash}");
					}
					task.remainingCost = task.remainingCost - effectiveSpend;
				}
				
				Mod.Log.Debug.Log("\tAdd to Output List");
				//If any are complete add them to the output list with updated days
				foreach (var task in workerQueue.Where((ParallelWorker t) => t.remainingCost<=0))
				{
					SimWorkOrder finishedTask = simQueue.Find((SimWorkOrder sWO)=> sWO.hash == task.activeHash);
					simOutput.Add(finishedTask);
					Mod.Log.Debug.Log($"Finished: oIndex: {finishedTask.origIndex} | {finishedTask.mechOrder} | Rem. Cost: {finishedTask.remainingCost} | Hash: {finishedTask.hash} | Days: {finishedTask.elapsedDays}");
				}
				
				//Nuke the finished tasks
				Mod.Log.Debug.Log("\tFlush Finished Tasks");

                foreach (var item in workerQueue.Where(i=>i.remainingCost<=0))
                {
                    Mod.Log.Debug.Log($"\tPopping Mech: {item.mechOrder} | {simElapsedDays} | oIndex {item.origIndex}");
                }

				workerQueue.RemoveAll((ParallelWorker pW)=>pW.remainingCost<=0);


				//Refill worker queue
				Mod.Log.Debug.Log("\tRefill Worker Queue");
				for (int i = 0; i < parallelWorkers-workerQueue.Count; i++)
				{
					if(nextIndex <= totalTasks && nextIndex < simQueue.Count)
					{
						Mod.Log.Debug.Log($"\tRefill Index: {simQueue[nextIndex].origIndex}");
						ParallelWorker newTask = ParallelWorkerHelper.CreateParallelWorker(simQueue[nextIndex].hash, simQueue[nextIndex].remainingCost,simQueue[nextIndex].origIndex, simQueue[nextIndex].mechOrder );
						nextIndex++;
						workerQueue.Add(newTask);
					}
				}

				//Out of work, we're done here.
				Mod.Log.Debug.Log($"\t== Elapsed: {simElapsedDays}");
				Mod.Log.Debug.Log("\tOut of Work Check");
				if(workerQueue.Count == 0)
				{
					hasWork = false;
				}
			}
			
            Mod.Log.Debug.Log("== Checking Unsorted Simulation Output ==");
            foreach (var item in simOutput)
            {
                Mod.Log.Debug.Log($"\t {item.origIndex} | {item.elapsedDays} | {item.mechOrder} | {item.hash}");
            }

			//Correct any order issues caused by items finishing out of the initial sequence
			List<SimWorkOrder> sortedSimOutput = simOutput.OrderBy((SimWorkOrder sWO)=> sWO.origIndex).ToList();

            Mod.Log.Debug.Log("== Checking Sorted Simulation Output ==");
            foreach (var item in sortedSimOutput)
            {
                Mod.Log.Debug.Log($"\t {item.origIndex} | {item.elapsedDays} | {item.mechOrder} | {item.hash}");
            }

			Mod.Log.Debug.Log($"== Sim MLQ Count: {___Sim.MechLabQueue.Count} ==");

            return sortedSimOutput;
        }

    }

}