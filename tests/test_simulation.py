from pathlib import Path

from lan_chat.simulation import SimulationRunner


def test_simulation_produces_history(tmp_path: Path) -> None:
    result = SimulationRunner(tmp_path).run()

    assert len(result.outbound_lines) == 2
    assert len(result.inbound_lines) == 2
    assert any("ping from alice" in line for line in result.history_lines)
    assert any("pong from bob" in line for line in result.history_lines)
