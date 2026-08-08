using System.Globalization;
using UnityEngine;

namespace Petalpals
{
    /// <summary>
    /// Keeps the farmhouse sign in sync with the one-time farmer name choice.
    /// The cottage keeps Marianna's name until the player confirms their farmer.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DynamicBuildingLabel : MonoBehaviour
    {
        [SerializeField] private FarmerChoiceController farmerChoice;
        [SerializeField] private TextMesh buildingLabel;
        [SerializeField] private string unclaimedLabel = "MARIANNA'S COTTAGE";

        private string displayedName = string.Empty;

        public void Configure(FarmerChoiceController choiceController, TextMesh label)
        {
            farmerChoice = choiceController;
            buildingLabel = label;
            RefreshLabel(true);
        }

        private void Awake()
        {
            RefreshLabel(true);
        }

        private void Update()
        {
            RefreshLabel(false);
        }

        private void RefreshLabel(bool force)
        {
            if (buildingLabel == null)
            {
                buildingLabel = GetComponent<TextMesh>();
            }

            if (buildingLabel == null)
            {
                return;
            }

            string farmerName = farmerChoice != null && farmerChoice.HasChosenFarmer
                ? farmerChoice.PlayerName
                : string.Empty;
            if (!force && string.Equals(displayedName, farmerName, System.StringComparison.Ordinal))
            {
                return;
            }

            displayedName = farmerName;
            if (string.IsNullOrWhiteSpace(farmerName))
            {
                buildingLabel.text = unclaimedLabel;
                return;
            }

            string uppercaseName = farmerName.Trim().ToUpper(CultureInfo.InvariantCulture);
            string possessive = uppercaseName.EndsWith("S", System.StringComparison.Ordinal) ? "'" : "'S";
            buildingLabel.text = uppercaseName + possessive + " HOME";
        }
    }
}
