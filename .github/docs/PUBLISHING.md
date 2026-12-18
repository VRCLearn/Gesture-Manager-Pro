# Publishing Gesture Manager Pro

Restore the Avatars SDK with VCC. Run the Unity integration checks and Python tests before publishing. Preserve the upstream and vendor notices in the package.

1. Update the version in `Packages/com.vrclearn.gesture-manager-pro/package.json` and the matching root changelog section.
2. Run `python .github/scripts/generate_contributors.py` before tagging. Review and commit the generated snapshot with the release preparation. Package builds use the committed file.
3. Run the package workflow manually and inspect the ZIP, UnityPackage, manifest and checksums.
4. Push a signed stable version tag matching the manifest. The shared builder publishes the changelog entry and refreshes the website from the default branch.

The root `source.json` selects stable packages. The SDK and local development tools stay outside the distribution.
