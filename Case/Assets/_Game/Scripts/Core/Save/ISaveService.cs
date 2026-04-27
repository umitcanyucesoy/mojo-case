using _Game.Scripts.Service;

namespace _Game.Scripts.Core.Save
{
    public interface ISaveService : IService
    {
        public int    GetInt(string key, int defaultValue = 0);
        public void   SetInt(string key, int value);

        public float  GetFloat(string key, float defaultValue = 0f);
        public void   SetFloat(string key, float value);

        public string GetString(string key, string defaultValue = "");
        public void   SetString(string key, string value);

        public bool   HasKey(string key);
        public void   DeleteKey(string key);
        public void   DeleteAll();

        public void   Save();
    }
}
