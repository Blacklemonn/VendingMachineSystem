using UnityEngine;

namespace VendingMachine
{
    public static class DataLoader
    {
        private const string ResourcePath = "Items";

        public static MachineData Load()
        {
            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null)
            {
                Debug.LogError($"[VendingMachine] Resources/{ResourcePath}.json not found");
                return null;
            }
            return JsonUtility.FromJson<MachineData>(asset.text);
        }
    }
}
