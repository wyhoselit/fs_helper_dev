using System;
using System.Collections.Generic;
using FSStatusHelper.Helper;
using FSStatusHelper.Model;

namespace FSStatusHelper
{
    public partial class StatusHelper
    {
        public List<StatusObject> GetAllViews()
        {
            var allStatusObjects = new List<StatusObject>();
            try
            {
                return StatusObjectModel.Views
                    ?.Components
                    ?.GetViewComponent();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return allStatusObjects;
        }
    }
}