---
name: update-mechjeb
description: Move the service to the latest MechJeb dev build - pin it, scan MechJeb's changes for API to bind or add, test in game, and prepare the pull request and release
---

Follow UPDATING.md, on a branch `mechjeb-<build number>` off main.

1. `.venv/bin/python scripts/update.py status`. Stop if there is no newer build.
2. `.venv/bin/python scripts/update.py bump`, and commit `Pin MechJeb <build>`.
3. Run `.venv/bin/python scripts/update.py diff`, then write the scan to the brief below,
   from MechJeb's release notes and pull requests rather than the diff. Most of a diff is
   mechanical, such as refactors, vendored UI code and tests, and the notes and PR
   descriptions say what changed and why.
   * Read the release page of each new build that `status` listed,
     `gh release view <tag> -R MuMech/MechJeb2 --json body`. Its "What's Changed" names the
     PRs in that build, so the scan can say which build brought each change.
   * Read each PR with `gh pr view <n> -R MuMech/MechJeb2 --json title,body,files`. Skip
     those that touch only docs, UI layout or localization. `files` stops at 100, so for a
     larger PR list its changes outside the UI from the clone, with its merge commit `<m>`:
     `git -C build/update/MechJeb2 diff --stat <m>^1 <m> -- MechJeb2 MechJebLib`.
   * Check the release notes against the merges on main's first-parent history,
     `git -C build/update/MechJeb2 log --first-parent --oneline <old commit>..<new commit>`,
     with the commits from `pins.toml`, and read the message of any commit pushed to main
     without a PR.
   * Check the bindings mechanically, rather than reading the diff. Collect the quoted names
     in `src/`, and flag each that occurs more often in `api.diff`'s removed lines than in its
     added ones; then look at those hunks. Only a changed file can lose a name, so the diff is
     enough. Don't `git grep` the clone's whole tree: it is blobless, and fetches every file.
     Open the diff of a single PR only where its description leaves a binding or behavior
     question open.

   With many PRs, give the reading to an agent with the same instructions.
4. Show the user the scan, and stop there. Ask which new features to add.
5. Once the user says to, run the in-game suite, `.venv/bin/pytest`, in the background. Show
   the user the failures.
6. Fix the bindings and the failures, then add the chosen features. Give each its tests, its
   doc examples and a CHANGELOG.md entry under `## [Unreleased]`. Re-run the affected tests.
   Make one commit per change.
7. Propose a version, as UPDATING.md describes. Run
   `.venv/bin/python scripts/update.py release <version>`, and commit `Release v<version>`.
8. Ask before pushing the branch and opening the pull request. The user publishes the release.

## Scan Brief

> MechJeb moved from one dev build to another. The release page of each build between them
> lists its pull requests, and those PRs describe the changes; `build/update/api.diff` has the C#
> changes, to grep for bound names and to settle what a description leaves open. This
> repository's service, in `src/`, binds MechJeb members by name.
> `Bindings.Type ("MuMech.<Class>")` gives a type, and the calls on it and
> `Bindings.EditableDouble` and `EditableInt` name the members. Write `build/update/scan.md`
> with three sections:
>
> 1. **Bindings.** Each bound type or member that the diff renames, removes, or changes in type
>    or signature. Give the `src/` file and line, and the MechJeb change.
> 2. **Behavior.** Each change to a feature the service exposes that may change its result,
>    default or units. These may need a test, doc or changelog change.
> 3. **New API.** Each new user-facing feature or setting the service could expose, such as a
>    new `[Persistent]` or `EditableDouble` field, a module, a maneuver operation or an
>    autopilot mode. Give the MechJeb class and member names, and say what the user sees in
>    MechJeb's window.
>
> Leave out UI layout, localization and refactors that keep the bound names. Say "None" for an
> empty section. Cite each item with its PR number and build, or its commit hash for a commit
> without a PR.
