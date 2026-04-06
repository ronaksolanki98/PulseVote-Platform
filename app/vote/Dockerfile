FROM python:3.11-slim AS builder

ENV PYTHONDONTWRITEBYTECODE=1
ENV PYTHONUNBUFFERED=1
ENV VOTE_APP_HOME=/app

WORKDIR ${VOTE_APP_HOME}

COPY requirements.txt ./requirements.txt
RUN pip install --no-cache-dir -r requirements.txt

COPY src src
COPY gunicorn.conf.py .

FROM builder AS dev
RUN pip install --no-cache-dir watchdog
ENV FLASK_APP=src.app:app
ENV FLASK_ENV=development
CMD ["flask", "run", "--host", "0.0.0.0", "--port", "80"]

FROM builder AS final
EXPOSE 80
CMD ["gunicorn", "--config", "gunicorn.conf.py", "src.app:app"]
