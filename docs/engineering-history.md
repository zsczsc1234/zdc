# Engineering History

This repository has gone through a few distinct stages.

## First stage

At the beginning it was simply a VB.NET Windows Forms LAN chat sample.
That code still matters because it shows the original intent more clearly than any rewritten summary ever could.
It also carries the cost of its era: old project files, old components, and a very UI-heavy structure.

## Second stage

The next step was to add a Python runtime core.
That was the point where the repository stopped being only a preserved sample and started becoming something we could
actually exercise in a modern environment. Protocol handling, history, transfer planning, service orchestration, and
simulation all came in during that stage.

## Third stage

After that, the focus shifted from just "can it run" to "can it be maintained".
That is where the repository audit, changelog, test expansion, and English-only maintained artifact policy came from.
The aim was not purity. The aim was to stop small regressions from piling up silently.

## Current stage

Right now the repository is best understood as a bridge.
The legacy desktop code is the product memory. The Python path is the working engineering surface.
The job is no longer to make the repository look new. The job is to make it easier to keep improving without losing the
original product shape.
