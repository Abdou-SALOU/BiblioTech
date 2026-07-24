"""
Build the final TP report (DOCX) for Gestion_Bibliotheque.

Layout:
- Cover page (no page number, no header)
- Body with header (project title + section) and footer with page number
- Color theme: beige (matches the BiblioTech UI)
"""

import os
from datetime import date
from docx import Document
from docx.shared import Cm, Pt, Inches, RGBColor, Emu
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_BREAK
from docx.enum.section import WD_SECTION
from docx.enum.table import WD_ALIGN_VERTICAL, WD_TABLE_ALIGNMENT
from docx.oxml.ns import qn, nsmap
from docx.oxml import OxmlElement

# ----------------------------------------------------------------------
# Palette inspirée du site BiblioTech (beige + bordeaux + encre)
# ----------------------------------------------------------------------
CREAM        = "F5EFE0"   # fond crème
BEIGE_LIGHT  = "EFE7D2"
BEIGE        = "E5DAB9"
BEIGE_DARK   = "B8A87A"   # filets et accents
INK          = "2A241B"   # texte foncé
BORDEAUX     = "7A2E2E"   # accents discrets
GOLD         = "9C7A2A"

CAPTURES_DIR = "Captures"
PROJECT_DIR  = "."
LOGO_PATH    = os.path.join(CAPTURES_DIR, "_logo_isga.jpg")
OUTPUT       = "Rapport_TP_Gestion_Bibliotheque_Abdou_SALOU_ABDOU.docx"

# ----------------------------------------------------------------------
# Helpers
# ----------------------------------------------------------------------
def _set_run(run, *, color=INK, size=11, bold=False, italic=False, font="Garamond"):
    run.font.name = font
    run.font.size = Pt(size)
    run.font.color.rgb = RGBColor.from_string(color)
    run.bold = bold
    run.italic = italic
    rPr = run._element.get_or_add_rPr()
    rFonts = rPr.find(qn('w:rFonts'))
    if rFonts is None:
        rFonts = OxmlElement('w:rFonts')
        rPr.append(rFonts)
    for k in ('w:ascii', 'w:hAnsi', 'w:cs', 'w:eastAsia'):
        rFonts.set(qn(k), font)

def add_paragraph(doc, text="", *, style=None, align=None, color=INK,
                  size=11, bold=False, italic=False, font="Garamond",
                  space_before=0, space_after=4):
    p = doc.add_paragraph()
    if align is not None:
        p.alignment = align
    pf = p.paragraph_format
    pf.space_before = Pt(space_before)
    pf.space_after  = Pt(space_after)
    if text:
        r = p.add_run(text)
        _set_run(r, color=color, size=size, bold=bold, italic=italic, font=font)
    return p

def shade_cell(cell, hex_color):
    tcPr = cell._tc.get_or_add_tcPr()
    shd = OxmlElement('w:shd')
    shd.set(qn('w:val'), 'clear')
    shd.set(qn('w:color'), 'auto')
    shd.set(qn('w:fill'), hex_color)
    tcPr.append(shd)

def set_cell_borders(cell, color=BEIGE_DARK, sz="6"):
    tcPr = cell._tc.get_or_add_tcPr()
    tcBorders = OxmlElement('w:tcBorders')
    for edge in ('top', 'left', 'bottom', 'right'):
        b = OxmlElement(f'w:{edge}')
        b.set(qn('w:val'), 'single')
        b.set(qn('w:sz'), sz)
        b.set(qn('w:color'), color)
        tcBorders.append(b)
    tcPr.append(tcBorders)

def add_horizontal_line(doc, color=BEIGE_DARK):
    p = doc.add_paragraph()
    pPr = p._element.get_or_add_pPr()
    pBdr = OxmlElement('w:pBdr')
    bottom = OxmlElement('w:bottom')
    bottom.set(qn('w:val'), 'single')
    bottom.set(qn('w:sz'), '8')
    bottom.set(qn('w:space'), '1')
    bottom.set(qn('w:color'), color)
    pBdr.append(bottom)
    pPr.append(pBdr)
    return p

def add_section_title(doc, number, title, sub=None):
    """Banner-style chapter title with beige background."""
    table = doc.add_table(rows=1, cols=1)
    table.autofit = False
    table.columns[0].width = Cm(16)
    cell = table.cell(0, 0)
    cell.width = Cm(16)
    shade_cell(cell, BEIGE)
    set_cell_borders(cell, color=BEIGE_DARK, sz="4")

    # Numéro
    p_num = cell.paragraphs[0]
    p_num.paragraph_format.space_before = Pt(6)
    p_num.paragraph_format.space_after  = Pt(0)
    r = p_num.add_run(f"CHAPITRE {number}")
    _set_run(r, color=GOLD, size=10, bold=True, font="Garamond")

    # Titre
    p_t = cell.add_paragraph()
    p_t.paragraph_format.space_after = Pt(2)
    r = p_t.add_run(title)
    _set_run(r, color=INK, size=20, bold=True, font="Garamond")

    if sub:
        p_s = cell.add_paragraph()
        p_s.paragraph_format.space_after = Pt(8)
        r = p_s.add_run(sub)
        _set_run(r, color=BORDEAUX, size=10, italic=True, font="Garamond")

    add_paragraph(doc, "", size=4)

def add_sub_title(doc, text, color=INK):
    p = add_paragraph(doc, text, size=13, bold=True, color=color,
                       space_before=10, space_after=4)
    pf = p.paragraph_format
    pPr = p._element.get_or_add_pPr()
    pBdr = OxmlElement('w:pBdr')
    bottom = OxmlElement('w:bottom')
    bottom.set(qn('w:val'), 'single')
    bottom.set(qn('w:sz'), '6')
    bottom.set(qn('w:space'), '4')
    bottom.set(qn('w:color'), BEIGE_DARK)
    pBdr.append(bottom)
    pPr.append(pBdr)
    return p

def add_body(doc, text, *, justify=True):
    p = add_paragraph(doc, text, size=11, align=WD_ALIGN_PARAGRAPH.JUSTIFY if justify else None,
                      space_after=6)
    return p

def add_bullet(doc, text):
    p = doc.add_paragraph(style='List Bullet')
    pf = p.paragraph_format
    pf.space_after = Pt(2)
    r = p.add_run(text)
    _set_run(r, color=INK, size=11, font="Garamond")
    return p

def add_caption(doc, text):
    add_paragraph(doc, text, size=9, italic=True, color=BEIGE_DARK,
                  align=WD_ALIGN_PARAGRAPH.CENTER, space_after=10)

def add_figure(doc, image_path, width_cm=15, caption=None):
    if not os.path.exists(image_path):
        add_paragraph(doc, f"[Image manquante : {image_path}]", italic=True, color=BORDEAUX)
        return
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r = p.add_run()
    r.add_picture(image_path, width=Cm(width_cm))
    if caption:
        add_caption(doc, caption)

def add_code_block(doc, code):
    table = doc.add_table(rows=1, cols=1)
    table.autofit = False
    table.columns[0].width = Cm(16)
    cell = table.cell(0, 0)
    cell.width = Cm(16)
    shade_cell(cell, "F4EFE0")
    set_cell_borders(cell, color=BEIGE_DARK, sz="4")
    p = cell.paragraphs[0]
    p.paragraph_format.space_before = Pt(4)
    p.paragraph_format.space_after  = Pt(4)
    for i, line in enumerate(code.split("\n")):
        if i:
            p = cell.add_paragraph()
            p.paragraph_format.space_after = Pt(0)
        r = p.add_run(line if line else " ")
        _set_run(r, color=INK, size=9, font="Consolas")
    add_paragraph(doc, "", size=4)

def add_info_box(doc, title, lines, *, fill=BEIGE_LIGHT, accent=BORDEAUX):
    table = doc.add_table(rows=1, cols=1)
    table.autofit = False
    table.columns[0].width = Cm(16)
    cell = table.cell(0, 0)
    cell.width = Cm(16)
    shade_cell(cell, fill)
    set_cell_borders(cell, color=BEIGE_DARK, sz="4")
    p = cell.paragraphs[0]
    p.paragraph_format.space_before = Pt(4)
    p.paragraph_format.space_after  = Pt(2)
    r = p.add_run(title)
    _set_run(r, color=accent, size=11, bold=True, font="Garamond")
    for line in lines:
        p = cell.add_paragraph()
        p.paragraph_format.space_after = Pt(2)
        r = p.add_run(line)
        _set_run(r, color=INK, size=10, font="Garamond")
    add_paragraph(doc, "", size=4)

# ----------------------------------------------------------------------
# Page-numbering helpers (Word fields)
# ----------------------------------------------------------------------
def add_page_number_field(paragraph, *, color=BEIGE_DARK, size=9):
    r1 = paragraph.add_run()
    fldChar1 = OxmlElement('w:fldChar')
    fldChar1.set(qn('w:fldCharType'), 'begin')
    instrText = OxmlElement('w:instrText')
    instrText.set(qn('xml:space'), 'preserve')
    instrText.text = ' PAGE   \\* MERGEFORMAT '
    fldChar2 = OxmlElement('w:fldChar')
    fldChar2.set(qn('w:fldCharType'), 'separate')
    fldChar3 = OxmlElement('w:t')
    fldChar3.text = '1'
    fldChar4 = OxmlElement('w:fldChar')
    fldChar4.set(qn('w:fldCharType'), 'end')

    r_el = r1._element
    r_el.append(fldChar1)
    r_el.append(instrText)
    r_el.append(fldChar2)
    r_el.append(fldChar3)
    r_el.append(fldChar4)
    _set_run(r1, color=color, size=size, font="Garamond", italic=True)

def set_section_page_num_start(section, start=1):
    sectPr = section._sectPr
    pgNumType = sectPr.find(qn('w:pgNumType'))
    if pgNumType is None:
        pgNumType = OxmlElement('w:pgNumType')
        sectPr.append(pgNumType)
    pgNumType.set(qn('w:start'), str(start))

def set_different_first_page(section, value=True):
    sectPr = section._sectPr
    titlePg = sectPr.find(qn('w:titlePg'))
    if value and titlePg is None:
        titlePg = OxmlElement('w:titlePg')
        sectPr.append(titlePg)
    if not value and titlePg is not None:
        sectPr.remove(titlePg)

def _fill_footer(paragraph, *, color=BEIGE_DARK, size=10):
    paragraph.alignment = WD_ALIGN_PARAGRAPH.CENTER
    paragraph.paragraph_format.space_before = Pt(0)
    paragraph.paragraph_format.space_after = Pt(0)
    r = paragraph.add_run("— ")
    _set_run(r, color=color, size=size, italic=True, font="Garamond")
    add_page_number_field(paragraph, color=color, size=size)
    r = paragraph.add_run(" —")
    _set_run(r, color=color, size=size, italic=True, font="Garamond")

def _fill_header(paragraph):
    paragraph.alignment = WD_ALIGN_PARAGRAPH.LEFT
    paragraph.paragraph_format.space_after = Pt(0)
    r = paragraph.add_run("BiblioTech")
    _set_run(r, color=INK, size=11, bold=True, font="Garamond")
    r = paragraph.add_run("   ·   Rapport TP · Plateforme .NET · ISGA")
    _set_run(r, color=BEIGE_DARK, size=9, italic=True, font="Garamond")
    pPr = paragraph._element.get_or_add_pPr()
    pBdr = OxmlElement('w:pBdr')
    bottom = OxmlElement('w:bottom')
    bottom.set(qn('w:val'), 'single')
    bottom.set(qn('w:sz'), '6')
    bottom.set(qn('w:space'), '4')
    bottom.set(qn('w:color'), BEIGE_DARK)
    pBdr.append(bottom)
    pPr.append(pBdr)

def _clear_paragraph(p):
    # Remove every <w:r> and <w:fldSimple> from the paragraph
    for tag in ('w:r', 'w:fldSimple', 'w:hyperlink'):
        for el in p._element.findall(qn(tag)):
            p._element.remove(el)

# ----------------------------------------------------------------------
# Page background (cream tint)
# ----------------------------------------------------------------------
def set_document_background(doc, color):
    bg = OxmlElement('w:background')
    bg.set(qn('w:color'), color)
    doc.element.insert(0, bg)
    # Make Word actually display it
    settings = doc.settings.element
    dgb = settings.find(qn('w:displayBackgroundShape'))
    if dgb is None:
        dgb = OxmlElement('w:displayBackgroundShape')
        settings.append(dgb)

def force_update_fields_on_open(doc):
    """Tells Word to recompute every field (incl. PAGE) the first time the doc opens."""
    settings = doc.settings.element
    upd = settings.find(qn('w:updateFields'))
    if upd is None:
        upd = OxmlElement('w:updateFields')
        settings.append(upd)
    upd.set(qn('w:val'), 'true')

# ----------------------------------------------------------------------
# Build the document
# ----------------------------------------------------------------------
doc = Document()
# Arrière-plan du document laissé en blanc (les éléments graphiques restent beiges/bordeaux).
force_update_fields_on_open(doc)

# Default style
style = doc.styles['Normal']
style.font.name = "Garamond"
style.font.size = Pt(11)
style.font.color.rgb = RGBColor.from_string(INK)

# Margins
for s in doc.sections:
    s.top_margin    = Cm(2.5)
    s.bottom_margin = Cm(2.5)
    s.left_margin   = Cm(2.5)
    s.right_margin  = Cm(2.5)

# ======================================================================
# COVER PAGE  (section 1 — no header, no page number)
# ======================================================================
cover = doc.sections[0]

# Spacer
add_paragraph(doc, "", size=10, space_after=20)

# Logo
if os.path.exists(LOGO_PATH):
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r = p.add_run()
    r.add_picture(LOGO_PATH, width=Cm(6))

# Sub-line
add_paragraph(doc, "INSTITUT SUPÉRIEUR D'INGÉNIERIE ET DES AFFAIRES",
              align=WD_ALIGN_PARAGRAPH.CENTER, color=BEIGE_DARK,
              size=11, bold=True, space_before=12, space_after=2, font="Garamond")
add_paragraph(doc, "Filière 2CI · ISI · Groupe 2",
              align=WD_ALIGN_PARAGRAPH.CENTER, color=BORDEAUX,
              size=10, italic=True, space_after=24, font="Garamond")

# Decorative rule
add_horizontal_line(doc, color=BEIGE_DARK)

# Course
add_paragraph(doc, "Plateforme .NET",
              align=WD_ALIGN_PARAGRAPH.CENTER, color=BEIGE_DARK,
              size=12, bold=True, space_before=18, space_after=4, font="Garamond")
add_paragraph(doc, "TRAVAIL PRATIQUE — ANNÉE UNIVERSITAIRE 2025–2026",
              align=WD_ALIGN_PARAGRAPH.CENTER, color=GOLD,
              size=10, bold=True, space_after=20, font="Garamond")

# Title
add_paragraph(doc, "BiblioTech",
              align=WD_ALIGN_PARAGRAPH.CENTER, color=INK,
              size=44, bold=True, font="Garamond", space_after=2)
add_paragraph(doc, "Application ASP.NET Core MVC de gestion de bibliothèque",
              align=WD_ALIGN_PARAGRAPH.CENTER, color=BORDEAUX,
              size=14, italic=True, font="Garamond", space_after=24)

# Decorative rule
add_horizontal_line(doc, color=BEIGE_DARK)

# Author / supervisor block
add_paragraph(doc, "", size=8, space_after=18)

t = doc.add_table(rows=2, cols=2)
t.alignment = WD_TABLE_ALIGNMENT.CENTER
t.autofit = False
for c in t.columns:
    c.width = Cm(7.5)

def _cover_cell(cell, label, value):
    cell.width = Cm(7.5)
    cell.vertical_alignment = WD_ALIGN_VERTICAL.CENTER
    shade_cell(cell, BEIGE_LIGHT)
    set_cell_borders(cell, color=BEIGE_DARK, sz="4")
    p = cell.paragraphs[0]
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.space_before = Pt(6)
    p.paragraph_format.space_after  = Pt(0)
    r = p.add_run(label)
    _set_run(r, color=GOLD, size=9, bold=True, font="Garamond")
    p2 = cell.add_paragraph()
    p2.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p2.paragraph_format.space_after = Pt(6)
    r = p2.add_run(value)
    _set_run(r, color=INK, size=12, bold=True, font="Garamond")

_cover_cell(t.cell(0, 0), "RÉDIGÉ PAR", "Abdou SALOU ABDOU")
_cover_cell(t.cell(0, 1), "SOUS LA DIRECTION DE", "Dr. Abdelouahed TRICHA")
_cover_cell(t.cell(1, 0), "ÉTABLISSEMENT", "ISGA — 2CI · ISI · g2")
_cover_cell(t.cell(1, 1), "DATE DE REMISE", date.today().strftime("%d %B %Y"))

add_paragraph(doc, "", size=10, space_after=24)
add_horizontal_line(doc, color=BEIGE_DARK)
add_paragraph(doc, "« Une collection vivante »",
              align=WD_ALIGN_PARAGRAPH.CENTER, color=BORDEAUX,
              size=11, italic=True, space_before=6, font="Garamond")

# =====================================================================
# Pagination — une seule section, « première page différente ».
#   - Page 1 (couverture) : aucun en-tête, aucun pied → pas de numéro
#   - Pages suivantes     : en-tête BiblioTech + pied avec n° de page
# =====================================================================
set_different_first_page(cover, True)

# 1) Page de garde : en-tête / pied vides
fp_header = cover.first_page_header
fp_header.is_linked_to_previous = False
_clear_paragraph(fp_header.paragraphs[0])
fp_footer = cover.first_page_footer
fp_footer.is_linked_to_previous = False
_clear_paragraph(fp_footer.paragraphs[0])

# 2) Pages suivantes : en-tête + numéro de page
header = cover.header
header.is_linked_to_previous = False
_clear_paragraph(header.paragraphs[0])
_fill_header(header.paragraphs[0])

footer = cover.footer
footer.is_linked_to_previous = False
_clear_paragraph(footer.paragraphs[0])
_fill_footer(footer.paragraphs[0])

# ======================================================================
# TABLE OF CONTENTS
# ======================================================================
add_paragraph(doc, "Sommaire",
              size=26, bold=True, color=INK, space_after=6, font="Garamond")
add_horizontal_line(doc, color=BEIGE_DARK)
add_paragraph(doc, "Itinéraire du rapport",
              size=11, italic=True, color=BORDEAUX, space_after=14, font="Garamond")

toc_entries = [
    ("I",   "Introduction",                          "4"),
    ("II",  "Structure du projet",                   "5"),
    ("III", "Base de données & Entity Framework Core","7"),
    ("IV",  "Fonctionnalités CRUD",                  "10"),
    ("V",   "Validation des données",                "13"),
    ("VI",  "Sécurité & Authentification",           "14"),
    ("VII", "Déploiement",                           "16"),
    ("VIII","Conclusion",                            "19"),
]

t = doc.add_table(rows=len(toc_entries), cols=3)
t.autofit = False
t.columns[0].width = Cm(1.5)
t.columns[1].width = Cm(12.5)
t.columns[2].width = Cm(2.0)

for (num, title, page), row in zip(toc_entries, t.rows):
    c0, c1, c2 = row.cells
    c0.width, c1.width, c2.width = Cm(1.5), Cm(12.5), Cm(2.0)
    shade_cell(c0, BEIGE_LIGHT)
    for c in (c0, c1, c2):
        set_cell_borders(c, color=BEIGE_DARK, sz="4")

    p0 = c0.paragraphs[0]
    p0.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p0.paragraph_format.space_before = Pt(4)
    p0.paragraph_format.space_after  = Pt(4)
    r = p0.add_run(num)
    _set_run(r, color=GOLD, size=11, bold=True, font="Garamond")

    p1 = c1.paragraphs[0]
    p1.paragraph_format.space_before = Pt(4)
    p1.paragraph_format.space_after  = Pt(4)
    r = p1.add_run(title)
    _set_run(r, color=INK, size=12, bold=True, font="Garamond")

    p2 = c2.paragraphs[0]
    p2.alignment = WD_ALIGN_PARAGRAPH.RIGHT
    p2.paragraph_format.space_before = Pt(4)
    p2.paragraph_format.space_after  = Pt(4)
    r = p2.add_run("p. " + page)
    _set_run(r, color=BORDEAUX, size=11, italic=True, font="Garamond")

doc.add_page_break()

# ======================================================================
# INTRODUCTION
# ======================================================================
add_section_title(doc, "I", "Introduction",
                  "Présentation générale du projet BiblioTech")

add_sub_title(doc, "Contexte")
add_body(doc,
    "Dans le cadre du module Plateforme .NET dispensé en deuxième année du cycle ingénieur "
    "à l'Institut Supérieur d'Ingénierie et des Affaires (ISGA), il nous a été demandé "
    "de concevoir et de réaliser une application web complète à l'aide de la technologie "
    "ASP.NET Core MVC. Le sujet retenu est la conception d'un système de gestion de "
    "bibliothèque baptisé « BiblioTech », pensé à la fois comme un outil interne "
    "destiné au personnel et comme un portail public à l'attention des lecteurs.")

add_sub_title(doc, "Objectifs pédagogiques")
add_body(doc,
    "L'objectif principal est de mettre en pratique l'ensemble des notions abordées en cours "
    "et en travaux dirigés autour de l'écosystème .NET : architecture MVC, ORM Entity Framework "
    "Core, validations par DataAnnotations, authentification par cookies, déploiement local "
    "puis sur le cloud Microsoft Azure. Cette mise en situation a vocation à démontrer la "
    "maîtrise d'un cycle de vie complet, du modèle relationnel jusqu'à la mise en production.")

add_sub_title(doc, "Aperçu du résultat")
add_body(doc,
    "L'application livrée propose une identité visuelle propre, dans des tons crème et "
    "bordeaux, avec deux espaces distincts : un back-office riche (catalogue, auteurs, "
    "genres, lecteurs, registre des emprunts, statistiques) et un portail lecteur "
    "permettant la consultation du fonds, la notation des ouvrages et la demande d'emprunt.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 132637.png"),
           width_cm=15.5,
           caption="Figure 1 — Tableau de bord BiblioTech : vue d'ensemble du fonds et de la circulation.")

doc.add_page_break()

# ======================================================================
# 1. STRUCTURE DU PROJET
# ======================================================================
add_section_title(doc, "II", "Structure du projet",
                  "Architecture MVC, organisation des dossiers et du code")

add_sub_title(doc, "Architecture MVC retenue")
add_body(doc,
    "Le projet suit fidèlement le patron Modèle–Vue–Contrôleur (MVC) proposé par ASP.NET Core. "
    "Chaque entité métier est représentée par un modèle dans le dossier Models, exposée par un "
    "contrôleur dédié dans Controllers et restituée par un ensemble de vues Razor regroupées "
    "par contexte dans Views. Les éléments transverses (filtres, helpers) sont isolés dans le "
    "dossier Helpers, et le seeding de la base est confié à un service dédié dans Data.")

add_figure(doc, os.path.join(CAPTURES_DIR, "structure_solution.png"),
           width_cm=10,
           caption="Figure 2 — Arborescence de la solution dans l'explorateur Visual Studio.")

add_sub_title(doc, "Organisation des dossiers")
add_bullet(doc, "Controllers — neuf contrôleurs (Home, Account, Portail, Auteur, Genre, Livre, Membre, Emprunt, Notation) qui orientent strictement la responsabilité métier.")
add_bullet(doc, "Models — sept entités EF Core, un contexte ApplicationDbContext et un ErrorViewModel pour le rendu d'erreurs.")
add_bullet(doc, "Views — un dossier par contrôleur, plus Shared pour les layouts (_Layout.cshtml admin, _PortailLayout.cshtml lecteur) et les partiels.")
add_bullet(doc, "Data — classe statique DbInitializer qui amorce les données de démonstration (auteurs, livres, genres, membres, emprunts, notations).")
add_bullet(doc, "Helpers — filtre PendingRequestsFilter injecté dans le pipeline MVC pour faire remonter en bandeau les demandes d'emprunt en attente.")
add_bullet(doc, "Migrations — historique EF Core (AzureMigration et snapshot) qui matérialise le schéma sur SQL Server / SQLite.")

add_sub_title(doc, "Point d'entrée — Program.cs")
add_body(doc,
    "Le fichier Program.cs configure la couche données, l'authentification par cookie, le filtre "
    "transverse et le seeding au démarrage. Il bascule automatiquement entre SQL Server (chaîne "
    "DefaultConnection) et SQLite (fichier local bibliotheque.db) selon ce qui est disponible "
    "dans la configuration, ce qui rend l'application portable du poste de développement au "
    "cloud sans modification du code.")

add_code_block(doc,
'''var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    if (!string.IsNullOrWhiteSpace(connStr))
        options.UseSqlServer(connStr);
    else
        options.UseSqlite($"Data Source={dbPath}");
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath        = "/Account/Login";
        options.LogoutPath       = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
        options.Cookie.Name      = "BiblioAuth";
        options.ExpireTimeSpan   = TimeSpan.FromHours(8);
    });''')

add_figure(doc, os.path.join(CAPTURES_DIR, "program_cs_1.png"),
           width_cm=14,
           caption="Figure 3 — Program.cs : bascule SQL Server / SQLite et configuration du cookie d'authentification.")

doc.add_page_break()

# ======================================================================
# 2. BASE DE DONNÉES & EF CORE
# ======================================================================
add_section_title(doc, "III", "Base de données & Entity Framework Core",
                  "Modèles, relations, migrations et fonctionnement de la base")

add_sub_title(doc, "Modèle de données")
add_body(doc,
    "Le modèle relationnel s'articule autour de sept entités : Auteur, Livre, Genre, Membre, "
    "Emprunt, Notation et CompteUtilisateur. Les relations sont configurées de manière "
    "explicite dans OnModelCreating afin d'imposer les bons comportements de suppression "
    "(restriction lorsqu'un livre référence un auteur, cascade lorsqu'un membre est retiré "
    "du registre, etc.) et un index unique sur l'email d'authentification.")

add_figure(doc, os.path.join(CAPTURES_DIR, "dbcontext.png"),
           width_cm=15,
           caption="Figure 4 — ApplicationDbContext : déclaration des DbSet de l'application.")

add_code_block(doc,
'''public DbSet<Auteur>            Auteurs            { get; set; }
public DbSet<Livre>             Livres             { get; set; }
public DbSet<Membre>            Membres            { get; set; }
public DbSet<Emprunt>           Emprunts           { get; set; }
public DbSet<Notation>          Notations          { get; set; }
public DbSet<Genre>             Genres             { get; set; }
public DbSet<CompteUtilisateur> CompteUtilisateurs { get; set; }

modelBuilder.Entity<Livre>()
    .HasOne(l => l.Auteur).WithMany(a => a.Livres)
    .HasForeignKey(l => l.AuteurId).OnDelete(DeleteBehavior.Restrict);

modelBuilder.Entity<Emprunt>()
    .HasOne(e => e.Livre).WithMany(l => l.Emprunts)
    .HasForeignKey(e => e.LivreId).OnDelete(DeleteBehavior.Restrict);

modelBuilder.Entity<CompteUtilisateur>()
    .HasIndex(c => c.Email).IsUnique();''')

add_sub_title(doc, "Relations")
add_bullet(doc, "Un Auteur possède plusieurs Livres (1–N) et inversement, chaque livre n'est rattaché qu'à un seul auteur.")
add_bullet(doc, "Un Livre possède plusieurs Genres et un Genre regroupe plusieurs Livres (N–N matérialisée par la table de jonction GenreLivre).")
add_bullet(doc, "Un Membre peut faire de nombreux Emprunts ; chaque emprunt cible un seul Livre et un seul Membre.")
add_bullet(doc, "Un Livre peut recevoir plusieurs Notations (N–1 vers Livre), chacune décrivant un avis lecteur.")
add_bullet(doc, "Un CompteUtilisateur est facultativement associé à un Membre — l'unicité de l'email garantit l'identification.")

add_sub_title(doc, "Migrations EF Core")
add_body(doc,
    "Le schéma est généré par Entity Framework Core via la migration AzureMigration. "
    "Cette migration crée l'ensemble des tables, les clés étrangères, l'index unique sur "
    "l'email et la table de jonction GenreLivre. Le même historique est utilisé sur SQL Server "
    "(Azure) et sur SQLite (poste local) : la portabilité est totale.")

add_figure(doc, os.path.join(CAPTURES_DIR, "migration.png"),
           width_cm=15,
           caption="Figure 5 — Extrait de la migration AzureMigration : création de la table Auteurs.")

add_figure(doc, os.path.join(CAPTURES_DIR, "db_sqlite_tables.png"),
           width_cm=15.5,
           caption="Figure 6 — Schéma matérialisé : neuf tables et sept index générés automatiquement.")

add_sub_title(doc, "Données de démonstration")
add_body(doc,
    "Au premier démarrage, la classe DbInitializer remplit la base d'un jeu réaliste : "
    "vingt-quatre auteurs représentés, cinquante-huit titres au fonds, plusieurs membres "
    "inscrits et un historique d'emprunts. Cela permet de présenter l'application avec un "
    "contenu vivant dès la première ouverture, sans intervention manuelle.")

add_figure(doc, os.path.join(CAPTURES_DIR, "db_donnees_livres.png"),
           width_cm=15.5,
           caption="Figure 7 — Table Livres : extrait des données de démonstration générées au démarrage.")

doc.add_page_break()

# ======================================================================
# 3. FONCTIONNALITÉS CRUD
# ======================================================================
add_section_title(doc, "IV", "Fonctionnalités CRUD",
                  "Ajout, modification, suppression, affichage et recherche")

add_sub_title(doc, "Catalogue des livres")
add_body(doc,
    "Le catalogue est la pièce maîtresse de l'application. Il propose deux modes de visualisation "
    "(grille et liste), un filtrage par statut (tous, disponibles, empruntés) et par genre, ainsi "
    "qu'une recherche textuelle. Chaque carte affiche la couverture générée à partir du genre du "
    "livre, le titre, l'auteur et l'année de publication.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 132727.png"),
           width_cm=15.5,
           caption="Figure 8 — Catalogue des livres : filtrage par statut et par genre, vue grille.")

add_sub_title(doc, "Fiche détaillée d'un ouvrage")
add_body(doc,
    "La fiche bibliographique d'un livre rassemble toutes les informations utiles : titre, "
    "auteur, ISBN, année, nationalité de l'auteur, résumé, statut de circulation, registre "
    "des emprunts passés, note moyenne et avis des lecteurs. Elle permet aussi, depuis le "
    "back-office, d'enregistrer un emprunt en un seul clic.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 133008.png"),
           width_cm=15.5,
           caption="Figure 9 — Fiche d'un livre : informations bibliographiques et bloc de notation.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 133052.png"),
           width_cm=15.5,
           caption="Figure 10 — Suite de la fiche : statut, registre et avis détaillés des lecteurs.")

add_sub_title(doc, "Gestion des auteurs et des genres")
add_body(doc,
    "Le module Auteurs liste, recherche, crée, édite et supprime les auteurs, en affichant pour "
    "chacun le nombre d'œuvres rattachées. Le module Genres présente des cartes thématiques "
    "(Biographie, Classique, Conte, Fantasy, Histoire, Littérature africaine, Philosophie, "
    "Policier, Poésie, Roman, Science-fiction, Théâtre, Épopée) avec leur description et le "
    "compteur de titres associés.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 133117.png"),
           width_cm=15.5,
           caption="Figure 11 — Liste des auteurs avec tri, recherche et compteur d'œuvres.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 133134.png"),
           width_cm=15.5,
           caption="Figure 12 — Genres : cartes thématiques avec couleur de signature et description.")

add_sub_title(doc, "Cercle des lecteurs")
add_body(doc,
    "Le cercle des lecteurs regroupe l'ensemble des membres inscrits. Pour chacun, la vue affiche "
    "le nombre d'emprunts en cours et le total historique, avec actions de modification, de "
    "création d'un nouvel emprunt et de suppression. Un export CSV est également proposé.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 133156.png"),
           width_cm=15.5,
           caption="Figure 13 — Liste des lecteurs avec compteurs d'emprunts et actions rapides.")

add_sub_title(doc, "Registre de circulation")
add_body(doc,
    "Le registre est le journal complet des emprunts : sorties, retours, retards et demandes en "
    "attente. Le statut de chaque mouvement est codifié par un badge (en cours, rendu, demande, "
    "en retard), et un filtre rapide permet de basculer entre vues. Cette page constitue la "
    "véritable colonne vertébrale opérationnelle du back-office.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 133222.png"),
           width_cm=15.5,
           caption="Figure 14 — Registre de circulation : suivi en temps réel des mouvements.")

doc.add_page_break()

# ======================================================================
# 4. VALIDATION DES DONNÉES
# ======================================================================
add_section_title(doc, "V", "Validation des données",
                  "DataAnnotations côté serveur et restitution des erreurs côté client")

add_sub_title(doc, "Approche retenue")
add_body(doc,
    "Toute saisie est validée à deux niveaux : côté client par jQuery Validation (inclus dans le "
    "layout par défaut), puis côté serveur via les attributs DataAnnotations des modèles. Le "
    "couple ModelState + tag-helpers asp-validation-for assure la remontée des messages dans la "
    "vue, et chaque contrôleur vérifie ModelState.IsValid avant tout accès à la base.")

add_code_block(doc,
'''[Required(ErrorMessage = "Le titre est obligatoire")]
[MaxLength(255, ErrorMessage = "Le titre ne peut pas dépasser 255 caractères")]
public string Titre { get; set; } = string.Empty;

[Required(ErrorMessage = "L'ISBN est obligatoire")]
[MaxLength(20, ErrorMessage = "L'ISBN ne peut pas dépasser 20 caractères")]
[RegularExpression(@"^(?:\\d{9}[\\dXx]|\\d{13}|[\\d-]{10,17})$",
    ErrorMessage = "Format ISBN invalide (ex: 978-2-07-036822-8 ou 9782070368228)")]
public string ISBN { get; set; } = string.Empty;

[Range(1800, 2100, ErrorMessage = "L'année doit être entre 1800 et 2100")]
[Display(Name = "Année de publication")]
public int AnneePublication { get; set; }''')

add_sub_title(doc, "Restitution dans l'interface")
add_body(doc,
    "Lorsqu'une règle est violée, le formulaire ne se soumet pas et chaque champ fautif est "
    "encadré dans une teinte bordeaux discrète, avec en dessous le message d'erreur en "
    "majuscules. Cette restitution s'aligne avec la charte typographique BiblioTech : les "
    "erreurs restent informatives sans rompre l'harmonie de la page.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 133428.png"),
           width_cm=14,
           caption="Figure 15 — Validation : messages d'erreur restitués sous chaque champ obligatoire.")

add_info_box(doc, "Règles couvertes",
    ["• Champs obligatoires : titre, ISBN, auteur, nom et prénom du membre, email, mot de passe.",
     "• Plages numériques : année de publication 1800–2100, note 1–5.",
     "• Format : ISBN à 10 ou 13 chiffres avec ou sans tirets, email RFC, mot de passe ≥ 6 caractères.",
     "• Unicité : email du compte utilisateur (index unique base de données).",
     "• Cohérence métier : impossible de supprimer un auteur qui possède encore des livres."])

doc.add_page_break()

# ======================================================================
# 5. SÉCURITÉ & AUTHENTIFICATION
# ======================================================================
add_section_title(doc, "VI", "Sécurité & Authentification",
                  "Login, sessions et protection des pages sensibles")

add_sub_title(doc, "Stratégie d'authentification")
add_body(doc,
    "L'application utilise l'authentification par cookie d'ASP.NET Core. Le cookie nommé "
    "BiblioAuth est émis à la connexion et reste valide 8 heures. La gestion des comptes "
    "repose sur l'entité CompteUtilisateur, dont le mot de passe n'est jamais stocké en clair : "
    "il est haché côté serveur avant insertion. Deux rôles coexistent — Admin pour le personnel "
    "et Lecteur pour les membres du cercle.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 133531.png"),
           width_cm=12,
           caption="Figure 16 — Écran d'accès réservé : identification du personnel.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 133555.png"),
           width_cm=12,
           caption="Figure 17 — Création d'un compte lecteur avec validation des champs.")

add_sub_title(doc, "Stockage et hachage des mots de passe")
add_body(doc,
    "Lorsqu'un lecteur s'inscrit ou qu'un administrateur crée un compte, le mot de passe est "
    "transformé via un hachage robuste avant d'être stocké dans la colonne MotDePasseHash. "
    "Aucune information sensible n'est lisible en base, comme le montre l'inspection directe "
    "de la table CompteUtilisateurs.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 133822.png"),
           width_cm=15.5,
           caption="Figure 18 — Table CompteUtilisateurs : le mot de passe est stocké uniquement sous forme de hash.")

add_sub_title(doc, "Protection des pages sensibles")
add_body(doc,
    "Toutes les vues administratives (gestion des livres, auteurs, genres, membres, emprunts) "
    "sont protégées par l'attribut [Authorize(Roles = \"Admin\")]. Les vues du portail lecteur "
    "exigent simplement l'authentification. Tout accès anonyme à une ressource protégée "
    "redirige l'utilisateur vers /Account/Login en conservant l'URL d'origine via ReturnUrl. "
    "Le filtre transverse PendingRequestsFilter exécute aussi un comptage de demandes en "
    "attente uniquement pour les administrateurs connectés.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 134722.png"),
           width_cm=15,
           caption="Figure 19 — Redirection automatique vers /Account/Login pour les pages sensibles.")

doc.add_page_break()

# ======================================================================
# 6. DÉPLOIEMENT
# ======================================================================
add_section_title(doc, "VII", "Déploiement",
                  "Déploiement local et publication sur Microsoft Azure")

add_sub_title(doc, "Phase 1 — Déploiement local")
add_body(doc,
    "Une première publication a été réalisée sur le poste de développement en utilisant la "
    "cible Dossier de Visual Studio. Le projet est publié dans un répertoire local "
    "« Publication Local » qui contient les binaires .NET, les vues compilées et les "
    "ressources statiques. Cette étape valide la chaîne de build avant toute publication "
    "cloud.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 134851.png"),
           width_cm=14,
           caption="Figure 20 — Assistant de publication : sélection de la cible « Dossier ».")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 135008.png"),
           width_cm=14,
           caption="Figure 21 — Choix du dossier de destination local pour la publication.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 135027.png"),
           width_cm=14,
           caption="Figure 22 — Création du profil de publication local (FolderProfile1.pubxml).")

add_sub_title(doc, "Phase 2 — Provisioning Azure")
add_body(doc,
    "La seconde phase concerne l'hébergement cloud sur Microsoft Azure (abonnement Azure for "
    "Students). Un App Service Windows a été créé pour exécuter l'application, et une base "
    "de données Azure SQL pour persister les données. La connexion entre les deux est gérée "
    "comme variable d'environnement de l'App Service (chaîne « DefaultConnection » de type "
    "SQLAzure), ce qui permet à Program.cs de basculer automatiquement sur SQL Server sans "
    "modification du code.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 135625.png"),
           width_cm=12,
           caption="Figure 23 — Création de l'App Service Windows depuis Visual Studio.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 142603.png"),
           width_cm=15,
           caption="Figure 24 — Portail Azure : création d'une base SQL gratuite (Azure for Students).")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 142725.png"),
           width_cm=15.5,
           caption="Figure 25 — Configuration du serveur SQL « gestionbiblio-server » et de la base « BibliothequeDB ».")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 143017.png"),
           width_cm=14,
           caption="Figure 26 — Déploiement Azure SQL terminé : serveur, base et règle de pare-feu créés.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 144142.png"),
           width_cm=15.5,
           caption="Figure 27 — Règles de pare-feu : ouverture des IP autorisées et services Azure.")

add_sub_title(doc, "Phase 3 — Configuration de la chaîne de connexion")
add_body(doc,
    "La chaîne de connexion « DefaultConnection » est ajoutée comme variable d'environnement "
    "de l'App Service. Au démarrage en production, Program.cs détecte cette chaîne et utilise "
    "UseSqlServer() ; au démarrage en local sans chaîne renseignée, c'est la base SQLite "
    "bibliotheque.db qui est utilisée. Le même binaire est donc déployable indifféremment.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 143609.png"),
           width_cm=15.5,
           caption="Figure 28 — Ajout de la chaîne de connexion SQLAzure dans l'App Service.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 150427.png"),
           width_cm=15.5,
           caption="Figure 29 — Variables d'environnement de l'App Service : DefaultConnection visible.")

add_sub_title(doc, "Phase 4 — Publication finale")
add_body(doc,
    "La publication a été déclenchée depuis Visual Studio via le profil "
    "« GestionBibliotheque20260524135051 - Web Deploy.pubxml ». Le déploiement a duré environ "
    "quatre minutes et a installé l'extension AzureAppServices.SiteExtension. L'application "
    "est désormais accessible publiquement à l'URL https://gestionbibliotheque20260524135051"
    "-dgfuhfcvaqewhtc6.germanywestcentral-01.azurewebsites.net.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 135835.png"),
           width_cm=14,
           caption="Figure 30 — Création réussie du profil de publication Web Deploy vers Azure.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 144910.png"),
           width_cm=15.5,
           caption="Figure 31 — Sortie du build et de la publication Azure : succès en 4 min 08 s.")

add_info_box(doc, "Bilan du déploiement",
    ["• Hébergement : Microsoft Azure App Service (plan Germany West Central, S1).",
     "• Base de données : Azure SQL serverless gratuit (Azure for Students).",
     "• Bascule SQL Server / SQLite automatique via Program.cs — zéro modification de code.",
     "• Authentification opérationnelle en production (cookies BiblioAuth 8 h).",
     "• Démonstration : inscription d'un nouveau lecteur effectuée avec succès sur le site Azure."])

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-24 145242.png"),
           width_cm=11,
           caption="Figure 32 — Inscription d'un compte lecteur réalisée directement sur la version Azure.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-25 000118.png"),
           width_cm=15.5,
           caption="Figure 33 — Espace lecteur après authentification : suggestion du jour et emprunts en cours.")

add_figure(doc, os.path.join(CAPTURES_DIR, "Capture d'écran 2026-05-25 000152.png"),
           width_cm=15.5,
           caption="Figure 34 — Suggestions de lecture pour un lecteur authentifié.")

doc.add_page_break()

# ======================================================================
# 7. CONCLUSION
# ======================================================================
add_section_title(doc, "VIII", "Conclusion",
                  "Bilan, difficultés rencontrées et perspectives")

add_sub_title(doc, "Bilan technique")
add_body(doc,
    "Le projet BiblioTech atteint l'ensemble des objectifs fixés par le sujet : architecture MVC "
    "propre, modèle relationnel cohérent porté par Entity Framework Core, CRUD complet sur "
    "toutes les entités, validation systématique des saisies, authentification par cookie avec "
    "deux rôles distincts, et publication réussie sur Microsoft Azure. La portabilité entre "
    "SQLite (développement) et SQL Server (production) est assurée sans modification du code.")

add_sub_title(doc, "Difficultés rencontrées")
add_bullet(doc, "Configuration du pare-feu Azure SQL : par défaut le serveur n'autorise aucune IP, il a fallu ajouter explicitement la règle pour le poste de développement et activer l'accès aux services Azure.")
add_bullet(doc, "Gestion des migrations entre SQLite et SQL Server : la migration AzureMigration a dû être conçue de façon neutre pour fonctionner sur les deux moteurs.")
add_bullet(doc, "Choix d'une charte graphique cohérente : le rendu typographique « beige + bordeaux » a demandé plusieurs itérations sur le CSS du layout pour rester lisible sur l'ensemble des pages.")

add_sub_title(doc, "Perspectives")
add_body(doc,
    "Le socle posé permet plusieurs évolutions naturelles : intégration d'un moteur de "
    "recommandation plus poussé (au-delà des suggestions aléatoires), envoi d'emails de rappel "
    "automatiques pour les retours en retard, dashboard analytique pour les bibliothécaires "
    "(statistiques de fréquentation, genres préférés, top lecteurs), et migration vers une "
    "authentification fédérée via Microsoft Entra ID en s'appuyant sur le compte ISGA déjà "
    "présent dans Azure for Students.")

add_sub_title(doc, "Remerciements")
add_body(doc,
    "Je tiens à remercier le Dr. Abdelouahed Tricha pour la qualité de son enseignement et "
    "pour la rigueur des consignes données tout au long du semestre. Ce travail pratique a "
    "été l'occasion de manipuler de bout en bout l'écosystème .NET et de mesurer la "
    "robustesse de la plateforme dans un contexte réel.")

add_paragraph(doc, "", size=8, space_after=10)
add_horizontal_line(doc, color=BEIGE_DARK)
add_paragraph(doc, "— Fin du rapport —",
              align=WD_ALIGN_PARAGRAPH.CENTER, color=BORDEAUX,
              size=11, italic=True, space_before=6, font="Garamond")

# ----------------------------------------------------------------------
# Save (fallback to a suffixed name if the file is locked by Word)
# ----------------------------------------------------------------------
try:
    doc.save(OUTPUT)
    print(f"OK -> {OUTPUT}")
except PermissionError:
    import time
    alt = OUTPUT.replace(".docx", f"_v{int(time.time())}.docx")
    doc.save(alt)
    print(f"FICHIER ORIGINAL VERROUILLÉ — sauvegardé sous : {alt}")
