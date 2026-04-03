using System;
using System.Globalization;
using System.IO;
using Engine;
using Game;
using RuthlessConquest;
using StringReader = Game.IContentReader.StringReader;

namespace RuthlessConquestServer {
    class Program {
        static void Main(string[] args) {
            try {
                ContentManager.Initialize();
                ContentManager.AddContentReader(new StringReader());
                foreach (string path in Directory.EnumerateFiles("Assets/RCNames")) {
                    ContentInfo contentInfo = new($"RCNames/{Path.GetFileName(path)}");
                    MemoryStream memoryStream = new();
                    using (FileStream stream = File.OpenRead(path)) {
                        stream.CopyTo(memoryStream);
                        contentInfo.SetContentStream(memoryStream);
                        ContentManager.Add(contentInfo);
                    }
                }
                LanguageControl.LoadEnglishJson(File.OpenRead("Assets/Lang/en-US.json"));
                if (CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "zh") {
                    LanguageControl.loadJson(File.OpenRead("Assets/Lang/zh-CN.json"));
                }
                else {
                    LanguageControl.jsonNode = LanguageControl.englishJsonNode;
                }
                LanguageControl.SetUsual();
                _ = new Server(true, false);
            }
            catch (Exception ex) {
                Log.Error(ex.Message);
            }
        }
    }
}