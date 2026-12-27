import hashlib
import generate_contributors as contributors
import validate_steamvr
import json
from pathlib import Path
import unittest


ROOT = Path(__file__).resolve().parents[2]
PACKAGE = ROOT / "Packages/com.vrclearn.gesture-manager-pro"


class PackageTests(unittest.TestCase):
    def test_package_identity(self):
        manifest = json.loads((PACKAGE / "package.json").read_bytes())
        self.assertEqual(manifest["name"], "com.vrclearn.gesture-manager-pro")
        runtime = (PACKAGE / "Scripts/Runtime/GestureManager.cs").read_text(encoding="utf-8-sig")
        self.assertIn(f'public const string Version = "{manifest["displayName"]} {manifest["version"]}";', runtime)
        self.assertEqual(manifest["license"], "SEE LICENSE IN LICENSING.md")
        self.assertNotIn("zipSHA256", manifest)
        self.assertTrue(manifest["author"]["email"])
        self.assertEqual(set(manifest.get("vpmDependencies", {})), set(["com.vrchat.avatars"]))
        self.assertEqual(json.loads((ROOT / "source.json").read_bytes())["githubRepos"][0]["packages"], ["com.vrclearn.gesture-manager-pro"])
        self.assertEqual(manifest["legacyFolders"], {"Assets/VRCLearn/GestureManagerPro": "2adf77dcbd7b51e09ec05535b7920724"})

    def test_vendor_licenses_and_binary(self):
        validate_steamvr.validate(PACKAGE)
        contributors.validate_snapshot(json.loads((PACKAGE / contributors.CONTRIBUTORS_ASSET).read_bytes()))
        files = {x.relative_to(PACKAGE).as_posix(): x.read_bytes() for x in (PACKAGE / "ThirdParty").rglob("*") if x.is_file()}
        for name in ("LICENSE.md", "LICENSING.md"):
            files[name] = (ROOT / name).read_bytes()
        OVR_BINARY_SHA256 = "2318c42eb806753e340b426d0b83dd3278f5b8d3b851ccf90a5be0ea8e1d2cd3"
        AGPL_TEXT_SHA256 = "0d96a4ff68ad6d4b6f1f30f713b18d5184912ba8dd389f86aa7710db079abcb0"
        vendor = "ThirdParty/OVRLipSync/"
        upstream = "ThirdParty/GestureManager/LICENSE.txt"
        for name in ("LICENSE.md", "LICENSING.md", upstream, vendor + "LICENSE.txt", vendor + "THIRD_PARTY_NOTICES.txt", vendor + "PROVENANCE.json"):
            if not files.get(name):
                raise ValueError("Release is missing its required license or vendor notice: " + name)
        if hashlib.sha256(files["LICENSE.md"].replace(b"\r\n", b"\n")).hexdigest() != AGPL_TEXT_SHA256:
            raise ValueError("The complete, unmodified GNU AGPL version 3 license text must remain in the release.")
        if b"AGPL-3.0-only" not in files["LICENSING.md"] or b"Additional permission under GNU AGPL version 3 section 7" not in files["LICENSING.md"]:
            raise ValueError("The AGPL version-3-only grant and SDK linking permission must remain in the licensing notice.")
        if b"BlackStartx" not in files[upstream] or b"Permission is hereby granted, free of charge" not in files[upstream]:
            raise ValueError("The upstream MIT copyright notice must remain in the release.")
        provenance = json.loads(files[vendor + "PROVENANCE.json"])
        binary_path = provenance.get("bundledAsset", "")
        if not binary_path or ".." in Path(binary_path).parts or Path(binary_path).is_absolute():
            raise ValueError("Vendor binary provenance contains an unsafe asset path.")
        binary = files.get(vendor + binary_path)
        if binary is None or provenance.get("binarySHA256") != OVR_BINARY_SHA256 or hashlib.sha256(binary).hexdigest() != OVR_BINARY_SHA256 or len(binary) != provenance.get("binaryBytes"):
            raise ValueError("Bundled Oculus Lipsync binary does not match its recorded official SHA256 and byte count.")
