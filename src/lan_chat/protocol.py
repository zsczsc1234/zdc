from __future__ import annotations

from lan_chat.models import MessageEnvelope


class ProtocolCodec:
    CHAT = "MSG"
    DISCONNECT = "BYE"
    HELLO = "HELLO"
    STATUS = "STATUS"
    FILE = "FILE"
    PROJECT = "PROJECT"

    def encode_chat(self, author: str, body: str) -> MessageEnvelope:
        return MessageEnvelope(self.CHAT, f"{author}|{body}")

    def decode_chat(self, envelope: MessageEnvelope) -> tuple[str, str]:
        self._assert_header(envelope, self.CHAT)
        author, body = envelope.payload.split("|", 1)
        return author, body

    def encode_hello(self, user_name: str) -> MessageEnvelope:
        return MessageEnvelope(self.HELLO, user_name)

    def encode_disconnect(self, reason: str) -> MessageEnvelope:
        return MessageEnvelope(self.DISCONNECT, reason)

    def encode_status(self, status: str) -> MessageEnvelope:
        return MessageEnvelope(self.STATUS, status)

    def encode_project(self, project_name: str, project_purpose: str) -> MessageEnvelope:
        return MessageEnvelope(self.PROJECT, f"{project_name}|{project_purpose}")

    def encode_file(self, file_name: str, total_bytes: int, chunk_count: int) -> MessageEnvelope:
        return MessageEnvelope(self.FILE, f"{file_name}|{total_bytes}|{chunk_count}")

    def parse_line(self, line: str) -> MessageEnvelope:
        header, payload = line.split("|", 1)
        return MessageEnvelope(header, payload)

    def _assert_header(self, envelope: MessageEnvelope, expected: str) -> None:
        if envelope.header != expected:
            raise ValueError(f"Expected {expected}, got {envelope.header}")
