using UnityEngine;

namespace Utils
{
    public class CursorManager : MonoBehaviour
    {
        [SerializeField] private Texture2D cursorTexture;

        private void Awake()
        {
            if (!cursorTexture) return;
            
            Cursor.SetCursor(
                cursorTexture,
                Vector2.zero,
                CursorMode.Auto
            );
        }
    }
}