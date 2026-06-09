from __future__ import annotations

from dataclasses import dataclass
from pathlib import Path

from lan_chat.models import ChatMessage, SessionState
from lan_chat.transfer import FileTransferPlanner


@dataclass(frozen=True, slots=True)
class SessionReport:
    title: str
    summary: str
    metrics: dict[str, str]
    recent_lines: list[str]

    def to_markdown(self) -> str:
        lines = [f"# {self.title}", "", self.summary, "", "## Metrics", ""]
        for key, value in self.metrics.items():
            lines.append(f"- {key}: {value}")
        lines.extend(["", "## Recent Activity", ""])
        for line in self.recent_lines:
            lines.append(f"- {line}")
        lines.append("")
        return "\n".join(lines)


class SessionReporter:
    def __init__(self, planner: FileTransferPlanner) -> None:
        self.planner = planner

    def build(self, state: SessionState) -> SessionReport:
        total_messages = sum(1 for item in state.log if item.kind == "chat")
        total_events = sum(1 for item in state.log if item.kind == "event")
        total_status = sum(1 for item in state.log if item.kind == "status")
        recent_lines = [item.render() for item in state.log[:8]]
        summary = (
            f"Session for {state.local_user}. "
            f"Connected={state.connected}. "
            f"Remote={state.remote_user or 'none'}. "
            f"Purpose={state.project_purpose}"
        )
        metrics = {
            "status": state.status,
            "chat_messages": str(total_messages),
            "events": str(total_events),
            "status_updates": str(total_status),
        }
        return SessionReport(
            title=f"{state.project_name} session report",
            summary=summary,
            metrics=metrics,
            recent_lines=recent_lines,
        )

    def write(self, report: SessionReport, target: Path) -> Path:
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_text(report.to_markdown(), encoding="utf-8")
        return target
