using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace SampleChat.Chat
{
	[Serializable]
	public class ChatMessage
	{
		public string MessageBody
		{
			get;
			set;
		}

		public string UserName
		{
			get;
			set;
		}
        public string UID
        {
            get;
            set;
        }
        public DateTime Date
		{
			get;
			set;
		}

		public ChatMessage()
		{

		}

		public ChatMessage(int id, string messageBody, string userName, DateTime date,string UID)
		{
			this.Id = id;
			this.MessageBody = messageBody;
            string UserId= System.Web.HttpContext.Current.Request.Cookies[ConfigurationManager.AppSettings["UserLoginCookieName"].ToString()]["UserID"];
            if(UID==UserId)
            {
                this.UserName = "Me";
            }
            else
            { 
            this.UserName = userName;
            }

            this.Date = date;
		}

		public int Id
		{
			get;
			set;
		}
	

	}
}
