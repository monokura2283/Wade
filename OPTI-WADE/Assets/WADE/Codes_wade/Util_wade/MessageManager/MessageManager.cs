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

        /// <summary>
        ///  create a new gameobject as tick
        /// </summary>
        private static MessageManagerMono messageManagerMono = (new GameObject("MessageManager")).AddComponent<MessageManagerMono>();
        /// <summary>
        ///  check each frame if send messages
        /// </summary>
        public static void Update()
        {
            for (int i = 0; i < _messages.Count; i++)
            {
                var message = _messages[i];
                
                if (message.Delay == MessageDelayType.NEXT_UPDATE)
                {
                    if (message.FrameIndex < FrameIndex)
                    {
                        message.Delay = MessageDelayType.IMMEDIATE;
                    }
                }  else
                {
                    // Reduce the delay
                    message.Delay -= Time.deltaTime;
                    if (message.Delay < 0)
                    {
                        message.Delay = MessageDelayType.IMMEDIATE;
                    }
                }
                
                if (!message.IsSent && message.Delay == MessageDelayType.IMMEDIATE)
                {
                    SendMessage(message, true);
                }
            }
            
            // Remove sent messages
            for (int i = _messages.Count - 1; i >= 0; i--)
            {
                IMessage lMessage = _messages[i];
                if (lMessage.IsSent || lMessage.IsHandled)
                {
                    _messages.RemoveAt(i);

                    // If a message is handled (done being processed),
                    // we'll release it for reuse.
                    if (lMessage.IsHandled)
                    {
                        lMessage.Release();
                    }
                }
            }
            
            // Remove listeners
            for (int i = _listenersRemoves.Count - 1; i >= 0; i--)
            {
                RemoveListener(_listenersRemoves[i]);
            }
            _listenersRemoves.Clear();
            // Add Listeners
            for (int i = _listenersAdds.Count - 1; i >= 0; i--)
            {
                AddListener(_listenersAdds[i]);
            }
            _listenersAdds.Clear();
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

        #region Add Listener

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

        #endregion

        #region Remove Listener
  public static void RemoveListener(string msgType, MsgAction callback)
        {
            RemoveListener(msgType, "", callback, false);
        }
        
        public static void RemoveListener(string msgType, MsgAction callback, bool isImmediate)
        {
            RemoveListener(msgType, "", callback, isImmediate);
        }
        
        public static void RemoveListener(UnityEngine.Object rOwner, string msgType, MsgAction callback)
        {
            RemoveListener(rOwner, msgType, callback, false);
        }
        
        public static void RemoveListener(UnityEngine.Object rOwner, string msgType, MsgAction callback, bool isImmediate)
        {
            // If there is no owner, setup a general listener
            if (rOwner == null)
            {
                RemoveListener(msgType, "", callback, isImmediate);
            }
            // Depending on how the dispatcher is setup, use the name
            else if (receiverType == MessageReceiverType.NAME)
            {
                if (rOwner is UnityEngine.Object)
                {
                    RemoveListener(msgType, ((UnityEngine.Object)rOwner).name, callback, isImmediate);
                }
            }
            // Depending on how the dispatcher is setup, use the tag
            else if (receiverType == MessageReceiverType.TAG)
            {
                if (rOwner is GameObject)
                {
                    RemoveListener(msgType, ((GameObject)rOwner).tag, callback, isImmediate);
                }
            }
            // Use a general listener
            else
            {
                RemoveListener(msgType, "", callback, isImmediate);
            }
        }
        
        public static void RemoveListener(string msgType, string filter, MsgAction callback)
        {
            RemoveListener(msgType, filter, callback, false);
        }

        public static void RemoveListener(string msgType, string filter, MsgAction callback, bool isImmediate)
        {
            // Post for clean up outside of any processing loops
            MessageListener lListener = MessageListener.Allocate();
            lListener.MessageType = msgType;
            lListener.Filter = filter;
            lListener.actionCallback = callback;

            if (isImmediate)
            {
                RemoveListener(lListener);
                //MessageListenerDefinition.Release(lListener);
            }
            else
            {
                _listenersRemoves.Add(lListener);
            }
        }
        
        private static void RemoveListener(MessageListener rListener)
        {
            if (_messageActions.ContainsKey(rListener.MessageType))
            {
                if (_messageActions[rListener.MessageType].ContainsKey(rListener.Filter))
                {
                    // Test if we have listeners assigned
                    if (_messageActions[rListener.MessageType][rListener.Filter] != null && rListener.actionCallback != null)
                    {
                        _messageActions[rListener.MessageType][rListener.Filter] -= rListener.actionCallback;
                    }

                    // TT 2/18 - If removing the handler leaves no handlers left, remove the filter
                    if (_messageActions[rListener.MessageType][rListener.Filter] == null)
                    {
                        _messageActions[rListener.MessageType].Remove(rListener.Filter);
                    }

                    // TT 2/18 - If removing the filter leaves no filters left, remove the message type
                    if (_messageActions[rListener.MessageType].Count == 0)
                    {
                        _messageActions.Remove(rListener.MessageType);
                    }
                }
            }

            // Release the definition
            MessageListener.Release(rListener);
        }
        

        #endregion
        
        
        public static void SendMessage(string msgType, float delay = 0f)
        {
            // Create the message
            Message lMessage = Message.Allocate();
            lMessage.Sender = null;
            lMessage.Receiver = "";
            lMessage.Type = msgType;
            lMessage.Data = null;
            lMessage.Delay = delay;

            // Send it or store it
            SendMessage(lMessage);

            // Free up the message since we created it
            if (delay == MessageDelayType.IMMEDIATE) { lMessage.Release(); }
        }
        
        
        public static void SendMessageData(string msgType, object data, float delay = 0f)
        {
            // Create the message
            Message lMessage = Message.Allocate();
            lMessage.Sender = null;
            lMessage.Receiver = "";
            lMessage.Type = msgType;
            lMessage.Data = data;
            lMessage.Delay = delay;

            // Send it or store it
            SendMessage(lMessage);

            // Free up the message since we created it
            if (delay == MessageDelayType.IMMEDIATE) { lMessage.Release(); }
        }

        
        public static void SendMessage(string msgType, string filter, float delay = 0f)
        {
            // Create the message
            Message lMessage = Message.Allocate();
            lMessage.Sender = null;
            lMessage.Receiver = filter;
            lMessage.Type = msgType;
            lMessage.Data = null;
            lMessage.Delay = delay;

            // Send it or store it
            SendMessage(lMessage);

            // Free up the message since we created it
            if (delay == MessageDelayType.IMMEDIATE) { lMessage.Release(); }
        }
        
        public static void SendMessage(object sender, string msgType, object data, float delay)
        {
            // Create the message
            Message lMessage = Message.Allocate();
            lMessage.Sender = sender;
            lMessage.Receiver= "";
            lMessage.Type = msgType;
            lMessage.Data = data;
            lMessage.Delay = delay;

            // Send it or store it
            SendMessage(lMessage);

            // Free up the message since we created it
            if (delay == MessageDelayType.IMMEDIATE) { lMessage.Release(); }
        }
        
        public static void SendMessage(object sender, object receiver, string msgType, object data, float delay)
        {
            // Create the message
            Message lMessage = Message.Allocate();
            lMessage.Sender = sender;
            lMessage.Receiver = (receiver != null ? receiver : "");
            lMessage.Type = msgType;
            lMessage.Data = data;
            lMessage.Delay = delay;

            // Send it or store it
            SendMessage(lMessage);

            // Free up the message since we created it
            if (delay == MessageDelayType.IMMEDIATE) { lMessage.Release(); }
        }
        
        
        public static void SendMessage(object sender, string receiver, string msgType, object data, float delay)
        {
            // Create the message
            var message = Message.Allocate();
            message.Sender = sender;
            message.Receiver = receiver;
            message.Type = msgType;
            message.Data = data;
            message.Delay = delay;

            // Send it or store it
            SendMessage(message);

            // Free up the message since we created it
            if (delay == MessageDelayType.IMMEDIATE) { message.Release(); }
        }
      
           public static void SendMessage(IMessage message, bool isSetUnhandledToHandled = false)
        {
            if (message == null) { return; }

            bool reportMissingRecipient = true;

            // Use the ID of the message as the default type
            if (message.Type.Length == 0 && message.ID != 0)
            {
                message.Type = message.ID.ToString();
            }

            // Hold the message for the delay or the next frame (< 0)
            if (message.Delay > 0 || message.Delay < 0)
            {
                if (!_messages.Contains(message))
                {
                    message.FrameIndex = FrameIndex;
                    _messages.Add(message);
                }

                reportMissingRecipient = false;
            }
            // Send the message now if there are handlers
            else if (_messageActions.ContainsKey(message.Type))
            {
                // Get handlers for the message type
                Dictionary<string, MsgAction> messageAction = _messageActions[message.Type];

                // Process the results of the solve. We use the enumerator to
                // avoid garbage from the ForEach
                Dictionary<string, MsgAction>.Enumerator lEnumerator = messageAction.GetEnumerator();
                while (lEnumerator.MoveNext())
                {
                    string lFilter = lEnumerator.Current.Key;

                    // If there are no listeners left, flag the entries for removal
                    if (messageAction[lFilter] == null)
                    {
                        RemoveListener(message.Type, lFilter, null);
                        continue;
                    }

                    // Send to anyone listening to all filters
                    if (lFilter == "")
                    {
                        message.IsSent = true;
                        messageAction[lFilter](message);

                        reportMissingRecipient = false;
                    }
                    // Check if we are filtering by name (with an object)
                    else if (receiverType == MessageReceiverType.NAME && message.Receiver is UnityEngine.Object)
                    {
                        if (lFilter.ToLower() == ((UnityEngine.Object)message.Receiver).name.ToLower())
                        {
                            message.IsSent = true;
                            messageAction[lFilter](message);

                            reportMissingRecipient = false;
                        }
                    }
                    // Check if we are filtering by tag (with an object)
                    else if (receiverType == MessageReceiverType.TAG && message.Receiver is UnityEngine.GameObject)
                    {
                        if (lFilter.ToLower() == ((UnityEngine.GameObject)message.Receiver).tag.ToLower())
                        {
                            message.IsSent = true;
                            messageAction[lFilter](message);

                            reportMissingRecipient = false;
                        }
                    }
                    // If we have a string as the recipient, just test it
                    else if (message.Receiver is string)
                    {
                        if (lFilter.ToLower() == ((string)message.Receiver).ToLower())
                        {
                            message.IsSent = true;
                            messageAction[lFilter](message);

                            reportMissingRecipient = false;
                        }
                    }
                }
            }

            // If we were unable to send the message, we may need to report it
            if (reportMissingRecipient)
            {
                if (isReportUnhandledMsg)
                {
                    if (NotHandledAction == null)
                    {
#if UNITY_EDITOR
                        Debug.LogWarning("MessageDispatcher: Unhandled Message of type " + message.Type);
#endif
                    }
                    else
                    {
                        NotHandledAction(message);
                    }
                }

                // Flag the message as handled so we can remove it
                if (!message.IsHandled) { message.IsHandled = isSetUnhandledToHandled; }
            }
        }
    }
}
