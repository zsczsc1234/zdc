from pathlib import Path

from lan_chat.cli import main


def test_describe_command(capsys, tmp_path: Path, monkeypatch) -> None:
    monkeypatch.setattr("sys.argv", ["lan_chat", "describe", "--workspace", str(tmp_path)])
    exit_code = main()
    captured = capsys.readouterr()
    assert exit_code == 0
    assert "LAN Chat Modern Core" in captured.out


def test_audit_command(capsys, monkeypatch) -> None:
    monkeypatch.setattr("sys.argv", ["lan_chat", "audit", "--workspace", str(Path.cwd())])
    exit_code = main()
    captured = capsys.readouterr()
    assert exit_code == 0
    assert "policy=ok" in captured.out


def test_report_command(capsys, tmp_path: Path, monkeypatch) -> None:
    monkeypatch.setattr(
        "sys.argv",
        ["lan_chat", "report", "--workspace", str(tmp_path), "--session", "demo", "--user", "tester"],
    )
    exit_code = main()
    captured = capsys.readouterr()
    assert exit_code == 0
    assert captured.out.strip().endswith("session-report.md")
