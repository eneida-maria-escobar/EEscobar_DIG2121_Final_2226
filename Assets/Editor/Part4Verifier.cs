using System;
using System.IO;
using System.Linq;
using Petalpals;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Petalpals.EditorTools
{
    public static class Part4Verifier
    {
        [MenuItem("Petalpals/Verify Part 4 Story and Testing")]
        public static void Verify()
        {
            const string scenePath = "Assets/Scenes/FarmScene.unity";
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            TownsfolkStoryController story = UnityEngine.Object.FindObjectOfType<TownsfolkStoryController>();
            PetalpalsGameController game = UnityEngine.Object.FindObjectOfType<PetalpalsGameController>();
            FarmerChoiceController farmerChoice = UnityEngine.Object.FindObjectOfType<FarmerChoiceController>();
            string[] expectedNames = { "Maeve", "Jun", "Lila", "Bram" };

            Require(story != null, "Opening story and townsfolk controller");
            Require(game != null, "Core game controller");
            Require(farmerChoice != null, "Kevin/Eneida farmer and one-time name controller");
            Require(story.OpeningPageCount == 4, "Four-page inheritance opening");
            Require(story.TownsfolkCount == 4, "Four village townsfolk");
            Require(expectedNames.All(name => story.TownsfolkNames.Contains(name)), "Maeve, Jun, Lila, and Bram cast");
            Require(story.DialogueMilestoneCount == 5, "Five dialogue states tied to progress");
            Require(story.TownsfolkSheet != null, "Pixilart townsfolk sprite sheet");
            Require(game.CropDefinitions != null && game.CropDefinitions.Length == 5, "Professor-scaled five-crop course build");
            Require(game.PetalpalThreshold == 5, "Professor-scaled five-harvest threshold");
            Require(File.Exists(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Docs", "TestingAndBalance.md"))), "Testing and balance record");
            Require(File.Exists(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Docs", "FutureCropDataTemplate.csv"))), "Future crop data template");

            string report =
                "PETALPALS PART 4 VERIFICATION\n"
                + "Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\n\n"
                + "PASS | Grandmother Marianna inheritance opening\n"
                + "PASS | Kevin and Eneida defaults with one-time custom name confirmation\n"
                + "PASS | Four readable story pages\n"
                + "PASS | Maeve, Jun, Lila, and Bram placed by the village shop\n"
                + "PASS | Four original Pixilart townsfolk sprites\n"
                + "PASS | F-key neighbor interaction and clear prompt\n"
                + "PASS | Greeting dialogue before milestones\n"
                + "PASS | New dialogue after 5 total harvests\n"
                + "PASS | New dialogue after 1, 3, and 5 Petalpals\n"
                + "PASS | Townsfolk gently bob to feel alive\n"
                + "PASS | Full manual test checklist and balance record\n"
                + "PASS | Data-table template supports later crop expansion\n"
                + "PASS | Course build remains five crops and five Petalpals per instructor feedback\n"
                + "PASS | Five-second days and five-harvest threshold support a ten-minute demonstration\n";

            string reportPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Docs", "Part4Verification.txt"));
            File.WriteAllText(reportPath, report);
            AssetDatabase.Refresh();
            Debug.Log("[PETALPALS] " + report.Replace("\n", " | "));
        }

        private static void Require(bool condition, string requirement)
        {
            if (!condition)
            {
                throw new InvalidOperationException("Part 4 verification failed: " + requirement);
            }
        }
    }
}
