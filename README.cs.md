# VR Education Electromagnetic App
Aplikace je tvořena v Unity s využitím Unity XR Interaction Toolkit. Skládá se z uvítacího hubu, ve kterém je popis simulace a návod na ovládání, a ze čtyř modulů:
 
### Siločáry kolem kladného náboje
V tomto modulu se hráč podívá, jak se vykreslují siločáry kolem jednoho kladného náboje. Měl by si odnést, že siločáry vedou od kladného náboje a že vedou do všech směrů.
 
### Siločáry vícebodového elektrického pole
Zde již hráč může přidávat kladné a záporné náboje a nastavovat jejich velikost. Následně pozoruje, jak se pole ohýbá kolem různě silných nábojů.
 
### Siločáry kolem magnetu
V této místnosti jsou k dispozici dva magnety, se kterými může hráč manipulovat. Hráč by si měl zapamatovat, že siločáry vedou vně magnetu ze severního pólu k jižnímu a uvnitř pokračují z jižního k severnímu - jsou tedy cyklické.
 
### Siločáry kolem vodiče
Do této místnosti je umístěn vodič, který je vykreslen pomocí Line Rendereru za použití GitHub projektu Optimized Ropes and Cables (viz [Optimized Ropes and Cables](LICENSE-OptimizedRopesAndCables.txt)). S tímto vodičem může hráč manipulovat pomocí 8 úchopů. Kolem vodiče jsou vykresleny magnetické indukční čáry.

## Požadavky
- Meta Quest 2 nebo 3 s ovladači
- Pro sestavení: Unity 6000.6.2f1 s modulem Android Build Support (včetně SDK, NDK a OpenJDK), Git a Git LFS, USB-C kabel
 
## Instalace
 
### Příprava headsetu
1. V mobilní aplikaci Meta Horizon zapni pro headset vývojářský režim (vyžaduje vývojářský účet Meta).
2. Připoj headset k počítači kabelem a v headsetu povol ladění přes USB.
 
### Instalace hotového APK
1. Nainstaluj ADB (součást Android SDK Platform Tools) nebo SideQuest.
2. Spusť `adb install -r <nazev-souboru>.apk`, případně APK nahraj přes SideQuest.
3. V headsetu aplikaci najdeš v knihovně v sekci neznámých zdrojů.
 
### Sestavení ze zdrojového kódu
1. Naklonuj repozitář s Git LFS. Stažení přes „Download ZIP“ nemusí obsahovat textury a modely.
   ```
   git lfs install
   git clone https://github.com/StudentTraineeCenter/vr-eduaction-physics-app.git
   ```
2. Otevři projekt v Unity Hub ve verzi 6000.6.2f1.
3. Ve **File > Build Profiles** vyber profil **Meta Quest** a přepni na něj.
4. Zkontroluj, že je v seznamu scén `Assets/Scenes/SampleScene.unity`.
5. S připojeným headsetem zvol **Build And Run**.
 
### Jak se siločáry počítají
 
### Elektrické pole
Objektu Field Manager jsou přiřazeny všechny náboje, které mají v jedné místnosti spolu interagovat. Skript kolem každého kladného náboje rozmístí počáteční body rovnoměrně po povrchu koule (Fibonacciho rozložení). Počet bodů je úměrný velikosti náboje a nastavenému počtu siločar a vrstev.
 
Z každého bodu skript postupuje po malých krocích pevné délky ve směru intenzity elektrického pole (Eulerova metoda). Intenzita je dána superpozicí polí všech nábojů:
 
$$
\vec{E}(\vec{r}) = \frac{1}{4\pi \epsilon_0}\sum_{j} q_j \frac{\vec{r} - \vec{r}_j}{|\vec{r} - \vec{r}_j|^3},
$$
 
kde $q_j$ je náboj a $\vec{r}_j$ jeho poloha. Konstanta $\frac{1}{4 \pi \epsilon_0}$ je ve skriptu vynechána, protože na tvar siločar nemá vliv.
 
Trasování skončí blízko záporného náboje, v místě s téměř nulovým polem nebo po dosažení maximálního počtu kroků. Body se vykreslí pomocí Line Rendereru. Při změně polohy nebo velikosti náboje se čáry přepočítají.
 
### Magnet
Magnet ve třetím modulu je modelován dvěma opačnými náboji uvězněnými v kvádru, které nemohou měnit vzájemnou polohu.
 
### Magnetické pole vodiče
Magnetické pole kolem vodiče je počítáno obdobně jako u pole kolem náboje. Vodič je rozdělen na jednotlivé úseky a u každého se uloží střed $\vec{r}_i$ a vektor délky úseku $d\vec{l}_i$. Následně pro každý bod $\vec{r}$ počítá magnetickou indukci součtem příspěvků všech úseků $i$, numerickou aproximací Biotova-Savartova zákona (čáry se trasují metodou Runge-Kutta 4. řádu):
 
$$
\vec{B}(\vec{r}) \approx \frac{\mu_0}{4\pi}I \sum_{i} \frac{d\vec{l}_i \times (\vec{r} - \vec{r}_i)}{|\vec{r} - \vec{r}_i|^3},
$$
 
kde $\frac{\mu_0}{4\pi} \approx 10^{-7}\ \mathrm{T \cdot m \cdot A^{-1}}$ je konstanta úměrnosti, ve které $\mu_0$ je permeabilita vakua a $I$ je proud.
 
## Zjednodušení modelu
- Siločáry jsou jen vybrané křivky. Pole existuje i v prostoru mezi nimi.
- Numerický výpočet po krocích má chybu, která se podél čáry sčítá.
- Elektrické siločáry se trasují jen od kladných nábojů. Samotné záporné náboje se proto nezobrazí.
- Model magnetu pomocí dvou „magnetických nábojů“ přibližuje pole jen vně magnetu. Skutečné indukční čáry pokračují uvnitř od jižního pólu k severnímu a tvoří uzavřené křivky. Simulace je uvnitř nepočítá, jen spojí konec čáry se začátkem úsečkou.
- Vodič je konečný úsek bez zbytku elektrického obvodu.
 
## Licence a zdroje
 
Licence a zdroje třetích stran jsou uvedené v [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
 
## Licenses and sources
 
Third-party licenses and sources are listed in [THIRD_PARTY_NOTICES.en.md](THIRD_PARTY_NOTICES.en.md).
 