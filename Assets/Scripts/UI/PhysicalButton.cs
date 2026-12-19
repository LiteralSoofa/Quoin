using UnityEngine;
using Utils;

namespace UI
{
    public class PhysicalButton : MonoBehaviour, IInteractable
    {
        public void Interact()
        {
            print("btn clck");
        }
    }
}