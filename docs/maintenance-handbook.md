# Maintenance Handbook

I use this file as the practical note for future work, not as a marketing sheet.
If you only read one document before changing code, read this one.

## Where to put new work

The repository has two code paths.

The first is `legacy_chat_desktop/`, which preserves the original VB.NET desktop sample. That path is useful when checking
how the old product behaved, how the UI was arranged, and what the original transport workflow looked like.

The second is `src/lan_chat/`, which is the part I actually expect to grow. It has config loading, workspace setup,
protocol logic, service orchestration, reporting, GUI glue, repository audit logic, and tests.

As a rule, new behavior belongs in the Python source tree first.

## The shape of the modern code

The current structure is small, but each module has a real job.

- `app.py`
  - top-level application wiring
- `config.py`
  - runtime defaults and config-file loading
- `workspace.py`
  - runtime directories and report targets
- `service.py`
  - message flow, history writes, transfer planning, and runtime metrics
- `reporting.py`
  - session summaries written to disk
- `simulation.py`
  - in-process workflow execution
- `audit.py`
  - repository policy checks
- `gui.py`
  - local dashboard built on top of the same runtime services

If you are about to add a helper module, pause and check whether it should really be a method on an existing service,
a report concern, a workspace concern, or part of the application layer.

## What I expect in a normal change

Most non-trivial changes should include three pieces:

- code changes under `src/lan_chat/`
- tests under `tests/`
- a small doc or changelog update if the behavior or direction changed

That is not bureaucracy. It is how this repository avoids sliding back into a pile of disconnected examples.

## Language policy

Maintained text artifacts are English-only.
That includes README content, docs, config, and the text-based source files we actively maintain.
The repository audit command exists specifically to stop accidental regressions here.

## CI expectations

The CI workflow is intentionally simple.
It should continue to do three things:

- install the package
- run the test suite
- run the repository audit and generate a sample report

If a future change makes CI slower or more complex, the benefit should be obvious.

## Legacy code policy

The legacy desktop code is still useful, but it is easy to over-invest in it.
Please do not turn it into the primary development surface again.
If you need to touch it, keep the change focused and make sure the Python path still reflects the same behavior when that matters.

The `Send/` and `Receive/` folders are historical side samples. Treat them the same way.

## GUI note

The Tk dashboard is not meant to replace the legacy desktop UI. It exists so the modern code path has a visual surface.
It should stay lightweight, but it should read real service state, real report output, and real audit data.
If the GUI becomes a dead mock shell, it is not worth keeping.

## A few good next steps

If I were continuing this work, I would pick from this list:

- add a transport adapter layer so the service logic is no longer tied to in-process simulation only
- add integrity checks around file transfer plans and chunk reassembly
- add a small smoke test around report generation and config loading together
- decide whether the legacy desktop project should keep evolving or stay frozen as a reference snapshot
