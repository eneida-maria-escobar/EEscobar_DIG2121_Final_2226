using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Petalpals.EditorTools
{
    public static class WebGLBuild
    {
        private const string FarmScenePath = "Assets/Scenes/FarmScene.unity";
        private const string TemplateName = "PROJECT:Petalpals";
        private const long GitHubMaximumArtifactBytes = 100L * 1024L * 1024L;

        [MenuItem("Petalpals/Build WebGL for GitHub Pages")]
        public static void Build()
        {
            EnsureWebGLSupport();
            EnsureFarmSceneIsEnabled();
            EnsureTemplateExists();
            ConfigureWebGLPlayer();

            string outputDirectory = GetOutputDirectory();
            Directory.CreateDirectory(outputDirectory);

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { FarmScenePath },
                locationPathName = outputDirectory,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            Debug.Log("[PETALPALS] Building WebGL player at " + outputDirectory);
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report == null || report.summary.result != BuildResult.Succeeded)
            {
                string result = report == null ? "no BuildReport returned" : report.summary.result.ToString();
                int errors = report == null ? -1 : report.summary.totalErrors;
                int warnings = report == null ? -1 : report.summary.totalWarnings;
                throw new InvalidOperationException(
                    "Petalpals WebGL build failed (result: " + result +
                    ", errors: " + errors + ", warnings: " + warnings + "). " +
                    "Review the Unity build log for the first reported error."
                );
            }

            WriteNoJekyllFile(outputDirectory);
            ValidateBuildArtifacts(outputDirectory);

            Debug.Log(
                "[PETALPALS] WebGL build succeeded at " + outputDirectory +
                " (" + report.summary.totalSize + " bytes, " +
                report.summary.totalWarnings + " warnings)."
            );
        }

        private static void EnsureWebGLSupport()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            {
                throw new InvalidOperationException(
                    "Unity WebGL Build Support is not installed for this Unity editor. " +
                    "Add WebGL Build Support for Unity 2022.3.62f3 before running this command."
                );
            }
        }

        private static void EnsureFarmSceneIsEnabled()
        {
            bool farmSceneEnabled = EditorBuildSettings.scenes.Any(scene =>
                scene.enabled && string.Equals(scene.path, FarmScenePath, StringComparison.OrdinalIgnoreCase));

            if (!farmSceneEnabled || AssetDatabase.LoadAssetAtPath<SceneAsset>(FarmScenePath) == null)
            {
                throw new InvalidOperationException(
                    FarmScenePath + " must exist and be enabled in Build Settings before building WebGL."
                );
            }
        }

        private static void EnsureTemplateExists()
        {
            string templateIndex = Path.Combine(
                Application.dataPath,
                "WebGLTemplates",
                "Petalpals",
                "index.html"
            );

            if (!File.Exists(templateIndex))
            {
                throw new FileNotFoundException(
                    "The Petalpals WebGL template is incomplete. Expected " + templateIndex,
                    templateIndex
                );
            }
        }

        private static void ConfigureWebGLPlayer()
        {
            PlayerSettings.defaultWebScreenWidth = 1280;
            PlayerSettings.defaultWebScreenHeight = 720;
            PlayerSettings.WebGL.template = TemplateName;
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.threadsSupport = false;
            PlayerSettings.WebGL.dataCaching = true;
            PlayerSettings.WebGL.linkerTarget = WebGLLinkerTarget.Wasm;
            PlayerSettings.WebGL.memorySize = 128;
            PlayerSettings.WebGL.initialMemorySize = 128;
            PlayerSettings.WebGL.maximumMemorySize = 512;
            PlayerSettings.WebGL.memoryGrowthMode = WebGLMemoryGrowthMode.Geometric;
            PlayerSettings.WebGL.geometricMemoryGrowthStep = 0.2f;
            PlayerSettings.WebGL.memoryGeometricGrowthCap = 96;
            AssetDatabase.SaveAssets();
        }

        private static string GetOutputDirectory()
        {
            string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            return Path.GetFullPath(Path.Combine(projectRoot, "Builds", "WebGL"));
        }

        private static void WriteNoJekyllFile(string outputDirectory)
        {
            File.WriteAllText(Path.Combine(outputDirectory, ".nojekyll"), string.Empty);
        }

        private static void ValidateBuildArtifacts(string outputDirectory)
        {
            string indexPath = Path.Combine(outputDirectory, "index.html");
            string buildDirectory = Path.Combine(outputDirectory, "Build");
            if (!File.Exists(indexPath) || !Directory.Exists(buildDirectory))
            {
                throw new InvalidOperationException(
                    "WebGL BuildReport succeeded, but index.html or the Build directory is missing from " +
                    outputDirectory + "."
                );
            }

            string[] files = Directory.GetFiles(outputDirectory, "*", SearchOption.AllDirectories);
            string oversizedFile = files.FirstOrDefault(path => new FileInfo(path).Length >= GitHubMaximumArtifactBytes);
            if (!string.IsNullOrEmpty(oversizedFile))
            {
                long bytes = new FileInfo(oversizedFile).Length;
                throw new InvalidOperationException(
                    "GitHub Pages artifact is too large: " + oversizedFile + " is " + bytes +
                    " bytes. Every published artifact must remain below 100 MiB."
                );
            }

            bool hasLoader = files.Any(path => path.EndsWith(".loader.js", StringComparison.OrdinalIgnoreCase));
            bool hasWasm = files.Any(path => Path.GetFileName(path).IndexOf(".wasm", StringComparison.OrdinalIgnoreCase) >= 0);
            bool hasData = files.Any(path => Path.GetFileName(path).IndexOf(".data", StringComparison.OrdinalIgnoreCase) >= 0);
            if (!hasLoader || !hasWasm || !hasData)
            {
                throw new InvalidOperationException(
                    "WebGL build is missing a loader, WebAssembly code, or data artifact. " +
                    "Do not publish this incomplete output."
                );
            }
        }
    }
}
