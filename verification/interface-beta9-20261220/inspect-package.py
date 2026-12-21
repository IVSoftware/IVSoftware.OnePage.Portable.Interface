"""Inspect a publication candidate without installing it or changing any feed."""

import hashlib
import json
import sys
import xml.etree.ElementTree as ET
import zipfile
from pathlib import Path


package = Path(sys.argv[1]).resolve()
expected_version = sys.argv[2]
repo = Path(__file__).resolve().parents[2]
project_dir = repo / "IVSoftware.OnePage.Portable.Interface"
ns = {"n": "http://schemas.microsoft.com/packaging/2013/05/nuspec.xsd"}

with zipfile.ZipFile(package) as archive:
    names = archive.namelist()
    metadata = ET.fromstring(archive.read(next(name for name in names if name.endswith(".nuspec"))))
    # NuGet's manifest namespace can vary independently of its package format.
    namespace = metadata.tag.partition("}")[0].removeprefix("{")
    ns = {"n": namespace}
    assert metadata.findtext("n:metadata/n:id", namespaces=ns) == "IVSoftware.OnePage.Portable.Interface"
    assert metadata.findtext("n:metadata/n:version", namespaces=ns) == expected_version
    dependencies = {
        item.attrib["id"]: item.attrib["version"]
        for item in metadata.findall("n:metadata/n:dependencies/n:group/n:dependency", ns)
    }
    project = ET.parse(project_dir / "IVSoftware.OnePage.Portable.Interface.csproj")
    expected_dependencies = {
        item.attrib["Include"]: item.attrib["Version"]
        for item in project.findall(".//PackageReference")
    }
    assert dependencies == expected_dependencies, (dependencies, expected_dependencies)
    assert metadata.findtext("n:metadata/n:releaseNotes", namespaces=ns) == project.findtext(".//PackageReleaseNotes")
    assets = {
        "README.md": repo / "README.md",
        "LICENSE.txt": repo / "LICENSE.txt",
        "ivs-nuget-logo.8.png": project_dir / "img/ivs-nuget-logo.8.png",
        "tools/Install-IVSSnippets.ps1": project_dir / "tools/Install-IVSSnippets.ps1",
        "tools/fonts/onepage-icons.ttf": project_dir / "tools/fonts/onepage-icons.ttf",
        "tools/snippets/one-page.snippet": project_dir / "tools/snippets/one-page.snippet",
    }
    for name, source in assets.items():
        assert archive.read(name) == source.read_bytes(), name
    assert not any(Path(name).suffix.lower() in {".pfx", ".snk", ".key"} for name in names)
    library = "lib/netstandard2.0/IVSoftware.OnePage.Portable.Interface.dll"
    assert [name for name in names if name.endswith(".dll")] == [library]
    snippets = ET.fromstring(archive.read("tools/snippets/one-page.snippet"))
    shortcuts = [item.text for item in snippets.findall(".//{*}Shortcut")]
    assert set(shortcuts) == {"opportable", "opmaui", "opxbvp", "opbvp", "opsvp", "oplfx", "opregionendregion"}
    assert len(shortcuts) == 7
    assert archive.read("tools/fonts/onepage-icons.ttf")[:4] == b"\x00\x01\x00\x00"
    extracted = package.parent / "extracted" / Path(library).name
    dll = archive.read(library)
    if extracted.exists():
        assert extracted.read_bytes() == dll, "An existing extracted assembly differs."
    else:
        extracted.parent.mkdir(parents=True, exist_ok=True)
        extracted.write_bytes(dll)

result = {
    "package": str(package),
    "version": expected_version,
    "sha256": hashlib.sha256(package.read_bytes()).hexdigest(),
    "assemblySha256": hashlib.sha256(dll).hexdigest(),
    "dependencies": dependencies,
    "assets": list(assets),
    "snippets": shortcuts,
    "extractedAssembly": str(extracted),
    "passed": True,
}
(package.parent / "package-validation.json").write_text(json.dumps(result, indent=2) + "\n")
print(json.dumps(result, indent=2))
