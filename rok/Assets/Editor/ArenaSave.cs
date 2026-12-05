using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Rok
{
    // Play 중 Scene 창에서 옮긴 전장 조각(원판·가운데 고리·받침대 12개) 배치를 Layout.json에 저장한다.
    // Play를 끄면 손으로 옮긴 것은 사라지므로, 끄기 전에 이 메뉴를 누른다.
    public static class ArenaSave
    {
        const string Path = "Assets/Resources/Layout.json";

        [MenuItem("Rok/전장 배치 저장 (Play 중)")]
        static void Save()
        {
            var game = Object.FindAnyObjectByType<RokGame>();
            if (game == null) { EditorUtility.DisplayDialog("전장 배치 저장", "Play 중에만 저장할 수 있습니다.", "확인"); return; }
            string json = File.ReadAllText(Path);
            File.WriteAllText(Path, game.ArenaJsonPatch(json), new UTF8Encoding(false));
            AssetDatabase.ImportAsset(Path);
            Debug.Log("전장 배치를 Layout.json에 저장했습니다.");
        }

        [MenuItem("Rok/전장 배치 저장 (Play 중)", true)]
        static bool CanSave() => Application.isPlaying;
    }
}
