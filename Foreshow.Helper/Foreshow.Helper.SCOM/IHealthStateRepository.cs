using Foreshow.Helper.Model;

namespace Foreshow.Helper.SCOM
{
    public interface IHealthStateRepository
    {
        OperationStatus GetHealthState();

        OperationStatus UpdateHealthState();
    }
}