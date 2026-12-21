# Open-LeanPrint-PlusTrim

**Open-LeanPrint with page trimming.** This is a fork of [Open-LeanPrint](https://github.com/azitc-ac/Open-LeanPrint) by Alexander Zarenko. The rest of the app is unchanged; this fork adds a **Trim** step for the pages in the job pool, so you can cut a captured page down to just the artwork before laying it out.

## What is added

Right-click a job in the job pool and choose **Trim...**

- **Crop to a paper size.** Pick a size and the page is cropped to it, measured from a corner of the page you choose (top left, top right, bottom left, bottom right or centre), in portrait or landscape.
  - ISO: A3, A4, A5, A6, A7, A8, DL, and half-sheet strips of A3, A4 and A5 (half the width, full height, for example 105 x 297 mm)
  - US: Letter, Legal, Tabloid (11 x 17 in), Super B (13 x 19 in), Half Letter
  - Photo: 4 x 6 in, 5 x 7 in
- **Or trim by hand.** Type how much to cut from the top, bottom, left and right, in millimetres. The dialog shows the page size before and after.
- **Copies of each page.** Set 2 and every trimmed page is repeated twice, so a 2-up layout fills with copies of the same artwork instead of leaving the second cell empty.
- **Reset trim.** Right-click the job and choose **Reset trim** to get the page back exactly as it was captured. Trimming always starts from the original, so trimming twice never compounds.
- **Save PDF stays vector.** The trimmed page is drawn from the original page, not rasterised. Printing straight to a printer renders each sheet as a picture (200 DPI by default), so use Save PDF when you need vector output.

The same trim is applied to every page of the job, and a trimmed job is marked "trimmed" in the pool.

Four more controls sit in the toolbar:

- **Scale to fit** (off by default). Off, every page keeps its true size in millimetres and nothing is scaled, so a 50 mm square stays 50 mm. A page is turned 90 degrees when that is what makes it fit its cell, and a red warning is shown over the preview when a page is still too big for its cell. On, each page is enlarged or reduced to fill its cell, as in the original program.
- **Landscape** turns the sheet sideways (not used for booklets).
- **Custom** in the Paper list takes a sheet width and height in millimetres.
- **Print quality** sets the resolution each sheet is rendered at when printing straight to a printer: 150, 200 (the default), 300 or 600 dpi. Higher is sharper but slower and uses more memory.

### Example

Two copies of an A5 design that sits in the top-right corner of an A4 capture: add or capture the PDF, right-click it, **Trim...**, set Crop to size to A5, From the to Top right, Copies of each page to 2, click **Trim**, then pick a layout such as 2-up.

## Limits today

- With Scale to fit off (the default), a page bigger than its cell is not scaled: it overflows its cell and a red warning is shown over the preview. Trim it smaller, use a bigger sheet or fewer pages per sheet, or tick Scale to fit. Ordinary full-page 2-up and 4-up printing needs Scale to fit ticked.
- Direct printing renders each sheet as a picture (200 dpi unless you pick another Print quality). Use Save PDF for vector output, and set the printer to 100% / Actual size so its driver does not rescale the sheet.
- A trim belongs to the job in the current session and is lost when the pool is cleared. The trim, Scale to fit, Landscape and Custom size are not saved in layout profiles.

## Installing

Download the installer from the [Releases page](https://github.com/crazymrzing-prog/Open-LeanPrint-trim/releases). It replaces the original Open-LeanPrint (same product, version 0.4.6). If Windows says another version of the product is already installed, remove the original under Settings, Apps first and run the installer again. It is not signed with a publicly trusted certificate, so Windows shows an "unknown publisher" warning: choose More info, then Run anyway.

To build it yourself, use the same scripts as the original (see below).

## Credit and licence

All of the capture, layout and printing work is Alexander Zarenko's, from [Open-LeanPrint](https://github.com/azitc-ac/Open-LeanPrint). This fork only adds the trim step. It is licensed as the original is: see the LICENSE file in this repository.

---
<div align="center">

<img src="docs/images/icon.png" width="88" alt="">

# Open-LeanPrint

**Four pages on one sheet — and you see the sheet before you print it.**

A free, open-source alternative to FinePrint. Runs on Windows on ARM as happily
as on Intel.

[![CI](https://github.com/azitc-ac/Open-LeanPrint/actions/workflows/ci.yml/badge.svg)](https://github.com/azitc-ac/Open-LeanPrint/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

</div>

**Install the `.msi` and print.** Setting up is the installation: it creates its
own printer along the way, and from then on *Open-LeanPrint* sits in every print
dialog on the machine like any other printer. Print to it, and the window comes up
with your document already in it — pick a layout, press Print.

A 40-page draft becomes **five sheets** at four pages a side, printed on both. The
preview is the sheet, so nothing is a surprise: page through it, right-click a page
you do not want, and print when it looks right.

What it saves you:

- **Paper and toner**, obviously — a stack of drafts turns into a handful.
- **Reading time.** Four pages on a sheet is a table of contents you can see at a
  glance; leafing through forty is not.
- **The reprint.** Wrong layout, page upside down, one page you forgot to drop —
  all of it visible before the printer starts rather than after.
- **Fiddling.** No driver to install, no settings to hunt through in three
  different dialogs, no account, nothing that phones home.

Booklets fold and staple properly, watermarks go across every sheet, and several
documents can share one sheet instead of each starting a new one.

## Why it works where the others are stopping

FinePrint and its kind install a **virtual printer driver**. Microsoft is
phasing that whole category out: Windows Protected Print only permits the in-box
IPP class driver, and on Windows on ARM, x64 print drivers are not emulated at
all. So Open-LeanPrint ships no driver. It registers a local printer that
Windows drives with its **own** IPP class driver, pointed at a loopback service —
driverless, ARM64-native, and future-proof by construction. The reasoning in
full: [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## What it does

| | |
|---|---|
| <img src="docs/images/example-4up.png" width="240" alt="Four pages imposed on one A4 sheet"> | **N-up imposition.** 1, 2, 4, 9 … pages per sheet, any rows × columns, with margins, gutters and automatic rotation. Four pages here on one A4 sheet. |
| <img src="docs/images/example-booklet.png" width="240" alt="A booklet sheet showing pages 8 and 1"> | **Booklets.** Saddle-stitch ordering for fold-and-staple booklets — sheet one carries pages 8 and 1, as it must. Pair it with short-edge duplex and the printer does the rest. |
| <img src="docs/images/example-watermark.png" width="240" alt="Two pages on a sheet with a CONFIDENTIAL watermark"> | **Watermarks.** Text across every sheet, sized to the paper, in the colour and opacity you choose. |

Plus:

- **Pool several jobs** onto shared sheets — three short memos become one 4-up
  sheet, not three.
- **Drop or turn pages** before printing — type a range, or right-click a page
  in the preview to remove or rotate it.
- **Page borders** — a thin frame around each page, so four pages on a sheet
  read as four pages rather than one crowded one.
- **Save layouts as profiles** and pick them again later.
- **Duplex**, including the short-edge flip that booklets need.
- **Colour goes through.** The virtual printer does not print, it hands the
  document to one that does, so it keeps colour rather than flattening it to grey
  on the way in.
- **Live WYSIWYG preview** that re-imposes as you change anything.
- **Print and close** — printing ends the job: the pool empties and the window
  goes away, while collecting carries on in the tray. Or **save** the imposed PDF
  instead.
- **Hands-free mode** — every job you print gets imposed and printed
  automatically, no window needed.

## Getting started

1. Download the installer from the [latest release](https://github.com/azitc-ac/Open-LeanPrint/releases/latest)
   and run it.
2. Print something — anything — to **Open-LeanPrint**.
3. The window comes up with it. Pick a layout, press **Print and close**.

That is the whole setup. No driver to approve, no configuration, no restart.

Already have PDFs? Drop them straight on the window instead.

### Privacy

Open-LeanPrint collects nothing and sends nothing — no telemetry, no update
check, no server. It does handle your documents, because that is what it is for:
[PRIVACY.md](PRIVACY.md) says exactly where they go and how long they stay.

### Code signing

Free code signing is provided by [SignPath.io](https://signpath.io/), with a
certificate from the [SignPath Foundation](https://signpath.org/). The installers
are built by [a GitHub Actions workflow](.github/workflows/release.yml) from the
tagged commit and signed from there, so a package can be traced back to the
source it came from.

> **While that certificate is being arranged**, releases carry a self-signed one
> instead. Windows will not recognise it until you say it should — the release
> notes explain the one command that does it. A self-signed certificate
> establishes that the files came from the same place, not who that place is;
> the point of the Foundation certificate is to remove that step.

Running from source instead:

```powershell
dotnet run --project src/OpenLeanPrint.App
```

It offers to add the printer on first start, just like the installed copy —
answer yes and confirm the Windows prompt. Full walkthrough:
[docs/USER-GUIDE.md](docs/USER-GUIDE.md).

## Command line

Everything the app does is scriptable:

```powershell
openleanprint impose report.pdf out.pdf --nup 2x2 --paper A4 --margin 8 --gutter 6
openleanprint impose report.pdf book.pdf --booklet --pages 1-16
openleanprint print out.pdf --printer "Office Printer" --duplex short
openleanprint watch --nup 2x2 --printer "Office Printer"   # hands-free
```

`watch` is the one that changes your day: print from any application, and a
4-up sheet comes out of the printer.

## Building

Requires only the [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet test                              # engine, capture, composition, printing
dotnet build OpenLeanPrint.Windows.sln   # everything, including the desktop app
```

The imposition engine and the capture service build and run on Linux and macOS
too; printing and the app are Windows-only and marked as such. To produce
something copyable — one self-contained executable, or an installable MSIX:

```powershell
.\scripts\New-SigningCertificate.ps1                              # once
.\scripts\Build-Installer.ps1 -CertificateSubject "CN=Your Name"  # .msi installer
.\scripts\Build-Msix.ps1 -CertificateSubject "CN=Your Name"       # .msix, app only
.\scripts\Publish-App.ps1                                         # one loose .exe
```

The **.msi** is the one to hand to someone else: it installs to Program Files,
creates the virtual printer, adds a Start-menu entry and starts Open-LeanPrint at
login. An .msix cannot create the printer — MSIX forbids install-time scripts —
so there the app asks once instead.

## Project layout

| Path | What |
|---|---|
| `src/OpenLeanPrint.Core` | Domain model and imposition engine. Platform-neutral, heavily tested. |
| `src/OpenLeanPrint.Capture` | Loopback IPP service, IPP codec, captured-folder watching. |
| `src/OpenLeanPrint.Capture.Host` | Console host that receives and stores print jobs. |
| `src/OpenLeanPrint.Compose` | Imposed sheets → output PDF, including watermarks. |
| `src/OpenLeanPrint.Print` | Output PDF → Windows printer (PDFium raster + spooler). |
| `src/OpenLeanPrint.App` | The WPF desktop app. |
| `src/OpenLeanPrint.Cli` | `openleanprint`: impose, print, watch, list-printers, sample. |
| `docs/` | Architecture, user guide, and a record of how each part was verified. |

## Status

Capture, imposition, printing, the desktop app and packaging all work and are
verified on Windows 11 ARM64. A Windows service holds the loopback port, so the
printer works from system start, with nobody logged in and with no window open.
163 automated tests; CI builds and tests on Linux and Windows.

See [docs/ROADMAP.md](docs/ROADMAP.md) for what each milestone delivered and what
is still open.

## Contributing

Contributions are welcome — see [CONTRIBUTING.md](CONTRIBUTING.md). The
imposition engine is the stable, well-tested core; printer compatibility reports
are especially useful, since every driver has its own opinions.

## Licence

[MIT](LICENSE) © Alexander Zarenko.

PDF rendering uses [PDFium](https://pdfium.googlesource.com/pdfium/) (BSD) via
[PDFtoImage](https://github.com/sungaila/PDFtoImage) (MIT), composition uses
[PdfSharpCore](https://github.com/ststeiger/PdfSharpCore) (MIT) and parsing uses
[PdfPig](https://github.com/UglyToad/PdfPig) (Apache-2.0). Ghostscript and MuPDF
are AGPL and are deliberately avoided so Open-LeanPrint can stay permissive.
