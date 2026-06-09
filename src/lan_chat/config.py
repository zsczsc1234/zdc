from __future__ import annotations

from dataclasses import dataclass
from pathlib import Path
import tomllib


@dataclass(frozen=True, slots=True)
class ProjectConfig:
    project_name: str = "LAN Chat Modern Core"
    project_purpose: str = "Provide a testable modernization layer for legacy LAN chat, state sync, and file transfer flows"
    chat_port: int = 9999
    file_port: int = 8888
    history_file_name: str = "history.log"
    transfer_chunk_size: int = 4096
    report_file_name: str = "session-report.md"
    default_status: str = "available"

    @classmethod
    def from_file(cls, file_path: Path) -> "ProjectConfig":
        data = tomllib.loads(file_path.read_text(encoding="utf-8"))
        return cls(
            project_name=data.get("project_name", cls.project_name),
            project_purpose=data.get("project_purpose", cls.project_purpose),
            chat_port=data.get("chat_port", cls.chat_port),
            file_port=data.get("file_port", cls.file_port),
            history_file_name=data.get("history_file_name", cls.history_file_name),
            transfer_chunk_size=data.get("transfer_chunk_size", cls.transfer_chunk_size),
            report_file_name=data.get("report_file_name", cls.report_file_name),
            default_status=data.get("default_status", cls.default_status),
        )

    def history_path(self, root: Path) -> Path:
        return root / self.history_file_name

    def report_path(self, root: Path) -> Path:
        return root / self.report_file_name
