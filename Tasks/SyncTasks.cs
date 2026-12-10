using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Emby.Bingers.Sync;
using MediaBrowser.Model.Tasks;

namespace Emby.Bingers.Tasks
{
    /// <summary>
    /// At start-up and once a day: send anything still queued, apply what changed on Bingers, and
    /// on the first run import Emby's existing watched history. Emby activity (an app connecting,
    /// playback starting) also runs it, see <see cref="SyncService.OnEmbyActivity"/>.
    /// No short interval on purpose: a run writes to disk (state file, Emby's log), and anything
    /// that writes more often than the server's disk standby timeout keeps the disks from ever
    /// spinning down (seen on a Synology with a 20-minute timeout and the old 15-minute interval).
    /// </summary>
    public sealed class SyncWithBingersTask : IScheduledTask
    {
        public string Name => "Sync with Bingers";

        /// <summary>Default time for the daily run; changeable in Emby's Scheduled Tasks.</summary>
        internal static readonly TimeSpan DailySyncTime = TimeSpan.FromHours(4);

        public string Key => "BingersSync";

        public string Description => "Sends queued Emby watches to Bingers, marks Bingers watches as played in Emby, and imports Emby's watched history once.";

        public string Category => "Bingers";

        public Task Execute(CancellationToken cancellationToken, IProgress<double> progress)
        {
            var service = SyncService.Instance ?? throw new InvalidOperationException("The Bingers plugin has not started yet.");
            return service.RunScheduledSyncAsync(cancellationToken, progress);
        }

        public IEnumerable<TaskTriggerInfo> GetDefaultTriggers() => new[]
        {
            new TaskTriggerInfo { Type = TaskTriggerInfo.TriggerStartup },
            new TaskTriggerInfo { Type = TaskTriggerInfo.TriggerDaily, TimeOfDayTicks = DailySyncTime.Ticks },
        };
    }

    /// <summary>Manual recovery: forget the cursor and the backfill flag and sync everything again.</summary>
    public sealed class FullResyncTask : IScheduledTask
    {
        public string Name => "Full resync with Bingers";

        public string Key => "BingersFullResync";

        public string Description => "Re-reads your whole Bingers history and re-checks every played item in Emby. Safe to run; nothing is recorded twice.";

        public string Category => "Bingers";

        public Task Execute(CancellationToken cancellationToken, IProgress<double> progress)
        {
            var service = SyncService.Instance ?? throw new InvalidOperationException("The Bingers plugin has not started yet.");
            return service.FullResyncAsync(cancellationToken, progress);
        }

        public IEnumerable<TaskTriggerInfo> GetDefaultTriggers() => Array.Empty<TaskTriggerInfo>();
    }
}
