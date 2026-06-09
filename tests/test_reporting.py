from pathlib import Path

from lan_chat.reporting import SessionReporter
from lan_chat.service import ChatService
from lan_chat.transfer import FileTransferPlanner


def test_session_report_contains_metrics(tmp_path: Path) -> None:
    service = ChatService(root=tmp_path / "runtime", local_user="alice")
    service.open_session(remote_user="bob", remote_host="127.0.0.1")
    service.send_chat("hello bob")
    service.update_status("available")

    reporter = SessionReporter(FileTransferPlanner())
    report = reporter.build(service.state)

    assert report.metrics["chat_messages"] == "1"
    assert any("hello bob" in line for line in report.recent_lines)
