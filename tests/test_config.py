from pathlib import Path

from lan_chat.config import ProjectConfig


def test_project_config_from_file(tmp_path: Path) -> None:
    config_file = tmp_path / "defaults.toml"
    config_file.write_text(
        "project_name = 'Configured Chat'\ntransfer_chunk_size = 1024\ndefault_status = 'busy'\n",
        encoding="utf-8",
    )

    config = ProjectConfig.from_file(config_file)
    assert config.project_name == "Configured Chat"
    assert config.transfer_chunk_size == 1024
    assert config.default_status == "busy"
