from __future__ import annotations

from pathlib import Path

from lan_chat.config import ProjectConfig
from lan_chat.history import HistoryStore
from lan_chat.models import ChatMessage, FileTransferRequest, SessionState
from lan_chat.protocol import ProtocolCodec
from lan_chat.transfer import FileTransferPlanner


class ChatService:
    def __init__(self, root: Path, local_user: str, config: ProjectConfig | None = None) -> None:
        self.config = config or ProjectConfig()
        self.codec = ProtocolCodec()
        self.history = HistoryStore(self.config.history_path(root))
        self.transfer = FileTransferPlanner()
        self.state = SessionState(
            project_name=self.config.project_name,
            project_purpose=self.config.project_purpose,
            local_user=local_user,
            status="idle",
        )

    def describe_project(self) -> str:
        return f"{self.state.project_name}: {self.state.project_purpose}"

    def open_session(self, remote_user: str, remote_host: str) -> list[str]:
        self.state.attach(remote_user=remote_user, remote_host=remote_host)
        return [
            self.codec.encode_project(self.state.project_name, self.state.project_purpose).encode(),
            self.codec.encode_hello(self.state.local_user).encode(),
        ]

    def close_session(self, reason: str = "normal_shutdown") -> str:
        self.state.detach()
        return self.codec.encode_disconnect(reason).encode()

    def update_status(self, status: str) -> str:
        self.state.status = status
        message = ChatMessage(author=self.state.local_user, body=status, kind="status")
        self.state.record(message)
        self.history.append(message)
        return self.codec.encode_status(status).encode()

    def send_chat(self, body: str) -> str:
        if not self.state.connected:
            raise RuntimeError("session is not connected")
        message = ChatMessage(author=self.state.local_user, body=body)
        self.state.record(message)
        self.history.append(message)
        return self.codec.encode_chat(self.state.local_user, body).encode()

    def receive_line(self, line: str) -> ChatMessage:
        envelope = self.codec.parse_line(line)
        if envelope.header == self.codec.CHAT:
            author, body = self.codec.decode_chat(envelope)
            message = ChatMessage(author=author, body=body)
        elif envelope.header == self.codec.STATUS:
            message = ChatMessage(author=self.state.remote_user or "remote", body=envelope.payload, kind="status")
        elif envelope.header == self.codec.HELLO:
            self.state.remote_user = envelope.payload
            message = ChatMessage(author="system", body=f"connected:{envelope.payload}", kind="event")
        elif envelope.header == self.codec.PROJECT:
            message = ChatMessage(author="system", body=f"project:{envelope.payload}", kind="event")
        elif envelope.header == self.codec.DISCONNECT:
            self.state.detach()
            message = ChatMessage(author="system", body=f"disconnect:{envelope.payload}", kind="event")
        elif envelope.header == self.codec.FILE:
            message = ChatMessage(author="system", body=f"file:{envelope.payload}", kind="event")
        else:
            raise ValueError(f"Unsupported header: {envelope.header}")
        self.state.record(message)
        self.history.append(message)
        return message

    def plan_file_transfer(self, source_path: Path, receiver: str) -> tuple[str, list[bytes]]:
        request = FileTransferRequest(
            source_path=source_path,
            receiver=receiver,
            chunk_size=self.config.transfer_chunk_size,
        )
        plan = self.transfer.build_plan(request)
        header = self.codec.encode_file(plan.file_name, plan.total_bytes, plan.chunk_count).encode()
        chunks = self.transfer.chunk_file(request)
        event = ChatMessage(author="system", body=f"planned_transfer:{plan.summary()}", kind="event")
        self.state.record(event)
        self.history.append(event)
        return header, chunks

    def metrics(self) -> dict[str, int | str]:
        return {
            "log_entries": len(self.state.log),
            "chat_messages": sum(1 for item in self.state.log if item.kind == "chat"),
            "events": sum(1 for item in self.state.log if item.kind == "event"),
            "status_updates": sum(1 for item in self.state.log if item.kind == "status"),
            "connected": int(self.state.connected),
            "status": self.state.status,
        }

    def recent_messages(self, limit: int = 8) -> list[ChatMessage]:
        return self.state.log[:limit]
