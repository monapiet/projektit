# Unity 3D Practice Project / Unity 3D -harjoitusprojekti

[![Watch Gameplay Demo on YouTube](https://img.youtube.com/vi/HkkG9X9hiao/maxresdefault.jpg)](https://youtu.be/HkkG9X9hiao)

> **Click the image above to watch the gameplay demo** / **Katso gameplay-demo klikkaamalla kuvaa**

---

## English:

### Overview
This folder documents a 3D practice scene built in Unity to explore and learn core game engine workflows—specifically level assembly, animation pipelines, Animator state machines, and wiring physics, audio, and C# scripts together. Rather than a finished game, this is a hands-on learning prototype taken from an empty scene to a working standalone build.

### Key Features & Systems
* **Character Controller (Unity Input System):** Movement, sprinting, jumping, and shooting (`EinarinLiikutin.cs`).
* **Animation & State Machines:** Mixamo animation setup, *Animator State Machine* transitions, and layered animations (Avatar Mask separating upper-body shooting from lower-body locomotion).
* **Enemy AI & State Logic:** Proximity detection, dynamic audio interruption, chasing, and health/death state handling (`HaamunHeallth.cs`).
* **Combat Feedback & VFX:** Blood splatter particle systems, dynamically expanding blood pools timed with death animations (`LammikkoKasvu.cs`), and event-driven sound effects.

### Controls (Build)
| Action | Key |
| :--- | :--- |
| **Move & Turn** | `W`, `A`, `S`, `D` / Arrow Keys |
| **Sprint** | `Left Shift` |
| **Jump** | `Left Ctrl` |
| **Shoot** | `Space` |

### Tech Stack & Workflow
* **Engine & Language:** Unity (3D), C#
* **Assets:** Mixamo (animations), Pixabay (sound effects)
* **Development Approach:** While AI was used as a sparring partner to help write small C# snippets along the way, all scene assembly, Animator state machines, component wiring in the Unity Editor, and system integration were built manually from scratch.

---

## Suomi:

### Yleiskuvaus
Tämä kansio esittelee Unitylla rakennetun 3D-harjoitusprojektin ("sandbox"), jonka tavoitteena oli oppia pelimoottorin toimintaa käytännön tasolla: scenen rakentamista, animaatioiden ja tilakoneiden hallintaa sekä fysiikan, äänien ja C#-skriptien yhdistämistä toimivaksi kokonaisuudeksi. Kyseessä ei ole valmis peli, vaan oppimisprojekti, joka vietiin alusta loppuun toimivaksi itsenäiseksi buildiksi.

### Toteutetut ominaisuudet ja järjestelmät
* **Hahmon ohjaus (Unity Input System):** Liikkuminen, juoksu, hyppy ja ampuminen (`EinarinLiikutin.cs`).
* **Animaatiot ja tilakoneet:** Mixamo-animaatioiden tuonti, *Animator State Machine* -siirtymät sekä kerrostetut animaatiot (Avatar Mask erottaa ylävartalon ampumisen alavartalon liikkeestä).
* **Vihollisen peruslogiikka:** Pelaajan etäisyyden tunnistus, reagoiva äänimaailma, liike sekä hyökkäys- ja kuolintilat (`HaamunHeallth.cs`).
* **Taistelupalaute ja efektit:** Osumapartikkelit, asteittain kasvava verilammikko maahan kaatumisen yhteydessä (`LammikkoKasvu.cs`) sekä tapahtumiin sidotut ääniefektit.

### Ohjaimet (Build)
| Toiminto | Näppäin |
| :--- | :--- |
| **Liikkuminen & kääntyminen** | `W`, `A`, `S`, `D` / Nuolinäppäimet |
| **Juoksu** | `Left Shift` |
| **Hyppy** | `Left Ctrl` |
| **Ampuminen** | `Space` (Välilyönti) |

### Kehitystapa ja työkalut
* **Pelimoottori:** Unity (3D) & C#
* **Animaatiot & ääniefektit:** Mixamo & Pixabay
* **Työnkulku:** C#-skriptit on koottu pienissä osissa kysymällä tekoälyltä apua yksittäisiin toteutuksiin, mutta koko projektin rakenne, objektien ja komponenttien kytkennät Unityn editorissa, tilakoneet sekä kokonaisuuden saattaminen toimivaksi buildiksi on tehty käsin.

---

## Screenshots / Kuvakaappauksia kehitysympäristöstä

### Scene View / Pelimaailma
![Scene View](images/scene-view.png)

### Animator State Machines / Animaatioiden tilakoneet
| Player Base Layer (Liike & Hyppy) | Player Upper Body Layer (Ampuminen) | Enemy (Haamu) |
| :---: | :---: | :---: |
| ![Einari Base Animator](images/einari-animator.png) | ![Einari Upper Body Animator](images/einari-animator-upperbody.png) | ![Haamu Animator](images/haamu-animator.png) |

### Component Wiring (Inspector) / Hahmojen komponentit
**Player (Einari):**
![Einari Inspector](images/einari-inspector.png)

**Enemy (Haamu):**
![Haamu Inspector](images/haamu-inspector.png)
