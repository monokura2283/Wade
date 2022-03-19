using UnityEngine;

namespace Forrest.Codes.Util.MessageManager
{
    /// <summary>
    ///  delegate for msg 
    /// </summary>
    public delegate void MsgHandler();
    public class MessageManager : MonoBehaviour
    {
        public static int FrameIndex = 0;
        public static int receiverType { get; } = MessageReceiverType.NAME;

        public static bool isReportUnhandledMsg = false;
        
        // public static  
        public static void Update()
        {
            
        }


        public static void ClearMessages()
        {
            
        }

        public static void ClearListeners()
        {
            
        }
    }
}
