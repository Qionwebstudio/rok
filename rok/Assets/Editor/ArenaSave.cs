using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Rok
{
    // Play 중 Scene 창에서 옮긴 전장 조각(원판·가운데 고리·받침대 12개) 배치를 Layout.json에 저장한다.
    // 메뉴로 저장하거나, 저장하지 않은 조절이 있으면 Play를 끌 때 자동으로 저장한다.
    [InitializeOnLoad]
    public static class ArenaSave
    {
        static ArenaSave()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.ExitingPlayMode) return;
                var game = Object.FindAnyObjectByType<RokGame>();
                if (game != null && game.arenaDirty) Write(game, "Play를 끄면서 자동 저장");
            };
        }

        [MenuItem("Rok/전장 배치 저장 (Play 중)")]
        static void Save()
        {
            var game = Object.FindAnyObjectByType<RokGame>();
            if (game == null) { EditorUtility.DisplayDialog("전장 배치 저장", "Play 중에만 저장할 수 있습니다.", "확인"); return; }
            Write(game, "메뉴로 저장");
        }

        [MenuItem("Rok/전장 배치 저장 (Play 중)", true)]
        static bool CanSave() => Application.isPlaying;

        static void Write(RokGame game, string how)
        {
            game.ArenaSyncNow(); // 일시정지 중에 옮긴 것도 읽는다
            string path = Path.Combine(Application.dataPath, "Resources/Layout.json");
            string before = File.ReadAllText(path);
            string after = game.ArenaJsonPatch(before);
            File.WriteAllText(path, after, new UTF8Encoding(false));
            game.arenaDirty = false;
            AssetDatabase.ImportAsset("Assets/Resources/Layout.json");
            Debug.Log("전장 배치 저장(" + how + ", " + (before == after ? "바뀐 값 없음" : "값 바뀜") + "): " + path);
        }
    }
}
