using System.Collections.Generic;
using UnityEngine;

namespace UI
{
    public class ScreenMessageManager : MonoBehaviour
    {
        private static ScreenMessageManager instance;
        
        
        private readonly List<ScreenMessageController> messageList = new List<ScreenMessageController>();
        
        
        [SerializeField] private ScreenMessageController messagePrefab;
        
        
        private void Awake()
        {
            instance = this;
        }

        public static void PushMessage(string message, float duration)
        {
            ScreenMessageController msgController = null;
            
            foreach (ScreenMessageController m in instance.messageList)
            {
                if (m && !m.gameObject.activeSelf)
                {
                    msgController = m;
                    msgController.gameObject.SetActive(true);
                    break;
                }
            }

            if (!msgController)
            {
                msgController = Instantiate(instance.messagePrefab, instance.transform);
                instance.messageList.Add(msgController);
            }

            msgController.Duration = duration;
            msgController.Text = message;
            msgController.Show();
        }
        
    }
}