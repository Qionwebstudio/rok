using UnityEditor;

// Unity 프로젝트를 만든 뒤 Assets/Editor/ArtImport.cs로 옮겨 쓴다(천명록에서 가져온 설정).
namespace Rok
{
    // Resources/Art 그림의 가져오기 설정을 맞춘다.
    // Unity 기본값(Non-Power of 2: To Nearest)은 384×340 같은 그림을 512×256으로 늘려 찌그러뜨리므로 원래 크기를 유지한다.
    public sealed class ArtImport : AssetPostprocessor
    {
        const string Root = "Assets/Resources/Art/";

        // 이 값을 올리면 Unity가 Art 그림을 모두 다시 가져온다.
        public override uint GetVersion() => 1;

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Root)) return;
            var importer = (TextureImporter)assetImporter;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.alphaIsTransparency = true;
        }

        [MenuItem("Rok/그림 다시 가져오기")]
        public static void Reimport() =>
            AssetDatabase.ImportAsset("Assets/Resources/Art", ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);
    }
}
