from pathlib import Path

from lan_chat.service import ChatService


def test_session_lifecycle_and_history(tmp_path: Path) -> None:
    service = ChatService(root=tmp_path, local_user="alice")
    outbound = service.open_session(remote_user="bob", remote_host="127.0.0.1")
    assert len(outbound) == 2

    encoded_chat = service.send_chat("hello bob")
    assert encoded_chat.startswith("MSG|")

    loaded = service.history.load_lines()
    assert any("hello bob" in line for line in loaded)

    bye = service.close_session()
    assert bye.startswith("BYE|")
    assert service.state.connected is False


def test_file_transfer_plan_uses_chunking(tmp_path: Path) -> None:
    source = tmp_path / "sample.bin"
    source.write_bytes(b"abcdef" * 1000)

    service = ChatService(root=tmp_path / "runtime", local_user="alice")
    service.open_session(remote_user="bob", remote_host="127.0.0.1")
    header, chunks = service.plan_file_transfer(source_path=source, receiver="bob")

    assert header.startswith("FILE|")
    assert len(chunks) > 1
    assert sum(len(chunk) for chunk in chunks) == source.stat().st_size
