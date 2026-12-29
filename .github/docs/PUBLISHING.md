# Publishing Gesture Manager Pro

Restore the Avatars SDK with VCC. Run the Unity integration checks and Python tests before publishing. Preserve the upstream and vendor notices in the package.

1. Update the version in `Packages/com.vrclearn.gesture-manager-pro/package.json` and the matching root changelog section.
2. Run `python .github/scripts/generate_contributors.py` before tagging. Review and commit the generated snapshot with the release preparation. Package builds use the committed file.
3. Run the package workflow manually and inspect the ZIP, UnityPackage, manifest and checksums.
4. Push a signed tag that matches the manifest and dated changelog entry exactly. Use a bare version such as `1.2.3` or `1.2.3-beta.1`. A prerelease leaves GitHub Latest unchanged. The shared builder publishes the changelog entry and refreshes the website from the default branch.

The VPM index includes stable releases and prereleases. Users can opt in to prereleases in their package manager. The SDK and local development tools stay outside the distribution.
