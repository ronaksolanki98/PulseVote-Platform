import multiprocessing

workers = multiprocessing.cpu_count() * 2 + 1
bind = "0.0.0.0:80"
accesslog = "-"
errorlog = "-"
keepalive = 5
timeout = 30
