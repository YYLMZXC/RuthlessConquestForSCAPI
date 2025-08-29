using Game;

namespace RuthlessConquest {
    public static class Names {
        public static string Prefixes => ContentManager.Get<string>("RCNames/Prefixes");

        public static string Adjectives => ContentManager.Get<string>("RCNames/Adjectives");

        public static string Nouns => ContentManager.Get<string>("RCNames/Nouns");

        public static string Forbidden => ContentManager.Get<string>("RCNames/Forbidden");

        public static string ForbiddenAnywhere => ContentManager.Get<string>("RCNames/ForbiddenAnywhere");
    }
}