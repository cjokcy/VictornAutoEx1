using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace ArrkAutoExercise.Config
{
    public static class ConfigReader
    {
        private static IConfigurationRoot config;

        static ConfigReader()
        {
            config = new ConfigurationBuilder()
               .SetBasePath(AppContext.BaseDirectory)
               .AddJsonFile("Config/appsettings.json", optional: false, reloadOnChange: true)
               .Build();
        }

        public static string? BaseUrl => config["TestSettings:BaseUrl"];
        public static string? Username => config["TestSettings:Username"];
        public static string? Password => config["TestSettings:Password"];
        public static string? TestDataPath => config["TestSettings:TestDataPath"];
        public static string? LoggedInUserText => config["TestSettings:LoggedInUserText"]; 
    }
}
