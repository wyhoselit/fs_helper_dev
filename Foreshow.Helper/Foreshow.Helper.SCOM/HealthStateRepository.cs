using Foreshow.Helper.Model;

namespace Foreshow.Helper.SCOM
{
    public class HealthStateRepository : RepositoryBase<FSSCOMDB>, IHealthStateRepository
    {
        public OperationStatus GetHealthState()
        {
            var opStatus = new OperationStatus { Status = true };
            using (DataContext)
            {
            }
            return opStatus;
        }

        public OperationStatus UpdateHealthState()
        {
            var opStatus = new OperationStatus { Status = true };

            return opStatus;
        }
    }
}