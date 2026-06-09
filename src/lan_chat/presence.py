from __future__ import annotations

from dataclasses import dataclass


@dataclass(frozen=True, slots=True)
class PresenceState:
    key: str
    label: str
    accent: str
    description: str


class PresenceCatalog:
    def __init__(self) -> None:
        self._states = {
            "available": PresenceState("available", "Available", "#2e8b57", "Ready for chat and file transfer"),
            "away": PresenceState("away", "Away", "#b8860b", "Connected but not actively watching"),
            "busy": PresenceState("busy", "Busy", "#b22222", "Connected but should not be interrupted"),
            "idle": PresenceState("idle", "Idle", "#708090", "No active session yet"),
            "connected": PresenceState("connected", "Connected", "#1f6feb", "Session is open and messages can flow"),
        }

    def resolve(self, key: str) -> PresenceState:
        return self._states.get(key, self._states["idle"])

    def labels(self) -> list[str]:
        return [state.label for state in self._states.values()]
