using Foreshow.Helper.Model;

namespace FSHelper.Scom.Repository
{
    public partial class ScomRepository
    {
        public OperationStatus RepoOperationStatus { get; } = new OperationStatus {Status = true};
    }
}