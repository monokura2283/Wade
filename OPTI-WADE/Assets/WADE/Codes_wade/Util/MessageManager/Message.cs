using Forrest.Codes.Util.Core.Collection;

namespace Forrest.Codes.Util.MessageManager
{
    public class Message:IMessage
    {
        public int ID { get; set; }
        public object Data { get; set; }
        public string Type { get; set; }
        public object Sender { get; set; }
        public object Receiver { get; set; }
        public float Delay { get; set; }
        public bool IsSent { get; set; }
        public bool IsHandled { get; set; }
        public int FrameIndex { get; set; }
        public void Clear()
        {
            Type = "";
            Sender = null;
            Receiver = null;
            ID = 0;
            Data = null;
            IsSent = false;
            IsHandled = false;
            Delay = 0.0f;
        }

        public void Release()
        {
            Clear();
            IsSent = true;
            IsHandled = true;
            if (this is Message)
            {
                _pool.Release(this);
            }
        }
        
        
        
        private static ObjectPool<Message> _pool = new ObjectPool<Message>(40, 10);
        
        public static Message Allocate()
        {
            // Grab the next available object
            Message instance = _pool.Allocate();

            // Reset the sent flags. We do this so messages are flagged as 'completed'
            // by default.
            instance.IsSent = false;
            instance.IsHandled = false;

            // For this type, guarentee we have something
            // to hand back tot he caller
            if (instance == null) { instance = new Message(); }
            return instance;
        }
        
        public static void Release(Message instance)
        {
            if (instance == null) { return; }

            // Reset the sent flags. We do this so messages are flagged as 'completed'
            // and removed by default.
            instance.IsSent = true;
            instance.IsHandled = true;

            // Make it available to others.
            _pool.Release(instance);
        }
        
        public static void Release(IMessage instance)
        {
            if (instance == null) { return; }

            // We should never release an instance unless we're
            // sure we're done with it. So clearing here is fine
            instance.Clear();

            // Reset the sent flags. We do this so messages are flagged as 'completed'
            // and removed by default.
            instance.IsSent = true;
            instance.IsHandled = true;

            // Make it available to others.
            if (instance is Message)
            {
                _pool.Release((Message)instance);
            }
        }
    }
}