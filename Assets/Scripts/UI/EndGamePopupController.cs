using TMPro;
using UnityEngine;

namespace UI
{
    public class EndGamePopupController : MonoBehaviour
    {
        [SerializeField] private TextMeshPro textMesh;
        public void Show()
        {
            gameObject.SetActive(true);
        }
    }
}