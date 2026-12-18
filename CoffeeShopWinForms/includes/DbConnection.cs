using System.Configuration;

namespace CoffeeShopWinForms
{
    public static class DbConnection
    {
        public static string ConnStr
        {
            get
            {
                ConnectionStringSettings cfg = ConfigurationManager.ConnectionStrings["CoffeeShopDb"];
                if (cfg != null && !string.IsNullOrWhiteSpace(cfg.ConnectionString))
                {
                    return cfg.ConnectionString;
                }
                return @"Data Source=.;Initial Catalog=CoffeeShopDb;Integrated Security=True";
            }
        }
    }

    public static class PhienDangNhap
    {
        public static int UserId = 0;
        public static string Username = "";
        public static string FullName = "";
        public static string Role = "";
        public static int SessionId = 0;

        public static void DangXuat()
        {
            UserId = 0;
            Username = "";
            FullName = "";
            Role = "";
            SessionId = 0;
        }
    }
}
