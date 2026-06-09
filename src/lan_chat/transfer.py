from __future__ import annotations

from math import ceil
from pathlib import Path

from lan_chat.models import FileTransferPlan, FileTransferRequest


class FileTransferPlanner:
    def build_plan(self, request: FileTransferRequest) -> FileTransferPlan:
        total_bytes = request.total_bytes
        chunk_size = request.chunk_size
        if chunk_size <= 0:
            raise ValueError("chunk_size must be positive")
        chunk_count = 0 if total_bytes == 0 else ceil(total_bytes / chunk_size)
        return FileTransferPlan(
            file_name=request.file_name,
            total_bytes=total_bytes,
            chunk_size=chunk_size,
            chunk_count=chunk_count,
        )

    def chunk_file(self, request: FileTransferRequest) -> list[bytes]:
        path = Path(request.source_path)
        chunks: list[bytes] = []
        with path.open("rb") as handle:
            while True:
                data = handle.read(request.chunk_size)
                if not data:
                    break
                chunks.append(data)
        return chunks
