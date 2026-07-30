using UnityEngine;

namespace Petalpals
{
    [CreateAssetMenu(fileName = "Crop", menuName = "Petalpals/Crop Definition")]
    public sealed class CropDefinition : ScriptableObject
    {
        [SerializeField] private string cropId;
        [SerializeField] private string displayName;
        [SerializeField] private string petalpalName;
        [SerializeField] private int seedPrice = 2;
        [SerializeField] private int sellPrice = 4;
        [SerializeField] private int unlockSalesRequired;
        [SerializeField] private int growthDays = 3;
        [SerializeField] private Sprite[] growthSprites;
        [SerializeField] private Sprite petalpalSprite;

        public string CropId => cropId;
        public string DisplayName => displayName;
        public string PetalpalName => petalpalName;
        public int SeedPrice => seedPrice;
        public int SellPrice => sellPrice;
        public int UnlockSalesRequired => unlockSalesRequired;
        public int GrowthDays => Mathf.Max(1, growthDays);
        public Sprite[] GrowthSprites => growthSprites;
        public Sprite PetalpalSprite => petalpalSprite;

        public void Configure(
            string id,
            string cropName,
            string palName,
            int buyPrice,
            int cropSellPrice,
            int salesToUnlock,
            int daysToGrow,
            Sprite[] stages,
            Sprite palSprite
        )
        {
            cropId = id;
            displayName = cropName;
            petalpalName = palName;
            seedPrice = Mathf.Max(0, buyPrice);
            sellPrice = Mathf.Max(0, cropSellPrice);
            unlockSalesRequired = Mathf.Max(0, salesToUnlock);
            growthDays = Mathf.Max(1, daysToGrow);
            growthSprites = stages;
            petalpalSprite = palSprite;
        }
    }
}
