using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Subsystem1.Data
{
    // The adviser shown on Schedule Approval, Manuscript Management and Defense Schedule.
    // A schedule keeps the adviser's name as it was when the schedule was made, so renaming the
    // adviser's account did not show up. When the schedule (or its title) knows the adviser's id,
    // the account's CURRENT name is used instead; the saved name is only the fallback.
    public static class AdviserLookup
    {
        private static readonly object Gate = new object();
        private static Dictionary<string, string> names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private static DateTime loadedAt = DateTime.MinValue;

        private static string Text(BsonDocument d, string name)
        {
            BsonValue v;
            if (d == null || !d.TryGetValue(name, out v) || v == null || v.IsBsonNull) return "";
            if (v.IsString) return v.AsString.Trim();
            if (v.IsObjectId) return v.AsObjectId.ToString();
            return "";
        }

        private static Dictionary<string, string> Names()
        {
            lock (Gate)
            {
                if ((DateTime.UtcNow - loadedAt).TotalSeconds < 5) return names;
                var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                try
                {
                    var users = Db.Database.GetCollection<BsonDocument>("users").Find(new BsonDocument()).ToList();
                    foreach (BsonDocument u in users)
                    {
                        string name = (Text(u, "firstName") + " " + Text(u, "lastName") + (Text(u, "suffix") != "" ? " " + Text(u, "suffix") : "")).Trim();
                        if (name != "") map[u["_id"].ToString()] = name;
                    }
                    names = map;
                    loadedAt = DateTime.UtcNow;
                }
                catch { /* keep the previous list; the saved names still work */ }
                return names;
            }
        }

        /// <summary>The adviser's current name for a schedule (and its capstone title), or the name saved on them.</summary>
        public static string NameOf(BsonDocument schedule, BsonDocument title)
        {
            string saved = Text(schedule, "adviser");
            if (saved == "") saved = Text(title, "adviser");
            string id = Text(schedule, "adviserId");
            if (id == "") id = Text(title, "adviserId");
            if (id == "") return saved;
            string current;
            return Names().TryGetValue(id, out current) ? current : saved;
        }
    }
}
