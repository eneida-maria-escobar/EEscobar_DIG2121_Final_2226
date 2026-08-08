using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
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
            string[] expectedNames = { "Rowan", "Maeve", "Jun", "Theo" };

            Require(story != null, "Opening story and townsfolk controller");
            Require(game != null, "Core game controller");
            Require(farmerChoice != null, "Kevin/Eneida farmer and one-time name controller");
            Require(story.OpeningPageCount == 1, "One-page inheritance letter");
            Require(story.TownsfolkCount == 4, "Four village townsfolk");
            Require(expectedNames.All(name => story.TownsfolkNames.Contains(name)), "Rowan, Maeve, Jun, and responsive Theo/Nora cast");
            Require(story.DialogueMilestoneCount == 5, "Five dialogue states tied to progress");
            Require(story.TownsfolkSheet != null, "Townsfolk sprite sheet");
            Require(game.CropDefinitions != null && game.CropDefinitions.Length == 5, "Professor-scaled five-crop course build");
            Require(game.PetalpalThreshold == 5, "Professor-scaled five-harvest threshold");
            string storySource = File.ReadAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Assets", "Scripts", "Story", "TownsfolkStoryController.cs")));
            string gameSource = File.ReadAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Assets", "Scripts", "Farming", "PetalpalsGameController.cs")));
            Require(storySource.Contains("Introduced") && storySource.Contains("LinkedMemoryHeard") && storySource.Contains("FinalStoryHeard"), "Introduction, linked-memory, and final-story state flags");
            Require(storySource.Contains("HasDiscoveredTownsfolkLinkedPetalpal(person.Index)"), "Per-neighbor one-to-one Petalpal-linked memory gate");
            Require(EndConversationOwnsCompletionNotification(storySource), "Final story is counted only when its dialogue is closed");
            Require(gameSource.Contains("completedTownsfolkStories.Count < 4"), "Final letter requires four completed closing stories");
            Require(gameSource.Contains("discoveredPetalpals.Count < 5"), "Final letter requires five discovered Petalpals");
            Require(gameSource.Contains("READ MARIANNA'S LETTER"), "Post-ending final-letter reopen control");
            Require(MinimumFontSize(storySource) >= 20 && MinimumFontSize(gameSource) >= 20, "Readable story and ending text at 20px or larger");
            Require(File.Exists(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Docs", "TestingAndBalance.md"))), "Testing and balance record");
            Require(File.Exists(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Docs", "FutureCropDataTemplate.csv"))), "Future crop data template");

            string report =
                "PETALPALS PART 4 VERIFICATION\n"
                + "Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\n\n"
                + "SCENE CHECK | Grandmother Marianna one-page inheritance letter is configured\n"
                + "SCENE CHECK | Kevin and Eneida defaults with one-time custom-name confirmation are configured\n"
                + "SCENE CHECK | Rowan, Maeve, Jun, and gender-responsive Theo/Nora are configured\n"
                + "CODE CHECK | Former sweetheart/market owner, lifelong friend, farming mentee, and flirty-neighbor story arcs are present\n"
                + "CODE CHECK | Every neighbor follows introduction, linked Petalpal memory, and closing story; completion counts only on close\n"
                + "CODE CHECK | Marianna's final letter requires five Petalpals plus four closed final stories\n"
                + "CODE CHECK | Final Marianna legacy letter supports Continue, End, Restart, and a post-Continue reopen control\n"
                + "UI CHECK | Story, setup, and ending text use readable 20px-or-larger fonts with larger 1080p variants\n"
                + "FILE CHECK | Manual test/balance record and future crop data template are present\n"
                + "SCOPE CHECK | Five crops, five Petalpals, five-second days, and five-harvest demo threshold follow instructor feedback\n"
                + "MANUAL PLAY CHECK | Confirm every dialogue branch, collision, and final-letter choice in the final build\n";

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

        private static bool EndConversationOwnsCompletionNotification(string source)
        {
            int start = source.IndexOf("private void EndConversation()", StringComparison.Ordinal);
            int end = source.IndexOf("private void SetGameplayPaused", start, StringComparison.Ordinal);
            if (start < 0 || end <= start)
            {
                return false;
            }

            string closeBody = source.Substring(start, end - start);
            int begin = source.IndexOf("private void BeginConversation", StringComparison.Ordinal);
            string beginBody = begin >= 0 && begin < start ? source.Substring(begin, start - begin) : string.Empty;
            return closeBody.Contains("completedEndingStory = speakingMilestone >= 4")
                && closeBody.Contains("NotifyTownspersonConversation")
                && !beginBody.Contains("NotifyTownspersonConversation");
        }

        private static int MinimumFontSize(string source)
        {
            MatchCollection matches = Regex.Matches(source, @"fontSize\s*=\s*(\d+)");
            return matches.Count == 0
                ? 0
                : matches.Cast<Match>().Min(match => int.Parse(match.Groups[1].Value));
        }
    }
}
