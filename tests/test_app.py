from pathlib import Path

from lan_chat.app import ChatApplication


def test_application_creates_report_and_service(tmp_path: Path) -> None:
    config_dir = tmp_path / "config"
    config_dir.mkdir()
    (config_dir / "defaults.toml").write_text(
        "project_name = 'Demo Chat'\nproject_purpose = 'Demo runtime for tests'\nreport_file_name = 'report.md'\n",
        encoding="utf-8",
    )

    app = ChatApplication(tmp_path)
    service = app.create_service("smoke", "alice")
    service.open_session(remote_user="bob", remote_host="127.0.0.1")
    service.send_chat("hello")
    report_path = app.create_report(service, "smoke")

    assert app.describe().startswith("Demo Chat")
    assert report_path.exists()
    assert "hello" in report_path.read_text(encoding="utf-8")
