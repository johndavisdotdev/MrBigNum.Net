# Releasing MrBigNum.Net

## Prerequisites

- The GitHub repository secret `NUGET_API_KEY` must be set to a NuGet.org API key that can publish the MrBigNum.Net packages.
- Release tags must follow SemVer and use a leading `v`, for example `v0.1.0-preview.1`.
- Agent-authored release commits must follow the commit trailer policy in [CONTRIBUTING.md](CONTRIBUTING.md).
- Run the release workflow from a clean commit that already contains the package version you intend to publish.

## Releasing a real version

Create and push a real release tag that matches `v*`. The release workflow builds native assets for all supported RIDs, packs the NuGet packages, uploads package artifacts, and publishes the packages to NuGet.org.

```sh
git tag v0.1.0-preview.1
git push origin v0.1.0-preview.1
```

After pushing the tag, open GitHub Actions, select the `release` workflow run for that tag, and confirm that the `Pack and publish NuGet packages` job completes successfully.

## Doing a dry-run first

Use a tag ending in `-dryrun`, for example `v0.1.0-preview.1-dryrun`. Dry-run tags still match the release workflow trigger, run the full native build matrix, pack the NuGet packages, and upload the `.nupkg` artifacts. The NuGet push step is skipped for dry-run tags.

```sh
git tag v0.1.0-preview.1-dryrun
git push origin v0.1.0-preview.1-dryrun
```

Download the dry-run packages from the completed GitHub Actions run before creating the real release tag.

## Inspecting dry-run artifacts

1. Open GitHub Actions and select the `release` workflow run for the `vX.Y.Z-dryrun` tag.
2. In the run summary, download the `nuget-packages` artifact.
3. Unzip the artifact locally and inspect each `.nupkg` file.
4. Confirm that each package contains the expected native assets under `runtimes/<rid>/native/`.

```sh
unzip nuget-packages.zip -d nuget-packages
unzip -l nuget-packages/MrBigNum.Net.Gmp.0.1.0-preview.1.nupkg | grep 'runtimes/.*/native/'
unzip -l nuget-packages/MrBigNum.Net.Mpir.0.1.0-preview.1.nupkg | grep 'runtimes/.*/native/'
unzip -l nuget-packages/MrBigNum.Net.Mpfr.0.1.0-preview.1.nupkg | grep 'runtimes/.*/native/'
```

Also verify the package IDs, versions, license metadata, README content, and dependency/runtime asset layout before pushing the real tag.

## If something goes wrong

If a dry-run is incorrect, delete only the dry-run tag, fix the issue, and push a new dry-run tag from the corrected commit.

```sh
git push --delete origin v0.1.0-preview.1-dryrun
git tag --delete v0.1.0-preview.1-dryrun
```

Never re-tag a version that has already been published to NuGet.org. If a real package version was published with a problem, fix forward with a new SemVer version.