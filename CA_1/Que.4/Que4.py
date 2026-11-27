import requests
from bs4 import BeautifulSoup
import json
import csv
import re

# Wikipedia page
url = "https://en.wikipedia.org/wiki/List_of_Dublin_postal_districts"
JSON_FILE = "dublin_postal_districts.json"
CSV_FILE = "dublin_postal_districts.csv"


# CHANGED: helper to turn a description paragraph into a clean list of areas
def extract_areas(text):
    # Remove anything in brackets, e.g. "(including East Point)"
    text = re.sub(r"\([^)]*\)", "", text)
    text = " ".join(text.split())

    # Only use the first sentence
    first_sentence = re.split(r"\.\s+(?=[A-Z])", text)[0]

    # Keep the part after "includes" / "including" / "areas such as" / "areas around"
    areas_text = re.split(
        r"\binclud(?:es|ing)\b|\bareas (?:such as|around)\b", first_sentence
    )[-1]

    # Cut off extra notes like "and contains the RDS grounds..."
    areas_text = re.split(r"\s+and (?:contains|takes in)\b", areas_text)[0]

    areas = []
    for piece in re.split(r",|\band\b", areas_text):
        piece = piece.strip(" .;:")
        # Remove words like "most of", "parts of", "the"
        # and endings like "east of Ballymun Road"
        while True:
            new = re.sub(
                r"^(?:most of|parts of|part of|all of|central|lower|upper|the)\s+",
                "", piece)
            new = re.sub(r"\s+(?:east|west|north|south) of .*$", "", new)
            if new == piece:
                break
            piece = new
        if piece and piece not in areas:
            areas.append(piece)
    return areas


# Step 1: Download the webpage
response = requests.get(
    url,
    headers={"User-Agent": "DublinPostalDistrictStudentProject/1.0"},
    timeout=20
)
response.raise_for_status()

soup = BeautifulSoup(response.text, "html.parser")

# CHANGED: remove citation markers like [1] or [a]
for sup in soup.find_all("sup"):
    sup.decompose()

# Step 2: Extract postal district information
districts = {}   # CHANGED: dictionary -> {"D15": [areas]}

for heading in soup.find_all(["h2", "h3"]):
    heading_text = heading.get_text(" ", strip=True)

    match = re.match(r"^Dublin\s+(\d+|6\s+West)\s*(?:\((D\d+W?)\))?$",
                     heading_text)

    if not match:
        continue

    district_number = match.group(1)
    district_code = match.group(2)

    if not district_code:
        district_code = "D6W" if district_number == "6 West" else "D" + district_number

    # Find the paragraph describing the district
    for element in heading.find_all_next():
        if element.name in ["h2", "h3"]:
            break

        if element.name == "p":
            paragraph = element.get_text(" ", strip=True)

            if "includes" in paragraph.lower():
                areas = extract_areas(paragraph)   # CHANGED
                if areas:
                    districts[district_code] = areas
                break

# Step 3: Save information into JSON
with open(JSON_FILE, "w", encoding="utf-8") as file:
    json.dump(districts, file, indent=4, ensure_ascii=False)

print(f"Data successfully saved to {JSON_FILE} ({len(districts)} districts).")

# Step 4: Read JSON data
with open(JSON_FILE, "r", encoding="utf-8") as file:
    data = json.load(file)

# Step 5: Save JSON data into CSV (one row per area)   # CHANGED
with open(CSV_FILE, "w", newline="", encoding="utf-8") as file:
    writer = csv.writer(file)
    writer.writerow(["district_code", "area"])

    for district_code, areas in data.items():
        for area in areas:
            writer.writerow([district_code, area])

print(f"Data successfully converted into {CSV_FILE}.")

# Step 6: Read and display CSV data   # CHANGED: grouped by district
print("\n===== DUBLIN POSTAL DISTRICTS =====")

current_code = None
row_count = 0

with open(CSV_FILE, "r", encoding="utf-8") as file:
    reader = csv.DictReader(file)

    for row in reader:
        if row["district_code"] != current_code:
            current_code = row["district_code"]
            print(f"\n{current_code}:")
        print("   -", row["area"])
        row_count += 1

print(f"\nTotal districts: {len(data)} | Total areas: {row_count}")