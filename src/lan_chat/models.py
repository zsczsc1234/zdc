from __future__ import annotations

from dataclasses import dataclass, field
from datetime import datetime, timezone
from pathlib import Path
from typing import Iterable


def utc_now() -> datetime:
    return datetime.now(timezone.utc)


@dataclass(slots=True)
class ChatMessage:
    author: str
    body: str
    created_at: datetime = field(default_factory=utc_now)
    kind: str = "chat"

    def render(self) -> str:
        timestamp = self.created_at.isoformat()
        return f"{timestamp} | {self.kind} | {self.author} | {self.body}"


@dataclass(slots=True)
class MessageEnvelope:
    header: str
    payload: str

    def encode(self) -> str:
        return f"{self.header}|{self.payload}"


@dataclass(slots=True)
class FileTransferRequest:
    source_path: Path
    receiver: str
    chunk_size: int = 4096

    @property
    def file_name(self) -> str:
        return self.source_path.name

    @property
    def total_bytes(self) -> int:
        return self.source_path.stat().st_size


@dataclass(slots=True)
class FileTransferPlan:
    file_name: str
    total_bytes: int
    chunk_size: int
    chunk_count: int

    def summary(self) -> str:
        return f"{self.file_name}:{self.total_bytes}:{self.chunk_size}:{self.chunk_count}"


@dataclass(slots=True)
class SessionState:
    project_name: str
    project_purpose: str
    local_user: str
    remote_user: str | None = None
    remote_host: str | None = None
    connected: bool = False
    status: str = "idle"
    log: list[ChatMessage] = field(default_factory=list)

    def attach(self, remote_user: str, remote_host: str) -> None:
        self.remote_user = remote_user
        self.remote_host = remote_host
        self.connected = True
        self.status = "connected"

    def detach(self) -> None:
        self.connected = False
        self.status = "idle"

    def record(self, message: ChatMessage) -> ChatMessage:
        self.log.insert(0, message)
        return message

    def export_lines(self) -> Iterable[str]:
        for item in self.log:
            yield item.render()
