# Source Control and Backups

## Git repository

- Working folder: C:\Dev\AntColonySimulator
- Default branch: main
- Remote: https://github.com/cesartgames/AntColonySimulator.git
- Remote visibility: created by the owner as private; remote access and main-branch synchronization were verified.
- Git author identity is configured locally for this repository. Do not put credentials or tokens in Git configuration, remotes, scripts, or commits.

Source code, configuration, project files, documentation, and intentional source assets belong in Git. Generated Binaries, Intermediate, Saved, and DerivedDataCache output is excluded by .gitignore. Review ignore behavior before adding new asset folders.

The first editor launch generated DefaultEngine.ini and DefaultInput.ini with engine defaults; DefaultEngine.ini contains a local Android File Server security value. These two generated files remain on this PC and are excluded by the repository-local .git/info/exclude file, so they are not pushed. Add reviewed, project-specific, token-free configuration to version control when required.

## Git LFS

The .gitattributes file routes Unreal maps and assets, models, textures, audio, and video formats through Git LFS. The repository currently has no production art or audio. The 226-byte Documentation/SourceControl/LFSVerification.png fixture verifies an LFS upload and retrieval without introducing a gameplay asset. See LFSVerification.md.

Do not track build output, caches, temporary captures, or derived assets in LFS. LFS stores a pointer in Git and stores the binary payload separately. Revisions of a binary asset consume separate LFS storage.

GitHub Free currently includes 10 GiB LFS storage and 10 GiB monthly download bandwidth. Its Free plan LFS file-size limit is 2 GiB. The ordinary Git file limit is 100 MiB; keep the Git repository small and route suitable binary assets through LFS. Do not enable paid overages without the owner's approval.

Reference: https://docs.github.com/en/billing/concepts/product-billing/git-lfs

## Remote verification

The initial commit was pushed to main and then checked with an authenticated remote reference query. The local branch tracks origin/main. LFS object verification is recorded separately in Documentation/PROGRESS.md after the fixture is uploaded and retrieved from a fresh clone.

## Separate backup

Approved backup root: D:\Backups\AntColonySimulator on the separate WD USB drive. Keep timestamped checkpoints; do not overwrite the only restore point. Backups include project source, committed project configuration, documentation, .git metadata, history, and the local Git LFS object store. They exclude regenerable build output and caches. The editor-generated local DefaultEngine.ini and DefaultInput.ini files are omitted and can be regenerated on restore.

Verified checkpoints are listed in Documentation/PROGRESS.md. A checkpoint is considered verified only after confirming its files, SHA-256 hashes, repository metadata, and restore instructions. No destructive restore test is performed on the active project.

Recommended cadence: create a checkpoint after significant milestones, daily while actively developing, and manually before major changes. No scheduled backup job is configured. A separate physical drive is useful local protection; add an approved off-site copy for protection against loss of the PC and drive together.

## Restoration

Copy the full contents of a chosen timestamped checkpoint, including hidden .git files, into a new empty folder. Inspect the restored repository status there before changing the active project. Confirm the Git branch/history and local LFS object directory. If assets are missing, retrieve them from the authenticated remote with Git LFS before opening the Unreal project.
