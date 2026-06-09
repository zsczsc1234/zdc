from pathlib import Path

from lan_chat.config import ProjectConfig
from lan_chat.workspace import WorkspacePaths


def test_workspace_paths_create_runtime_and_reports(tmp_path: Path) -> None:
    workspace = WorkspacePaths.from_root(tmp_path).ensure()
    config = ProjectConfig()

    session_root = workspace.session_root("alice")
    report_path = workspace.report_path("alice", config)

    assert session_root.exists()
    assert report_path.parent.exists()
