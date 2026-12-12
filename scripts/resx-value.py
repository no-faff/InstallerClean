# Prints the English value of one string in Strings.resx, the neutral resource, for a
# workflow step that expects the text the app prints. Exits with a message where the
# resource does not hold the name exactly once.
#
# Run: python3 scripts/resx-value.py <name>
import os
import sys
import xml.etree.ElementTree as ET

resx = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'src', 'InstallerClean.Core', 'Resources', 'Strings.resx')
root = ET.parse(resx).getroot()
hits = [d.find('value').text for d in root.iter('data') if d.get('name') == sys.argv[1]]
if len(hits) != 1:
    sys.exit(f'Strings.resx holds {len(hits)} values named {sys.argv[1]}')
print(hits[0])
