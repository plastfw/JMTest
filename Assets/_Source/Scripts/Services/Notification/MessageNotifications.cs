using System;
using System.Collections.Generic;

namespace _Source.Scripts.Services.Notification
{
    public static class MessageNotifications
    {
        public const string Placed = "element_add";
        public const string Missed = "element_miss";
        public const string Deleted = "element_destroy";
        public const string HeightLimit = "element_drop_max_tower";

        private static readonly Dictionary<string, string> RuTexts = new()
        {
            { Placed, "Кубик установлен" },
            { Missed, "Промах" },
            { Deleted, "Кубик удалён" },
            { HeightLimit, "Достигнут лимит по высоте" },
        };

        public static string Get(string id)
        {
            try
            {
                return string.IsNullOrEmpty(id) ? string.Empty : RuTexts.GetValueOrDefault(id, id);
            }
            catch (Exception)
            {
                return id;
            }
        }
    }
}