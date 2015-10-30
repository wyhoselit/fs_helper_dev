// --------------------------------------------------------------------------------------------------------------------
// <copyright file="HealthStateList.cs" company="">
//   
// </copyright>
// <summary>
//   The health state list.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Model.SCOM
{
    #region

    using System.Collections.Generic;
    using System.Linq;

    #endregion

    /// <summary>
    ///     The health state list.
    /// </summary>
    public class HealthStateList
    {
        /// <summary>
        ///     The _health state views.
        /// </summary>
        private List<HealthStateView> _healthStateViews;

        /// <summary>
        ///     The _name.
        /// </summary>
        private string _name;

        /// <summary>
        /// Initializes a new instance of the <see cref="HealthStateList"/> class.
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        /// <param name="healthStateViews">
        /// The health state views.
        /// </param>
        public HealthStateList(string name, List<HealthStateView> healthStateViews)
        {
            _name = name;
            _healthStateViews = healthStateViews;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="HealthStateList"/> class.
        /// </summary>
        /// <param name="name">
        /// The name.
        /// </param>
        public HealthStateList(string name)
        {
            _name = name;
            _healthStateViews = new List<HealthStateView>();
        }

        /// <summary>
        ///     Gets or sets the name.
        /// </summary>
        public string Name
        {
            get
            {
                return _name;
            }

            set
            {
                _name = value;
            }
        }

        /// <summary>
        ///     Gets the total.
        /// </summary>
        public int Total
        {
            get
            {
                return _healthStateViews.Count;
            }
        }

        /// <summary>
        ///     Gets or sets the health state views.
        /// </summary>
        public List<HealthStateView> HealthStateViews
        {
            get
            {
                return _healthStateViews;
            }

            set
            {
                _healthStateViews = value;
            }
        }

        /// <summary>
        ///     Gets the health state groups.
        /// </summary>
        public List<HealthStateGroup> HealthStateGroups
        {
            get
            {
                var healthStateGroups = new List<HealthStateGroup>();

                healthStateGroups =
                    _healthStateViews.GroupBy(g => g.SCOMHealthState)
                        .Select(
                            g => new HealthStateGroup { SCOMHealthState = g.First().SCOMHealthState, Count = g.Count() })
                        .OrderByDescending(o => o.SCOMHealthState)
                        .ToList();

                return healthStateGroups;
            }
        }

        /// <summary>
        /// The health state views top.
        /// </summary>
        /// <param name="healthState">
        /// The health state.
        /// </param>
        /// <param name="top">
        /// The top.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public List<HealthStateView> HealthStateViewsTop(SCOMHealthState healthState, int top = 0)
        {
            var healthStateList =
                _healthStateViews.Where(s => s.SCOMHealthState == healthState)
                    .OrderByDescending(o => o.StateLastModified)
                    .ToList();
            if (top == 0)
            {
                return healthStateList;
            }
            else
            {
                return healthStateList.Take(top).ToList();
            }
        }

        /// <summary>
        /// The health state count.
        /// </summary>
        /// <param name="healthState">
        /// The health state.
        /// </param>
        /// <returns>
        /// The <see cref="int"/>.
        /// </returns>
        public int HealthStateCount(SCOMHealthState healthState)
        {
            var count = 0;
            count = HealthStateViews.Select(s => s.SCOMHealthState == healthState).Count();

            return count;
        }
    }
}