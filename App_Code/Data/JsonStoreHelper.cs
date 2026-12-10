using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Hosting;
using System.Web.Script.Serialization;
using OtpSmsModule.Models;

namespace OtpSmsModule.Data
{
    public class JsonStoreData
    {
        public int NextUserId { get; set; }
        public int NextOtpId { get; set; }
        public List<UserRecord> Users { get; set; }
        public List<OtpRecord> OtpRequests { get; set; }

        public JsonStoreData()
        {
            NextUserId = 1;
            NextOtpId = 1;
            Users = new List<UserRecord>();
            OtpRequests = new List<OtpRecord>();
        }
    }

    public static class JsonStoreHelper
    {
        private static readonly object StoreLock = new object();

        private static string StorePath
        {
            get
            {
                string appData = HostingEnvironment.MapPath("~/App_Data");
                if (string.IsNullOrEmpty(appData))
                    appData = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data");

                if (!Directory.Exists(appData))
                    Directory.CreateDirectory(appData);

                return Path.Combine(appData, "OtpAuthStore.json");
            }
        }

        public static T Read<T>(Func<JsonStoreData, T> reader)
        {
            lock (StoreLock)
            {
                JsonStoreData data = LoadInternal();
                return reader(data);
            }
        }

        public static T Write<T>(Func<JsonStoreData, T> mutator)
        {
            lock (StoreLock)
            {
                JsonStoreData data = LoadInternal();
                T result = mutator(data);
                SaveInternal(data);
                return result;
            }
        }

        public static void Write(Action<JsonStoreData> mutator)
        {
            lock (StoreLock)
            {
                JsonStoreData data = LoadInternal();
                mutator(data);
                SaveInternal(data);
            }
        }

        private static JsonStoreData LoadInternal()
        {
            string path = StorePath;
            if (!File.Exists(path))
                return new JsonStoreData();

            string json = File.ReadAllText(path);
            if (string.IsNullOrWhiteSpace(json))
                return new JsonStoreData();

            var serializer = new JavaScriptSerializer();
            JsonStoreData data = serializer.Deserialize<JsonStoreData>(json);
            return data ?? new JsonStoreData();
        }

        private static void SaveInternal(JsonStoreData data)
        {
            var serializer = new JavaScriptSerializer();
            string json = serializer.Serialize(data);
            File.WriteAllText(StorePath, json);
        }
    }
}
