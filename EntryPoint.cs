using System;
using Emby.Bingers.Sync;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.Plugins;
using MediaBrowser.Controller.Session;
using MediaBrowser.Model.Logging;

namespace Emby.Bingers
{
    /// <summary>Started by Emby at server start-up; owns the sync service.</summary>
    public sealed class EntryPoint : IServerEntryPoint
    {
        private readonly SyncService service;
        private readonly ISessionManager sessionManager;

        public EntryPoint(ILibraryManager libraryManager, IUserManager userManager, IUserDataManager userDataManager, ISessionManager sessionManager, IApplicationPaths paths, ILogManager logManager)
        {
            this.sessionManager = sessionManager;
            this.service = new SyncService(libraryManager, userManager, userDataManager, paths, logManager.GetLogger(Plugin.PluginName));
        }

        public void Run()
        {
            this.service.Start();

            // Pull from Bingers when Emby is being used instead of on a short timer (see SyncService.OnEmbyActivity).
            this.sessionManager.SessionStarted += this.OnActivity;
            this.sessionManager.PlaybackStart += this.OnActivity;
        }

        public void Dispose()
        {
            this.sessionManager.SessionStarted -= this.OnActivity;
            this.sessionManager.PlaybackStart -= this.OnActivity;
            this.service.Dispose();
        }

        private void OnActivity(object sender, EventArgs e) => this.service.OnEmbyActivity();
    }
}
