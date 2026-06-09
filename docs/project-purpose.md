# Project Purpose

The point of this repository is not just to archive an old desktop sample.
It is to preserve the original LAN chat product idea while building a code path that is realistic to maintain today.

That product idea is still straightforward and useful:

- open a peer-to-peer session on a local network
- exchange short text messages
- show presence and session state
- move files between peers
- keep enough history to understand what happened in a session

The legacy desktop code proves that idea existed.
The Python code is where I want ongoing engineering work to happen.

## What the modern path is supposed to give us

The modern source tree is there to add the things the original sample never really had:

- a source layout that is easier to reason about
- config that can be loaded from a file
- testable runtime services
- report generation
- repository policy checks
- a lightweight GUI that uses the same runtime state as the CLI path
- CI that can tell us when we broke something obvious

## Decision rule

If a change improves product behavior, reliability, or maintainability, it should usually land in `src/lan_chat` first.
If the same behavior needs to stay visible in the legacy desktop code, that can happen after the Python path is clear.
