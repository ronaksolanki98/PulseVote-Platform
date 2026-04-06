import json
import logging
import random
import socket
from flask import Flask, g, make_response, render_template, request, jsonify
from redis import Redis, RedisError

from .config import VoteConfig


def create_app(config: VoteConfig | None = None) -> Flask:
    config = config or VoteConfig.from_env()

    app = Flask(
        __name__,
        template_folder="templates",
        static_folder="static",
    )

    app.config["VOTE_CONFIG"] = config

    gunicorn_logger = logging.getLogger("gunicorn.error")
    if gunicorn_logger.handlers:
        app.logger.handlers.extend(gunicorn_logger.handlers)
        app.logger.setLevel(logging.INFO)
    else:
        logging.basicConfig(level=logging.INFO)

    def get_redis() -> Redis:
        if not hasattr(g, "redis_client"):
            app.logger.debug("Connecting to Redis at %s", config.redis_url)
            g.redis_client = Redis.from_url(
                config.redis_url,
                socket_timeout=config.redis_socket_timeout,
                retry_on_timeout=config.redis_retry_on_timeout,
                decode_responses=True,
            )
        return g.redis_client

    @app.teardown_appcontext
    def close_connection(exception=None):
        redis_client = getattr(g, "redis_client", None)
        if redis_client:
            app.logger.debug("Closing Redis connection")
            redis_client.close()

    @app.route("/health")
    def healthcheck():
        return jsonify(status="ok", host=socket.gethostname())

    @app.route("/", methods=["GET", "POST"])
    def vote_page():
        config = app.config["VOTE_CONFIG"]
        voter_id = request.cookies.get("voter_id")
        if not voter_id:
            voter_id = hex(random.getrandbits(64))[2:-1]

        vote_choice = None
        if request.method == "POST":
            vote_choice = request.form.get("vote")
            if vote_choice:
                try:
                    redis = get_redis()
                    payload = json.dumps({"voter_id": voter_id, "vote": vote_choice})
                    redis.rpush("votes", payload)
                    app.logger.info("Queued vote %s from %s", vote_choice, voter_id)
                except RedisError as exc:
                    app.logger.error("Redis issue while queuing vote: %s", exc)

        resp = make_response(
            render_template(
                "index.html",
                option_a=config.option_a,
                option_b=config.option_b,
                hostname=socket.gethostname(),
                vote=vote_choice,
            )
        )
        resp.set_cookie("voter_id", voter_id, httponly=True, samesite="Lax")
        return resp

    return app


def main() -> None:
    app = create_app()
    app.run(host="0.0.0.0", port=80)


app = create_app()

if __name__ == "__main__":
    main()
