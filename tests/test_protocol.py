from lan_chat.protocol import ProtocolCodec


def test_chat_round_trip() -> None:
    codec = ProtocolCodec()
    envelope = codec.encode_chat("alice", "hello")
    parsed = codec.parse_line(envelope.encode())
    author, body = codec.decode_chat(parsed)
    assert author == "alice"
    assert body == "hello"


def test_project_metadata_round_trip() -> None:
    codec = ProtocolCodec()
    envelope = codec.encode_project("LAN Chat Modern Core", "Modernization layer")
    parsed = codec.parse_line(envelope.encode())
    assert parsed.header == codec.PROJECT
    assert parsed.payload == "LAN Chat Modern Core|Modernization layer"
