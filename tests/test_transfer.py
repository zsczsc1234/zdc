from pathlib import Path

from lan_chat.models import FileTransferRequest
from lan_chat.transfer import FileTransferPlanner


def test_transfer_planner_reports_chunks(tmp_path: Path) -> None:
    sample = tmp_path / "payload.bin"
    sample.write_bytes(b"abc" * 5000)

    planner = FileTransferPlanner()
    request = FileTransferRequest(source_path=sample, receiver="bob", chunk_size=1024)
    plan = planner.build_plan(request)
    chunks = planner.chunk_file(request)

    assert plan.total_bytes == sample.stat().st_size
    assert plan.chunk_count == len(chunks)
    assert all(len(chunk) <= 1024 for chunk in chunks)
