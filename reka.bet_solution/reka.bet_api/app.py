import os
from flask import Flask
from flask_cors import CORS
from dotenv import load_dotenv

# Route importları
from routes.matches import matches_bp
from routes.tournaments import tournaments_bp
# from routes.teams import teams_bp # Şimdilik kapalı, dosya oluşturulunca açarsın

# .env yükle
load_dotenv()

app = Flask(__name__)

# CORS: Frontend portuna (5001) izin ver
CORS(app, resources={
    r"/api/*": {
        "origins": ["http://localhost:5001", "https://localhost:5001"],
        "methods": ["GET", "POST", "PUT", "DELETE"],
        "allow_headers": ["Content-Type", "Authorization"]
    }
})

# Blueprintleri kaydet
app.register_blueprint(matches_bp)
app.register_blueprint(tournaments_bp)
# app.register_blueprint(teams_bp)

@app.route('/api/health', methods=['GET'])
def health_check():
    return {
        "status": "ok", 
        "message": "Reka.Bet API Calisiyor", 
        "db_host": os.getenv("DB_HOST") # Debug için (Production'da kaldırılabilir)
    }

if __name__ == '__main__':
    # Debug modunu .env'den de kontrol edebiliriz
    debug_mode = os.getenv("FLASK_DEBUG", "True") == "True"
    app.run(host='0.0.0.0', port=5000, debug=debug_mode)