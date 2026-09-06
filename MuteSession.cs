using System;

namespace HushBox
{
    internal class MuteSession
    {
        public DateTime StartAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public float PreviousVolume { get; set; }
        public bool PreviousMute { get; set; }
        public bool IsActive { get; set; }

        public TimeSpan TimeLeft => ExpiresAt - DateTime.Now;
    }
}