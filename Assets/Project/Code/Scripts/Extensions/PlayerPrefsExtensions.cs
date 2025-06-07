using Newtonsoft.Json;
using UnityEngine;

namespace Extensions
{
    public static class PlayerPrefsExtensions
    {
        public static float GetSavedValue(string key, float defaultValue = 0)
        {
            if (PlayerPrefs.HasKey(key))
                return PlayerPrefs.GetFloat(key);
            
            PlayerPrefs.SetFloat(key, defaultValue);
            return defaultValue;
        }
        
        public static int GetSavedValue(string key, int defaultValue = 0)
        {
            if (PlayerPrefs.HasKey(key))
                return PlayerPrefs.GetInt(key);
            
            PlayerPrefs.SetInt(key, defaultValue);
            return defaultValue;
        }
        
        public static string GetSavedValue(string key, string defaultValue = null)
        {
            if (PlayerPrefs.HasKey(key))
                return PlayerPrefs.GetString(key);
            
            PlayerPrefs.SetString(key, defaultValue);
            return defaultValue;
        }

        public static T GetDeserializedSavedValue<T>(string key, T defaultValue)
        {
            if (PlayerPrefs.HasKey(key))
                return JsonConvert.DeserializeObject<T>(PlayerPrefs.GetString(key));
            
            PlayerPrefs.SetString(key, JsonConvert.SerializeObject(defaultValue));
            return defaultValue;
        }
        
        public static bool GetSavedValue(string key, bool defaultValue = false)
        {
            if (PlayerPrefs.HasKey(key))
                return PlayerPrefs.GetInt(key) == 1;
            
            PlayerPrefs.SetInt(key, defaultValue ? 1 : 0);
            return defaultValue;
        }
    }
}