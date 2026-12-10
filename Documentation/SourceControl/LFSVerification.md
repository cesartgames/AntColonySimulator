# Git LFS Round-Trip Fixture

LFSVerification.png is a generated 16 × 16 checker texture used only to verify that Git LFS filters, remote upload, and fresh-clone retrieval work. It is 226 bytes and is not game art or a gameplay asset.

Keep this small fixture in the repository so the successful LFS round-trip remains reproducible. When real source art is introduced, verify a real asset as well; this fixture does not prove that every file type or large-file size works.

The verification record belongs in Documentation/PROGRESS.md. A valid check requires the committed file to be an LFS pointer in Git, an uploaded LFS object on GitHub, and matching file hashes after downloading from a fresh clone.
