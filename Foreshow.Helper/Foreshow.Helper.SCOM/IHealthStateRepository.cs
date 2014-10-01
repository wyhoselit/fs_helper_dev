using Foreshow.Helper.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Foreshow.Helper.SCOM
{
    public interface IHealthStateRepository
    {
        OperationStatus GetHealthState();
        OperationStatus UpdateHealthState();
    }
}
