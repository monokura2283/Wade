using System;

namespace Forrest.Codes.Util.MessageManager
{
    /// <summary>
    ///  basic body required for sending in the msg manager
    /// </summary>
    public interface IMessage
    {
        /*Msg Core Body*/
        int ID { get; set; }
        object Data { get; set; }
        String Type { get; set; }
        object Sender { get; set; }
        object Receiver { get; set; }
        float Delay { get; set; }
        
        /*Msg Status*/
        Boolean IsSent { get; set; }
        Boolean IsHandled { get; set; }
        
        /*ensure message are sent next frame*/
        int FrameIndex { get; set; }
        
        /// <summary>
        ///  used to clear the instance
        /// </summary>
        void Clear();

        /// <summary>
        ///  used to release message
        /// </summary>
        void Release();
    }
}