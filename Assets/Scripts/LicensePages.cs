// Texty stránek „O aplikaci / Licence“; Menu je připojí za stránky panelu se zapnutým license_pages.
// Při změně zdrojů uprav i THIRD_PARTY_NOTICES.md a anglickou verzi.

public static class LicensePages
{
    // Vrací stránky; jsou krátké, aby se ve VR vešly na panel.
    public static Menu.Page[] Create() => new[]
    {
        Page("O aplikaci / Licence",
            "Výuková VR aplikace o elektrickém a magnetickém poli.\n\nNa dalších stránkách najdeš licence a zdroje použitého obsahu."),

        // Celý text MIT ze souboru LICENSE-OptimizedRopesAndCables.txt.
        Page("Licence MIT (1/5)",
            "MIT License\n\nCopyright (c) 2024 Ali Rasheed\n\nPermission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the \"Software\"), to deal"),
        Page("Licence MIT (2/5)",
            "in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:"),
        Page("Licence MIT (3/5)",
            "The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software."),
        Page("Licence MIT (4/5)",
            "THE SOFTWARE IS PROVIDED \"AS IS\", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT."),
        Page("Licence MIT (5/5)",
            "IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE."),

        Page("Meta",
            "Modely a animace rukou (Oculus Sample Framework)\n\nCopyright © Meta Platform Technologies, LLC and its affiliates. All rights reserved.\n\nMeta Platform Technologies SDK License:\ndevelopers.meta.com/vr/licenses/oculussdk/"),

        Page("Zdroje (1/3)",
            "Kabel: OptimizedRopesAndCables (upraveno), Ali Rasheed (GogoGaga), MIT\n\nVR interakce, pohyb a ruce: série „How to Make a VR Game in Unity“, Valem Tutorials\nyoutube.com/playlist?list=PLpEoiloH-4eM15HYUXK_2a6rldDDx8FcF"),
        Page("Zdroje (2/3)",
            "Sci-fi Pipes 001: Katsukagi, 3dtextures.me, CC0 1.0\n\nSciFi Brick: AMD GPUOpen MaterialX Library, autor neuveden, licence neověřena\n\nPísmo Liberation Sans: © 2010 Google Corporation, © 2012 Red Hat, Inc., SIL OFL 1.1"),
        Page("Zdroje (3/3)",
            "Unity a balíčky Unity: © Unity Technologies, Unity Companion License\n\nČást obsahu a kódu vznikla s pomocí generativní AI: Claude (Anthropic) a GitHub Copilot."),
    };

    // Zkrácený zápis pro vytvoření stránky.
    static Menu.Page Page(string heading, string body) => new Menu.Page { heading = heading, body = body };
}
