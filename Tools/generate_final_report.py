from __future__ import annotations

import re
from pathlib import Path

from PIL import Image as PILImage
from reportlab.lib import colors
from reportlab.lib.enums import TA_CENTER, TA_LEFT
from reportlab.lib.pagesizes import letter
from reportlab.lib.styles import ParagraphStyle, getSampleStyleSheet
from reportlab.lib.units import inch
from reportlab.platypus import (
    HRFlowable,
    Image,
    PageBreak,
    Paragraph,
    SimpleDocTemplate,
    Spacer,
    Table,
    TableStyle,
)


SCRIPT_DIR = Path(__file__).resolve().parent
PROJECT = SCRIPT_DIR.parent if (SCRIPT_DIR.parent / "Assets").is_dir() else SCRIPT_DIR / "PetalpalsUpgrade"
OUTPUT = PROJECT / "output" / "pdf" / "EEscobar_DIG2121_Final_04.pdf"
TEMP = PROJECT / "tmp" / "pdfs"

CREAM = colors.HexColor("#EEE9DA")
INK = colors.HexColor("#2D2925")
BROWN = colors.HexColor("#5A4136")
GREEN = colors.HexColor("#63704A")
LIGHT_GREEN = colors.HexColor("#DCE0D3")
PINK = colors.HexColor("#8A5F47")
LIGHT_PINK = colors.HexColor("#E3D4C7")
GOLD = colors.HexColor("#D7C9A5")
LAVENDER = colors.HexColor("#CFD8D9")
SOIL = colors.HexColor("#8A5F47")


def ascii_safe(text: str) -> str:
    replacements = {
        "\u2010": "-",
        "\u2011": "-",
        "\u2012": "-",
        "\u2013": "-",
        "\u2014": "-",
        "\u2212": "-",
        "\u2018": "'",
        "\u2019": "'",
        "\u201c": '"',
        "\u201d": '"',
        "\u00d7": "x",
    }
    for source, target in replacements.items():
        text = text.replace(source, target)
    return text.replace("*", "")


def enlarge_pixel_art(source: Path, destination: Path, scale: int) -> Path:
    with PILImage.open(source) as image:
        image.resize(
            (image.width * scale, image.height * scale),
            PILImage.Resampling.NEAREST,
        ).save(destination)
    return destination


def fit_image(path: Path, max_width: float, max_height: float) -> Image:
    with PILImage.open(path) as image:
        width, height = image.size
    factor = min(max_width / width, max_height / height)
    result = Image(str(path), width=width * factor, height=height * factor)
    result.hAlign = "CENTER"
    return result


def require_fresh_capture(capture: Path, source_paths: list[Path]) -> None:
    """Prevent a polished report from silently reusing pre-polish screenshots."""
    if not capture.is_file():
        raise FileNotFoundError(f"Required fresh Unity capture is missing: {capture}")
    existing_sources = [path for path in source_paths if path.is_file()]
    if not existing_sources:
        return
    newest_source = max(existing_sources, key=lambda path: path.stat().st_mtime)
    if capture.stat().st_mtime <= newest_source.stat().st_mtime:
        raise ValueError(
            f"Stale Unity capture: {capture.name} is older than {newest_source.relative_to(PROJECT)}. "
            "Rebuild the scene, complete the manual play route, and recapture the image before regenerating Final 04."
        )


def page_background(canvas, document):
    canvas.saveState()
    width, height = letter
    canvas.setFillColor(CREAM)
    canvas.rect(0, 0, width, height, fill=1, stroke=0)
    canvas.restoreState()


def page_decor(canvas, document):
    """Draw strips and footer after flowables so content cannot overpaint them."""
    canvas.saveState()
    width, height = letter
    canvas.setFillColor(GREEN)
    canvas.rect(0, height - 0.18 * inch, width, 0.18 * inch, fill=1, stroke=0)
    canvas.setFillColor(PINK)
    canvas.rect(0, 0, width, 0.12 * inch, fill=1, stroke=0)
    canvas.setStrokeColor(BROWN)
    canvas.setLineWidth(0.7)
    canvas.line(0.55 * inch, 0.35 * inch, width - 0.55 * inch, 0.35 * inch)
    canvas.setFillColor(INK)
    canvas.setFont("Helvetica", 7.5)
    canvas.drawString(0.55 * inch, 0.2 * inch, "Eneida Escobar | DIG2121 Final Project 04")
    canvas.drawRightString(width - 0.55 * inch, 0.2 * inch, f"PETALPALS | {document.page}")
    canvas.restoreState()


class DecoratedSimpleDocTemplate(SimpleDocTemplate):
    def afterPage(self):
        page_decor(self.canv, self)


def title(text: str, size: float = 22) -> Paragraph:
    return Paragraph(
        ascii_safe(text),
        ParagraphStyle(
            f"Title-{text}",
            fontName="Helvetica-Bold",
            fontSize=size,
            leading=size + 3,
            textColor=BROWN,
            alignment=TA_CENTER,
            spaceAfter=8,
        ),
    )


def section(text: str, color=GREEN) -> Paragraph:
    return Paragraph(
        ascii_safe(text),
        ParagraphStyle(
            f"Section-{text}",
            fontName="Helvetica-Bold",
            fontSize=14,
            leading=17,
            textColor=color,
            spaceBefore=4,
            spaceAfter=5,
        ),
    )


def body(text: str, font_size: float = 9.2, leading: float = 12.6) -> Paragraph:
    return Paragraph(
        ascii_safe(text),
        ParagraphStyle(
            "Body",
            fontName="Helvetica",
            fontSize=font_size,
            leading=leading,
            textColor=INK,
            alignment=TA_LEFT,
            spaceAfter=6,
        ),
    )


def badge(text: str, background) -> Table:
    item = Paragraph(
        f"<b>{ascii_safe(text)}</b>",
        ParagraphStyle(
            "Badge",
            fontName="Helvetica-Bold",
            fontSize=8,
            leading=10,
            alignment=TA_CENTER,
            textColor=INK,
        ),
    )
    table = Table([[item]], colWidths=[1.72 * inch], rowHeights=[0.34 * inch])
    table.setStyle(
        TableStyle(
            [
                ("BACKGROUND", (0, 0), (-1, -1), background),
                ("BOX", (0, 0), (-1, -1), 1.2, BROWN),
                ("VALIGN", (0, 0), (-1, -1), "MIDDLE"),
            ]
        )
    )
    return table


def info_card(card_title: str, card_body: str, background, width: float) -> Table:
    title_p = Paragraph(
        f"<b>{ascii_safe(card_title)}</b>",
        ParagraphStyle(
            f"CardTitle-{card_title}",
            fontName="Helvetica-Bold",
            fontSize=9.5,
            leading=12,
            textColor=INK,
        ),
    )
    body_p = Paragraph(
        ascii_safe(card_body),
        ParagraphStyle(
            f"CardBody-{card_title}",
            fontName="Helvetica",
            fontSize=8.1,
            leading=10.8,
            textColor=INK,
        ),
    )
    table = Table([[title_p], [body_p]], colWidths=[width])
    table.setStyle(
        TableStyle(
            [
                ("BACKGROUND", (0, 0), (-1, -1), background),
                ("BOX", (0, 0), (-1, -1), 1.1, BROWN),
                ("LEFTPADDING", (0, 0), (-1, -1), 9),
                ("RIGHTPADDING", (0, 0), (-1, -1), 9),
                ("TOPPADDING", (0, 0), (-1, 0), 7),
                ("BOTTOMPADDING", (0, -1), (-1, -1), 8),
            ]
        )
    )
    return table


def two_cards(left: Table, right: Table) -> Table:
    return Table(
        [[left, right]],
        colWidths=[3.55 * inch, 3.55 * inch],
        style=TableStyle(
            [
                ("VALIGN", (0, 0), (-1, -1), "TOP"),
                ("LEFTPADDING", (0, 0), (-1, -1), 2),
                ("RIGHTPADDING", (0, 0), (-1, -1), 2),
            ]
        ),
    )


def build_report() -> None:
    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    TEMP.mkdir(parents=True, exist_ok=True)

    art_archive = PROJECT / "Assets" / "Art" / "Concept" / "FinalPixilartImportArchive.png"
    village = PROJECT / "Docs" / "Part4VillageTownsfolk.png"
    opening = PROJECT / "Docs" / "Part4OpeningStory.png"
    require_fresh_capture(
        village,
        [
            PROJECT / "Assets" / "Editor" / "FinalArtGenerator.cs",
            PROJECT / "Assets" / "Art" / "Characters" / "FarmerOptions.png",
            PROJECT / "Assets" / "Art" / "Characters" / "TownsfolkSheet.png",
            PROJECT / "Assets" / "Art" / "Characters" / "TownsfolkPixilartBoard.png",
            PROJECT / "Assets" / "Scripts" / "Farming" / "PetalpalsGameController.cs",
            PROJECT / "Assets" / "Scripts" / "Farming" / "PetalpalCompanion.cs",
            PROJECT / "Assets" / "Scripts" / "Player" / "FarmerChoiceController.cs",
            PROJECT / "Assets" / "Scripts" / "Story" / "TownsfolkStoryController.cs",
        ],
    )
    require_fresh_capture(
        opening,
        [
            PROJECT / "Assets" / "Art" / "Characters" / "FarmerOptions.png",
            PROJECT / "Assets" / "Scripts" / "Player" / "FarmerChoiceController.cs",
            PROJECT / "Assets" / "Scripts" / "Story" / "TownsfolkStoryController.cs",
        ],
    )
    farmer_sheet = enlarge_pixel_art(PROJECT / "Assets" / "Art" / "Characters" / "FarmerOptions.png", TEMP / "FarmerOptions_zoom.png", 6)
    crop_sheet = enlarge_pixel_art(PROJECT / "Assets" / "Art" / "Crops" / "PetalpalsStarterCrops.png", TEMP / "StarterCrops_zoom.png", 8)
    petalpal_sheet = enlarge_pixel_art(PROJECT / "Assets" / "Art" / "Characters" / "PetalpalsAnimalSheet.png", TEMP / "Petalpals_zoom.png", 10)
    townsfolk_sheet = enlarge_pixel_art(PROJECT / "Assets" / "Art" / "Characters" / "TownsfolkSheet.png", TEMP / "Townsfolk_zoom.png", 6)
    townsfolk_board = enlarge_pixel_art(PROJECT / "Assets" / "Art" / "Characters" / "TownsfolkPixilartBoard.png", TEMP / "TownsfolkPixilartBoard_zoom.png", 4)

    written_markdown = (PROJECT / "Docs" / "WrittenComponent.md").read_text(encoding="utf-8")
    written_body = re.sub(r"(?m)^#.*$\n?", "", written_markdown).strip()
    paragraphs = [part.strip() for part in written_body.split("\n\n") if part.strip()]
    word_count = len(re.findall(r"\b[\w][\w'’-]*\b", written_body, flags=re.UNICODE))
    if not 500 <= word_count <= 550:
        raise ValueError(f"Written component must be 500-550 words, found {word_count}.")
    if len(paragraphs) != 6:
        raise ValueError(f"Expected six written-component paragraphs, found {len(paragraphs)}.")

    document = DecoratedSimpleDocTemplate(
        str(OUTPUT),
        pagesize=letter,
        rightMargin=0.55 * inch,
        leftMargin=0.55 * inch,
        topMargin=0.44 * inch,
        bottomMargin=0.46 * inch,
        title="Petalpals - DIG2121 Final Project 04",
        author="Eneida Escobar",
        subject="Parts 1-4 project update and written component",
        creator="Eneida Escobar",
    )
    story = []

    # Page 1: cover and current playable build.
    story.extend(
        [
            Spacer(1, 0.08 * inch),
            title("PETALPALS", 30),
            Paragraph(
                "A cozy farming and creature-collecting game",
                ParagraphStyle("Subtitle", fontName="Helvetica-Bold", fontSize=14, leading=18, alignment=TA_CENTER, textColor=GREEN, spaceAfter=9),
            ),
            Table(
                [[badge("PARTS 1-4 COMPLETE", LIGHT_GREEN), badge("5 CROPS", GOLD), badge("5 PETALPALS", LIGHT_PINK)]],
                colWidths=[2.25 * inch] * 3,
                hAlign="CENTER",
                style=TableStyle([("VALIGN", (0, 0), (-1, -1), "MIDDLE")]),
            ),
            Spacer(1, 0.12 * inch),
            fit_image(village, 7.3 * inch, 4.05 * inch),
            Spacer(1, 0.11 * inch),
            info_card(
                "ONE-SENTENCE PITCH",
                "Restore Grandmother Marianna's homestead in a cozy 2D farming adventure where five ordinary harvests prepare that crop's exact sixth planted seed to awaken as a collectible Petalpal.",
                LIGHT_GREEN,
                7.15 * inch,
            ),
            Spacer(1, 0.09 * inch),
            two_cards(
                info_card("COURSE SCOPE", "Five crops, five Petalpals, three five-second growth days, and one loop that fits a ten-minute grading session.", LIGHT_PINK, 3.45 * inch),
                info_card("DELIVERABLE", "Unity 2D project, reproducible Unity pixel art, named Pixilart editor autosaves, six gallery uploads pending approval, documentation, and public source under Eneida's account.", LAVENDER, 3.45 * inch),
            ),
        ]
    )

    # Page 2: Unity pixel art and Pixilart archive workflow.
    story.extend(
        [
            PageBreak(),
            title("UNITY PIXEL ART + PIXILART ACCOUNT QUEUE", 20),
            body("The final character, building, and farm PNG sheets are created inside Unity with direct pixel placement and the Willowroot Earth palette. Eighteen named editor autosaves were independently visible in the signed-in EneidaMariaEsc Pixilart editor, including the 1024 x 589 complete archive, PetalpalsAnimalSprites, Townsfolk48, farmers, buildings, tiles, and crops. The gallery still reports exactly: 'You have (6) uploaded art pending approval'. Editor autosaves are not described as public gallery submissions, approvals, cloud files, or proof that the pixels originated in Pixilart.", 8.9, 12.2),
            fit_image(art_archive, 7.2 * inch, 2.95 * inch),
            section("Five Starter Crops", SOIL),
            fit_image(crop_sheet, 5.45 * inch, 1.35 * inch),
            body("Corn, strawberry, carrot, pumpkin, and turnip each have four growth stages and a reusable Unity CropDefinition data entry.", 8.3, 10.8),
            section("Farmers, Petalpals, and Townsfolk", PINK),
            Table(
                [
                    [fit_image(farmer_sheet, 1.75 * inch, 0.92 * inch), fit_image(petalpal_sheet, 3.6 * inch, 0.92 * inch), fit_image(townsfolk_board, 2.0 * inch, 0.92 * inch)],
                    [body("Kevin and Eneida: 9 frames each, 18 total.", 7.2, 8.8), body("Cobkin, Berribloom, Rootrunner, Gourdling, and Cloudroot.", 7.2, 8.8), body("Townsfolk48: named 240 x 144 editor autosave; not a gallery approval.", 7.2, 8.8)],
                ],
                colWidths=[2.0 * inch, 3.55 * inch, 1.55 * inch],
                style=TableStyle(
                    [
                        ("BACKGROUND", (0, 0), (-1, -1), LIGHT_PINK),
                        ("BOX", (0, 0), (-1, -1), 1.0, BROWN),
                        ("INNERGRID", (0, 0), (-1, -1), 0.5, colors.HexColor("#C98C8F")),
                        ("VALIGN", (0, 0), (-1, -1), "MIDDLE"),
                        ("ALIGN", (0, 0), (-1, 0), "CENTER"),
                        ("LEFTPADDING", (0, 0), (-1, -1), 6),
                        ("RIGHTPADDING", (0, 0), (-1, -1), 6),
                        ("TOPPADDING", (0, 0), (-1, -1), 6),
                        ("BOTTOMPADDING", (0, 0), (-1, -1), 6),
                    ]
                ),
            ),
        ]
    )

    # Page 3: playable loop and UI.
    story.extend(
        [
            PageBreak(),
            title("PLAYABLE FARMING-TO-PETALPAL LOOP", 20),
            fit_image(village, 7.25 * inch, 4.0 * inch),
            Spacer(1, 0.08 * inch),
            Table(
                [[
                    info_card("1. FARM", "Walk, choose the hoe, seeds, or water with 1, 2, or 3, then press E beside a plot.", GOLD, 2.25 * inch),
                    info_card("2. GROW + SELL", "Water crops for three quick days. Harvest, open Willowroot Market with B, sell produce, and buy seeds.", LIGHT_GREEN, 2.25 * inch),
                    info_card("3. DISCOVER", "After five ordinary harvests, the sixth planted crop becomes a wiggling Petalpal. The first one bonds with the player for life.", LAVENDER, 2.25 * inch),
                ]],
                colWidths=[2.37 * inch] * 3,
                style=TableStyle([("VALIGN", (0, 0), (-1, -1), "TOP")]),
            ),
            Spacer(1, 0.11 * inch),
            section("Readable Interface and Progression", GREEN),
            two_cards(
                info_card("BOTTOM BAR + PROMPTS", "Numbered actions, visible Q/R seed controls, time, coins, sales, memories, Petalpal progress, shortcuts, and a NEXT prompt share the bottom interface. Gameplay type starts at 20 px at 720p and grows at 1080p.", colors.HexColor("#FFF0D2"), 3.45 * inch),
                info_card("PETALDEX + MARKET", "Compact field-guide cards show one lifelong first friend plus four unique neighbor bonds. Willowroot Market keeps species, prices, owned amounts, unlocks, and sixth-plant progress readable.", colors.HexColor("#FFF0D2"), 3.45 * inch),
            ),
        ]
    )

    # Page 4: story, neighbors, and testing.
    story.extend(
        [
            PageBreak(),
            title("STORY, TOWNSFOLK, AND TESTING", 20),
            fit_image(opening, 7.25 * inch, 3.85 * inch),
            Spacer(1, 0.07 * inch),
            body("After Kevin or Eneida is chosen and the one-time player name is confirmed, one complete letter explains that Grandmother Marianna has passed away and left Willowroot Homestead to the player. Its closing is not cropped. Marianna says the four neighbors eagerly wait to talk and that the first Petalpal will become the player's lifelong friend.", 9, 12.3),
            section("Four Responsive Neighbors", PINK),
            Table(
                [[fit_image(townsfolk_sheet, 4.1 * inch, 1.05 * inch), body("<b>Rowan</b>, Willowroot Market owner<br/><b>Maeve</b>, lifelong friend and carpenter<br/><b>Jun</b>, Marianna's farming mentee<br/><b>Theo or Nora</b>, affectionate garden courier", 8.2, 10.8)]],
                colWidths=[4.5 * inch, 2.6 * inch],
                style=TableStyle([("BACKGROUND", (0, 0), (-1, -1), LAVENDER), ("BOX", (0, 0), (-1, -1), 1.0, BROWN), ("VALIGN", (0, 0), (-1, -1), "MIDDLE"), ("LEFTPADDING", (0, 0), (-1, -1), 8), ("RIGHTPADDING", (0, 0), (-1, -1), 8)]),
            ),
            Spacer(1, 0.09 * inch),
            two_cards(
                info_card("THREE-PART STORIES", "Press F to talk. Short, warm sentences explain each introduction, one unique Petalpal bond, and a final reflection a young reader can understand.", LIGHT_PINK, 3.45 * inch),
                info_card("LEGACY ENDING", "Five Petalpals plus four closed final stories open Marianna's letter. It names the first friend and promises that companion a loved home for life.", LIGHT_GREEN, 3.45 * inch),
            ),
        ]
    )

    headings = [
        "What I Have Completed So Far",
        "What Inspired Me",
        "Instructor Feedback and Revised Scope",
        "My Process",
        "Story, Townsfolk, and Testing",
        "What I Want Feedback On",
    ]

    # Pages 5-6: the required 500-550 word reflection.
    story.extend(
        [
            PageBreak(),
            title("WRITTEN COMPONENT", 22),
            Paragraph(f"Required reflection | {word_count} words", ParagraphStyle("WordCount", fontName="Helvetica-Bold", fontSize=9, leading=12, alignment=TA_CENTER, textColor=GREEN, spaceAfter=9)),
            HRFlowable(width="100%", thickness=1.2, color=PINK, spaceAfter=8),
        ]
    )
    for heading, paragraph in zip(headings[:3], paragraphs[:3]):
        story.append(section(heading, PINK if heading == headings[2] else GREEN))
        story.append(body(paragraph, 9.25, 12.8))

    story.extend([PageBreak(), title("WRITTEN COMPONENT - CONTINUED", 19)])
    for heading, paragraph in zip(headings[3:], paragraphs[3:]):
        story.append(section(heading, GREEN))
        story.append(body(paragraph, 9.25, 12.8))

    story.extend(
        [
            Spacer(1, 0.06 * inch),
            info_card(
                "VERIFIED PROJECT STATUS",
                "The final verification targets cover the Tilemap farm, movement, collision, camera, eighteen 48 x 48 farmer frames, fifteen 48 x 48 animated townsfolk frames, 18 plots, five crop entries, exact sixth-plant reservation, five fictional species, cream companion chatter, one permanent player bond plus four unique neighbor bonds, large responsive text, an uncropped one-page inheritance letter, child-friendly stories, the four-story completion gate, and the reopenable Marianna ending. June Songbirds (Google Actions Sound Library, CC BY 4.0) was converted from unsupported Ogg Opus to high-quality Ogg Vorbis, imported, assigned, looped, and verified in the final Windows build with zero runtime log issues.",
                LIGHT_GREEN,
                7.12 * inch,
            ),
            Spacer(1, 0.09 * inch),
            Table(
                [[Paragraph("<b>Project:</b> Petalpals", getSampleStyleSheet()["BodyText"]), Paragraph("<b>Student:</b> Eneida Escobar", getSampleStyleSheet()["BodyText"])], [Paragraph("<b>Course:</b> DIG2121", getSampleStyleSheet()["BodyText"]), Paragraph("<b>Submission:</b> Final Project 04", getSampleStyleSheet()["BodyText"])]],
                colWidths=[3.55 * inch, 3.55 * inch],
                style=TableStyle([("BACKGROUND", (0, 0), (-1, -1), LIGHT_PINK), ("BOX", (0, 0), (-1, -1), 1.0, BROWN), ("INNERGRID", (0, 0), (-1, -1), 0.5, BROWN), ("LEFTPADDING", (0, 0), (-1, -1), 10), ("RIGHTPADDING", (0, 0), (-1, -1), 10), ("TOPPADDING", (0, 0), (-1, -1), 8), ("BOTTOMPADDING", (0, 0), (-1, -1), 8)]),
            ),
        ]
    )

    document.build(story, onFirstPage=page_background, onLaterPages=page_background)


if __name__ == "__main__":
    build_report()
