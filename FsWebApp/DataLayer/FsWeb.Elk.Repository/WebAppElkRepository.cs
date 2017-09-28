using System;
using FsWeb.Models;

namespace FsWeb.Elk.Repository
{
    public partial class WebAppElkRepository
    {
        public static readonly Version Version = typeof (WebAppElkRepository).Assembly.GetName().Version;
        public WebAppRepositoryConfig Configuration => _configuration;
    }
}