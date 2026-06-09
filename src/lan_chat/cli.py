from __future__ import annotations

import argparse
import tempfile
from pathlib import Path

from lan_chat.app import ChatApplication
from lan_chat.gui import launch_gui


def build_parser() -> argparse.ArgumentParser:
    parser = argparse.ArgumentParser(description="LAN Chat modernization utilities")
    subcommands = parser.add_subparsers(dest="command", required=True)

    describe = subcommands.add_parser("describe", help="Print the current project purpose")
    describe.add_argument("--workspace", type=Path, default=Path("."))

    simulate = subcommands.add_parser("simulate", help="Run a local in-process workflow simulation")
    simulate.add_argument("--workspace", type=Path, default=Path("."))

    audit = subcommands.add_parser("audit", help="Scan maintained artifacts for repository policy violations")
    audit.add_argument("--workspace", type=Path, default=Path("."))

    report = subcommands.add_parser("report", help="Create a sample session report")
    report.add_argument("--workspace", type=Path, default=Path("."))
    report.add_argument("--session", default="manual")
    report.add_argument("--user", default="operator")

    gui = subcommands.add_parser("gui", help="Launch the local dashboard")
    gui.add_argument("--workspace", type=Path, default=None)

    return parser


def main() -> int:
    parser = build_parser()
    args = parser.parse_args()
    workspace = args.workspace if getattr(args, "workspace", None) is not None else Path(tempfile.mkdtemp(prefix="lan-chat-"))
    application = ChatApplication(workspace)

    if args.command == "describe":
        print(application.describe())
        return 0

    if args.command == "simulate":
        result = application.run_simulation()
        print(f"outbound={len(result.outbound_lines)} inbound={len(result.inbound_lines)} history={len(result.history_lines)}")
        return 0

    if args.command == "audit":
        report = application.audit()
        if report.ok:
            print(f"policy=ok scanned_files={report.scanned_files}")
            return 0
        print(f"policy=failed scanned_files={report.scanned_files} violations={','.join(report.violations)}")
        return 1

    if args.command == "report":
        service = application.create_service(args.session, args.user)
        service.open_session(remote_user="demo-peer", remote_host="127.0.0.1")
        service.send_chat("Session report requested from CLI")
        service.update_status(application.config.default_status)
        report_path = application.create_report(service, args.session)
        print(report_path)
        return 0

    if args.command == "gui":
        return launch_gui(workspace)

    parser.print_help()
    return 1


if __name__ == "__main__":
    raise SystemExit(main())
