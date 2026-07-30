using UnityEngine;

namespace Petalpals
{
    public sealed class FarmPlot : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer soilRenderer;
        [SerializeField] private SpriteRenderer cropRenderer;
        [SerializeField] private SpriteRenderer focusRenderer;

        private CropDefinition plantedCrop;
        private bool tilled;
        private bool watered;
        private bool mature;
        private bool petalpalCrop;
        private int elapsedGrowthDays;
        private int growthStage;

        public CropDefinition PlantedCrop => plantedCrop;
        public bool IsTilled => tilled;
        public bool IsWatered => watered;
        public bool IsPlanted => plantedCrop != null;
        public bool IsMature => mature;
        public bool IsPetalpalCrop => petalpalCrop;

        public string Status
        {
            get
            {
                if (!tilled)
                {
                    return "Untilled soil";
                }

                if (plantedCrop == null)
                {
                    return "Tilled soil - ready to plant";
                }

                if (mature)
                {
                    return petalpalCrop
                        ? plantedCrop.PetalpalName + " is ready!"
                        : plantedCrop.DisplayName + " is ready to harvest";
                }

                return plantedCrop.DisplayName + " - day " + elapsedGrowthDays + "/" + plantedCrop.GrowthDays
                    + (watered ? " - watered" : " - needs water");
            }
        }

        public void Configure(SpriteRenderer soil, SpriteRenderer crop, SpriteRenderer focus)
        {
            soilRenderer = soil;
            cropRenderer = crop;
            focusRenderer = focus;
            ResetPlot(false);
        }

        public void SetFocused(bool focused)
        {
            if (focusRenderer != null)
            {
                focusRenderer.enabled = focused;
            }
        }

        public bool Till()
        {
            if (tilled || plantedCrop != null)
            {
                return false;
            }

            tilled = true;
            UpdateVisuals();
            return true;
        }

        public bool Plant(CropDefinition crop)
        {
            if (!tilled || plantedCrop != null || crop == null || crop.GrowthSprites == null || crop.GrowthSprites.Length == 0)
            {
                return false;
            }

            plantedCrop = crop;
            watered = false;
            mature = false;
            petalpalCrop = false;
            elapsedGrowthDays = 0;
            growthStage = 0;
            UpdateVisuals();
            return true;
        }

        public bool Water()
        {
            if (!tilled || plantedCrop == null || mature)
            {
                return false;
            }

            watered = true;
            UpdateVisuals();
            return true;
        }

        public void AdvanceDay(PetalpalsGameController game)
        {
            if (plantedCrop == null || mature || !watered)
            {
                return;
            }

            elapsedGrowthDays++;
            int lastStage = plantedCrop.GrowthSprites.Length - 1;
            float progress = elapsedGrowthDays / (float)plantedCrop.GrowthDays;
            growthStage = Mathf.Clamp(Mathf.CeilToInt(progress * lastStage), 0, lastStage);

            if (elapsedGrowthDays >= plantedCrop.GrowthDays)
            {
                mature = true;
                growthStage = lastStage;
                petalpalCrop = game != null && game.TryReservePetalpal(plantedCrop);
            }

            UpdateVisuals();
        }

        public CropDefinition Harvest(out bool harvestedPetalpal)
        {
            harvestedPetalpal = false;
            if (!mature || plantedCrop == null)
            {
                return null;
            }

            CropDefinition result = plantedCrop;
            harvestedPetalpal = petalpalCrop;
            ResetPlot(true);
            return result;
        }

        private void ResetPlot(bool keepTilled)
        {
            plantedCrop = null;
            tilled = keepTilled;
            watered = false;
            mature = false;
            petalpalCrop = false;
            elapsedGrowthDays = 0;
            growthStage = 0;
            UpdateVisuals();
        }

        private void UpdateVisuals()
        {
            if (soilRenderer != null)
            {
                if (!tilled)
                {
                    soilRenderer.color = new Color32(148, 101, 68, 255);
                }
                else if (watered)
                {
                    soilRenderer.color = new Color32(67, 82, 91, 255);
                }
                else
                {
                    soilRenderer.color = new Color32(104, 62, 41, 255);
                }
            }

            if (cropRenderer == null)
            {
                return;
            }

            if (plantedCrop == null)
            {
                cropRenderer.enabled = false;
                cropRenderer.sprite = null;
                return;
            }

            cropRenderer.enabled = true;
            cropRenderer.sprite = petalpalCrop
                ? plantedCrop.PetalpalSprite
                : plantedCrop.GrowthSprites[Mathf.Clamp(growthStage, 0, plantedCrop.GrowthSprites.Length - 1)];
            cropRenderer.transform.localScale = petalpalCrop ? Vector3.one * 1.15f : Vector3.one;
        }
    }
}
