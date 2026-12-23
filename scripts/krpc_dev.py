"""Build an unreleased kRPC from a checkout, and pin it in pins.toml.

While the kRPC version the service builds against is not released, the [krpc] pin has no URL.
This script builds kRPC's archive and Python packages with Bazel in a kRPC checkout, by default
../krpc, at the commit it has checked out. It copies the archive to build/deps/krpc.zip, installs
the packages into the virtual environment running it, and pins the commit and the archive's
digest. Run it again to move to a newer commit.
"""

import argparse
import os
import shutil
import subprocess
import sys

import fetch
from update import set_pin

ROOT = fetch.ROOT

# The archive and the wheels, by their path under bazel-bin
TARGETS = {
    "//:krpc": "krpc-{version}-dev.zip",
    "//client/python:python": "client/python/krpc-{version}.dev0-py3-none-any.whl",
    "//tools/krpctools:krpctools": "tools/krpctools/krpctools-{version}.dev0-py3-none-any.whl",
}


def git(checkout, *args):
    return subprocess.check_output(["git", *args], cwd=checkout, text=True).strip()


def main():
    parser = argparse.ArgumentParser(
        description="Build an unreleased kRPC from a checkout, and pin it."
    )
    parser.add_argument(
        "checkout",
        nargs="?",
        default=os.path.join(os.path.dirname(ROOT), "krpc"),
        help="the kRPC checkout to build (default: ../krpc)",
    )
    args = parser.parse_args()
    pin = fetch.pins()["krpc"]
    if pin["url"]:
        sys.exit("pins.toml pins a kRPC release, %s" % pin["version"])
    if git(args.checkout, "status", "--porcelain", "--untracked-files=no"):
        sys.exit("%s has uncommitted changes" % args.checkout)
    commit = git(args.checkout, "rev-parse", "HEAD")
    subprocess.check_call(["bazel", "build", *TARGETS], cwd=args.checkout)
    outputs = [
        os.path.join(args.checkout, "bazel-bin", path.format(version=pin["version"]))
        for path in TARGETS.values()
    ]
    os.makedirs(fetch.DEPS, exist_ok=True)
    archive = os.path.join(fetch.DEPS, "krpc.zip")
    if os.path.exists(archive):
        os.chmod(archive, 0o644)
    shutil.copyfile(outputs[0], archive)
    os.chmod(archive, 0o644)
    # A dev build keeps its version from one commit to the next, so it is reinstalled. Then
    # its dependencies are installed
    pip = [sys.executable, "-m", "pip", "install", "-q"]
    subprocess.check_call(pip + ["--force-reinstall", "--no-deps"] + outputs[1:])
    # with the extra that runs the tests on several games, which pytest_plugin imports
    subprocess.check_call(pip + [outputs[1], outputs[2] + "[parallel]"])
    set_pin("krpc", {"commit": commit, "sha256": fetch.sha256(archive)})
    print("kRPC %s at %s" % (pin["version"], commit))


if __name__ == "__main__":
    main()
