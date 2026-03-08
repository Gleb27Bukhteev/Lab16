using Lab16.UserClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab16.UserClasses
{
   public class InfoMailRu : InfoEmail
   {
       public InfoMailRu(StringPair emailAdressTo, string subject, string body)
                : base (emailAdressTo, subject, body)
        {
            SmtpClientAdress = "smtp.mail.ru";

            EmailAdressFrom = new StringPair("jajojotaro@mail.ru", "Николаев Даниил Алексеевич");

            EmailPassword = "SECRET";

            Port = -1;
        }
   }
}
