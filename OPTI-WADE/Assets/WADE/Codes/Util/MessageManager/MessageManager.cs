using System.Collections.Generic;
using UnityEngine;

namespace Forrest.Codes.Util.MessageManager
{
    /// <summary>
    ///  delegate for msg 
    /// </summary>
    public delegate void MsgAction(IMessage message);
   
    /// <summary>
    ///  Message Manager
    /// </summary>
    public class MessageManager 
    {
        public static int FrameIndex = 0;
        public static int receiverType { get; } = MessageReceiverType.NAME;
        public static bool isReportUnhandledMsg = false;
        public static MsgAction NotHandledAction = null;

        /// <summary>
        /// message list being held in the pool
        /// </summary>
        private static List<IMessage> _messages = new List<IMessage>();
        public static List<IMessage> Messages
        {
            get => _messages;
            set => _messages = value;
        }


        private static Dictionary<string, Dictionary<string, MsgAction>> _messageActions =
            new Dictionary<string, Dictionary<string, MsgAction>>();
        public static Dictionary<string, Dictionary<string, MsgAction>> MessageActions => _messageActions;

        private static List<MessageListener> _listenersAdds = new List<MessageListener>();
        private static List<MessageListener> _listenersRemoves = new List<MessageListener>();

        

        // public static  
        public static void Update()
        {
            
        }


        public static void ClearMessages()
        {
           _messages.Clear(); 
        }

        public static void ClearListeners()
        {
            _messageActions.Clear();
            _listenersAdds.Clear();
            _listenersRemoves.Clear();
        }

        
        /// <summary>
        ///  Global Listener
        /// </summary>
        /// <param name="msgType"></param>
        /// <param name="filter"></param>
        /// <param name="callback"></param>
        /// <param name="isImmediate"></param>
        public static void AddListener(string msgType, string filter, MsgAction callback, bool isImmediate)
        {
            MessageListener lListener = MessageListener.Allocate();
            lListener.MessageType = msgType;
            lListener.Filter = filter;
            lListener.actionCallback = callback;

            if (isImmediate)
            {
                AddListener(lListener);
            }
            else
            {
                _listenersAdds.Add(lListener);
            }
        }
        
        public static void AddListener(string msgType, MsgAction callback)
        {
            AddListener(msgType,"",callback,false);
        }
        public static void AddListener(string msgType, MsgAction callback, bool isImmediate)
        {
            AddListener(msgType,"",callback,isImmediate);
        }
        /// <summary>
        ///  sp
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="msgType"></param>
        /// <param name="callback"></param>
        public static void AddListener(UnityEngine.Object owner, string msgType, MsgAction callback)
        {
            AddListener(owner, msgType, callback, false);
        }
        
        public static void AddListener(UnityEngine.Object owner, string msgType, MsgAction callback,bool isImmediate)
        {
            if (owner == null)
            {
                AddListener(msgType, "", callback, isImmediate);
            } 
            else if (receiverType == MessageReceiverType.NAME)
            {
                if (owner is UnityEngine.Object)
                {
                    AddListener(msgType, ((UnityEngine.Object)owner).name, callback, isImmediate);
                }
            }
            else if (receiverType == MessageReceiverType.TAG)
            {
                if (owner is GameObject)
                {
                    AddListener(msgType, ((GameObject)owner).tag, callback, isImmediate);
                }
            }
            else
            {
                AddListener(msgType, "", callback, isImmediate);
            }
        }
        
        /// <summary>
        ///  Internal message listener
        /// </summary>
        /// <param name="listener"></param>
        private static void AddListener(MessageListener listener)
        {
            Dictionary<string, MsgAction> callbackDictionary = null;

            // First check if we know about the message type
            if (_messageActions.ContainsKey(listener.MessageType))
            {
                callbackDictionary = _messageActions[listener.MessageType];
            }
            // If we don't know about the message type, add it
            else if (!_messageActions.ContainsKey(listener.MessageType))
            {
                callbackDictionary = new Dictionary<string, MsgAction>();
                _messageActions.Add(listener.MessageType, callbackDictionary);
            }

            // Check if we know about the owner, then add the handler
            if (callbackDictionary != null && !callbackDictionary.ContainsKey(listener.Filter))
            {
                callbackDictionary.Add(listener.Filter, null);
            }

            if (callbackDictionary != null) callbackDictionary[listener.Filter] += listener.actionCallback;

            MessageListener.Release(listener);
        }
    }
}
