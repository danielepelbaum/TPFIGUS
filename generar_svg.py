import os

jugadores = [
    ("SCOCCO.svg", "SCOCCO", "10", "TURKFC", "#75AADB"),
    ("SABBAGH.svg", "SABBAGH", "9", "TURKFC", "#75AADB"),
    ("SHLOMA.svg", "SHLOMA", "23", "TURKFC", "#75AADB"),
    ("GLINSKY.svg", "GLINSKY", "24", "TURKFC", "#75AADB"),
    ("EPELBAUM.svg", "EPELBAUM", "13", "TURKFC", "#75AADB"),

    ("LOW.svg", "LOW", "10", "BRASIL", "#FFDD00"),
    ("F.NAKAH.svg", "F.NAKAH", "7", "BRASIL", "#FFDD00"),
    ("M.UVI.svg", "M.UVI", "1", "BRASIL", "#FFDD00"),
    ("M.HERNO.svg", "M.HERNO", "5", "BRASIL", "#FFDD00"),
    ("S.GORCHS.svg", "S.GORCHS", "4", "BRASIL", "#FFDD00"),

    ("M.TRUFEL.svg", "M.TRUFEL", "26", "NASA FC", "#DD0032"),
    ("S.ADOBATTO.svg", "S.ADOBATTO", "9", "NASA FC", "#DD0032"),
    ("SUAREZ.svg", "SUAREZ", "23", "NASA FC", "#DD0032"),
    ("M.MOGUE.svg", "M.MOGUE", "11", "NASA FC", "#DD0032"),
    ("E.MOGUE.svg", "E.MOGUE", "4", "NASA FC", "#DD0032"),

    ("LOSICER.svg", "LOSICER", "10", "FRANCIA", "#0055A4"),
    ("CHESKIS.svg", "CHESKIS", "7", "FRANCIA", "#0055A4"),
    ("AKSA.svg", "AKSA", "1", "FRANCIA", "#0055A4"),
    ("CHAPUF.svg", "CHAPUF", "6", "FRANCIA", "#0055A4"),
    ("LAUCHAS.svg", "LAUCHAS", "4", "FRANCIA", "#0055A4"),

    ("HONGO.svg", "HONGO", "10", "ALEMANIA", "#000000"),
    ("DOBLE.L.svg", "DOBLE.L", "6", "ALEMANIA", "#000000"),
    ("S.JACK.svg", "S.JACK", "1", "ALEMANIA", "#000000"),
    ("CAPALDO.svg", "CAPALDO", "7", "ALEMANIA", "#000000"),
    ("F.TINEZ.svg", "F.TINEZ", "2", "ALEMANIA", "#000000"),

    ("F.ABDO.svg", "F.ABDO", "9", "INGLATERRA", "#C8102E"),
    ("POPO.svg", "POPO", "7", "INGLATERRA", "#C8102E"),
    ("BRUSCHAS.svg", "BRUSCHAS", "1", "INGLATERRA", "#C8102E"),
    ("PAPARDO.svg", "PAPARDO", "22", "INGLATERRA", "#C8102E"),
    ("M.FIERRO.svg", "M.FIERRO", "6", "INGLATERRA", "#C8102E"),
]

template = '''<svg width="200" height="280" xmlns="http://www.w3.org/2000/svg">
  <defs>
    <linearGradient id="grad-{id}" x1="0%" y1="0%" x2="0%" y2="100%">
      <stop offset="0%" style="stop-color:{color};stop-opacity:1" />
      <stop offset="100%" style="stop-color:#ffffff;stop-opacity:1" />
    </linearGradient>
  </defs>
  <rect width="200" height="280" fill="url(#grad-{id})" stroke="#333" stroke-width="3" rx="10"/>
  <rect x="10" y="10" width="180" height="200" fill="#ffffff" opacity="0.3" rx="5"/>
  <text x="100" y="110" font-family="Arial, sans-serif" font-size="22" font-weight="bold" fill="#333" text-anchor="middle">{nombre}</text>
  <text x="100" y="160" font-family="Arial, sans-serif" font-size="48" font-weight="bold" fill="#333" text-anchor="middle">{numero}</text>
  <rect x="10" y="220" width="180" height="50" fill="#ffffff" opacity="0.8" rx="5"/>
  <text x="100" y="245" font-family="Arial, sans-serif" font-size="14" font-weight="bold" fill="#333" text-anchor="middle">{pais}</text>
  <text x="100" y="262" font-family="Arial, sans-serif" font-size="12" fill="#666" text-anchor="middle">Mundial 2026</text>
</svg>'''

base_path = "wwwroot/images/jugadores"

for archivo, nombre, numero, pais, color in jugadores:
    svg_content = template.format(
        id=archivo.replace('.svg', ''),
        nombre=nombre.upper(),
        numero=numero,
        pais=pais,
        color=color
    )

    file_path = os.path.join(base_path, archivo.upper())
    with open(file_path, 'w', encoding='utf-8') as f:
        f.write(svg_content)

    print(f"✓ {archivo.upper()}")

print("\n✅ Todas las figuritas generadas exitosamente!")
