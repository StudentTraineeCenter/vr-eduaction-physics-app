# VR Education Electromagnetic App
*English version below.*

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
 
Vlastní kód projektu je dostupný pod licencí MIT (viz [LICENSE](LICENSE)). Licence MIT platí jen pro tento vlastní kód. Na obsah třetích stran se vztahují licence uvedené v [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md), kde jsou i jeho zdroje.

---


# VR Education Electromagnetic App

The application is developed in Unity using the Unity XR Interaction Toolkit. It consists of a welcome hub containing a description of the simulation and instructions on how to use the controls, and four modules:

### Electric Field Lines Around a Positive Charge
In this module, the player can observe how electric field lines are drawn around a single positive charge. The key takeaway should be that electric field lines originate from a positive charge and extend in all directions.

### Electric Field Lines of Multiple Point Charges
Here, the player can add positive and negative charges and adjust their magnitudes. They can then observe how the electric field bends around charges of different strengths.

### Magnetic Field Lines Around a Magnet
Two magnets are available in this room for the player to manipulate. The player should remember that magnetic field lines run from the north pole to the south pole outside the magnet, and continue from the south pole to the north pole inside it — forming closed loops.

### Magnetic Field Lines Around a Wire
A wire is placed in this room and rendered using a Line Renderer with the help of the GitHub project Optimized Ropes and Cables (see [Optimized Ropes and Cables](LICENSE-OptimizedRopesAndCables.txt)). The player can manipulate the wire using 8 grab points. Magnetic field lines are rendered around the wire.

## Requirements
- Meta Quest 2 or 3 with controllers
- For building: Unity 6000.6.2f1 with Android Build Support module (including SDK, NDK, and OpenJDK), Git and Git LFS, USB-C cable

## Installation

### Headset Preparation
1. Enable Developer Mode for the headset in the Meta Horizon mobile app (requires a Meta developer account).
2. Connect the headset to your computer using a cable and allow USB debugging in the headset.

### Installing the Pre-built APK
1. Install ADB (included in Android SDK Platform Tools) or SideQuest.
2. Run `adb install -r <filename>.apk`, or upload the APK using SideQuest.
3. On the headset, you can find the application in the library under the Unknown Sources section.

### Building from Source
1. Clone the repository using Git LFS. Downloading via "Download ZIP" may not include textures and models.
   ```
   git lfs install
   git clone https://github.com/StudentTraineeCenter/vr-eduaction-physics-app.git
   ```
2. Open the project in Unity Hub using version 6000.6.2f1.
3. Under **File > Build Profiles**, select the **Meta Quest** profile and switch to it.
4. Make sure `Assets/Scenes/SampleScene.unity` is included in the scene list.
5. With the headset connected, select **Build And Run**.

### How the Field Lines Are Calculated

### Electric Field
All charges that are supposed to interact within a room are assigned to the Field Manager object. The script distributes starting points evenly across the surface of a sphere around each positive charge (using Fibonacci sphere sampling). The number of points is proportional to the charge magnitude and the configured number of field lines and layers.

Starting from each point, the script advances in small steps of fixed length in the direction of the electric field intensity (Euler's method). The field intensity is determined by the superposition of the fields generated by all charges:

$$
\vec{E}(\vec{r}) = \frac{1}{4\pi \epsilon_0}\sum_{j} q_j \frac{\vec{r} - \vec{r}_j}{|\vec{r} - \vec{r}_j|^3},
$$

where $q_j$ is the charge and $\vec{r}_j$ is its position. The constant $\frac{1}{4 \pi \epsilon_0}$ is omitted in the script because it does not affect the shape of the field lines.

Tracing stops near a negative charge, at a point where the field is almost zero, or when the maximum number of steps is reached. The points are rendered using a Line Renderer. Whenever the position or magnitude of a charge changes, the field lines are recalculated.

### Magnet
The magnet in the third module is modeled using two opposite charges enclosed within a cuboid, which cannot change their relative positions.

### Magnetic Field Around a Wire
The magnetic field around the wire is calculated similarly to the field around a charge. The wire is divided into individual segments, and for each segment, its midpoint $\vec{r}_i$ and length vector $d\vec{l}_i$ are stored. The magnetic flux density at each point $\vec{r}$ is then calculated as the sum of the contributions from all segments $i$, using a numerical approximation of the Biot-Savart law (the field lines are traced using the fourth-order Runge-Kutta method):

$$
\vec{B}(\vec{r}) \approx \frac{\mu_0}{4\pi}I \sum_{i} \frac{d\vec{l}_i \times (\vec{r} - \vec{r}_i)}{|\vec{r} - \vec{r}_i|^3},
$$

where $\frac{\mu_0}{4\pi} \approx 10^{-7}\ \mathrm{T \cdot m \cdot A^{-1}}$ is the proportionality constant, $\mu_0$ is the vacuum permeability, and $I$ is the electric current.

## Model Simplifications
- Field lines are only selected curves. The field also exists in the space between them.
- Numerical step-by-step calculations introduce errors that accumulate along the field line.
- Electric field lines are traced only from positive charges. Therefore, negative charges on their own are not displayed.
- The magnet model using two "magnetic charges" only approximates the field outside the magnet. In reality, magnetic field lines continue inside the magnet from the south pole to the north pole, forming closed loops. The simulation does not calculate the field inside the magnet; instead, it simply connects the end of a field line to its starting point with a straight line segment.
- The wire is a finite segment without the rest of the electrical circuit.
 
## Licenses and sources
 
The project's own code is available under the MIT License (see [LICENSE](LICENSE)). The MIT License applies only to this original code. Third-party content is covered by the licenses listed in [THIRD_PARTY_NOTICES.en.md](THIRD_PARTY_NOTICES.en.md), which also lists its sources.
 