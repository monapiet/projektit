# Drotter – Oma osuuteni projektissa

[![Play on Itch.io](https://img.shields.io/badge/Lataa%20%26%20Pelaa-Itch.io-fa5c5c?style=for-the-badge&logo=itch.io&logoColor=white)](https://ryhma5.itch.io/drotter)

**Rooli:** Pääohjelmoija (Blueprints), Level Designer & 3D/Audio (osittain)  
**Tiimi:** 6 hengen opiskelijaryhmä (Ryhmä 5)  
**Kurssi & Ajankohta:** Kesäpelikurssi (20 op), Kesä 2026  
**Teknologiat:** Unreal Engine 5.6, Blueprints, Niagara VFX, Blender, Git (Pekelab)  
**Peli ladattavissa:** [ryhma5.itch.io/drotter](https://ryhma5.itch.io/drotter)

**Drotter on Indiana Jones -henkinen 3D-seikkailu- ja mysteeripeli, jossa pelaaja ohjaa saarella seikkailevaa saukkoa.** Peli sisältää saaren tutkimista, NPC-hahmojen kanssa keskustelua, tavaroiden ja timanttien keräämistä, health-systeemin (hyviä ja huonoja hedelmiä) sekä erilaisia trigger-efektejä, kuten räjähtäviä esteitä. Seikkailu huipentuu luolaan, jossa kohdataan zombisaukkoja – ja lopulta pelaaja pääsee mystiselle arkulle tekemään valinnan, joka ratkaisee pelin loppuvideon.

![DrOtter - Kylä päivällä](./images/hero-kyla-paiva.jpg)

## 🛠️ Oma roolini ja työpanokseni

### 💻 Ohjelmointi & Pelilogiikka (Unreal Engine Blueprints)
Suurin painopisteeni oli pelin toiminnallisuuksien ja etenemislogiikan ohjelmoinnissa:
- **Tehtävät & Eteneminen:** Kaikkien alueiden tehtävä- ja avauslogiikat (esim. alue-ilmoitukset widgeteillä, lukitut portit ja ehtojen tarkistus ennen etenemistä). Muokkasin myös etenemistä niin, että *party itemit* ja avaimen hakeminen pysyivät tarinan välinäytösten kanssa loogisina.
- **Kerättävät esineet & Power-upit:**
  - *Jalokivilaskuri:* Kerättävien jalokivien seuranta ja päivittyvä UI-widget.
  - *Kakkubuff:* 10 sekunnin väliaikainen korkeampi hyppy.
  - *Avain- & arkku-järjestelmä:* `hasKey`-logiikka, arkun avautuminen vasta kun luolan 5 vihollista on kukistettu (muuten pelaajalle näytetään puhekuplailmoitus), kompassikiven spawnautuminen arkkuun sekä loppuratkaisu (kaksi eri loppuvideota sen mukaan, ottiko pelaaja kiven).
- **Viholliset & Interaktiot:** Luolan vihollisten pohjat (alkuperäinen valmis luurankoassetti) ja ääniefektit – toinen tiimiläinen teki lopulliset zombisaukot ja toinen hienosääti osan vihollisten käyttäytymisestä (esim. zombin kääntymisen pelaajaa kohti). Rannan ravut (tiimikaverin tekemä peruslogiikka) täydensin lisäämällä niiden tuhoamisen päälle hyppäämällä, laskurin, savuefektin (Niagara) sekä itse äänitetyn saksimisäänen.
- **Triggerit & Animaatiot:** Veneen ja vuoriston liikkuvan tason animaatiot, temppelin soihtujen syttyminen, kivikasan räjäytys (kun 5 jalokiveä kerätty) sekä avaimen nouseminen lattiasta.
- **Sivuhahmot & UI (Widgets):** Pause-valikon (*Continue, Instructions, Map, Quit*) nappien toiminnallisuuksien ohjelmointi, pelin puhekuplien ja dialogien toiminnallisuuksien ohjelmointi widgetteinä (mm. NPC-hahmojen keskustelut, pelaajan monologit ja vinkki-ilmoitukset) sekä välinäytösten **Skip-nappi**. *(Huom: en tehnyt pelin karttaa tai muuta visuaalista UI-grafiikkaa, vaan pelkän koodin/toiminnallisuuden.)*
- **Projektin ylläpito:** Projektin perustaminen Pekelabiin (Git) sekä Git-ongelmien ratkominen ja projektin palauttaminen toimivaan tilaan.

### 🌍 Level Design, 3D & Valaistus
- **Maailman rakennus:** Saaripohjan ja meren luonti sekä *whitebox*-vaiheen ja valmisassettien (Fab) avulla rakennetut kylä, vesiputous, luola ja vuoristo-/temppelialue.
- **3D-luola (Blender):** Muunsin palikoista rakennetun luolan meshiksi, poistin päällekkäiset seinät Blenderissä (välkkymisen korjaus) ja skulptasin luolan lopulliseen muotoonsa. Viimeistelin pinnan valmismateriaalilla ja kiviasseteilla.
- **Valaistus & Yömoodi (Post Process):** Säädin koko maailman värimaailman *stylized*-tyyliseksi Post Process Volumella. Loin aluekohtaisia volumeja ja ohjelmoin **yömoodin** – esimerkiksi kylän juhlien alkaessa valaistus muuttuu hämärämmäksi koodilla säädettävän *blend moden* avulla.

### 🎧 Äänisuunnittelu
- Lisäsin äänimaailmaa kylän, luolan ja vesiputouksen alueille (Pixabay).
- Äänitin ja editoin myös omia ääniefektejä: *ravun saksimisäänen* (lyijykynillä) sekä *arkun avautumisen kuiskauksen* ("Stones remember every choice" kaikuefektillä).

## 📸 Kuvia pelimaailmasta & mekaniikoista

### Päivä vs. Yömoodi (Post Process Volume)
| Kylä päivävalaistuksessa | Kylän juhlat yömoodissa (aktivoituu kun juhlaesineet on kerätty pelissä) |
| :---: | :---: |
| ![Kylä päivällä](./images/hero-kyla-paiva.jpg) | ![Kylä yöllä](./images/kyla-yomoodi.jpg) |

### Luola (muotoiltu Blenderissä) & Porttilogiikka
| Luolan malli Blenderissä | Luolan suuaukko ja animoitu portti | Luola ja loppuratkaisun arkku |
| :---: | :---: | :---: |
| ![Luola Blenderissä](./images/luola-blender.png) | ![Luolan portti](./images/luola-portti.jpg) | ![Luola sisältä](./images/luola-sisalla.jpg) |

### Temppelialue, Soihdut & UI-widgetit
| Temppelin portaat ja Niagara-soihdut | Dialogi- ja puhekuplawidget pelissä |
| :---: | :---: |
| ![Temppeli ja soihdut](./images/temppeli-soihdut.jpg) | ![Dialogi widget](./images/dialogi-widget.jpg) |

*Huom: Yllä olevan dialogikuvan teksti ja koodattu toiminnallisuus on omaa käsialaani; hahmokuva ja puhekuplan visuaalinen ulkoasu ovat muilta tiimiläisiltä.*

![Kiviportti ja rapu yöllä](./images/viidakko-kivikaari.jpg)
*Kiviportti yövalaistuksessa. Etualalla näkyy myös yksi pelin ravuista (tuhoutuu päälle hyppäämällä).*

---

*Huomio visuaalisesta sisällöstä: UI-grafiikat (esim. kartta ja puhekuplien ulkoasu) ovat muiden tiimiläisten käsialaa. Maailman sommittelussa hyödynsin valmisassetteja (Fab) keskittyen itse kenttäsuunnitteluun, valaistukseen, tunnelman luomiseen ja ohjelmointiin. Luolan muotoilun tein itse Blenderissä.*
