
namespace MultiTasker.Helper
{
    public class SimWorkOrder
	{
		public string hash;
		public int elapsedDays;
		public int remainingCost;
        public int origIndex;
        public string mechOrder;
	}

	public class ParallelWorker
	{
		public string activeHash;
		public int remainingCost;
        public int origIndex;
        public string mechOrder;
	};
    
    public class ParallelWorkerHelper
    {
        public static ParallelWorker CreateParallelWorker(string UID, int RemainingCost, int Index,string MechOrder)
        {
            ParallelWorker parallelWorker = new ParallelWorker
            {
                activeHash = UID,
                remainingCost = RemainingCost,
                origIndex = Index,
                mechOrder = MechOrder
            };
            
            return parallelWorker;
        
        }
    }
}