namespace SocialDBViewer.Presentation.Views;

using SocialDBViewer.Application.Features.UserContext.Dtos;

public class UserView
{
    public void Display(UserContextDto context)
    {
        PrintSection("ИНФОРМАЦИЯ О ПОЛЬЗОВАТЕЛЕ", ConsoleColor.DarkBlue, () =>
        {
            if (context.User is null)
            {
                return;
            }

            var age = DateTime.Today.Year - context.User.DateOfBirth.Year;
            if (context.User.DateOfBirth > DateTime.Today.AddYears(-age))
            {
                age--;
            }

            Console.WriteLine($"Привет, {context.User.Name.Full}!");
            Console.WriteLine($"Возраст: {age} лет");
            Console.WriteLine($"Последний визит: {context.User.LastVisit:dd.MM.yyyy HH:mm}");
        });

        PrintSection("ДРУЗЬЯ", ConsoleColor.DarkGreen, () =>
        {
            Console.WriteLine($"Всего друзей: {context.Friends.Count}");
            foreach (var f in context.Friends)
            {
                Console.WriteLine($"  • {f.Name} {(f.Online ? "🟢" : "⚫")}");
            }
        });

        PrintList("ДРУЗЬЯ ОНЛАЙН", context.OnlineFriends, ConsoleColor.Green);
        PrintList("ПОДПИСЧИКИ", context.Subscribers, ConsoleColor.Yellow);
        PrintList("НОВЫЕ ЗАЯВКИ В ДРУЗЬЯ", context.FriendshipOffers, ConsoleColor.Magenta);

        PrintSection("ЛЕНТА НОВОСТЕЙ", ConsoleColor.DarkCyan, () =>
        {
            Console.WriteLine($"Новых записей: {context.News.Count}");
            foreach (var n in context.News)
            {
                Console.WriteLine();
                Console.WriteLine($"{n.AuthorName}:");
                Console.WriteLine($"  {n.Text}");
                Console.WriteLine($"  ♥ {n.Likes.Count}");
            }
        });
    }

    private static void PrintSection(string title, ConsoleColor bg, Action action)
    {
        Console.BackgroundColor = bg;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"\n  === {title} ===");
        Console.ResetColor();
        Console.WriteLine();
        action();
        Console.WriteLine();
    }

    private static void PrintList(string title, List<UserInfoDto> items, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine($"\n{title} ({items.Count}):");
        Console.ResetColor();

        if (items.Count == 0)
        {
            Console.WriteLine("  — пусто —");
            return;
        }

        foreach (var item in items)
        {
            Console.WriteLine($"  • {item.Name} {(item.Online ? "🟢" : "⚫")}");
        }
    }
}
