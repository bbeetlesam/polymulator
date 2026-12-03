# POLYMULATOR — Implemented Story (Legacy)

**Status:** Historical record of the story currently represented by level
assets, scene fragments, and ending implementation, plus legacy material moved
out of `STORY_BIBLE.md`. Not canonical.
**Authority:** This document records implementation; `STORY_BIBLE.md` remains
the canonical story source.
**Sources:** `Assets/Resources/Levels/*.asset`, `Assets/Scenes/*.unity`,
`Assets/Localization/strings.csv`, and the ending scripts.

## 0. Scope and reading notes

This document summarizes the legacy narrative embedded in the project, not a
replacement for the canonical story. It prioritizes the actual level dialogue,
memory fragments, localized ending text, and implemented ending conditions.
Where those sources conflict or leave a connection unexplained, that uncertainty
is retained rather than filled in.

The implemented story is a reconstruction-and-disaster narrative about Tepi
City. Rect is sent through a series of simulation chambers that resemble city
spaces and infrastructure. The player restores access and routes energy while
recovering residents' memories. The final chamber presents three explicit
outcomes for the energy core.

## 1. Premise

Rect is the player-controlled unit moving through test and reconstruction spaces
associated with Tepi City. The chambers start with basic object placement and
progress through elevation, orientation, Fusion, and Partition. Their tasks are
framed as infrastructure work: open a market gate, reconnect an archive bridge,
reach apartment rooftops, unlock archive doors, and prepare the North Levee for
a storm.

The chambers contain signs of a city and its residents. Collectible fragments
preserve everyday memories, notes, music, and warnings. By the final chapter,
the player is told that the storm is reaching the control room and that the
energy core must be directed toward one of three needs: the levee, the archive,
or a transmitter.

### Legacy mechanic reading (non-canon)

The bible once described the certification instruments through the implemented
chain only. That reading is legacy; canon now leaves objective forms authored
per chamber:

- A weighted plate is not just a switch; it is a load-bearing test.
- An energy bridge is not a reward; it is a restored access route.
- A golden core seated at the correct yaw is not a trophy; it is the certified
  placement of a critical component.

The legacy vocabulary treated `Core` as “the certification component that must
be recovered and seated” and `Anchor` as “the fixed socket that verifies
placement and orientation.”

## 2. Voices and named identities in the implementation

The implementation uses several speaker labels, but does not provide a single,
consistent account of their identities or relationships.

- **Rect** is the controllable unit addressed by name in the final fragment. The
  game also gives Rect actions rather than ordinary dialogue.
- **SIM** provides simulation and system-like instructions in some levels. In
  the ending implementation, SIM is not a distinct ending voice; the three
  epilogues are localized outcomes.
- **Mira, Vela, Halim, Nara, and Danu** appear as dialogue or fragment speakers.
  Danu is associated with the piano and an apartment; Nara with a transmitter
  antenna. The assets do not fully establish biographies or relationships among
  them.
- **Tepi** appears as a speaker label in some level dialogue, while “Tepi City”
  is the city named in the fragment and ending text. The implementation does not
  explain whether the label denotes a person, a channel, or something else.
- **Resident recordings** are presented through memory fragments. The fragments
  do not identify most of their authors.

### Speaker delivery in the implementation

The labels above are data, not on-screen names. `SimulationHUDController`
uppercases the `speaker` field into `currentSpeakerRaw`, but the story card
renders only the line text; there is no visible speaker label and no per-speaker
colour mapping. The label is used only to choose audio: `PlayDialogBlip` treats
anything other than `SIM` as a "resident" blip, and `PlayTypewriterTick` raises
the pitch for `MIRA` (1.18), lowers it for `RECT` (0.86) and raises it for
`SIGNAL` (1.32), defaulting to 1.0 for every other label. `TEPI`, `VELA`,
`NARA`, `HALIM` and `DANU` therefore share the same typewriter sound. `RECT` is
never a speaker in any level line.

## 3. Campaign progression

### Chapter 1 — Translation (Translasi)

Rect reactivates in Test Room 01. A yellow core is already waiting in the
chamber, and the first task leads toward the Market District. The clear text
suggests that old street shapes are beginning to show through the chamber walls.

The route moves from the test room to the old market street, where a weight
plate controls a red barrier. A fragment recalls the smell of bread reaching a
street corner before sunrise, followed by a response that only containment boxes
and light barriers remain. In the next chamber, a broken stair blocks the way to
the archive deck. Two floor plates must be active together to restore the energy
bridge. A fragment calls the bridge a sign that someone still refuses to forget
the city.

### Chapter 2 — Elevation (Elevasi)

The campaign rises into apartment blocks. Rect must reach elevated plates and
rooftops, using stairs, flexible movement, and telekinesis to move weights
between floors. The dialogue describes old buildings responding again as routes
are restored.

Fragments connect these vertical routes to residents' lives: stairs were once
the only exit during power failures, and a rooftop view takes in the North Levee
before the water rises. Another fragment names Nara and asks that the elevation
path remain intact because the archive lies beyond it. The chapter's clear text
points toward the Archive Building.

### Chapter 3 — Rotation (Rotasi)

At the archive, orientation becomes part of the test. The core must face the
correct direction to lock into old archive doors. The levels then lead from the
archive lobby to a mirrored room and an unindexed apartment associated with
Danu.

In the apartment, a piano remains inside the simulation. Danu's fragment says
music cannot be measured by a grid and describes placing a score in an unindexed
corner. Its reply hopes that a tone can unlock residents' memories if the system
begins freezing them. The piano motif plays when the chamber is cleared. The
clear dialogue says that Fusion and Partition, described as reconstruction
systems, are now available.

### Chapter 4 — Fusion and Partition

Rect learns to combine different objects with Fusion and split a heavy object
with Partition. The tutorials explain these as practical ways to satisfy
different load requirements and activate paired mechanisms. The fragments extend
the same ideas into the archive's metaphor: splitting stored data can let it
fill two guardians, and alternating Partition with Fusion wastes no mass.

The final chamber of the chapter is called “Harmoni Dua Arah” (Two-Way Harmony).
Its clear dialogue says the main mechanics have been learned and that the main
storm over Tepi City lies ahead. A fragment also says that the storm at the
outer levee is beginning to be heard.

### Chapter 5 — Storm and Final Choice

In “Ambang Badai” (Storm Threshold), stormwater has reached the outside of the
control room. The player uses the full set of manipulation abilities to open the
route to the levee control core. A fragment warns that all paths soon lead to
the final decision chamber and reminds Rect that the remaining material can
still be split or joined.

“Pilihan Akhir Kota Tepi” (Tepi City’s Final Choice) presents three lit routes.
Mira's dialogue describes the eastern North Levee as saving the physical city,
the northern transmitter as requiring Partition, and the western archive vault
as preserving the records. The final fragment says Rect will not be forced to
choose, then names the three possible priorities: save the levee, lock the
archive, or divide the energy so the residents' voices survive too.

### Legacy phase-to-mechanic readings (non-canon)

The bible once assigned mechanics to narrative phases. These assignments
described the dummy campaign and are not canon; phases now govern reveal order
only:

- Imported place data introduced elevation and multi-platform balance, with
  place data becoming specific to housing, balconies, towers and logistics.
- Orientation became the certification focus, with the yaw rule treated as "fit
  the original structure".
- The bridge, archive and storm tasks were presented as parts of one recovery scenario.

### Exact in-engine chamber lines

These are the Indonesian fallback strings authored in `CampaignLevelCatalog.cs`
and stored in `Assets/Resources/Levels/*.asset`. The `level.*` keys in
`strings.csv` supply the displayed EN/ID text and can differ from them; the
lines below are the implementation's source text.

- `Level1.1` — *Bangun di Ruangan Kosong* / RUANG UJI 01
  - Opening — SIM: "Sesi simulasi dimulai. Unit Rect aktif kembali di Ruang Uji
    01." / TEPI: "Sebuah inti kuning menyala di tengah lantai. Seseorang
    meninggalkannya tepat di jalurmu."
  - Clear — SIM: "Kunci utama terpasang. Pintu menuju Distrik Pasar terbuka." /
    TEPI: "Di balik cahaya dinding ruangan ini, bayangan jalanan lama mulai
    terlihat."
- `Level1.2` — JALAN PASAR LAMA
  - Opening — MIRA: "Gerbang merah di depan dikunci pelat beban di lantai kiri."
    / TEPI: "Cari balok pemberat di sekitar lorong agar pagarnya padam."
  - Clear — MIRA: "Bagus, jalannya terbuka lagi. Ayo terus ke arah gedung arsip."
- `Level1.3` — GERBANG ARSIP
  - Opening — VELA: "Tangga menuju dek arsip terputus di tengah." / MIRA:
    "Aktifkan kedua pelat lantai agar jembatan energinya tersambung penuh."
  - Clear — SIM: "Sektor Translasi selesai. Akses ke tingkat elevasi rusun dibuka."
- `Level2.1` — RUSUN MATAHARI // L1
  - Opening — VELA: "Pelat pemicu jembatan berada di atas balkon kiri!" / TEPI:
    "Tekan [TAB] untuk beralih ke Mode Fleksibel agar Rect bisa melompat dan
    memakai telekinesis [F]."
  - Clear — NARA: "Pelan-pelan, bangunan lama ini mulai merespons langkah kita lagi."
- `Level2.2` — RUSUN MATAHARI // L2
  - Opening — MIRA: "CORE-01 terjebak di puncak tiang barat tanpa tangga!" /
    VELA: "Di Mode Fleksibel [TAB], gunakan sinar [F] Telekinesis untuk
    menurunkan benda dari tempat tinggi."
  - Clear — MIRA: "Sinar telekinesismu makin stabil. Puncak menara tinggal
    selangkah lagi."
- `Level2.3` — MENARA RUSUN
  - Opening — NARA: "Puncak menara dijaga pagar tengah sekaligus tangga putus."
    / VELA: "Buka pagar dengan pelat kiri dulu, lalu bawa pemberat kedua ke
    balkon kanan."
  - Clear — SIM: "Sektor Elevasi terhubung. Pintu Gedung Arsip mulai terbaca."
- `Level3.1` — LOBI ARSIP
  - Opening — SIM: "Soket Anchor ini memiliki pengunci arah. Perhatikan panah
    pada dudukan Anchor." / MIRA: "Tekan [R] saat memegang atau menarik kubus
    untuk memutarnya 90 derajat."
  - Clear — MIRA: "Pas sekali. Pintu menuju ruang dalam arsip langsung berbunyi
    klik."
- `Level3.2` — RUANG CERMIN ARSIP
  - Opening — VELA: "Soket kali ini membalik ke arah SELATAN — berlawanan dari
    arah kedatanganmu." / TEPI: "Putar CORE-01 dua kali sebelum memasangnya."
  - Clear — DANU: "Rekaman arsip kota tersembunyi di unit yang tidak pernah
    dicatat peta resmi..."
- `Level3.3` — UNIT PIANO DANU
  - Opening — HALIM: "Ruangan di sudut kiri itu apartemen lama Danu... bahkan di
    dalam simulasi, pianonya masih ada." / VELA: "Aktifkan kedua pelat agar
    jembatan naik, lalu kunci inti menghadap BARAT (270°)."
  - Clear — DANU: "Nada terakhir berbunyi. Kunci sistem Rekonstruksi — Fusion
    dan Partition — kini terbuka untukmu."
- `Level4.1` — BENGKEL FUSION // 01
  - Opening — SIM: "Pelat PAD-BERAT butuh minimal 2.2 ton. Di depanmu ada Kubus
    RINGAN-A (1.2 t) dan Prisma RINGAN-B (1.2 t)." / VELA: "Bawa salah satu
    mendekati pasangannya hingga garis lengkung hijau menyala, lalu tekan [2]
    FUSION untuk menyatukan bentuk yang berbeda."
  - Clear — VELA: "Berhasil! Sekarang kamu menguasai FUSION [2] untuk
    menggabungkan beban berat."
- `Level4.2` — RUANG PARTITION // 02
  - Opening — MIRA: "Hanya ada satu blok MONOLIT seberat 2.4 ton. Bidang laser
    oranye menunjukkan ke mana belahan akan jatuh." / VELA: "Secara otomatis
    arah potong mengikuti hadap Rect; tekan [3] untuk memutar bidang potong
    (Kiri|Kanan, Depan|Belakang, Atas|Bawah), lalu [1] PARTITION."
  - Clear — MIRA: "Satu benda jadi dua kunci. Pembagian yang adil menyelamatkan
    jalur ini."
- `Level4.3` — SIMPUL REKONSTRUKSI
  - Opening — SIM: "Uji gabungan: pelat kiri butuh >= 1.0 t, pelat kanan butuh
    >= 2.2 t." / TEPI: "Gunakan Partition [1] lalu Fusion [2] secara berurutan,
    lalu putar CORE-01 [R] ke arah 180°."
  - Clear — VELA: "Semua mekanik dasar telah dikuasai. Badai utama di Kota Tepi
    sudah di depan mata."
- `Level5.1` — AMBANG TANGGUL UTARA
  - Opening — HALIM: "Satu pagar energi dan jembatan rusak menghalangi pintu
    menuju inti pengendali tanggul." / VELA: "Gunakan seluruh kemampuanmu:
    Partition [1], Fusion [2], Telekinesis [F], dan Rotasi [R]."
  - Clear — SIM: "Peringatan: Ruang Pilihan Akhir telah dicapai. Bersiaplah
    mengambil keputusan untuk Kota Tepi."
- `Level5.2` — SIMPUL PUSAT KOTA TEPI
  - Opening — VELA: "Tiga jalur terakhir menyala di hadapanmu. Tentukan ke mana
    CORE-01 akan disalurkan:" / MIRA: "Timur: TANGGUL UTARA (selamatkan kota
    fisik)  •  Utara: PEMANCAR (pecah dengan Partition [1])  •  Barat: BRANKAS
    ARSIP."
  - Clear — TEPI: "Keputusan telah tercatat di sejarah Kota Tepi."

The Sandbox chamber is outside the narrative: `BuildSandbox` presents "Ruang
Showcase: Semua Mekanik" with a TIM 8 welcome and a demo-complete line. It is
the always-unlocked practice room, not a story beat.

## 4. Memory fragment thread (legacy — no longer in canon)

The canon has no record, memory, or collectible channel. The material below is
kept only as a record of the implemented dummy story.

The localization and scene assets contain fragments across the campaign.
Together, they move from familiar civic life toward preserving the city's
identity under threat:

- **Voices Behind the Glass:** an unidentified recording addresses Rect and says
  Tepi City is not truly gone; its reply refers to the quiet room and the voices
  left behind.
- **Morning Bread Stall:** remembers the smell of bread before sunrise,
  contrasted with containment boxes and light barriers.
- **Shift Closing Letter:** hopes that raising the archive bridge means someone
  refuses to forget the city.
- **Second-Floor Clothesline:** remembers the stairs as residents' only route
  out during power failures.
- **Nara's Transmitter Antenna:** looks toward the North Levee and asks that the
  route to the archive be kept intact.
- **Archive Chamber Twist Lock:** describes the directional locks on old archive
  doors.
- **Untitled Score:** links Danu, the unindexed room, and the possibility that
  music can unlock frozen memories.
- **Law of Conservation of Space, Controlled Fragments, and Final Laboratory
  Notes:** explain Fusion and Partition through mechanics, then foreshadow the
  storm.
- **North Levee Wave:** reports stormwater at the control room and points toward
  the final decision chamber.
- **Voices of Tepi City Residents:** tells Rect that the choice is voluntary and
  states the three possible uses for the core.

The presentation mixes personal recordings with direct gameplay guidance. Some
fragment replies explain controls rather than continuing the memory, so not
every exchange reads as a fully in-world conversation.

### Exact fragment text

`strings.csv` carries twelve fragments. Canon now has no fragments at all. Each
legacy fragment has a title, a line and a reply line; the reply frequently
explains a control instead of extending the record.

| Fragment | Line | Reply |
| --- | --- | --- |
| Voices Behind the Glass | If you can still hear this recording, Rect... Tepi City isn't truly gone yet. | We live in this quiet room with the voices that were left behind. |
| Morning Bread Stall | Back then, the smell of bread always reached the corner before the sun came up. | Now all that's left are containment boxes and light barriers. |
| Shift Closing Letter | If the archive bridge rises again someday, it means someone refuses to forget this city. | The bridge needs two weights at once. Don't leave either one behind. |
| Second-Floor Clothesline | When the power flickered, these stairs were the only way out for the residents. | In Flexible Mode you can jump and pull weights from a distance. |
| Nara's Transmitter Antenna | From this roof we can see the entire north dyke before the water rises. | Keep the elevation path intact, Nara. The archive is on the other side. |
| Archive Chamber Twist Lock | All the old archive doors only lock when the symbol on their side faces the right direction. | The wrong angle will only bounce the core out. |
| Untitled Score | Danu always said music can't be measured by a grid. He put it in an unindexed corner of the room. | If the system starts freezing the residents' memories, this tone will unlock them again. |
| Law of Conservation of Space | Two objects combined with Fusion don't have to be the same kind — a cube and a prism still merge into a new composite. | FUSION [2] active: combine two objects of different shape and mass into one composite core. |
| Controlled Fragments | Storing all the data in one big lump is dangerous. Split it so it can fill both guardians at once. | PARTITION [1] active: split one heavy object into two balanced parts. |
| Final Laboratory Notes | When Partition and Fusion are used alternately, no mass is wasted. | The storm at the outer levee is starting to be heard. Get ready to head to the main city. |
| North Levee Wave | Stormwater has reached the outer side of the control room. Soon all paths lead to the final decision chamber. | Remember, you still have full control to split or join whatever remains. |
| Voices of Tepi City Residents | We won't force you to choose, Rect. | Save the levee, lock the archive, or split its energy so our voices survive too. |

## 5. Implemented endings

`EndingChoiceController` accepts CORE-01 at one of three ending sockets. Once
accepted, it locks the core, records the selected `EndingPath`, and displays
that route's localized title, summary, and epilogue. The Archivist route
additionally requires a partitioned core piece or a partitioned counterweight
activating its relay plate.

### Ending A — Restoration: “City Saved, Memory Buried”

Rect sends all core power to the North Levee. The storm surge is held outside
the wall; the pier is dry and the market street remains intact. The cost is that
the underground memory bank floods. The archive building is left silent, with
its history list reduced to building coordinates. Rect remains behind the levee
with a piano note whose owner is unknown.

### Ending B — Preservation: “Memories Kept Behind Glass”

Rect places the core in the West Archive Vault. Photos, letters, and recordings
are protected from storm corrosion, and the collected fragments are preserved
for the next generation. Outside, the waves continue to strike the old
foundation and some piers must be abandoned as residents move to higher ground.
The epilogue leaves Rect as a silent keeper in the archive.

### Ending C — Archivist: “The District Goes on Air”

Rect divides the core's power between the emergency floodgate and the community
transmitter. An old radio signal returns: the message is a residents' recording
rather than the SIM system voice. Danu's piano score plays across the district
speakers before the storm subsides. Rect stands at the pier as the simulation
system opens, giving the city room to remember itself.

### Exact ending text

`EndingChoiceController` builds each outcome from the `ending.*` keys at choice
time. Values below are the English source strings.

- **Restoration** — badge "Ending A  •  Levee Closed"; title "City Saved, Memory
  Buried"; summary "All core power is routed to the North Levee. The storm surge
  is held outside the wall, but the entire underground memory bank floods with
  it."
  - "The seawater recedes, leaving a dry pier and an intact market street. Mira
    helps residents relight the apartment block."
  - "In the archive building, frozen silent, the SIM display shows a green
    status. No names remain in the history list, only tidy building
    coordinates."
  - "Rect gazes at the sea from behind the levee, holding a single piano note
    whose owner is unknown."
- **Preservation** — badge "Ending B  •  Eternal Vault"; title "Memories Kept
  Behind Glass"; summary "The energy core is placed in the West Archive Vault.
  Every photo, letter, and recording from the district is perfectly protected
  from storm corrosion."
  - "Outside the archive walls, waves still strike the old foundation. Several
    piers must be abandoned while residents move to higher ground."
  - "Inside the vault, though, the warm yellow light stays on. Every fragment
    you collected is laid out neatly so the next generation still knows this
    city's song."
  - "The system stops counting score; all that remains is a silent keeper named
    Rect."
- **Archivist** — badge "Ending C  •  Open Archive"; title "The District Goes on
  Air"; summary "With Partition [1], the energy core is split: half closes the
  emergency floodgate, half powers the community transmitter tower."
  - "Vela climbs the observation fence as an old radio signal comes back. It is
    not the SIM system voice but a recording of residents who once planted a
    message in the silent room."
  - "Danu never returned to the control tower, but his piano score played across
    every district speaker before the storm subsided."
  - "You stand as Rect at the edge of the pier: the simulation system slowly
    opens, giving the city room to remember who it is."

### Legacy ending sequence (non-canon)

The bible once illustrated its certification ending with the implemented dummy
objects. That sample is kept here for reference; canon now uses neutral
objective wording:

```text
SYSTEM // EXTERNAL FEED INTERRUPTED. RESERVE 00:12.
SIM // Terminate training. Clear retained state. Retain nothing.
TELEMETRY // CORE-01 LOCKED. ANCHOR-01 CALIBRATED.
SYSTEM // CONTAINER LINK ESTABLISHED. TRAINEE STATE CONTINUOUS.
ARCHIVE // [HANDOFF TRACE] ...transfer pre-authorised ...
SYSTEM // CHANNEL CLOSED. DEPLOYMENT AUTHORIZED.
ARCHIVE // [OPERATOR NOTE] ...if the container wakes, the bridge was real.
```

The legacy condition was “reached when the anchor lock completes before reserve
expires”, and the legacy rule read “`TELEMETRY` confirming the anchor lock shows
the task was completed through action, not choice.”

The `EndingPath` enum order is `Restoration = 0`, `Archivist = 1`,
`Preservation = 2`. `Level5.2.unity` contains three `EndingSocketTrigger`
components with those path values. The choice VFX colours are Sapphire for
Restoration, Teal for Archivist and Lavender for Preservation, and every ending
plays the same five-note piano motif.

## 6. Ending trade-offs

The three outcomes distribute a limited resource among physical protection,
archival preservation, and public communication. Restoration prioritizes the
city and sacrifices the memory bank. Preservation prioritizes the archive while
leaving parts of the city exposed. Archivist divides the core between flood
protection and broadcasting, so the residents' voices remain present in public
space.

These are explicit physical choices in the final level. They are not the
certification-versus-erasure outcomes described by the canonical story bible.

## 7. Implementation notes and ambiguities

- The level assets divide the campaign into five chapters, including “Fusion &
  Partition” and “Storm & Final Choice.” This is the implemented chapter
  structure, not a claim about canonical structure.
  `CampaignLevelCatalog.ChamberVisualTheme` enumerates
  `MarketStalls, HousingBalconies, ArchiveRacks, ArchiveBanks, FloodTurbines, Sandbox`;
  chapters 4 and 5 used the `ArchiveBanks` and `FloodTurbines` variants before
  chapter subtitles became ordinal.
- The code and localization implement three outcomes selected by placing CORE-01
  in a socket. This is the basis for the endings above.
- Speaker labels vary across assets and fragments. Their roles and identities
  are not consistently defined; this document does not infer that they are all
  residents, operators, or system channels.
- The ending epilogues name Mira, Vela, and Danu, while the fragments leave most
  recorded voices anonymous. The project does not fully connect every named
  person to the records.
- Some narrative text is stored both in scene components and in localization
  keys. If versions differ, this document follows the localized English text
  where available and records only the common story meaning.
- `EndingChoiceController` records the chosen route and emits the outcome. The
  narrative outcome text itself is supplied by localization, not generated by
  the controller.
- `LevelInfo` holds the story fields (`levelTitle`, `chapterSubtitle`,
  `districtLabel`, `fragmentTitle`, `openingDialogue`, `clearDialogue`, `hints`,
  plus `triggerGlitchOnClear` and `playPianoOnClear`). Each field is overridden
  at runtime by a matching `level.*` key in the active locale, so the `.asset`
  values are fallbacks, not the displayed source.
- `PrototypeSceneBuilder` regenerates scenes and `LevelInfo` assets from
  `CampaignLevelCatalog`; `LocalizationTableImporter` regenerates
  `English.asset` and `Indonesian.asset` from `strings.csv`. Editing generated
  assets directly is lost on the next rebuild.
- No canonical ending machinery exists in the build: no runtime reserve, no
  `SYSTEM` push notification, no certification state, no container transfer, no
  erasure by timeout, and no shutdown button tied to the story. The
  `btn-shutdown` in the Main Menu is a quit confirmation, not a narrative
  choice.
- The HUD does not render a speaker name, so the bible's `SIM` / `TELEMETRY` /
  `ARCHIVE` / `SYSTEM` channel distinction is not visible to the player yet;
  only the audio pitch differentiates a few labels.

## 8. Rework surface — where the canonical story must land

The canonical story lives in `docs/STORY_BIBLE.md` (v0.7), which declares that
it wins over every other story source. `docs/levels/_TEMPLATE.md` and
`docs/levels/Level1.1.md` are the per-chamber authoring format: exact SIM lines,
beat timelines and terminal state. The files below are the places where the
implemented dummy story currently lives and must be rewritten to match that
canon. Geometry, interaction code, camera, ribbon behaviour, passed-dot colours
and palette values are out of scope for a story-only change; the bible now
delegates this mapping here (§13).

| Layer | Files | What must change |
| --- | --- | --- |
| Story authority | `docs/STORY_BIBLE.md`, `docs/levels/*.md` | Keep canon here first; author each chamber with the template. Chapter counts are flexible; narrative phases and endings are not. |
| Campaign authoring | `Assets/Editor/CampaignLevelCatalog.cs` | Replace all `title`, `chapterSubtitle`, `districtLabel`, `fragmentTitle`, `openingDialogue`, `clearDialogue`, `hints`, `FragmentSpec` text and the `isEndingChamber` beat with canonical English text. Use only `SIM`, `TELEMETRY`, `ARCHIVE`, `SYSTEM` speakers; remove Mira, Vela, Nara, Danu, Halim and TEPI. |
| Scene generation | `Assets/Editor/PrototypeSceneBuilder.cs` | Rebuild scenes/assets after the catalog rewrite; no hand-edits to generated `.asset` files. |
| Level data | `Assets/Resources/Levels/*.asset` | Regenerated story fields only. Keep mechanical fields as-is unless a level's role changes with the storyboard. |
| Localization | `Assets/Localization/strings.csv` → `Assets/Resources/Localization/English.asset`, `Indonesian.asset` | Rewrite the `level.*` (149), `ending.*` (21) and relevant `ui.*` story keys; rebuild tables from the CSV. English is canonical; Indonesian translates it. Fragment keys and the memory counter are removed entirely in canon. |
| Final choice | `Assets/Scripts/World/EndingChoiceController.cs`, `EndingSocketTrigger.cs`, `Assets/Scenes/Level5.2.unity` | Remove the three sockets and `EndingPath` choice entirely. The finale becomes "finish the final objective before reserve expires" vs "reserve expires / leave unfinished". `RecordEnding` should store the canonical outcome, not a route name. |
| Ending presentation | `Assets/Scripts/UI/SimulationHUDController.cs`, `Assets/UI/SimulationHUD.uxml/.uss` | Replace the three-outcome epilogue overlay with the two canonical sequences; add the top-right `SYSTEM` reserve notification, visible speaker labels for `SIM`/`TELEMETRY`/`ARCHIVE`/`SYSTEM`, and no choice UI. |
| Progress | `Assets/Scripts/World/SimulationProgress.cs`, `Assets/Scripts/UI/MainMenu/MainMenuTitleView.cs` | Keep fragment tracking for seven records; store/read the canonical ending state; replay remains a fresh iteration. |
| Audio | `Assets/Scripts/Audio/SimulationAudio.cs` | Rename the named `AdiPianoMotif` / `PlayAdiPianoMotif` hooks to a generic archive motif; drop the `MIRA` / `RECT` / `SIGNAL` speaker-pitch special cases. |
| Ending text keys | `ending.*` in `strings.csv` | Replace the three-route summaries/epilogues with the two canonical line sequences from bible §10, keeping `SYSTEM`, `SIM`, `TELEMETRY` and `ARCHIVE` tokens language-neutral. |

Implementation order follows the bible's own rule: update `STORY_BIBLE.md`, then
the per-level docs, then the campaign text and UI keys, then regenerate assets
and verify in Play Mode. This section is the working map for that rework.

### Prototype and scope notes (moved from the bible)

- The current prototype chambers and their draft story are recorded here. They
  are not canon and may be expanded, renamed or rearranged during the
  storyboard. Only the phases in bible §6 and the endings in §10 are canon.
- Mechanic fields in the catalog and scenes are not changed by a text-only story
  change: spawn grids, plate positions, masses, barriers, bridges, props, par
  values, yaw rules and clear-state flags stay as they are. A structural story
  refactor may change objectives and level geometry when separately approved.
- A **text-only** change touches only `Assets/Editor/CampaignLevelCatalog.cs`,
  `Assets/Resources/Levels/LevelInfo` assets, `Assets/Localization/strings.csv`,
  `Assets/Scripts/UI/SimulationHUDController.cs`,
  `Assets/Scripts/UI/MainMenu/MainMenuTitleView.cs` and
  `Assets/Scripts/Audio/SimulationAudio.cs`. Use canonical English text;
  regenerate the locale catalogs from the CSV.
- A **structural** refactor also touches
  `Assets/Editor/PrototypeSceneBuilder.cs`,
  `Assets/Scripts/World/EndingChoiceController.cs`, `EndingSocketTrigger.cs`,
  `Assets/Scenes/Level5.2.unity` and
  `Assets/Scripts/World/SimulationProgress.cs`.
- Do not change level geometry, interaction code, camera configuration, ribbon
  behaviour, passed-dot colours, HUD overlay structure or palette values in a
  text-only change.
- Implementation may expose the countdown as an optional level setting so future
  levels can use timers, but canon assigns it only to the chamber carrying the
  ending beat. All other chambers are relaxed and untimed.

### Display and label details (moved from the bible)

- The game displays chapters only as `CHAPTER 1`, `CHAPTER 2`, and so on, with
  no semantic title or subtitle. Phase names are authoring terms in the bible
  and are not displayed as chapter labels.
- Chamber and district labels are functional identifiers, not named landscapes:
  `TEST CHAMBER 01`, `CHAMBER 02`, `FINAL CHAMBER`, and similar. The Indonesian
  locale translates the function without changing the neutral identifier.
- The legacy Main Menu counter read `MEMORIES {n} / 7`; canon has no memory counter.
- Palette values are implementation data: Lavender stays `#B4BEFF`; Mantle stays
  `#11111B` for MainMenu and fade contexts.

### Former draft names (moved from the bible)

The reserved roster is Mira, Danu, SIGNAL, Adi, Nara, Vela and RECT-126. They
are not characters, speakers, titles, locations or records in canon and must not
appear in player-facing text. They may be promoted only by an explicit revision
to the bible. No substitute labels are used; the only player-facing sources are
`SIM`, `TELEMETRY` and `SYSTEM`.

### Record channel and human trace (removed from canon)

Bible v0.8 removed the `ARCHIVE` speaker, the seven-record inventory, the `PI//`
metadata stamp and the personal `[OPERATOR NOTE]` ending lines. `HANDOFF TRACE`
survives only as a `SYSTEM` log of a pre-authorised transfer. Glitches are now
incidental simulation faults that SIM may acknowledge or ignore, and extremist
control of SIM is author-only context with no named group in player-facing text.
The implemented versions of all of the above remain in this document as legacy
material.
