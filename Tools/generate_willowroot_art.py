from pathlib import Path

from PIL import Image, ImageColor, ImageDraw


SCRIPT_DIR = Path(__file__).resolve().parent
PROJECT = SCRIPT_DIR.parent if (SCRIPT_DIR.parent / "Assets").is_dir() else SCRIPT_DIR / "PetalpalsUpgrade"
ROOT = PROJECT / "Assets" / "Art" / "Characters"
CROP_SHEET = ROOT.parent / "Crops" / "PetalpalsStarterCrops.png"

TRANSPARENT = (0, 0, 0, 0)
BARK = "#2D2925"
WALNUT = "#5A4136"
CLAY = "#8A5F47"
RUST = "#9A6A52"
MOSS = "#63704A"
PINE = "#3F5545"
DENIM = "#526A78"
SLATE = "#6E7B80"
STONE = "#9AA09B"
SAGE = "#89977B"
OAT = "#D7C9A5"
CREAM = "#EEE9DA"
SKIN_LIGHT = "#C99B75"
SKIN_DEEP = "#8D674F"
SKIN_FAIR = "#E5BD99"
SKIN_FAIR_LIGHT = "#F3D5B5"
SKIN_FAIR_SHADOW = "#C88D68"
SKIN_PALE = "#F2DCC7"
SKIN_PALE_LIGHT = "#FFF3E5"
SKIN_PALE_SHADOW = "#D8AF8D"
DIRTY_BLONDE = "#9F824A"
DIRTY_BLONDE_LIGHT = "#C2A466"
DIRTY_BLONDE_DARK = "#705633"


def rect(draw, xy, color):
    draw.rectangle(xy, fill=color)


def pixels(draw, points, color, ox=0, oy=0):
    for x, y in points:
        draw.point((x + ox, y + oy), fill=color)


def farmer_frame(image, ox, oy, *, name, step=0):
    """Draw a detailed, big-headed cozy-adventure farmer in a 24x24 frame."""
    d = ImageDraw.Draw(image)
    female = name == "Eneida"
    skin = SKIN_FAIR if female else SKIN_PALE
    skin_light = SKIN_FAIR_LIGHT if female else SKIN_PALE_LIGHT
    skin_shadow = SKIN_FAIR_SHADOW if female else SKIN_PALE_SHADOW
    hair = WALNUT if female else DIRTY_BLONDE
    hair_light = CLAY if female else DIRTY_BLONDE_LIGHT
    hair_dark = BARK if female else DIRTY_BLONDE_DARK
    jacket = SAGE if female else DENIM
    accent = SLATE if female else MOSS

    # Walking offsets keep both farmers lively without changing their silhouettes.
    left_foot = 7 + (1 if step == 1 else 0)
    right_foot = 13 - (1 if step == 2 else 0)

    if female:
        # Eneida has a softer A-line silhouette: cream blouse, sage pinafore,
        # walnut belt, blue-grey satchel, fitted leggings, and ankle boots.
        rect(d, (ox + 8, oy + 19, ox + 10, oy + 21), WALNUT)
        rect(d, (ox + 13, oy + 19, ox + 15, oy + 21), WALNUT)
        rect(d, (ox + left_foot, oy + 21, ox + left_foot + 3, oy + 23), BARK)
        rect(d, (ox + right_foot, oy + 21, ox + right_foot + 3, oy + 23), BARK)
        pixels(d, [(left_foot + 1, 21), (right_foot + 1, 21)], OAT, ox, oy)

        rect(d, (ox + 7, oy + 12, ox + 16, oy + 17), BARK)
        rect(d, (ox + 8, oy + 12, ox + 15, oy + 16), CREAM)
        rect(d, (ox + 5, oy + 13, ox + 7, oy + 17), BARK)
        rect(d, (ox + 5, oy + 14, ox + 6, oy + 16), OAT)
        rect(d, (ox + 16, oy + 13, ox + 18, oy + 17), BARK)
        rect(d, (ox + 17, oy + 14, ox + 18, oy + 16), OAT)
        pixels(d, [(6, 18), (17, 18)], skin_shadow, ox, oy)

        pixels(d, [(8, 13), (15, 13)], SAGE, ox, oy)
        rect(d, (ox + 9, oy + 14, ox + 14, oy + 17), SAGE)
        pixels(d, [(10, 14), (13, 14)], OAT, ox, oy)
        rect(d, (ox + 7, oy + 17, ox + 16, oy + 18), WALNUT)
        pixels(d, [(11, 17), (12, 17)], OAT, ox, oy)
        rect(d, (ox + 7, oy + 19, ox + 16, oy + 20), BARK)
        rect(d, (ox + 8, oy + 18, ox + 15, oy + 20), SAGE)
        pixels(d, [(7, 20), (16, 20)], SAGE, ox, oy)

        rect(d, (ox + 18, oy + 15, ox + 20, oy + 19), BARK)
        rect(d, (ox + 18, oy + 16, ox + 19, oy + 18), accent)
        pixels(d, [(19, 16)], STONE, ox, oy)
    else:
        # Kevin keeps the compact field-jacket silhouette.
        rect(d, (ox + 7, oy + 18, ox + 10, oy + 21), WALNUT)
        rect(d, (ox + 13, oy + 18, ox + 16, oy + 21), WALNUT)
        rect(d, (ox + left_foot, oy + 21, ox + left_foot + 3, oy + 23), BARK)
        rect(d, (ox + right_foot, oy + 21, ox + right_foot + 3, oy + 23), BARK)
        pixels(d, [(left_foot + 1, 21), (right_foot + 1, 21)], STONE, ox, oy)

        rect(d, (ox + 5, oy + 12, ox + 18, oy + 20), BARK)
        rect(d, (ox + 6, oy + 13, ox + 17, oy + 19), jacket)
        rect(d, (ox + 3, oy + 13, ox + 6, oy + 19), BARK)
        rect(d, (ox + 4, oy + 14, ox + 5, oy + 18), accent)
        rect(d, (ox + 18, oy + 14, ox + 20, oy + 19), BARK)
        rect(d, (ox + 18, oy + 15, ox + 19, oy + 18), accent)
        pixels(d, [(5, 19), (19, 19)], skin_shadow, ox, oy)
        rect(d, (ox + 10, oy + 12, ox + 13, oy + 18), CREAM)
        pixels(d, [(9, 13), (14, 13)], OAT, ox, oy)
        pixels(d, [(11, 15), (12, 17)], BARK, ox, oy)
        rect(d, (ox + 6, oy + 18, ox + 17, oy + 19), WALNUT)
        pixels(d, [(11, 18), (12, 18)], OAT, ox, oy)

    # Neck and large readable face.
    rect(d, (ox + 10, oy + 11, ox + 13, oy + 14), skin_shadow)
    rect(d, (ox + 7, oy + 3, ox + 16, oy + 12), skin)
    rect(d, (ox + 8, oy + 4, ox + 15, oy + 5), skin_light)
    pixels(d, [(7, 9), (16, 9), (8, 12), (15, 12)], skin_shadow, ox, oy)

    # Individual hairstyles. Eneida has a side-swept fringe and softly waved
    # long hair; Kevin's dirty-blonde hair stays fully visible.
    if female:
        rect(d, (ox + 6, oy + 2, ox + 17, oy + 5), hair_dark)
        rect(d, (ox + 7, oy + 1, ox + 16, oy + 4), hair)
        pixels(d, [(6, 3), (17, 3), (8, 1), (15, 1)], hair, ox, oy)
        rect(d, (ox + 5, oy + 5, ox + 7, oy + 13), hair_dark)
        rect(d, (ox + 16, oy + 5, ox + 18, oy + 13), hair_dark)
        rect(d, (ox + 6, oy + 7, ox + 7, oy + 14), hair)
        rect(d, (ox + 16, oy + 7, ox + 17, oy + 14), hair)
        pixels(d, [(5, 14), (6, 15), (7, 13), (18, 14), (17, 15), (16, 13)], hair_dark, ox, oy)
        rect(d, (ox + 8, oy + 2, ox + 15, oy + 2), SAGE)
        pixels(d, [(16, 2), (17, 1), (18, 2), (17, 3)], OAT, ox, oy)
        pixels(d, [(7, 3), (10, 1), (14, 2), (6, 8), (17, 7), (6, 12), (17, 11)], hair_light, ox, oy)
        pixels(d, [(8, 4), (9, 4), (10, 5), (15, 4)], hair_dark, ox, oy)
    else:
        rect(d, (ox + 6, oy + 2, ox + 17, oy + 5), hair_dark)
        rect(d, (ox + 7, oy + 1, ox + 16, oy + 4), hair)
        pixels(d, [(8, 1), (11, 2), (15, 1), (7, 4), (16, 3)], hair_light, ox, oy)
        rect(d, (ox + 6, oy + 5, ox + 7, oy + 8), hair_dark)
        rect(d, (ox + 16, oy + 4, ox + 17, oy + 8), hair_dark)
        pixels(d, [(7, 5), (16, 5)], hair, ox, oy)

    # Brows, two-tone eyes, nose, cheeks, and a small friendly smile.
    pixels(d, [(9, 6), (10, 6), (13, 6), (14, 6)], hair_dark, ox, oy)
    pixels(d, [(9, 7), (14, 7)], CREAM, ox, oy)
    pixels(d, [(9, 8), (14, 8)], BARK, ox, oy)
    if female:
        pixels(d, [(8, 7), (15, 7)], hair_dark, ox, oy)
    pixels(d, [(12, 9)], skin_shadow, ox, oy)
    pixels(d, [(8, 10), (15, 10)], RUST, ox, oy)
    pixels(d, [(11, 11), (12, 11)], BARK, ox, oy)
    pixels(d, [(12, 12)], skin_light, ox, oy)


def farmer_back_frame(image, ox, oy, *, name, step=0):
    """Draw the rear view with visibly alternating arms and feet."""
    d = ImageDraw.Draw(image)
    female = name == "Eneida"
    skin = SKIN_FAIR if female else SKIN_PALE
    skin_shadow = SKIN_FAIR_SHADOW if female else SKIN_PALE_SHADOW
    hair = WALNUT if female else DIRTY_BLONDE
    hair_light = CLAY if female else DIRTY_BLONDE_LIGHT
    hair_dark = BARK if female else DIRTY_BLONDE_DARK
    coat = SAGE if female else DENIM

    left_foot = 7 + (1 if step == 1 else 0)
    right_foot = 13 - (1 if step == 2 else 0)
    rect(d, (ox + 8, oy + 19, ox + 10, oy + 21), WALNUT)
    rect(d, (ox + 13, oy + 19, ox + 15, oy + 21), WALNUT)
    rect(d, (ox + left_foot, oy + 21, ox + left_foot + 3, oy + 23), BARK)
    rect(d, (ox + right_foot, oy + 21, ox + right_foot + 3, oy + 23), BARK)
    pixels(d, [(left_foot + 1, 21), (right_foot + 1, 21)], OAT if female else STONE, ox, oy)

    left_arm_y = 13 + (1 if step == 1 else 0)
    right_arm_y = 13 + (1 if step == 2 else 0)
    rect(d, (ox + 5, oy + left_arm_y, ox + 7, oy + left_arm_y + 5), BARK)
    rect(d, (ox + 6, oy + left_arm_y + 1, ox + 7, oy + left_arm_y + 4), CREAM if female else coat)
    rect(d, (ox + 16, oy + right_arm_y, ox + 18, oy + right_arm_y + 5), BARK)
    rect(d, (ox + 16, oy + right_arm_y + 1, ox + 17, oy + right_arm_y + 4), CREAM if female else coat)
    pixels(d, [(6, left_arm_y + 6), (17, right_arm_y + 6)], skin_shadow, ox, oy)

    if female:
        rect(d, (ox + 7, oy + 12, ox + 16, oy + 17), BARK)
        rect(d, (ox + 8, oy + 13, ox + 15, oy + 17), CREAM)
        pixels(d, [(8, 13), (15, 13)], SAGE, ox, oy)
        rect(d, (ox + 9, oy + 14, ox + 14, oy + 17), SAGE)
        rect(d, (ox + 7, oy + 17, ox + 16, oy + 18), WALNUT)
        rect(d, (ox + 8, oy + 18, ox + 15, oy + 20), SAGE)
        pixels(d, [(7, 20), (16, 20), (11, 17), (12, 17)], OAT, ox, oy)
    else:
        rect(d, (ox + 6, oy + 12, ox + 17, oy + 20), BARK)
        rect(d, (ox + 7, oy + 13, ox + 16, oy + 19), coat)
        rect(d, (ox + 9, oy + 14, ox + 14, oy + 18), MOSS)
        rect(d, (ox + 10, oy + 15, ox + 13, oy + 18), WALNUT)
        pixels(d, [(11, 15), (12, 15)], OAT, ox, oy)

    rect(d, (ox + 10, oy + 10, ox + 13, oy + 13), skin)
    if female:
        rect(d, (ox + 6, oy + 2, ox + 17, oy + 11), hair_dark)
        rect(d, (ox + 7, oy + 1, ox + 16, oy + 10), hair)
        rect(d, (ox + 5, oy + 5, ox + 7, oy + 14), hair_dark)
        rect(d, (ox + 16, oy + 5, ox + 18, oy + 14), hair_dark)
        pixels(d, [(6, 15), (7, 13), (17, 15), (16, 13)], hair, ox, oy)
        rect(d, (ox + 8, oy + 2, ox + 15, oy + 2), SAGE)
        pixels(d, [(16, 2), (17, 1), (18, 2), (17, 3)], OAT, ox, oy)
        pixels(d, [(8, 3), (11, 2), (14, 4), (6, 8), (17, 9)], hair_light, ox, oy)
    else:
        rect(d, (ox + 6, oy + 2, ox + 17, oy + 9), hair_dark)
        rect(d, (ox + 7, oy + 1, ox + 16, oy + 8), hair)
        pixels(d, [(8, 1), (11, 2), (15, 1), (7, 5), (16, 4)], hair_light, ox, oy)


def farmer_side_frame(image, ox, oy, *, name, step=0):
    """Draw the right-facing profile; Unity mirrors it for left movement."""
    d = ImageDraw.Draw(image)
    female = name == "Eneida"
    skin = SKIN_FAIR if female else SKIN_PALE
    skin_light = SKIN_FAIR_LIGHT if female else SKIN_PALE_LIGHT
    skin_shadow = SKIN_FAIR_SHADOW if female else SKIN_PALE_SHADOW
    hair = WALNUT if female else DIRTY_BLONDE
    hair_light = CLAY if female else DIRTY_BLONDE_LIGHT
    hair_dark = BARK if female else DIRTY_BLONDE_DARK
    coat = SAGE if female else DENIM

    rear_foot = 8 + (2 if step == 2 else 0)
    front_foot = 13 + (2 if step == 1 else 0)
    rect(d, (ox + 9, oy + 18, ox + 11, oy + 21), WALNUT)
    rect(d, (ox + 13, oy + 18, ox + 15, oy + 21), WALNUT)
    rect(d, (ox + rear_foot, oy + 21, ox + rear_foot + 3, oy + 23), BARK)
    rect(d, (ox + front_foot, oy + 21, ox + front_foot + 3, oy + 23), BARK)
    pixels(d, [(rear_foot + 1, 21), (front_foot + 2, 21)], OAT if female else STONE, ox, oy)

    if female:
        rect(d, (ox + 7, oy + 12, ox + 16, oy + 18), BARK)
        rect(d, (ox + 8, oy + 13, ox + 15, oy + 16), CREAM)
        rect(d, (ox + 10, oy + 14, ox + 15, oy + 17), SAGE)
        rect(d, (ox + 8, oy + 17, ox + 16, oy + 18), WALNUT)
        rect(d, (ox + 9, oy + 18, ox + 16, oy + 20), SAGE)
        pixels(d, [(8, 20), (16, 20), (12, 17)], OAT, ox, oy)
    else:
        rect(d, (ox + 7, oy + 12, ox + 17, oy + 20), BARK)
        rect(d, (ox + 8, oy + 13, ox + 16, oy + 19), coat)
        rect(d, (ox + 8, oy + 15, ox + 10, oy + 18), MOSS)
        pixels(d, [(12, 15), (13, 17)], OAT, ox, oy)

    # The near arm swings opposite the leading leg; the far hand peeks behind.
    near_arm_y = 13 + (2 if step == 2 else 0)
    far_arm_y = 15 + (1 if step == 1 else 0)
    rect(d, (ox + 6, oy + far_arm_y, ox + 8, oy + far_arm_y + 3), BARK)
    pixels(d, [(7, far_arm_y + 4)], skin_shadow, ox, oy)
    rect(d, (ox + 15, oy + near_arm_y, ox + 18, oy + near_arm_y + 5), BARK)
    rect(d, (ox + 16, oy + near_arm_y + 1, ox + 17, oy + near_arm_y + 4), CREAM if female else coat)
    pixels(d, [(17, near_arm_y + 6)], skin_shadow, ox, oy)

    rect(d, (ox + 10, oy + 10, ox + 13, oy + 13), skin_shadow)
    rect(d, (ox + 8, oy + 3, ox + 16, oy + 12), skin)
    rect(d, (ox + 10, oy + 4, ox + 15, oy + 5), skin_light)
    pixels(d, [(16, 8), (15, 11)], skin_shadow, ox, oy)
    if female:
        rect(d, (ox + 6, oy + 3, ox + 10, oy + 13), hair_dark)
        rect(d, (ox + 7, oy + 2, ox + 15, oy + 5), hair)
        rect(d, (ox + 6, oy + 8, ox + 8, oy + 15), hair)
        pixels(d, [(7, 16), (8, 14), (9, 3), (12, 2), (7, 8)], hair_light, ox, oy)
        rect(d, (ox + 9, oy + 3, ox + 14, oy + 3), SAGE)
        pixels(d, [(8, 2), (7, 1), (6, 2), (7, 3)], OAT, ox, oy)
        pixels(d, [(13, 5), (14, 6)], hair_dark, ox, oy)
    else:
        rect(d, (ox + 7, oy + 2, ox + 16, oy + 5), hair_dark)
        rect(d, (ox + 8, oy + 1, ox + 15, oy + 4), hair)
        pixels(d, [(9, 1), (12, 2), (15, 1)], hair_light, ox, oy)
        rect(d, (ox + 7, oy + 5, ox + 8, oy + 9), hair_dark)

    pixels(d, [(14, 7)], CREAM, ox, oy)
    pixels(d, [(15, 8)], BARK, ox, oy)
    if female:
        pixels(d, [(15, 7)], hair_dark, ox, oy)
    pixels(d, [(16, 9)], skin_shadow, ox, oy)
    pixels(d, [(14, 11)], RUST, ox, oy)
    pixels(d, [(15, 11)], BARK, ox, oy)


def make_farmers():
    image = Image.new("RGBA", (72, 144), TRANSPARENT)
    for frame, step in enumerate((0, 1, 2)):
        farmer_frame(image, frame * 24, 0, name="Kevin", step=step)
        farmer_back_frame(image, frame * 24, 24, name="Kevin", step=step)
        farmer_side_frame(image, frame * 24, 48, name="Kevin", step=step)
        farmer_frame(image, frame * 24, 72, name="Eneida", step=step)
        farmer_back_frame(image, frame * 24, 96, name="Eneida", step=step)
        farmer_side_frame(image, frame * 24, 120, name="Eneida", step=step)
    image.save(ROOT / "FarmerOptions.png")


def townsfolk_frame(image, ox, *, role):
    d = ImageDraw.Draw(image)
    schemes = {
        "Maeve": (CLAY, WALNUT, SKIN_DEEP, CREAM, RUST),
        "Jun": (PINE, BARK, SKIN_LIGHT, OAT, MOSS),
        "Lila": (DENIM, WALNUT, SKIN_DEEP, STONE, CLAY),
        "Bram": (OAT, SLATE, SKIN_LIGHT, CLAY, CREAM),
    }
    coat, hair, skin, accent, detail = schemes[role]
    # Feet, trousers, outlined coat, sleeves, collar, belt, and hands.
    rect(d, (ox + 7, 18, ox + 10, 21), WALNUT)
    rect(d, (ox + 13, 18, ox + 16, 21), WALNUT)
    rect(d, (ox + 6, 21, ox + 10, 23), BARK)
    rect(d, (ox + 13, 21, ox + 17, 23), BARK)
    rect(d, (ox + 5, 12, ox + 18, 20), BARK)
    rect(d, (ox + 6, 13, ox + 17, 19), coat)
    rect(d, (ox + 3, 14, ox + 6, 19), BARK)
    rect(d, (ox + 18, 14, ox + 20, 19), BARK)
    pixels(d, [(5, 19), (19, 19)], skin, ox, 0)
    pixels(d, [(9, 13), (14, 13)], accent, ox, 0)
    rect(d, (ox + 10, 12, ox + 13, 18), accent)
    rect(d, (ox + 6, 18, ox + 17, 19), WALNUT)
    pixels(d, [(11, 18), (12, 18)], OAT, ox, 0)

    # Head, face lighting, brows, eyes, nose, cheeks, and mouth.
    rect(d, (ox + 6, 2, ox + 17, 12), BARK)
    rect(d, (ox + 7, 4, ox + 16, 12), skin)
    pixels(d, [(8, 4), (9, 4), (8, 11), (15, 11)], detail, ox, 0)
    rect(d, (ox + 10, 11, ox + 13, 14), skin)
    pixels(d, [(9, 6), (10, 6), (13, 6), (14, 6)], BARK, ox, 0)
    pixels(d, [(9, 7), (14, 7)], CREAM, ox, 0)
    pixels(d, [(9, 8), (14, 8)], BARK, ox, 0)
    pixels(d, [(12, 9)], detail, ox, 0)
    pixels(d, [(8, 10), (15, 10)], RUST, ox, 0)
    pixels(d, [(11, 11), (12, 11)], BARK, ox, 0)

    # Each neighbor has a distinct hairstyle, role prop, and clothing pattern.
    if role == "Maeve":
        rect(d, (ox + 5, 2, ox + 18, 5), hair)
        rect(d, (ox + 5, 4, ox + 7, 14), hair)
        rect(d, (ox + 16, 4, ox + 18, 14), hair)
        pixels(d, [(6, 2), (9, 1), (13, 2), (17, 3)], RUST, ox, 0)
        rect(d, (ox + 15, 16, ox + 16, 18), OAT)
        pixels(d, [(16, 15), (17, 15)], STONE, ox, 0)
    elif role == "Jun":
        rect(d, (ox + 6, 2, ox + 17, 4), hair)
        rect(d, (ox + 6, 1, ox + 17, 3), MOSS)
        rect(d, (ox + 16, 3, ox + 19, 4), MOSS)
        pixels(d, [(8, 8), (10, 8), (13, 8), (15, 8)], STONE, ox, 0)
        rect(d, (ox + 8, 15, ox + 15, 19), OAT)
        pixels(d, [(10, 16), (13, 16)], MOSS, ox, 0)
    elif role == "Lila":
        rect(d, (ox + 6, 1, ox + 17, 4), hair)
        rect(d, (ox + 16, 3, ox + 19, 12), hair)
        pixels(d, [(18, 13), (17, 14), (18, 15)], CLAY, ox, 0)
        rect(d, (ox + 3, 14, ox + 5, 18), DENIM)
        pixels(d, [(4, 13), (5, 12)], OAT, ox, 0)
        pixels(d, [(8, 15), (15, 15)], STONE, ox, 0)
    else:
        rect(d, (ox + 6, 3, ox + 17, 5), hair)
        rect(d, (ox + 6, 1, ox + 17, 3), CREAM)
        pixels(d, [(7, 1), (10, 0), (13, 1), (16, 0), (18, 2)], CREAM, ox, 0)
        rect(d, (ox + 10, 10, ox + 13, 13), SLATE)
        rect(d, (ox + 8, 14, ox + 15, 19), CREAM)
        pixels(d, [(11, 15), (12, 17)], CLAY, ox, 0)


def make_townsfolk():
    image = Image.new("RGBA", (96, 24), TRANSPARENT)
    for i, role in enumerate(("Maeve", "Jun", "Lila", "Bram")):
        townsfolk_frame(image, i * 24, role=role)
    image.save(ROOT / "TownsfolkSheet.png")


def animal_base(image, ox, oy, *, kind, run):
    """Draw an original 24x24 creature-collector companion with a bold silhouette."""
    d = ImageDraw.Draw(image)
    bob = -1 if run else 0
    stride = 2 if run else 0

    if kind == "Cornocopia":
        # Golden squirrel-drake: corn-kernel armor, husk fins, spiral cob tail.
        d.polygon(
            [(ox + 9, oy + 6 + bob), (ox + 16, oy + 6 + bob), (ox + 19, oy + 10 + bob),
             (ox + 18, oy + 16 + bob), (ox + 15, oy + 19 + bob), (ox + 9, oy + 18 + bob),
             (ox + 6, oy + 15 + bob), (ox + 7, oy + 9 + bob)],
            fill=BARK,
        )
        d.polygon(
            [(ox + 10, oy + 7 + bob), (ox + 15, oy + 7 + bob), (ox + 18, oy + 10 + bob),
             (ox + 17, oy + 16 + bob), (ox + 14, oy + 18 + bob), (ox + 10, oy + 17 + bob),
             (ox + 7, oy + 14 + bob), (ox + 8, oy + 9 + bob)],
            fill=OAT,
        )
        rect(d, (ox + 9, oy + 10 + bob, ox + 16, oy + 16 + bob), DIRTY_BLONDE_LIGHT)
        pixels(d, [(9, 11 + bob), (12, 10 + bob), (15, 11 + bob), (10, 14 + bob), (14, 14 + bob)], CREAM, ox, oy)
        pixels(d, [(8, 6 + bob), (9, 4 + bob), (11, 6 + bob), (15, 6 + bob), (17, 4 + bob), (18, 7 + bob)], MOSS, ox, oy)
        rect(d, (ox + 2, oy + 9 + bob, ox + 7, oy + 17 + bob), BARK)
        rect(d, (ox + 1, oy + 11 + bob, ox + 5, oy + 16 + bob), OAT)
        pixels(d, [(2, 12 + bob), (3, 11 + bob), (4, 13 + bob), (3, 15 + bob), (2, 15 + bob)], WALNUT, ox, oy)
        pixels(d, [(11, 11 + bob), (15, 11 + bob)], BARK, ox, oy)
        pixels(d, [(11, 10 + bob), (15, 10 + bob)], CREAM, ox, oy)
        pixels(d, [(13, 13 + bob), (14, 14 + bob)], WALNUT, ox, oy)
        rect(d, (ox + 8 + stride, oy + 19, ox + 11 + stride, oy + 21), BARK)
        rect(d, (ox + 14 - stride, oy + 19, ox + 17 - stride, oy + 21), BARK)

    elif kind == "Berrybell":
        # Strawberry fawn-cat: leafy crown, berry mantle, bell-shaped chest marking.
        d.polygon(
            [(ox + 7, oy + 7 + bob), (ox + 10, oy + 6 + bob), (ox + 15, oy + 6 + bob),
             (ox + 18, oy + 8 + bob), (ox + 19, oy + 14 + bob), (ox + 16, oy + 19 + bob),
             (ox + 8, oy + 18 + bob), (ox + 5, oy + 14 + bob)],
            fill=BARK,
        )
        d.polygon(
            [(ox + 8, oy + 8 + bob), (ox + 16, oy + 8 + bob), (ox + 18, oy + 11 + bob),
             (ox + 17, oy + 15 + bob), (ox + 15, oy + 18 + bob), (ox + 9, oy + 17 + bob),
             (ox + 6, oy + 14 + bob), (ox + 7, oy + 10 + bob)],
            fill=CLAY,
        )
        pixels(d, [(6, 7 + bob), (5, 5 + bob), (8, 7 + bob), (16, 7 + bob), (19, 5 + bob), (18, 8 + bob)], BARK, ox, oy)
        pixels(d, [(6, 6 + bob), (18, 6 + bob)], SKIN_FAIR_LIGHT, ox, oy)
        pixels(d, [(8, 6 + bob), (10, 4 + bob), (12, 6 + bob), (14, 4 + bob), (16, 6 + bob)], SAGE, ox, oy)
        pixels(d, [(9, 10 + bob), (15, 10 + bob)], CREAM, ox, oy)
        pixels(d, [(9, 11 + bob), (15, 11 + bob)], BARK, ox, oy)
        pixels(d, [(12, 13 + bob)], SKIN_FAIR_LIGHT, ox, oy)
        pixels(d, [(9, 14 + bob), (15, 14 + bob), (11, 16 + bob), (14, 9 + bob)], OAT, ox, oy)
        pixels(d, [(11, 15 + bob), (12, 17 + bob), (13, 15 + bob)], CREAM, ox, oy)
        rect(d, (ox + 3, oy + 13 + bob, ox + 6, oy + 16 + bob), BARK)
        pixels(d, [(3, 14 + bob), (2, 13 + bob)], SAGE, ox, oy)
        rect(d, (ox + 7 + stride, oy + 19, ox + 10 + stride, oy + 21), BARK)
        rect(d, (ox + 14 - stride, oy + 19, ox + 17 - stride, oy + 21), BARK)

    elif kind == "Carrohare":
        # Leaf-eared runner hare: angular mask, root chest stripe, huge spring feet.
        d.polygon(
            [(ox + 8, oy + 8 + bob), (ox + 16, oy + 8 + bob), (ox + 19, oy + 12 + bob),
             (ox + 17, oy + 18 + bob), (ox + 13, oy + 20 + bob), (ox + 7, oy + 17 + bob),
             (ox + 6, oy + 12 + bob)],
            fill=BARK,
        )
        d.polygon(
            [(ox + 9, oy + 9 + bob), (ox + 15, oy + 9 + bob), (ox + 18, oy + 12 + bob),
             (ox + 16, oy + 17 + bob), (ox + 13, oy + 19 + bob), (ox + 8, oy + 16 + bob),
             (ox + 7, oy + 12 + bob)],
            fill=RUST,
        )
        rect(d, (ox + 7, oy + 2 + bob, ox + 10, oy + 9 + bob), BARK)
        rect(d, (ox + 14, oy + 1 + bob, ox + 17, oy + 9 + bob), BARK)
        rect(d, (ox + 8, oy + 3 + bob, ox + 9, oy + 8 + bob), OAT)
        rect(d, (ox + 15, oy + 2 + bob, ox + 16, oy + 8 + bob), OAT)
        pixels(d, [(6, 5 + bob), (7, 3 + bob), (9, 5 + bob), (15, 4 + bob), (17, 2 + bob), (18, 5 + bob)], PINE, ox, oy)
        pixels(d, [(10, 11 + bob), (15, 11 + bob)], CREAM, ox, oy)
        pixels(d, [(10, 12 + bob), (15, 12 + bob)], BARK, ox, oy)
        pixels(d, [(13, 14 + bob)], OAT, ox, oy)
        rect(d, (ox + 11, oy + 15 + bob, ox + 13, oy + 18 + bob), OAT)
        pixels(d, [(5, 15 + bob), (4, 14 + bob)], CREAM, ox, oy)
        rect(d, (ox + 5 + stride, oy + 19, ox + 10 + stride, oy + 21), BARK)
        rect(d, (ox + 14 - stride, oy + 19, ox + 19 - stride, oy + 21), BARK)

    elif kind == "Pumpkit":
        # Pumpkin fox-cat: carved mask markings, leaf crest, curling vine tail.
        d.polygon(
            [(ox + 6, oy + 8 + bob), (ox + 9, oy + 6 + bob), (ox + 16, oy + 6 + bob),
             (ox + 19, oy + 9 + bob), (ox + 18, oy + 16 + bob), (ox + 15, oy + 19 + bob),
             (ox + 9, oy + 18 + bob), (ox + 5, oy + 14 + bob)],
            fill=BARK,
        )
        d.polygon(
            [(ox + 8, oy + 8 + bob), (ox + 16, oy + 8 + bob), (ox + 18, oy + 11 + bob),
             (ox + 17, oy + 15 + bob), (ox + 14, oy + 18 + bob), (ox + 9, oy + 17 + bob),
             (ox + 6, oy + 14 + bob), (ox + 7, oy + 10 + bob)],
            fill=CLAY,
        )
        pixels(d, [(6, 7 + bob), (7, 4 + bob), (10, 7 + bob), (16, 7 + bob), (18, 4 + bob), (18, 8 + bob)], BARK, ox, oy)
        pixels(d, [(8, 5 + bob), (17, 5 + bob)], RUST, ox, oy)
        pixels(d, [(10, 10 + bob), (15, 10 + bob)], OAT, ox, oy)
        pixels(d, [(10, 11 + bob), (15, 11 + bob)], BARK, ox, oy)
        pixels(d, [(12, 13 + bob), (13, 13 + bob), (11, 15 + bob), (14, 15 + bob)], WALNUT, ox, oy)
        pixels(d, [(11, 6 + bob), (13, 4 + bob), (15, 6 + bob)], PINE, ox, oy)
        rect(d, (ox + 2, oy + 12 + bob, ox + 6, oy + 17 + bob), BARK)
        pixels(d, [(1, 13 + bob), (2, 11 + bob), (4, 11 + bob), (5, 13 + bob), (3, 15 + bob)], PINE, ox, oy)
        rect(d, (ox + 7 + stride, oy + 19, ox + 10 + stride, oy + 21), BARK)
        rect(d, (ox + 14 - stride, oy + 19, ox + 17 - stride, oy + 21), BARK)

    else:
        # Turnipuff: cloud-lamb guardian with a slate face mask and sprout antlers.
        d.polygon(
            [(ox + 7, oy + 7 + bob), (ox + 11, oy + 6 + bob), (ox + 16, oy + 7 + bob),
             (ox + 20, oy + 10 + bob), (ox + 19, oy + 16 + bob), (ox + 16, oy + 19 + bob),
             (ox + 8, oy + 18 + bob), (ox + 4, oy + 15 + bob), (ox + 5, oy + 10 + bob)],
            fill=BARK,
        )
        d.polygon(
            [(ox + 8, oy + 8 + bob), (ox + 15, oy + 8 + bob), (ox + 19, oy + 11 + bob),
             (ox + 18, oy + 15 + bob), (ox + 15, oy + 18 + bob), (ox + 9, oy + 17 + bob),
             (ox + 5, oy + 14 + bob), (ox + 6, oy + 10 + bob)],
            fill=CREAM,
        )
        pixels(d, [(5, 9 + bob), (4, 12 + bob), (5, 16 + bob), (19, 9 + bob), (20, 12 + bob), (19, 16 + bob)], CREAM, ox, oy)
        rect(d, (ox + 9, oy + 9 + bob, ox + 16, oy + 16 + bob), SLATE)
        pixels(d, [(10, 11 + bob), (15, 11 + bob)], CREAM, ox, oy)
        pixels(d, [(10, 12 + bob), (15, 12 + bob)], BARK, ox, oy)
        pixels(d, [(13, 14 + bob), (12, 15 + bob)], SKIN_FAIR_SHADOW, ox, oy)
        pixels(d, [(8, 7 + bob), (9, 5 + bob), (11, 7 + bob), (14, 7 + bob), (16, 5 + bob), (17, 7 + bob)], SAGE, ox, oy)
        pixels(d, [(10, 4 + bob), (9, 3 + bob), (15, 4 + bob), (16, 3 + bob)], PINE, ox, oy)
        rect(d, (ox + 7 + stride, oy + 19, ox + 10 + stride, oy + 21), BARK)
        rect(d, (ox + 15 - stride, oy + 19, ox + 18 - stride, oy + 21), BARK)


def make_petals():
    image = Image.new("RGBA", (120, 48), TRANSPARENT)
    names = ("Cornocopia", "Berrybell", "Carrohare", "Pumpkit", "Turnipuff")
    for i, name in enumerate(names):
        animal_base(image, i * 24, 0, kind=name, run=False)
        animal_base(image, i * 24, 24, kind=name, run=True)
    image.save(ROOT / "PetalpalsAnimalSheet.png")


def make_preview():
    sheets = [
        Image.open(ROOT / "FarmerOptions.png"),
        Image.open(ROOT / "TownsfolkSheet.png"),
        Image.open(ROOT / "PetalpalsAnimalSheet.png"),
    ]
    widths = [sheet.width for sheet in sheets]
    preview = Image.new("RGBA", (max(widths), sum(sheet.height for sheet in sheets) + 8), CREAM)
    y = 2
    for sheet in sheets:
        preview.alpha_composite(sheet, ((preview.width - sheet.width) // 2, y))
        y += sheet.height + 2
    preview_path = ROOT.parents[2] / "Docs" / "WillowrootEarthCharacterPreview.png"
    preview_path.parent.mkdir(parents=True, exist_ok=True)
    preview.resize((preview.width * 6, preview.height * 6), Image.Resampling.NEAREST).save(preview_path)


def recolor_crops():
    replacements = {
        (87, 148, 72, 255): MOSS,
        (54, 104, 61, 255): PINE,
        (143, 184, 93, 255): SAGE,
        (115, 70, 58, 255): WALNUT,
        (57, 45, 46, 255): BARK,
        (83, 48, 43, 255): BARK,
        (239, 132, 48, 255): RUST,
        (220, 103, 38, 255): CLAY,
        (222, 107, 46, 255): RUST,
        (225, 118, 53, 255): CLAY,
        (232, 112, 47, 255): RUST,
        (249, 160, 59, 255): OAT,
        (247, 143, 60, 255): RUST,
        (208, 83, 39, 255): CLAY,
        (180, 76, 37, 255): WALNUT,
        (255, 184, 77, 255): OAT,
        (255, 183, 78, 255): OAT,
        (218, 61, 66, 255): CLAY,
        (201, 59, 62, 255): RUST,
        (238, 84, 75, 255): CLAY,
        (177, 45, 61, 255): WALNUT,
        (247, 203, 65, 255): OAT,
        (222, 163, 45, 255): OAT,
        (255, 226, 113, 255): CREAM,
        (255, 222, 118, 255): CREAM,
        (187, 125, 172, 255): SLATE,
        (178, 119, 164, 255): STONE,
        (152, 94, 144, 255): DENIM,
        (252, 235, 202, 255): CREAM,
        (238, 215, 183, 255): OAT,
    }
    for crop_path in CROP_SHEET.parent.glob("*.png"):
        image = Image.open(crop_path).convert("RGBA")
        px = image.load()
        for y in range(image.height):
            for x in range(image.width):
                replacement = replacements.get(px[x, y])
                if replacement is not None:
                    px[x, y] = ImageColor.getcolor(replacement, "RGBA")
        image.save(crop_path)


if __name__ == "__main__":
    ROOT.mkdir(parents=True, exist_ok=True)
    make_farmers()
    make_townsfolk()
    make_petals()
    recolor_crops()
    make_preview()
