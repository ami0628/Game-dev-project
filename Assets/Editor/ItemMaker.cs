using System.IO;
using UnityEditor;
using UnityEngine;

public static class ItemMaker
{
    [MenuItem("Assets/Create Inventory Item From Prefab")]
    static void Make()
    {
        Directory.CreateDirectory("Assets/Items");

        foreach (var obj in Selection.objects)
        {
            var go = obj as GameObject;
            if (go == null) continue;

            // wait for Unity to render the preview
            Texture2D prev = AssetPreview.GetAssetPreview(go);
            for (int i = 0; i < 100 && (prev == null || AssetPreview.IsLoadingAssetPreview(go.GetInstanceID())); i++)
            {
                System.Threading.Thread.Sleep(30);
                prev = AssetPreview.GetAssetPreview(go);
            }
            if (prev == null) { Debug.LogWarning("No preview for " + go.name); continue; }

            // copy to a readable texture and save as PNG
            var rt = RenderTexture.GetTemporary(prev.width, prev.height);
            Graphics.Blit(prev, rt);
            RenderTexture.active = rt;
            var tex = new Texture2D(prev.width, prev.height, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, prev.width, prev.height), 0, 0);
            tex.Apply();
            RenderTexture.active = null;
            RenderTexture.ReleaseTemporary(rt);

            string png = "Assets/Items/" + go.name + "_icon.png";
            File.WriteAllBytes(png, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(png);
            var imp = (TextureImporter)AssetImporter.GetAtPath(png);
            imp.textureType = TextureImporterType.Sprite;
            imp.SaveAndReimport();

            var item = ScriptableObject.CreateInstance<ItemData>();
            item.itemName = go.name;
            item.itemType = "Item";
            item.description = "";
            item.icon = AssetDatabase.LoadAssetAtPath<Sprite>(png);
            item.worldPrefab = go;
            AssetDatabase.CreateAsset(item, "Assets/Items/" + go.name + ".asset");
        }
        AssetDatabase.SaveAssets();
    }
}