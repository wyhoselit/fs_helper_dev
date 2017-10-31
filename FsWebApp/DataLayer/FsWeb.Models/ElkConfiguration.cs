using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Foreshow.Helper;

namespace FsWeb.Models
{
    public class ElkConfiguration
    {
        private bool _active;
        private string _password;
        private string _username;
        private string _serverUrl;

        public ElkConfiguration()
        {
            _serverUrl = "http://localhost:9200";
            _active = false;
        }
        [Key]
        public int Id { get; set; }

        public string ServerUrl
        {
            get { return _serverUrl; }
            set { SetPropertyField("ServerUrl", ref _serverUrl, value); }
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

        public bool Active
        {
            get { return _active; }
            set { SetPropertyField("Active", ref _active, value); }
        }

        [NotMapped]
        public virtual bool IsComplete
        {
            get
            {
                if (ServerUrl.IsEmpty()) return false;
                if (!Username.IsEmpty() && Password.IsEmpty()) return false;
                return true;
            }
        }

        #region PropertyChanged

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            var handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        protected void SetPropertyField<T>(string propertyName, ref T field, T newValue)
        {
            if (!EqualityComparer<T>.Default.Equals(field, newValue))
            {
                field = newValue;
                OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion
    }
}