from __future__ import annotations

import tempfile
import tkinter as tk
from pathlib import Path
from tkinter import ttk

from lan_chat.app import ChatApplication


class ChatDashboard(ttk.Frame):
    def __init__(self, master: tk.Misc, root: Path) -> None:
        super().__init__(master, padding=16)
        self.application = ChatApplication(root)
        self.service = self.application.create_service("dashboard", "operator")
        self.service.open_session(remote_user="demo-peer", remote_host="127.0.0.1")
        self.service.send_chat("Dashboard boot sequence complete")
        self.service.update_status(self.application.config.default_status)
        sample_file = self.application.workspace.session_root("dashboard") / "sample-payload.bin"
        sample_file.write_bytes(b"demo" * 2048)
        self.transfer_header, self.transfer_chunks = self.service.plan_file_transfer(sample_file, "demo-peer")
        self.report_path = self.application.create_report(self.service, "dashboard")
        self.policy_report = self.application.audit()
        self._build()
        self._populate()

    def _build(self) -> None:
        self.pack(fill="both", expand=True)
        self.columnconfigure(0, weight=3)
        self.columnconfigure(1, weight=2)
        self.rowconfigure(1, weight=1)

        header = ttk.Frame(self)
        header.grid(row=0, column=0, columnspan=2, sticky="ew", pady=(0, 12))
        header.columnconfigure(0, weight=1)

        self.title_label = ttk.Label(header, text=self.application.config.project_name, font=("Segoe UI", 18, "bold"))
        self.title_label.grid(row=0, column=0, sticky="w")
        self.subtitle_label = ttk.Label(header, text=self.application.config.project_purpose, foreground="#55606e")
        self.subtitle_label.grid(row=1, column=0, sticky="w", pady=(4, 0))

        stats = ttk.LabelFrame(self, text="Session Overview", padding=12)
        stats.grid(row=1, column=0, sticky="nsew", padx=(0, 12))
        stats.columnconfigure((0, 1, 2), weight=1)

        self.status_card = self._metric_card(stats, 0, 0, "Status")
        self.messages_card = self._metric_card(stats, 0, 1, "Messages")
        self.events_card = self._metric_card(stats, 0, 2, "Events")
        self.audit_card = self._metric_card(stats, 1, 0, "Policy")
        self.transfers_card = self._metric_card(stats, 1, 1, "Transfer Chunks")
        self.report_card = self._metric_card(stats, 1, 2, "Report File")

        notebook = ttk.Notebook(self)
        notebook.grid(row=2, column=0, sticky="nsew", padx=(0, 12), pady=(12, 0))

        transcript_tab = ttk.Frame(notebook, padding=12)
        activity_tab = ttk.Frame(notebook, padding=12)
        transfer_tab = ttk.Frame(notebook, padding=12)
        notebook.add(transcript_tab, text="Transcript")
        notebook.add(activity_tab, text="Activity")
        notebook.add(transfer_tab, text="Transfer")

        self.transcript_list = tk.Listbox(transcript_tab, borderwidth=0, highlightthickness=0)
        self.transcript_list.pack(fill="both", expand=True)

        self.activity_tree = ttk.Treeview(activity_tab, columns=("kind", "body"), show="headings", height=8)
        self.activity_tree.heading("kind", text="Kind")
        self.activity_tree.heading("body", text="Body")
        self.activity_tree.column("kind", width=100, anchor="center")
        self.activity_tree.column("body", width=520)
        self.activity_tree.pack(fill="both", expand=True)

        self.transfer_tree = ttk.Treeview(transfer_tab, columns=("field", "value"), show="headings", height=6)
        self.transfer_tree.heading("field", text="Field")
        self.transfer_tree.heading("value", text="Value")
        self.transfer_tree.column("field", width=140, anchor="center")
        self.transfer_tree.column("value", width=420)
        self.transfer_tree.pack(fill="both", expand=True)

        sidebar = ttk.Frame(self)
        sidebar.grid(row=1, column=1, rowspan=2, sticky="nsew")
        sidebar.rowconfigure(1, weight=1)
        sidebar.columnconfigure(0, weight=1)

        purpose_box = ttk.LabelFrame(sidebar, text="Purpose", padding=12)
        purpose_box.grid(row=0, column=0, sticky="ew")
        self.purpose_text = ttk.Label(purpose_box, wraplength=280, justify="left")
        self.purpose_text.pack(fill="x")

        notes_box = ttk.LabelFrame(sidebar, text="Maintainer Notes", padding=12)
        notes_box.grid(row=1, column=0, sticky="nsew", pady=(12, 0))
        self.notes = tk.Text(notes_box, wrap="word", height=18, borderwidth=0, highlightthickness=0)
        self.notes.pack(fill="both", expand=True)

    def _metric_card(self, parent: ttk.Frame, row: int, column: int, title: str) -> ttk.Label:
        frame = ttk.Frame(parent, padding=10, relief="ridge")
        frame.grid(row=row, column=column, sticky="nsew", padx=6, pady=6)
        parent.rowconfigure(row, weight=1)
        parent.columnconfigure(column, weight=1)
        ttk.Label(frame, text=title, foreground="#55606e").pack(anchor="w")
        value = ttk.Label(frame, text="-", font=("Segoe UI", 15, "bold"))
        value.pack(anchor="w", pady=(8, 0))
        return value

    def _populate(self) -> None:
        metrics = self.service.metrics()
        self.status_card.configure(text=str(metrics["status"]).title())
        self.messages_card.configure(text=str(metrics["chat_messages"]))
        self.events_card.configure(text=str(metrics["events"]))
        self.audit_card.configure(text="Clean" if self.policy_report.ok else "Attention")
        self.transfers_card.configure(text=str(len(self.transfer_chunks)))
        self.report_card.configure(text=self.report_path.name)

        self.purpose_text.configure(text=(
            "This dashboard is intentionally simple, but it is not a toy label-and-box screen. "
            "It reads real service state, transfer planning output, report generation, and repository policy data."
        ))

        for message in self.service.recent_messages(limit=12):
            self.transcript_list.insert("end", f"[{message.kind}] {message.author}: {message.body}")
            self.activity_tree.insert("", "end", values=(message.kind, message.body))

        transfer_rows = {
            "header": self.transfer_header,
            "chunks": len(self.transfer_chunks),
            "first_chunk_bytes": len(self.transfer_chunks[0]) if self.transfer_chunks else 0,
            "report": self.report_path.name,
        }
        for key, value in transfer_rows.items():
            self.transfer_tree.insert("", "end", values=(key, value))

        self.notes.insert(
            "1.0",
            "The desktop VB.NET sample is still here for migration reference.\n\n"
            "The Python path is now the main engineering lane. It has config loading, workspace bootstrapping, "
            "service orchestration, transfer planning, report generation, audit checks, and tests.\n\n"
            f"Repository policy status: {'clean' if self.policy_report.ok else 'violations found'}.\n"
            f"Generated report: {self.report_path.name}.\n"
        )
        self.notes.configure(state="disabled")


def launch_gui(root: Path | None = None) -> int:
    workspace_root = root or Path(tempfile.mkdtemp(prefix="lan-chat-gui-"))
    app = tk.Tk()
    app.title("LAN Chat Dashboard")
    app.geometry("1180x760")
    ChatDashboard(app, workspace_root)
    app.mainloop()
    return 0
