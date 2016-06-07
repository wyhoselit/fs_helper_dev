using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Newtonsoft.Json;

namespace FsHelper.SiteScope.Model
{
    public class SiteScopeConfiguration
    {
        private string _apiUrl;
        private string _username;
        private string _password;
        private double _ageInMinute = 1.5;

        public SiteScopeConfiguration()
        {
        }

        public SiteScopeConfiguration(string apiUrl, string username, string password)
        {
            _apiUrl = apiUrl;
            _username = username;
            _password = password;
        }
        public string ApiUrl
        {
            get
            {
                return _apiUrl;
            }
            set
            {
                SetPropertyField("ApiUrl", ref _apiUrl, value);
            }
        }

        public string Username
        {
            get { return _username; }
            set { SetPropertyField("Username", ref _username, value); }
        }

        public string Password
        {
            get { return _password; }
            set { SetPropertyField("Password", ref _password, value); }
        }

        public double AgeInMinute
        {
            get { return _ageInMinute; }
            set { SetPropertyField("AgeInMinute", ref _ageInMinute, value); }
        }
        [JsonIgnore]
        public virtual bool IsComplete
        {
            get
            {
                return !_apiUrl.IsEmpty()
                    && !_username.IsEmpty()
                    && !_password.IsEmpty();
            }
        }
        #region PropertyChanged

        /// <summary>
        ///     The on property changed.
        /// </summary>
        /// <param name="e">
        ///     The e.
        /// </param>
        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        /// <summary>
        ///     The set property field.
        /// </summary>
        /// <param name="propertyName">
        ///     The property name.
        /// </param>
        /// <param name="field">
        ///     The field.
        /// </param>
        /// <param name="newValue">
        ///     The new value.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        protected void SetPropertyField<T>(string propertyName, ref T field, T newValue)
        {
            if (!EqualityComparer<T>.Default.Equals(field, newValue))
            {
                field = newValue;
                OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
            }
        }

        /// <summary>
        ///     The property changed.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

    }
}
