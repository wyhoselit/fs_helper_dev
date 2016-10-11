using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Model;

namespace Foreshow.Helper
{
    public static class OperationStatusExtensions
    {
        public static OperationStatus Add(this OperationStatus optState, string message)
        {
            optState.Message = optState.Message.Add(message);
            return optState;
        }

        public static OperationStatus Add(this OperationStatus optState, string message, string expMessage)
        {
            optState.Message = optState.Message.Add(message);
            optState.ExceptionMessage = optState.ExceptionMessage.Add(expMessage);
            return optState;
        }

        public static OperationStatus Add(this OperationStatus optState, string message, Exception exp)
        {
            if (exp.IsNull()) return optState;

            optState.Status = false;
            optState.Message = optState.Message.Add(message);
            optState.ExceptionMessage = optState.ExceptionMessage.Add(exp.Message);
            optState.ExceptionInnerMessage = optState.ExceptionInnerMessage.Add(exp.InnerException);
            return optState;
        }

        public static OperationStatus Add(this OperationStatus optState, OperationStatus addOperation)
        {
            optState.Status = addOperation.Status;
            optState.Message = optState.Message.Add(addOperation.Message);
            optState.ExceptionMessage = optState.ExceptionMessage.Add(addOperation.Message);
            optState.ExceptionInnerMessage = optState.ExceptionInnerMessage.Add(addOperation.ExceptionInnerMessage);
            return optState;
        }

    }
}
