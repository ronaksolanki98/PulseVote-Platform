import os

from app.vote.src.config import VoteConfig


def test_vote_defaults(monkeypatch):
    monkeypatch.delenv("OPTION_A", raising=False)
    monkeypatch.delenv("OPTION_B", raising=False)
    monkeypatch.setenv("REDIS_HOST", "redis")

    config = VoteConfig.from_env()

    assert config.option_a == "Cats"
    assert config.option_b == "Dogs"
    assert config.redis_db == 0
