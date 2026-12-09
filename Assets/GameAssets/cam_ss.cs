
using UnityEngine;
using System.IO;

public class SaveMap : MonoBehaviour
{
    public RenderTexture mapTexture;

    [ContextMenu("Export Map")]
    void ExportMap()
    {
        RenderTexture.active = mapTexture;

        Texture2D image = new Texture2D(
            mapTexture.width,
            mapTexture.height,
            TextureFormat.RGB24,
            false
        );

        image.ReadPixels(
            new Rect(0, 0, mapTexture.width, mapTexture.height),
            0, 0
        );

        image.Apply();

        byte[] bytes = image.EncodeToPNG();

        string path = Application.dataPath + "/CityMap.png";
        File.WriteAllBytes(path, bytes);

        RenderTexture.active = null;
        DestroyImmediate(image);

        Debug.Log("Map exported to: " + path);
    }
}
