from __future__ import annotations

import os
from dataclasses import dataclass


@dataclass
class VoteConfig:
    option_a: str
    option_b: str
    redis_host: str
    redis_port: int
    redis_db: int
    redis_url: str
    redis_socket_timeout: int
    redis_retry_on_timeout: bool

    @classmethod
    def from_env(cls) -> 'VoteConfig':
        redis_host = os.getenv('REDIS_HOST', 'redis')
        redis_port = int(os.getenv('REDIS_PORT', '6379'))
        redis_db = int(os.getenv('REDIS_DB', '0'))
        redis_url = os.getenv('REDIS_URL', f'redis://{redis_host}:{redis_port}/{redis_db}')

        return cls(
            option_a=os.getenv('OPTION_A', 'Cats'),
            option_b=os.getenv('OPTION_B', 'Dogs'),
            redis_host=redis_host,
            redis_port=redis_port,
            redis_db=redis_db,
            redis_url=redis_url,
            redis_socket_timeout=int(os.getenv('REDIS_SOCKET_TIMEOUT', '5')),
            redis_retry_on_timeout=bool(int(os.getenv('REDIS_RETRY_ON_TIMEOUT', '1'))),
        )
