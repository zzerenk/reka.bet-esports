from os import environ
# Paketi içeri alıyoruz
from reka_bet_api import app

if __name__ == '__main__':
    HOST = environ.get('SERVER_HOST', 'localhost')
    try:
        PORT = int(environ.get('SERVER_PORT', '5555'))
    except ValueError:
        PORT = 5555
    
    # debug=True geliştirme yaparken hayat kurtarır
    app.run(HOST, PORT, debug=True)