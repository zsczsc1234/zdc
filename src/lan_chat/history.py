from __future__ import annotations

from pathlib import Path
from typing import Iterable

from lan_chat.models import ChatMessage


class HistoryStore:
    def __init__(self, path: Path) -> None:
        self.path = path
        self.path.parent.mkdir(parents=True, exist_ok=True)

    def append(self, message: ChatMessage) -> None:
        with self.path.open("a", encoding="utf-8") as handle:
            handle.write(message.render())
            handle.write("\n")

    def append_many(self, messages: Iterable[ChatMessage]) -> None:
        for message in messages:
            self.append(message)

    def load_lines(self) -> list[str]:
        if not self.path.exists():
            return []
        return self.path.read_text(encoding="utf-8").splitlines()
