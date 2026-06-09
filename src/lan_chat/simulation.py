from __future__ import annotations

from dataclasses import dataclass
from pathlib import Path

from lan_chat.config import ProjectConfig
from lan_chat.service import ChatService


@dataclass(slots=True)
class SimulationResult:
    outbound_lines: list[str]
    inbound_lines: list[str]
    history_lines: list[str]


class SimulationRunner:
    def __init__(self, root: Path, config: ProjectConfig | None = None) -> None:
        self.root = root
        self.config = config or ProjectConfig()

    def run(self) -> SimulationResult:
        alice_root = self.root / "alice"
        bob_root = self.root / "bob"
        alice = ChatService(alice_root, local_user="alice", config=self.config)
        bob = ChatService(bob_root, local_user="bob", config=self.config)

        outbound = alice.open_session(remote_user="bob", remote_host="127.0.0.1")
        for line in outbound:
            bob.receive_line(line)

        inbound = bob.open_session(remote_user="alice", remote_host="127.0.0.1")
        for line in inbound:
            alice.receive_line(line)

        alice_chat = alice.send_chat("ping from alice")
        bob.receive_line(alice_chat)

        bob_chat = bob.send_chat("pong from bob")
        alice.receive_line(bob_chat)

        alice_status = alice.update_status(self.config.default_status)
        bob.receive_line(alice_status)

        merged_history = alice.history.load_lines() + bob.history.load_lines()
        return SimulationResult(outbound_lines=outbound, inbound_lines=inbound, history_lines=merged_history)
