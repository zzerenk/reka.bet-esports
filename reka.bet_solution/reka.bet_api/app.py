import os
from flask import Flask
from flask_cors import CORS
from dotenv import load_dotenv

# Mevcut importlar
from routes.matches import matches_bp
from routes.tournaments import tournaments_bp
from routes.teams import teams_bp
from routes.auth import auth_bp
from routes.betting import betting_bp
from routes.users import users_bp
from routes.admin import admin_bp
from routes.stats import stats_bp
from routes.moderator import mod_bp

load_dotenv()

app = Flask(__name__)

# GÜNCELLEME BURADA: 5176 portlarını ekledik
CORS(app, resources={
    r"/api/*": {
        "origins": [
            "http://localhost:5001", "https://localhost:5001",
            "http://localhost:5176", "https://localhost:5176" 
        ],
        "methods": ["GET", "POST", "PUT", "DELETE"],
        "allow_headers": ["Content-Type", "Authorization"]
    }
})

# Blueprintleri kaydet
app.register_blueprint(matches_bp)
app.register_blueprint(tournaments_bp)
app.register_blueprint(teams_bp)
app.register_blueprint(auth_bp)
app.register_blueprint(betting_bp)
app.register_blueprint(users_bp)
app.register_blueprint(admin_bp)
app.register_blueprint(stats_bp)
app.register_blueprint(mod_bp)

@app.route('/api/health', methods=['GET'])
def health_check():
    return {"status": "ok", "message": "Reka.Bet API Full Mod"}

if __name__ == '__main__':
    debug_mode = os.getenv("FLASK_DEBUG", "True") == "True"
    app.run(host='0.0.0.0', port=5000, debug=debug_mode)