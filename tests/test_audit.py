from pathlib import Path

from lan_chat.audit import RepositoryPolicy


def test_repository_policy_reports_no_han_in_maintained_paths() -> None:
    report = RepositoryPolicy(Path.cwd()).scan_for_han()
    assert report.ok, report.violations
    assert report.scanned_files > 0
