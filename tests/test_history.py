from pathlib import Path

from lan_chat.history import HistoryStore
from lan_chat.models import ChatMessage


def test_history_store_persists_lines(tmp_path: Path) -> None:
    store = HistoryStore(tmp_path / "history.log")
    store.append(ChatMessage(author="alice", body="hello"))
    store.append(ChatMessage(author="bob", body="world"))

    lines = store.load_lines()
    assert len(lines) == 2
    assert any("hello" in line for line in lines)
    assert any("world" in line for line in lines)
