using System;
using System.Collections.Generic;
using System.Linq;
using FSStatusHelper.Model;
using Opc.Ua;
using Status.DataModel.ObjectModel.Assets;
using Status.DataModel.ObjectModel.Common;
using Status.DataModel.ObjectModel.Types;

namespace FSStatusHelper.Helper
{
    public static class StatusObjectBaseExtensions
    {
        public static List<NodeId> ToNodeId(this IEnumerable<StatusObject> statusObjects)
        {
            return statusObjects?
                .Select(s => s.ToNodeId()).ToList();
            
        }
        public static NodeId ToNodeId(this StatusObject statusObject)
        {
            return new NodeId(statusObject.NodeId);
        }
        public static List<NodeId> ToNodeLists(this StatusObject statusObject)
        {
            var nodelists = new List<NodeId>();
            nodelists.Add(statusObject.ToNodeId());
            return  nodelists;

        }
        public static List<StatusObject> GetViewComponent(this IEnumerable<ObjectBase> objectLists)
        {
            var statusObjects = new List<StatusObject>();
            try
            {
                if (objectLists == null) return statusObjects;
                var objLists = objectLists.ToList();
                statusObjects
                    .AddRange(objLists
                        .Where(w => w.GetType() == typeof(Asset))
                        .Select(s => s as Asset)
                        .ToStatusObjectList());

                var allViews = objLists
                    .Where(w => w.GetType() == typeof(View))
                    .Select(s => s as View);
                foreach (var view in allViews)
                    if (view?.Components != null
                        && view.Components.Any())
                        statusObjects.AddRange(
                            view
                                .Components
                                .GetViewComponent()
                        );
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return statusObjects;
        }
    }
}