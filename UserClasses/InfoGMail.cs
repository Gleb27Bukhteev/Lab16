using Lab16.UserClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab16.UserClasses
{
   public class InfoGMail : InfoEmail
    {
        public InfoGMail(StringPair emailAdressTo, string subject, string body)
            :base(emailAdressTo, subject, body)
        {
            SmtpClientAdress = "smtp.google.com";

            EmailAdressFrom = new StringPair("glebbukhteev@gmail.com", "Бухтеев Глеб Викторович");

            EmailPassword = "пароль";
            Port = 587;

        }
    }
}
