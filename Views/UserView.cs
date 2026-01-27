namespace SocialDB.Views
{
    using System;
    using SocialDB.Models;

    public class UserView
    {
        public void Display(UserContext userContext)
        {
            DisplaySection(
                "ИНФОРМАЦИЯ О ПОЛЬЗОВАТЕЛЕ",
                () => DisplayUserInfo(userContext),
                ConsoleColor.DarkBlue);

            DisplaySection(
                "ДРУЗЬЯ",
                () => DisplayFriends(userContext),
                ConsoleColor.DarkGreen);

            DisplayUserList("ДРУЗЬЯ ОНЛАЙН", userContext.OnlineFriends, ConsoleColor.DarkGreen);
            DisplayUserList("ПОДПИСЧИКИ", userContext.Subscribers, ConsoleColor.DarkYellow);
            DisplayUserList("НОВЫЕ ПРЕДЛОЖЕНИЯ ДРУЖБЫ", userContext.FriendshipOffers, ConsoleColor.DarkMagenta);

            DisplaySection(
                "ЛЕНТА НОВОСТЕЙ",
                () => DisplayNews(userContext),
                ConsoleColor.DarkCyan);
        }

        private void DisplaySection(string title, Action content, ConsoleColor backgroundColor)
        {
            Console.BackgroundColor = backgroundColor;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"=== {title.ToUpper()} ===");
            Console.ResetColor();
            Console.WriteLine();

            content?.Invoke();
            Console.WriteLine();
        }

        private void DisplayUserList(string title, List<UserInformation> users, ConsoleColor color)
        {
            DisplaySection(title, () => DisplayUserListContent(users), color);
        }

        private void DisplayUserListContent(List<UserInformation> users)
        {
            Console.WriteLine($"Количество: {users.Count}");
            foreach (var user in users)
            {
                Console.WriteLine($"- {user.Name}");
            }
        }

        private void DisplayUserInfo(UserContext userContext)
        {
            if (userContext.User == null)
            {
                return;
            }

            var user = userContext.User;
            var today = DateTime.Today;
            var age = today.Year - user.DateOfBirth.Year;

            if (user.DateOfBirth.Date > today.AddYears(-age))
            {
                age--;
            }

            Console.WriteLine($"Привет, {user.Name}!");
            Console.WriteLine($"Возраст: {age} лет");
            Console.WriteLine($"Последний визит: {user.LastVisit:dd.MM.yyyy HH:mm}");
        }

        private void DisplayFriends(UserContext userContext)
        {
            Console.WriteLine($"Количество друзей: {userContext.Friends.Count}");
            foreach (var friend in userContext.Friends)
            {
                Console.WriteLine($"- {friend.Name} {(friend.Online ? "🟢 онлайн" : "⚫ офлайн")}");
            }
        }

        private void DisplayNews(UserContext userContext)
        {
            Console.WriteLine($"Количество новых сообщений: {userContext.News.Count}");
            foreach (var news in userContext.News)
            {
                Console.WriteLine($"{news.AuthorName}: {news.Text}");
                Console.WriteLine($"{news.Likes.Count} лайков");
                Console.WriteLine();
            }
        }
    }
}
