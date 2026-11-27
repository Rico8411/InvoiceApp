using InvoiceApp.Models;
namespace InvoiceApp
{
    internal static class CurrentUser
    {
        public static User User { get; private set; }
        public static bool IsAuthenticated { get { return User != null; } }
        public static void Set(User user) { User = user; }
        public static void Clear() { User = null; }
    }
}
