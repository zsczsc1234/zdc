from __future__ import annotations

from dataclasses import dataclass
from pathlib import Path
import re


HAN_PATTERN = re.compile(r"[\u3400-\u4dbf\u4e00-\u9fff\uf900-\ufaff]")


@dataclass(slots=True)
class PolicyReport:
    scanned_files: int
    violations: list[str]

    @property
    def ok(self) -> bool:
        return not self.violations


class RepositoryPolicy:
    def __init__(self, root: Path) -> None:
        self.root = root

    def maintained_paths(self) -> list[Path]:
        return [
            self.root / "README.md",
            self.root / "CHANGELOG.md",
            self.root / "legacy-notes.txt",
            self.root / "pyproject.toml",
            self.root / ".gitignore",
            self.root / ".github",
            self.root / "config",
            self.root / "docs",
            self.root / "src",
            self.root / "tests",
            self.root / "legacy_chat_desktop",
            self.root / "Send",
            self.root / "Receive",
        ]

    def scan_for_han(self) -> PolicyReport:
        violations: list[str] = []
        scanned_files = 0
        for base in self.maintained_paths():
            if not base.exists():
                continue
            if base.is_file():
                scanned_files += 1
                if self._has_han(base):
                    violations.append(str(base.relative_to(self.root)))
                continue
            for candidate in sorted(path for path in base.rglob("*") if path.is_file()):
                scanned_files += 1
                if self._has_han(candidate):
                    violations.append(str(candidate.relative_to(self.root)))
        return PolicyReport(scanned_files=scanned_files, violations=violations)

    def _has_han(self, path: Path) -> bool:
        try:
            text = path.read_text(encoding="utf-8")
        except UnicodeDecodeError:
            return False
        return bool(HAN_PATTERN.search(text))
