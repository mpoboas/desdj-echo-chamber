using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using GLTFast;
using GLTFast.Export;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EchoChamber.Editor
{
    /// <summary>
    /// Exports the street block (buildings, road, square, trees) as a GLB for the website hero, plus the shop
    /// sign texts as JSON (text is drawn in the browser). Neighbours and cars are left out: the site animates them.
    /// Menu: Echo Chamber/Export Website Diorama. Batchmode: -executeMethod EchoChamber.Editor.DioramaExport.Run
    /// </summary>
    public static class DioramaExport
    {
        private const string ScenePath = "Assets/_Project/Scenes/Game.unity";
        private const string OutDir = "website/public/diorama";
        private static readonly Bounds Block = new Bounds(new Vector3(0f, 0f, -12.95f), new Vector3(14.6f, 40f, 9.3f));
        private static readonly string[] SkipParents = { "Neighbours", "Traffic", "PoliceCar" };

        [MenuItem("Echo Chamber/Export Website Diorama")]
        public static void Run()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(ScenePath);
            Directory.CreateDirectory(OutDir);

            var root = new GameObject("Diorama");
            var signs = new StringBuilder("[\n");
            int count = 0, signCount = 0;
            foreach (var r in Object.FindObjectsByType<MeshRenderer>())
            {
                if (!r.enabled || !r.gameObject.activeInHierarchy || !Block.Contains(r.bounds.center)) continue;
                if (r.name.Contains("Skyline") || r.bounds.size.x > 20f || UnderSkipped(r.transform)) continue; // skyline, the big ground plane
                if (r.GetComponent("TextMeshPro") != null || r.GetComponent<TextMesh>() != null)
                {
                    AppendSign(signs, r.transform, ref signCount);
                    continue;
                }
                var mf = r.GetComponent<MeshFilter>();
                if (mf == null || mf.sharedMesh == null) continue;
                var copy = new GameObject(r.name);
                copy.transform.SetParent(root.transform, false);
                copy.transform.SetPositionAndRotation(r.transform.position, r.transform.rotation);
                copy.transform.localScale = r.transform.lossyScale;
                copy.AddComponent<MeshFilter>().sharedMesh = mf.sharedMesh;
                copy.AddComponent<MeshRenderer>().sharedMaterials = r.sharedMaterials;
                count++;
            }
            signs.Append("\n]\n");
            File.WriteAllText(Path.Combine(OutDir, "signs.json"), signs.ToString());

            var export = new GameObjectExport(
                new ExportSettings { Format = GltfFormat.Binary, FileConflictResolution = FileConflictResolution.Overwrite, ComponentMask = ComponentType.Mesh },
                new GameObjectExportSettings { OnlyActiveInHierarchy = true });
            export.AddScene(new[] { root }, "diorama");
            bool ok = export.SaveToFileAndDispose(Path.Combine(OutDir, "street.glb"), true).Result;
            Object.DestroyImmediate(root);
            Debug.Log($"[DioramaExport] {(ok ? "ok" : "FAILED")}: {count} meshes, {signCount} signs -> {OutDir}");
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        private static bool UnderSkipped(Transform t)
        {
            for (; t != null; t = t.parent)
                if (System.Array.IndexOf(SkipParents, t.name) >= 0) return true;
            return false;
        }

        // Signs: the text sits on a quad (its parent); the readable side is the quad's local -Z.
        private static void AppendSign(StringBuilder sb, Transform text, ref int n)
        {
            var quad = text.parent;
            if (quad == null) return;
            string label = text.GetComponent<TextMesh>() != null ? text.GetComponent<TextMesh>().text : (string)text.GetComponent("TextMeshPro").GetType().GetProperty("text").GetValue(text.GetComponent("TextMeshPro"));
            var bg = quad.GetComponent<MeshRenderer>()?.sharedMaterial;
            Color fg = Color.white;
            var tmp = text.GetComponent("TextMeshPro");
            if (tmp != null) fg = (Color)tmp.GetType().GetProperty("color").GetValue(tmp);
            Vector3 p = text.position, f = quad.rotation * Vector3.back, u = quad.rotation * Vector3.up;
            Vector3 s = quad.lossyScale;
            string V(Vector3 v) => string.Format(CultureInfo.InvariantCulture, "[{0:0.####},{1:0.####},{2:0.####}]", v.x, v.y, v.z);
            if (n++ > 0) sb.Append(",\n");
            sb.AppendFormat(CultureInfo.InvariantCulture,
                "  {{\"text\":\"{0}\",\"pos\":{1},\"normal\":{2},\"up\":{3},\"w\":{4:0.####},\"h\":{5:0.####},\"fg\":\"#{6}\",\"bg\":\"#{7}\"}}",
                label.Replace("\"", "\\\""), V(p), V(f), V(u), s.x, s.y, ColorUtility.ToHtmlStringRGB(fg),
                bg != null && bg.HasProperty("_BaseColor") ? ColorUtility.ToHtmlStringRGB(bg.GetColor("_BaseColor")) : "1E2333");
        }
    }
}
