using Jumpalia2DVEA.I18n;
using TMPro;
using UnityEngine;

namespace Platformer.UI
{
    /// <summary>
    /// Binds existing MainMenu TMP labels to localization keys when the scene
    /// was built before LocalizedTmp components were authored into it.
    /// </summary>
    public sealed class MainMenuLocalizationBinder : MonoBehaviour
    {
        static readonly (string path, string key)[] Bindings =
        {
            ("MainMenuCanvas/Header/Title", "menu.title"),
            ("MainMenuCanvas/Header/Subtitle", "menu.subtitle"),
            ("MainMenuCanvas/TileGrid/ContinueTile/Label", "menu.continue"),
            ("MainMenuCanvas/TileGrid/StartTile/Label", "menu.start"),
            ("MainMenuCanvas/TileGrid/OptionsTile/Label", "menu.options"),
            ("MainMenuCanvas/TileGrid/CreditsTile/Label", "menu.credits"),
            ("MainMenuCanvas/TileGrid/ShareTile/Label", "menu.share"),
            ("MainMenuCanvas/TileGrid/ExitTile/Label", "menu.exit"),
            ("MainMenuCanvas/StubOverlay/Card/CloseHint", "menu.tap_to_close"),
        };

        void Awake()
        {
            BindAll();
        }

        void BindAll()
        {
            for (int i = 0; i < Bindings.Length; i++)
            {
                var t = transform.Find(Bindings[i].path);
                if (t == null)
                    continue;
                var tmp = t.GetComponent<TextMeshProUGUI>();
                if (tmp == null)
                    continue;
                var loc = tmp.GetComponent<LocalizedTmp>();
                if (loc == null)
                    loc = tmp.gameObject.AddComponent<LocalizedTmp>();
                loc.Key = Bindings[i].key;
            }
        }
    }
}
