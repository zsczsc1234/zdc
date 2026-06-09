# LAN Chat Repository

This repository started life as a small VB.NET LAN chat sample. I kept that code because it still shows the original
product idea clearly: connect two peers on a local network, exchange messages, keep a running transcript, and move files
without dragging in a server.

What changed over time is everything around it. The old desktop code depends on a toolchain and component model that is
awkward to run in a modern Linux-based development workflow, so the repository now carries a second track: a Python core
that models the same concerns in a way we can actually test, lint, simulate, and wire into CI.

That split is intentional. The legacy desktop project is the product snapshot. The Python code is the maintenance path.

## What lives here

- `src/lan_chat/`
  - the modern runtime core
  - protocol handling, history storage, workspace bootstrapping, reporting, policy audit, simulation, CLI, and GUI code
- `tests/`
  - automated coverage for config loading, CLI behavior, policy scanning, reporting, service flow, transfer planning, and simulation
- `config/defaults.toml`
  - repository-level runtime defaults
- `.github/workflows/ci.yml`
  - CI job for tests, repository audit, and sample report generation
- `legacy_chat_desktop/`
  - the original desktop chat sample, kept in place as a migration reference
- `Send/` and `Receive/`
  - older one-way transfer samples that are still useful when checking historical behavior
- `docs/`
  - project notes written from a maintainer point of view, not just feature summaries

## Current direction

The current working goal is simple: treat the repository like a real small product instead of a loose code dump.
That means a few concrete things.

First, the maintained text artifacts stay English-only. That keeps tooling, review, and search predictable.
Second, new behavior should go into the Python source tree unless there is a good reason to touch the legacy desktop code.
Third, when the behavior changes, the tests and the maintenance notes should change in the same patch.

## Runtime shape

The Python side is no longer a couple of flat helpers. The call chain is deliberate now.

- `ChatApplication` loads config, prepares workspace paths, exposes repository policy checks, and creates services
- `ChatService` owns protocol flow, history writes, file transfer planning, and runtime metrics
- `SimulationRunner` drives multiple services through a local end-to-end conversation
- `SessionReporter` turns service state into a saved session report
- `RepositoryPolicy` scans maintained artifacts for language-policy regressions
- `gui.py` reads the same service and report data to render a richer local dashboard

That structure is modest, but it is finally large enough to evolve without every new change turning into another script.

## GUI

There is now a small Tk dashboard in the source tree. It is still lightweight, but it is no longer just a window with a
few plain text labels. The dashboard is built from panels that show session state, transcript items, transfer metadata,
audit status, and generated report information. It uses the same runtime services as the CLI path, which keeps it honest.

## Useful commands

For local work:

```bash
PYTHONPATH=src python3 -m lan_chat describe --workspace .
PYTHONPATH=src python3 -m lan_chat simulate --workspace .
PYTHONPATH=src python3 -m lan_chat report --workspace . --session manual --user operator
PYTHONPATH=src python3 -m lan_chat audit --workspace .
PYTHONPATH=src python3 -m pytest
```

If you install the package in editable mode, the script entry points are also available:

```bash
pip install -e .
lan-chat describe --workspace .
lan-chat-gui
```

## Notes on the legacy code

The old desktop forms are still here because they remain useful when checking product intent and interaction flow.
They should not be treated as the primary place for new business logic. If a change is only implemented in the legacy
folder, we are making future maintenance harder, not easier.

## A short maintainer rule of thumb

If a change affects how the product behaves, it should usually touch three places:

- code in `src/lan_chat`
- tests in `tests`
- one of the maintenance documents in `docs/` or the changelog

That is the standard I am trying to keep for this repository now.
