from __future__ import annotations

from dataclasses import dataclass
from pathlib import Path

from lan_chat.audit import RepositoryPolicy
from lan_chat.config import ProjectConfig
from lan_chat.presence import PresenceCatalog
from lan_chat.reporting import SessionReport, SessionReporter
from lan_chat.service import ChatService
from lan_chat.simulation import SimulationRunner, SimulationResult
from lan_chat.transfer import FileTransferPlanner
from lan_chat.workspace import WorkspacePaths


@dataclass(slots=True)
class ApplicationContext:
    workspace: WorkspacePaths
    config: ProjectConfig
    policy: RepositoryPolicy
    presence: PresenceCatalog


class ChatApplication:
    def __init__(self, root: Path) -> None:
        self.workspace = WorkspacePaths.from_root(root).ensure()
        self.config = self._load_config(self.workspace)
        self.policy = RepositoryPolicy(root)
        self.presence = PresenceCatalog()
        self.reporter = SessionReporter(FileTransferPlanner())
        self.context = ApplicationContext(
            workspace=self.workspace,
            config=self.config,
            policy=self.policy,
            presence=self.presence,
        )

    def _load_config(self, workspace: WorkspacePaths) -> ProjectConfig:
        if workspace.config_path.exists():
            return ProjectConfig.from_file(workspace.config_path)
        return ProjectConfig()

    def create_service(self, session_name: str, local_user: str) -> ChatService:
        session_root = self.workspace.session_root(session_name)
        return ChatService(root=session_root, local_user=local_user, config=self.config)

    def create_report(self, service: ChatService, session_name: str) -> Path:
        report = self.reporter.build(service.state)
        return self.reporter.write(report, self.workspace.report_path(session_name, self.config))

    def run_simulation(self) -> SimulationResult:
        return SimulationRunner(self.workspace.runtime_dir, config=self.config).run()

    def describe(self) -> str:
        return f"{self.config.project_name}: {self.config.project_purpose}"

    def audit(self):
        return self.policy.scan_for_han()
