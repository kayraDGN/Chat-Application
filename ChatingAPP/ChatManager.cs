using System;
using System.Collections.Generic;

namespace ChatingAPP
{
    public static class ChatManager
    {
        private static List<Message> sharedMessages = new List<Message>();
        private static List<ChatForm> openForms = new List<ChatForm>();

        public static void AddMessage(Message message)
        {
            sharedMessages.Add(message);
            
            // Tüm açık formlara mesajı gönder
            foreach (ChatForm form in openForms)
            {
                if (form != null && !form.IsDisposed)
                {
                    form.UpdateMessageDisplay();
                }
            }
        }

        public static List<Message> GetMessages()
        {
            return new List<Message>(sharedMessages);
        }

        public static void ClearMessages()
        {
            sharedMessages.Clear();
            
            // Tüm açık formları güncelle
            foreach (ChatForm form in openForms)
            {
                if (form != null && !form.IsDisposed)
                {
                    form.UpdateMessageDisplay();
                }
            }
        }

        public static void RegisterForm(ChatForm form)
        {
            if (!openForms.Contains(form))
            {
                openForms.Add(form);
            }
        }

        public static void UnregisterForm(ChatForm form)
        {
            openForms.Remove(form);
        }
    }
}
