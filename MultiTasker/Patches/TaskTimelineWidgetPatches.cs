using System;
using System.Collections.Generic;
using System.Linq;
using BattleTech.UI;
using MultiTasker.Helper;
using TB.ComponentModel;


namespace MultiTasker.Patches
{
	[HarmonyPatch(typeof(TaskTimelineWidget), "RefreshEntries", MethodType.Normal)]

	public static class TaskTimelineWidget_RefreshEntries
	{
		//To estimate how long each mech work order (WO) will take, need to simulate
		//How n number of parallel workers at different speeds accomplish the work.
		//During sim record the time it took per WO as they complete and feed sim data into timeline widget.
		public static void Postfix(TaskTimelineWidget __instance, SimGameState ___Sim)
		{
			Dictionary<int, float> efficiencies = TaskTimelineHelper.BuildEfficiencies(___Sim);
			List<SimWorkOrder> simQueue =TaskTimelineHelper.BuildSimQueue(__instance, ___Sim);
			List<SimWorkOrder> simOutput = new List<SimWorkOrder>();
			TaskManagementElement tme = null;
 			//Bail if nothing to simulate
			if(simQueue.Count ==0)
			{
				return;
			} 

            //Build parallel working queues
			Mod.Log.Debug.Log("== Building and Populating Initial Parallel Queues for Sim ==");
			List<ParallelWorker> workerQueue = new List<ParallelWorker>();
			int parallelQueueSize = simQueue.Count > efficiencies.Count ? efficiencies.Count : simQueue.Count;
			for (int i = 0; i < parallelQueueSize; i++)
			{
				ParallelWorker queue = ParallelWorkerHelper.CreateParallelWorker(simQueue[i].hash, simQueue[i].remainingCost, simQueue[i].origIndex, simQueue[i].mechOrder);
				workerQueue.Add(queue);
			}
			//Note how many workers are actually working in parallel
			int parallelWorkers = workerQueue.Count;

			//Run simulation to collect time estimates for each work order.
			List<SimWorkOrder> sortedSimOutput = TaskTimelineHelper.RunWorkQueueSim(__instance, ___Sim, simQueue, efficiencies, workerQueue);


			//Take simulation output and update Task TimelineWidget
			foreach (SimWorkOrder sWO in sortedSimOutput)
			{
				Mod.Log.Trace.Log($"\t Widget Update Loop {sWO.origIndex}");
				tme = null;

				WorkOrderEntry workOrder = ___Sim.MechLabQueue.Find((WorkOrderEntry wOE)=> $"{wOE.GetHashCode()}"==sWO.hash && wOE.Description == sWO.mechOrder);
				Mod.Log.Trace.Log($"\t\t ID {workOrder.ID} | {workOrder.Description} | Hash {workOrder.GetHashCode()}");
				//Update Task values
				if(__instance.ActiveItems.TryGetValue(workOrder, out tme) && ___Sim.WorkOrderIsMechTech(workOrder.Type))
				{
					int simIndex = sWO.origIndex;
					SimWorkOrder activeWO = sortedSimOutput[simIndex];
					int effIndex = simIndex < parallelWorkers ? simIndex : 0;
					float eff = efficiencies[effIndex];
					string efficiencyText = eff == 1 ? "" : $" at {eff*100}% Speed";
					tme.daysText.SetText("{0} Day{1}", activeWO.elapsedDays, (activeWO.elapsedDays == 1) ? "" : "s");
					//Active tasks
					if(efficiencies.Any(e => e.Key == simIndex))
					{
						tme.subTitleText.SetText($"Bay {effIndex + 1}{efficiencyText}"); 
					}
					//Inactive tasks
					else
					{
						tme.subTitleText.SetText($"Waiting for Open Bay"); 
					}
				}

			}

			Mod.Log.Debug.Log("=== Ending Work Time Estimates ===");	
		}
	}
}

	