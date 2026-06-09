from __future__ import annotations

from dataclasses import dataclass
from pathlib import Path

from lan_chat.config import ProjectConfig


@dataclass(frozen=True, slots=True)
class WorkspacePaths:
    root: Path
    config_path: Path
    runtime_dir: Path
    reports_dir: Path

    @classmethod
    def from_root(cls, root: Path) -> "WorkspacePaths":
        return cls(
            root=root,
            config_path=root / "config" / "defaults.toml",
            runtime_dir=root / ".runtime",
            reports_dir=root / "reports",
        )

    def ensure(self) -> "WorkspacePaths":
        self.runtime_dir.mkdir(parents=True, exist_ok=True)
        self.reports_dir.mkdir(parents=True, exist_ok=True)
        return self

    def session_root(self, session_name: str) -> Path:
        path = self.runtime_dir / session_name
        path.mkdir(parents=True, exist_ok=True)
        return path

    def history_path(self, session_name: str, config: ProjectConfig) -> Path:
        return config.history_path(self.session_root(session_name))

    def report_path(self, session_name: str, config: ProjectConfig) -> Path:
        return self.reports_dir / f"{session_name}-{config.report_file_name}"
