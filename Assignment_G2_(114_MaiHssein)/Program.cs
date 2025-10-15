using Assignment_G2__114_MaiHssein_.Q2;
using Assignment_G2__114_MaiHssein_.Q3;

namespace Assignment_G2__114_MaiHssein_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            Circle c = new Circle(5);
            c.DisplayShapeInfo();

            Rectangle r = new Rectangle(10, 4);
            r.DisplayShapeInfo();

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
            #endregion

            IAuthenticationService authService = new BasicAuthenticationService();

            bool isAuth = authService.AuthenticateUser("Mai", "1234");
            Console.WriteLine($"Authenticated: {isAuth}");

            bool isAuthorized = authService.AuthorizeUser("Mai", "Admin");
            Console.WriteLine($"Authorized: {isAuthorized}");

            Console.ReadKey();


            /////////////////////////////////////////////////////////
            ///
            INotificationService email = new EmailNotificationService();
            INotificationService sms = new SmsNotificationService();
            INotificationService push = new PushNotificationService();

            email.SendNotification("mai@gmail.com", "Welcome to the system!");
            sms.SendNotification("+201000000000", "Your code is 1234");
            push.SendNotification("Mai", "You have a new message!");

            Console.ReadKey();


        }
    }
}
