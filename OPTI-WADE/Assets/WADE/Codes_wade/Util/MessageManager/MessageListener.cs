using Forrest.Codes.Util.Core.Collection;

namespace Forrest.Codes.Util.MessageManager
{
    /// <summary>
    ///  a message listener object pool
    /// </summary>
    public class MessageListener
    {
        public string MessageType = string.Empty;
        public string Filter = string.Empty;
        public MsgAction actionCallback = null;

        private static ObjectPool<MessageListener> _pool = new ObjectPool<MessageListener>(40, 10);

        public static MessageListener Allocate()
        {
            MessageListener instance = _pool.Allocate();
            if (instance == null)
            {
                instance = new MessageListener();
            }

            return instance;
        }
        
        public static void Release(MessageListener instance)
        {
            if (instance == null) { return; }
            instance.Clear();         
            _pool.Release(instance);
        }

        private void Clear()
        {
            MessageType = string.Empty;
            Filter = string.Empty;
            actionCallback = null;
        }
    }
}